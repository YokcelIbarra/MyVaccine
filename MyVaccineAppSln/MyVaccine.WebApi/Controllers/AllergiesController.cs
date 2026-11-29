using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using MyVaccine.WebApi.Dtos;
using MyVaccine.WebApi.Services.Contracts;

namespace MyVaccine.WebApi.Controllers;

[Route("api/[controller]")]
[ApiController]
public class AllergiesController : ControllerBase
{
    private readonly IAllergyService _service;
    private readonly IValidator<AllergyRequestDto> _validator;

    public AllergiesController(IAllergyService service, IValidator<AllergyRequestDto> validator)
    {
        _service = service;
        _validator = validator;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll() => Ok(await _service.GetAll());

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var allergy = await _service.GetById(id);
        return allergy == null ? NotFound() : Ok(allergy);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] AllergyRequestDto request)
    {
        var validation = await _validator.ValidateAsync(request);
        if (!validation.IsValid) return BadRequest(validation.Errors);

        var allergy = await _service.Add(request);
        return CreatedAtAction(nameof(GetById), new { id = allergy.AllergyId }, allergy);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] AllergyRequestDto request)
    {
        var validation = await _validator.ValidateAsync(request);
        if (!validation.IsValid) return BadRequest(validation.Errors);

        var allergy = await _service.Update(request, id);
        return allergy == null ? NotFound() : Ok(allergy);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var allergy = await _service.Delete(id);
        return allergy == null ? NotFound() : Ok(allergy);
    }
}
