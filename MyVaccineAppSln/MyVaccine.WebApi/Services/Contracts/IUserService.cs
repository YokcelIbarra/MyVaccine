using MyVaccine.WebApi.Dtos;

namespace MyVaccine.WebApi.Services.Contracts;

public interface IUserService
{
    Task<AuthResponseDto> AddUserAsync(RegisterRequetDto request);
    Task<AuthResponseDto> Login(LoginRequestDto request);
    Task<AuthResponseDto> RefreshToken(string email);
    Task<IEnumerable<UserResponseDto>> GetAllProfiles();
    Task<UserResponseDto?> GetProfileById(int id);
    Task<(UserResponseDto? User, string[] Errors)> CreateProfile(UserCreateRequestDto request);
    Task<UserResponseDto?> UpdateProfile(UserUpdateRequestDto request, int id);
    Task<(bool Found, bool Conflict)> DeleteProfile(int id);
    Task<UserResponseDto?> GetUserInfo(string username);
}
