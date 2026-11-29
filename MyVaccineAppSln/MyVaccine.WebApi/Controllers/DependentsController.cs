using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using MyVaccine.WebApi.Dtos.Dependent;
using MyVaccine.WebApi.Services.Contracts;

namespace MyVaccine.WebApi.Controllers;
[Route("api/[controller]")]
[ApiController]
public class DependentsController : ControllerBase
{
    private readonly IDependentService _dependentService;
    private readonly IValidator<DependentRequestDto> _validator;

    public DependentsController(IDependentService dependentService, IValidator<DependentRequestDto> validator)
    {
        _dependentService = dependentService;
        _validator = validator;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var dependents = await _dependentService.GetAll();
        return Ok(dependents);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var dependents = await _dependentService.GetById(id);
        return dependents == null ? NotFound() : Ok(dependents);
    }

    [HttpPost]
    public async Task<IActionResult> Create(DependentRequestDto dependentsDto)
    {
        var validationResult = await _validator.ValidateAsync(dependentsDto);
        if (!validationResult.IsValid)
        {
            return BadRequest(validationResult.Errors);
        }
        var dependent = await _dependentService.Add(dependentsDto);
        return CreatedAtAction(nameof(GetById), new { id = dependent.Id }, dependent);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] DependentRequestDto dependentDto)
    {
        var validationResult = await _validator.ValidateAsync(dependentDto);
        if (!validationResult.IsValid)
        {
            return BadRequest(validationResult.Errors);
        }

        var dependent = await _dependentService.Update(dependentDto, id);
        return dependent == null ? NotFound() : Ok(dependent);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var dependent = await _dependentService.Delete(id);
        return dependent == null ? NotFound() : Ok(dependent);
    }
}
