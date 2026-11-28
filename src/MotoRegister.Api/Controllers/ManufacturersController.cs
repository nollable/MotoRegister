using Microsoft.AspNetCore.Mvc;
using MotoRegister.Application.Dtos;
using MotoRegister.Application.Exceptions;
using MotoRegister.Application.Services;

namespace MotoRegister.Api.Controllers;

[ApiController]
[Route("api/manufacturers")]
public class ManufacturersController : ControllerBase
{
    private readonly IManufacturerService _service;

    public ManufacturersController(IManufacturerService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<ManufacturerDto>>> GetAll()
    {
        var manufacturers = await _service.GetAllAsync();
        return Ok(manufacturers);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ManufacturerDto>> GetById(int id)
    {
        var manufacturer = await _service.GetByIdAsync(id);
        if (manufacturer is null)
        {
            return NotFound();
        }

        return Ok(manufacturer);
    }

    [HttpPost]
    public async Task<ActionResult<ManufacturerDto>> Create(CreateManufacturerDto dto)
    {
        try
        {
            var created = await _service.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }
        catch (ConflictException ex)
        {
            return Conflict(new { message = ex.Message });
        }
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _service.DeleteAsync(id);
        if (!deleted)
        {
            return NotFound();
        }

        return NoContent();
    }
}