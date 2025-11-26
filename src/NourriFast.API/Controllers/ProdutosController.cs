using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NourriFast.Application.DTOs;
using NourriFast.Application.Interfaces;

namespace NourriFast.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class ProdutosController : ControllerBase
{
    private readonly IProdutoService _produtoService;

    public ProdutosController(IProdutoService produtoService)
    {
        _produtoService = produtoService;
    }

    /// <summary>
    /// Obtém todos os produtos
    /// </summary>
    [HttpGet]
    [AllowAnonymous]
    [ProducesResponseType(typeof(IEnumerable<ProdutoDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<ProdutoDto>>> GetAll()
    {
        var produtos = await _produtoService.GetAllAsync();
        return Ok(produtos);
    }

    /// <summary>
    /// Obtém produto por ID
    /// </summary>
    [HttpGet("{id}")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(ProdutoDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ProdutoDto>> GetById(int id)
    {
        var produto = await _produtoService.GetByIdAsync(id);
        if (produto == null)
            return NotFound();

        return Ok(produto);
    }

    /// <summary>
    /// Obtém produtos disponíveis
    /// </summary>
    [HttpGet("disponiveis")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(IEnumerable<ProdutoDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<ProdutoDto>>> GetDisponiveis()
    {
        var produtos = await _produtoService.GetDisponiveisAsync();
        return Ok(produtos);
    }

    /// <summary>
    /// Obtém produtos por categoria
    /// </summary>
    [HttpGet("categoria/{categoriaId}")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(IEnumerable<ProdutoDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<ProdutoDto>>> GetByCategoria(int categoriaId)
    {
        var produtos = await _produtoService.GetByCategoriaAsync(categoriaId);
        return Ok(produtos);
    }

    /// <summary>
    /// Cria um novo produto
    /// </summary>
    [HttpPost]
    [Authorize(Roles = "Gerente")]
    [ProducesResponseType(typeof(ProdutoDto), StatusCodes.Status201Created)]
    public async Task<ActionResult<ProdutoDto>> Create([FromBody] CreateProdutoDto createDto)
    {
        var produto = await _produtoService.CreateAsync(createDto);
        return CreatedAtAction(nameof(GetById), new { id = produto.Id }, produto);
    }

    /// <summary>
    /// Atualiza um produto
    /// </summary>
    [HttpPut("{id}")]
    [Authorize(Roles = "Gerente")]
    [ProducesResponseType(typeof(ProdutoDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<ProdutoDto>> Update(int id, [FromBody] UpdateProdutoDto updateDto)
    {
        var produto = await _produtoService.UpdateAsync(id, updateDto);
        return Ok(produto);
    }

    /// <summary>
    /// Deleta um produto
    /// </summary>
    [HttpDelete("{id}")]
    [Authorize(Roles = "Gerente")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Delete(int id)
    {
        await _produtoService.DeleteAsync(id);
        return NoContent();
    }
}
