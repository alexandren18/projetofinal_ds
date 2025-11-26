using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NourriFast.Application.DTOs;
using NourriFast.Application.Interfaces;

namespace NourriFast.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class CategoriasController : ControllerBase
{
    private readonly ICategoriaService _categoriaService;

    public CategoriasController(ICategoriaService categoriaService)
    {
        _categoriaService = categoriaService;
    }

    /// <summary>
    /// Obtém todas as categorias
    /// </summary>
    [HttpGet]
    [AllowAnonymous]
    [ProducesResponseType(typeof(IEnumerable<CategoriaDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<CategoriaDto>>> GetAll()
    {
        var categorias = await _categoriaService.GetAllAsync();
        return Ok(categorias);
    }

    /// <summary>
    /// Obtém categoria por ID
    /// </summary>
    [HttpGet("{id}")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(CategoriaDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<CategoriaDto>> GetById(int id)
    {
        var categoria = await _categoriaService.GetByIdAsync(id);
        if (categoria == null)
            return NotFound();

        return Ok(categoria);
    }

    /// <summary>
    /// Obtém categorias ativas
    /// </summary>
    [HttpGet("ativas")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(IEnumerable<CategoriaDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<CategoriaDto>>> GetAtivas()
    {
        var categorias = await _categoriaService.GetAtivasAsync();
        return Ok(categorias);
    }

    /// <summary>
    /// Cria uma nova categoria
    /// </summary>
    [HttpPost]
    [Authorize(Roles = "Gerente")]
    [ProducesResponseType(typeof(CategoriaDto), StatusCodes.Status201Created)]
    public async Task<ActionResult<CategoriaDto>> Create([FromBody] CreateCategoriaDto createDto)
    {
        var categoria = await _categoriaService.CreateAsync(createDto);
        return CreatedAtAction(nameof(GetById), new { id = categoria.Id }, categoria);
    }

    /// <summary>
    /// Atualiza uma categoria
    /// </summary>
    [HttpPut("{id}")]
    [Authorize(Roles = "Gerente")]
    [ProducesResponseType(typeof(CategoriaDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<CategoriaDto>> Update(int id, [FromBody] UpdateCategoriaDto updateDto)
    {
        var categoria = await _categoriaService.UpdateAsync(id, updateDto);
        return Ok(categoria);
    }

    /// <summary>
    /// Deleta uma categoria
    /// </summary>
    [HttpDelete("{id}")]
    [Authorize(Roles = "Gerente")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Delete(int id)
    {
        await _categoriaService.DeleteAsync(id);
        return NoContent();
    }
}
