
using Microsoft.AspNetCore.Mvc;
using WebRadio20.Data.Repositories;
using WebRadio20.Models;

namespace WebRadio20.Controllers;

[ApiController]
[Route("api/[controller]")]
public class FilmeController : ControllerBase
{
    #region: membros do controle

    private readonly FilmeRepository _repository;
    private readonly ILogger<FilmeController> _logger;

    #endregion

    public FilmeController(
        FilmeRepository repository,
        ILogger<FilmeController> logger)
    {
        _repository = repository;
        _logger = logger;
    }

    /// <summary>
    /// Retorna a listagem de filmes conforme os filtros informados.
    /// </summary>
    /// <![CDATA[22/11/2026]]>
    [HttpGet]
    public async Task<IActionResult> GetAll(
        [FromQuery] FilmeCompactFiltro filtro)
    {
        try
        {
            var total = await _repository.CountAsync(filtro);

            filtro.Page.SetAllPage(total);

            var filmes = await _repository.FindAllAsync(filtro);

            return Ok(new
            {
                status = true,
                data = filmes,
                pagination = filtro.Page
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Erro ao consultar a listagem de filmes."
            );

            return StatusCode(500, new
            {
                status = false,
                message = "Não foi possível carregar os filmes no momento."
            });
        }
    }

    /// <summary>
    /// Retorna os detalhes de um filme selecionado.
    /// </summary>
    /// <![CDATA[22/11/2026]]>
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        try
        {
            var filme = await _repository.FindAsync(id);

            if (filme == null)
            {
                return NotFound(new
                {
                    status = false,
                    message = "Filme não encontrado."
                });
            }

            return Ok(new
            {
                status = true,
                data = filme
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Erro ao consultar os detalhes do filme {FilmeId}.",
                id
            );

            return StatusCode(500, new
            {
                status = false,
                message = "Não foi possível carregar os detalhes do filme."
            });
        }
    }

    /// <summary>
    /// Retorna os filtros disponíveis para a listagem de filmes.
    /// </summary>
    /// <returns>
    /// Uma resposta HTTP 200 response contém as opções disponíveis; por outro lado, uma resposta HTTP 500 response quando o carregamento das opções falha.
    /// </returns>
    /// <![CDATA[13/12/2026]]>
    [HttpGet("opcoes")]
    public async Task<IActionResult> GetOpcoes()
    {
        try
        {
            var opcoes = await _repository.GetFiltrosAsync();

            return Ok(new
            {
                status = true,
                data = opcoes
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao carregar opções da Filmoteca.");

            return StatusCode(500, new
            {
                status = false,
                message = "Erro ao carregar opções da Filmoteca."
            });
        }
    }

}
