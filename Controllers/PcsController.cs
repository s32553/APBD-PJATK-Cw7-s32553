using ComputerApi.DTOs;
using ComputerApi.Services;
using Microsoft.AspNetCore.Mvc;

namespace ComputerApi.Controllers;

[ApiController]
[Route("api/pcs")]
public class PcsController : ControllerBase
{
    private readonly IPcService _pcService;

    public PcsController(IPcService pcService)
    {
        _pcService = pcService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var pcs = await _pcService.GetAllPcsAsync();
        return Ok(pcs);
    }

    [HttpGet("{id:int}/components")]
    public async Task<IActionResult> GetComponents(int id)
    {
        var pc = await _pcService.GetPcWithComponentsAsync(id);
        if (pc is null)
            return NotFound(new { message = $"PC with id {id} was not found." });

        return Ok(pc);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreatePcDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var created = await _pcService.CreatePcAsync(dto);
        return CreatedAtAction(nameof(GetComponents), new { id = created.Id }, created);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdatePcDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var updated = await _pcService.UpdatePcAsync(id, dto);
        if (updated is null)
            return NotFound(new { message = $"PC with id {id} was not found." });

        return Ok(updated);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _pcService.DeletePcAsync(id);
        if (!deleted)
            return NotFound(new { message = $"PC with id {id} was not found." });

        return NoContent();
    }
}