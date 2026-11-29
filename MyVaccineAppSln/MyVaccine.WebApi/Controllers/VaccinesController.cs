using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using MyVaccine.WebApi.Dtos;
using MyVaccine.WebApi.Services.Contracts;

namespace MyVaccine.WebApi.Controllers;

[Route("api/[controller]")]
[ApiController]
public class VaccinesController : ControllerBase
{
    private readonly IVaccineService _service;
    private readonly IValidator<VaccineRequestDto> _validator;

    public VaccinesController(IVaccineService service, IValidator<VaccineRequestDto> validator)
    {
        _service = service;
        _validator = validator;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll() => Ok(await _service.GetAll());

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var vaccine = await _service.GetById(id);
        return vaccine == null ? NotFound() : Ok(vaccine);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] VaccineRequestDto request)
    {
        var validation = await _validator.ValidateAsync(request);
        if (!validation.IsValid) return BadRequest(validation.Errors);

        var vaccine = await _service.Add(request);
        return CreatedAtAction(nameof(GetById), new { id = vaccine.VaccineId }, vaccine);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] VaccineRequestDto request)
    {
        var validation = await _validator.ValidateAsync(request);
        if (!validation.IsValid) return BadRequest(validation.Errors);

        var vaccine = await _service.Update(request, id);
        return vaccine == null ? NotFound() : Ok(vaccine);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var vaccine = await _service.Delete(id);
        return vaccine == null ? NotFound() : Ok(vaccine);
    }
}
