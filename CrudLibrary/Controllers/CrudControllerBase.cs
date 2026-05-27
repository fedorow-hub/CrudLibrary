using CrudLibrary.Contracts.Paging;
using CrudLibrary.Services;
using Microsoft.AspNetCore.Mvc;

namespace CrudLibrary.Controllers;

[ApiController]
[Route("api/[controller]")]
public abstract class CrudControllerBase<TKey, TCreateDto, TUpdateDto, TReadDto, TFilter> : ControllerBase
    where TKey : notnull
{
    private readonly ICrudService<TKey, TCreateDto, TUpdateDto, TReadDto, TFilter> _service;

    protected CrudControllerBase(ICrudService<TKey, TCreateDto, TUpdateDto, TReadDto, TFilter> service)
    {
        _service = service;
    }

    [HttpGet]
    public virtual async Task<ActionResult<PagedResult<TReadDto>>> ListAsync(
        [FromQuery] PagedRequest request,
        [FromQuery] TFilter? filter,
        CancellationToken cancellationToken)
    {
        var result = await _service.ListAsync(request, filter, cancellationToken);
        return Ok(result);
    }

    [HttpGet("{id}")]
    [ActionName(nameof(GetByIdAsync))]
    public virtual async Task<ActionResult<TReadDto>> GetByIdAsync(TKey id, CancellationToken cancellationToken)
    {
        var result = await _service.GetByIdAsync(id, cancellationToken);
        return Ok(result);
    }

    [HttpPost]
    public virtual async Task<ActionResult<TReadDto>> CreateAsync([FromBody] TCreateDto dto, CancellationToken cancellationToken)
    {
        var result = await _service.CreateAsync(dto, cancellationToken);
        return CreatedAtAction(nameof(GetByIdAsync), new { id = GetEntityId(result) }, result);
    }

    [HttpPut("{id}")]
    public virtual async Task<ActionResult<TReadDto>> UpdateAsync(TKey id, [FromBody] TUpdateDto dto, CancellationToken cancellationToken)
    {
        var result = await _service.UpdateAsync(id, dto, cancellationToken);
        return Ok(result);
    }

    [HttpDelete("{id}")]
    public virtual async Task<IActionResult> DeleteAsync(TKey id, CancellationToken cancellationToken)
    {
        await _service.DeleteAsync(id, cancellationToken);
        return NoContent();
    }

    protected abstract object? GetEntityId(TReadDto dto);
}
