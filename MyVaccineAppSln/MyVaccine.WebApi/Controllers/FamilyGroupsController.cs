using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using MyVaccine.WebApi.Dtos;
using MyVaccine.WebApi.Services.Contracts;

namespace MyVaccine.WebApi.Controllers;

[Route("api/[controller]")]
[ApiController]
public class FamilyGroupsController : ControllerBase
{
    private readonly IFamilyGroupService _service;
    private readonly IValidator<FamilyGroupRequestDto> _validator;

    public FamilyGroupsController(
        IFamilyGroupService service,
        IValidator<FamilyGroupRequestDto> validator)
    {
        _service = service;
        _validator = validator;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll() => Ok(await _service.GetAll());

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var group = await _service.GetById(id);
        return group == null ? NotFound() : Ok(group);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] FamilyGroupRequestDto request)
    {
        var validation = await _validator.ValidateAsync(request);
        if (!validation.IsValid) return BadRequest(validation.Errors);

        var group = await _service.Add(request);
        return CreatedAtAction(nameof(GetById), new { id = group.FamilyGroupId }, group);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] FamilyGroupRequestDto request)
    {
        var validation = await _validator.ValidateAsync(request);
        if (!validation.IsValid) return BadRequest(validation.Errors);

        var group = await _service.Update(request, id);
        return group == null ? NotFound() : Ok(group);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var group = await _service.Delete(id);
        return group == null ? NotFound() : Ok(group);
    }
}
