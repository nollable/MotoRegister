using Microsoft.AspNetCore.Mvc;
using MotoRegister.Application.Common;
using MotoRegister.Application.Dtos;
using MotoRegister.Application.Queries;
using MotoRegister.Application.Services;

namespace MotoRegister.Api.Controllers;

[ApiController]
[Route("api/models")]
public class ModelsController : ControllerBase
{
    private readonly IModelService _service;

    public ModelsController(IModelService service)
    {
        _service = service;
    }


    [HttpGet]
    public async Task<ActionResult<PagedResult<ModelDto>>> GetAll([FromQuery] ModelQuery query)
    {
        var models = await _service.GetAllAsync(query);
        return Ok(models);
    }


    // GET: api/models/{id}
    [HttpGet("{id:int}")]
    public async Task<ActionResult<ModelDto>> GetById(int id)
    {
        var model = await _service.GetByIdAsync(id);
        if (model is null)
        {
            return NotFound();
        }

        return Ok(model);
    }


    // POST: api/models
    [HttpPost]
    public async Task<ActionResult<ModelDto>> Create(CreateModelDto dto)
    {
        var created = await _service.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }


    // DELETE: api/models/{id}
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