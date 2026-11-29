using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using MyVaccine.WebApi.Dtos;
using MyVaccine.WebApi.Services.Contracts;

namespace MyVaccine.WebApi.Controllers;

[Route("api/[controller]")]
[ApiController]
public class UsersController : ControllerBase
{
    private readonly IUserService _service;
    private readonly IValidator<UserCreateRequestDto> _createValidator;
    private readonly IValidator<UserUpdateRequestDto> _updateValidator;

    public UsersController(
        IUserService service,
        IValidator<UserCreateRequestDto> createValidator,
        IValidator<UserUpdateRequestDto> updateValidator)
    {
        _service = service;
        _createValidator = createValidator;
        _updateValidator = updateValidator;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll() => Ok(await _service.GetAllProfiles());

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var user = await _service.GetProfileById(id);
        return user == null ? NotFound() : Ok(user);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] UserCreateRequestDto request)
    {
        var validation = await _createValidator.ValidateAsync(request);
        if (!validation.IsValid) return BadRequest(validation.Errors);

        var (user, errors) = await _service.CreateProfile(request);
        if (user == null) return BadRequest(new { errors });

        return CreatedAtAction(nameof(GetById), new { id = user.UserId }, user);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] UserUpdateRequestDto request)
    {
        var validation = await _updateValidator.ValidateAsync(request);
        if (!validation.IsValid) return BadRequest(validation.Errors);

        var user = await _service.UpdateProfile(request, id);
        return user == null ? NotFound() : Ok(user);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var (found, conflict) = await _service.DeleteProfile(id);
        if (!found) return NotFound();
        if (conflict) return Conflict(new { message = "The user is linked to vaccine records or its identity account cannot be removed." });
        return NoContent();
    }
}
