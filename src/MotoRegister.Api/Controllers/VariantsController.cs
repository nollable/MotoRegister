using Microsoft.AspNetCore.Mvc;
using MotoRegister.Application.Common;
using MotoRegister.Application.Dtos;
using MotoRegister.Application.Queries;
using MotoRegister.Application.Services;

namespace MotoRegister.Api.Controllers;

[ApiController]
[Route("api/variants")]
public class VariantsController : ControllerBase
{
    private readonly IVariantService _service;

    public VariantsController(IVariantService service)
    {
        _service = service;
    }


    // GET: api/variants
    [HttpGet]
    public async Task<ActionResult<PagedResult<VariantDto>>> GetAll([FromQuery] VariantQuery query)
    {
        var variants = await _service.GetAllAsync(query);
        return Ok(variants);
    }


    // GET: api/variants/{id}
    [HttpGet("{id:int}")]
    public async Task<ActionResult<VariantDto>> GetById(int id)
    {
        var variant = await _service.GetByIdAsync(id);
        if (variant is null)
        {
            return NotFound();
        }

        return Ok(variant);
    }


    // POST: api/variants
    [HttpPost]
    public async Task<ActionResult<VariantDto>> Create(CreateVariantDto dto)
    {
        var created = await _service.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }


    // DELETE: api/variants/{id}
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
