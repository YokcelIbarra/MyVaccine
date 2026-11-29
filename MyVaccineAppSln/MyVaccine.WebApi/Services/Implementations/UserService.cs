using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using System.Transactions;
using AutoMapper;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using MyVaccine.WebApi.Dtos;
using MyVaccine.WebApi.Literals;
using MyVaccine.WebApi.Models;
using MyVaccine.WebApi.Repositories.Contracts;
using MyVaccine.WebApi.Services.Contracts;

namespace MyVaccine.WebApi.Services.Implementations;

public class UserService : IUserService
{
    private readonly UserManager<IdentityUser> _userManager;
    private readonly IUserRepository _userRepository;
    private readonly IBaseRepository<VaccineRecord> _vaccineRecords;
    private readonly IMapper _mapper;
    private readonly ILogger<UserService> _logger;
    private readonly string _jwtKey;

    public UserService(
        UserManager<IdentityUser> userManager,
        IUserRepository userRepository,
        IBaseRepository<VaccineRecord> vaccineRecords,
        IMapper mapper,
        ILogger<UserService> logger,
        IConfiguration configuration)
    {
        _userManager = userManager;
        _userRepository = userRepository;
        _vaccineRecords = vaccineRecords;
        _mapper = mapper;
        _logger = logger;
        _jwtKey = configuration["Jwt:Key"]
            ?? Environment.GetEnvironmentVariable(MyVaccineLiterals.JWT_KEY)
            ?? throw new InvalidOperationException("The JWT signing key is not configured.");
    }

    public async Task<AuthResponseDto> AddUserAsync(RegisterRequetDto request)
    {
        var response = new AuthResponseDto();
        try
        {
            var result = await _userRepository.AddUser(request);
            response.IsSuccess = result.Succeeded;
            response.Errors = result.Errors.Select(error => error.Description).ToArray();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "User registration failed due to an unexpected error.");
            response.IsSuccess = false;
            response.Errors = new[] { "Registration failed due to an unexpected server error." };
        }

        return response;
    }

    public async Task<AuthResponseDto> Login(LoginRequestDto request)
    {
        var response = new AuthResponseDto();
        try
        {
            var user = await _userManager.FindByNameAsync(request.Username);
            if (user == null || !await _userManager.CheckPasswordAsync(user, request.Password))
            {
                response.IsSuccess = false;
                return response;
            }

            var token = CreateToken(user);
            response.Token = new JwtSecurityTokenHandler().WriteToken(token);
            response.Expiration = token.ValidTo;
            response.IsSuccess = true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "User login failed due to an unexpected error.");
            response.IsSuccess = false;
            response.Errors = new[] { "Login failed due to an unexpected server error." };
        }

        return response;
    }

    public async Task<AuthResponseDto> RefreshToken(string username)
    {
        var response = new AuthResponseDto();
        try
        {
            var user = await _userManager.FindByNameAsync(username);
            if (user == null)
            {
                response.IsSuccess = false;
                return response;
            }

            var token = CreateToken(user);
            response.Token = new JwtSecurityTokenHandler().WriteToken(token);
            response.Expiration = token.ValidTo;
            response.IsSuccess = true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Token refresh failed due to an unexpected error.");
            response.IsSuccess = false;
            response.Errors = new[] { "Token refresh failed due to an unexpected server error." };
        }

        return response;
    }

    public async Task<IEnumerable<UserResponseDto>> GetAllProfiles()
    {
        var users = await _userRepository.GetAll().AsNoTracking().ToListAsync();
        return _mapper.Map<IEnumerable<UserResponseDto>>(users);
    }

    public async Task<UserResponseDto?> GetProfileById(int id)
    {
        var user = await _userRepository.FindByAsNoTracking(item => item.UserId == id)
            .FirstOrDefaultAsync();
        return user == null ? null : _mapper.Map<UserResponseDto>(user);
    }

    public async Task<(UserResponseDto? User, string[] Errors)> CreateProfile(UserCreateRequestDto request)
    {
        var result = await _userRepository.AddUser(new RegisterRequetDto
        {
            Username = request.Username,
            Password = request.Password,
            FirstName = request.FirstName,
            LastName = request.LastName
        });

        if (!result.Succeeded)
        {
            return (null, result.Errors.Select(error => error.Description).ToArray());
        }

        var identityUser = await _userManager.FindByNameAsync(request.Username);
        if (identityUser == null)
        {
            return (null, new[] { "The user account could not be retrieved after creation." });
        }

        var profile = await _userRepository.FindByAsNoTracking(
            user => user.AspNetUserId == identityUser.Id).FirstOrDefaultAsync();
        return profile == null
            ? (null, new[] { "The user profile could not be retrieved after creation." })
            : (_mapper.Map<UserResponseDto>(profile), Array.Empty<string>());
    }

    public async Task<UserResponseDto?> UpdateProfile(UserUpdateRequestDto request, int id)
    {
        var user = await _userRepository.FindBy(item => item.UserId == id).FirstOrDefaultAsync();
        if (user == null)
        {
            return null;
        }

        user.FirstName = request.FirstName;
        user.LastName = request.LastName;
        await _userRepository.Update(user);
        return _mapper.Map<UserResponseDto>(user);
    }

    public async Task<(bool Found, bool Conflict)> DeleteProfile(int id)
    {
        var user = await _userRepository.FindBy(item => item.UserId == id).FirstOrDefaultAsync();
        if (user == null)
        {
            return (false, false);
        }

        if (await _vaccineRecords.GetAll().AnyAsync(
            record => record.UserId == id || record.Dependent.UserId == id))
        {
            return (true, true);
        }

        var identityUser = await _userManager.FindByIdAsync(user.AspNetUserId);
        if (identityUser == null)
        {
            return (true, true);
        }

        using var transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);
        await _userRepository.Delete(user);

        var result = await _userManager.DeleteAsync(identityUser);
        if (!result.Succeeded)
        {
            return (true, true);
        }

        transaction.Complete();
        return (true, false);
    }

    public async Task<UserResponseDto?> GetUserInfo(string username)
    {
        var identityUser = await _userManager.FindByNameAsync(username);
        if (identityUser == null)
        {
            return null;
        }

        var user = await _userRepository.FindByAsNoTracking(
            profile => profile.AspNetUserId == identityUser.Id).FirstOrDefaultAsync();
        return user == null ? null : _mapper.Map<UserResponseDto>(user);
    }

    private JwtSecurityToken CreateToken(IdentityUser user)
    {
        var claims = new[] { new Claim(ClaimTypes.Name, user.UserName!) };
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtKey));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        return new JwtSecurityToken(
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(15),
            signingCredentials: credentials);
    }
}
