using Dapper;
using WebRadio20.Models;

namespace WebRadio20.Data.Repositories;

public class FilmeRepository
{
    private readonly DatabaseConnectionFactory _connectionFactory;

    public FilmeRepository(DatabaseConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    /// <summary>
    /// Retorna os filmes conforme os filtros informados.
    /// </summary>
    /// <![CDATA[20/11/2026]]>
    public async Task<IEnumerable<FilmeCompact>> FindAllAsync(
        FilmeCompactFiltro filtro)
    {
        using var connection = _connectionFactory.CreateConnection();

        const string sqlBase = """
            FROM techs832_filmoteca.FILMES F
            LEFT JOIN techs832_filmoteca.F_GENEROS G
                ON G.id = F.genero_id
            WHERE F.ativo = 1

              AND (
                    @Titulo = ''
                    OR F.titulo LIKE @TituloBusca
                    OR F.t_original LIKE @TituloBusca
              )

              AND (
                    @GeneroId = 0
                    OR F.genero_id = @GeneroId
                    OR EXISTS (
                        SELECT 1
                        FROM techs832_filmoteca.FILME_GENEROS FG
                        WHERE FG.filme_id = F.id
                          AND FG.genero_id = @GeneroId
                    )
              )
            """;

        int perPage = Math.Clamp(filtro.Page?.PerPage ?? 12, 1, 100);
        int page = Math.Max(filtro.Page?.Page ?? 1, 1);

        var parametros = new
        {
            Titulo = filtro.Titulo?.Trim() ?? string.Empty,
            TituloBusca = $"%{filtro.Titulo?.Trim() ?? string.Empty}%",
            GeneroId = filtro.GeneroId,
            PerPage = perPage,
            Offset = (page - 1) * perPage
        };

        string ordenacao = filtro.Ordenacao switch
        {
            1 => "F.id DESC",
            2 => "F.played_count DESC, F.id DESC",
            _ => "F.titulo ASC"
        };

        string sql = $"""
            SELECT
                F.id AS Id,
                F.titulo AS Title,
                F.t_original AS Titulo_Original,
                COALESCE(G.nome, '') AS Genre,
                F.ano AS Year,
                COALESCE(F.arte_link, '') AS CoverArt
            {sqlBase}
            ORDER BY {ordenacao}
            LIMIT @PerPage OFFSET @Offset;
            """;

        //return await connection.QueryAsync<FilmeCompact>(
        //    sql,
        //    parametros);
        var filmes = (await connection.QueryAsync<FilmeCompact>(
            sql,
            parametros)).ToList();

        //foreach (var filme in filmes)
        //{
        //    filme.FichaTecnica = await FindFichaTecnicaAsync(filme.Id);
        //    filme.Videos = (await FindVideosAsync(filme.Id)).ToArray();
        //}

        return filmes;
    }

    /// <summary>
    /// Retorna os dados completos de um filme selecionado.
    /// </summary>
    /// <![CDATA[22/11/2026]]>
    public async Task<FilmeCompact?> FindAsync(int filmeId)
    {
        using var connection = _connectionFactory.CreateConnection();

        const string sql = """
        SELECT
            F.id AS Id,
            F.titulo AS Title,
            F.t_original AS Titulo_Original,
            COALESCE(G.nome, '') AS Genre,
            F.ano AS Year,
            COALESCE(F.arte_link, '') AS CoverArt
        FROM techs832_filmoteca.FILMES F
        LEFT JOIN techs832_filmoteca.F_GENEROS G
            ON G.id = F.genero_id
        WHERE F.id = @FilmeId
          AND F.ativo = 1;
        """;

        var filme = await connection.QuerySingleOrDefaultAsync<FilmeCompact>(
            sql,
            new { FilmeId = filmeId });

        if (filme == null)
            return null;

        filme.FichaTecnica = await FindFichaTecnicaAsync(filmeId);
        filme.Videos = (await FindVideosAsync(filmeId)).ToArray();

        return filme;
    }

    /// <summary>
    /// Conta os filmes respeitando os filtros da listagem.
    /// </summary>
    /// <![CDATA[20/11/2026]]>
    public async Task<int> CountAsync(FilmeCompactFiltro filtro)
    {
        using var connection = _connectionFactory.CreateConnection();

        const string sql = """
            SELECT COUNT(*)
            FROM techs832_filmoteca.FILMES F
            WHERE F.ativo = 1

              AND (
                    @Titulo = ''
                    OR F.titulo LIKE @TituloBusca
                    OR F.t_original LIKE @TituloBusca
              )

              AND (
                    @GeneroId = 0
                    OR F.genero_id = @GeneroId
                    OR EXISTS (
                        SELECT 1
                        FROM techs832_filmoteca.FILME_GENEROS FG
                        WHERE FG.filme_id = F.id
                          AND FG.genero_id = @GeneroId
                    )
              );
            """;

        var parametros = new
        {
            Titulo = filtro.Titulo ?? string.Empty,
            TituloBusca = $"%{filtro.Titulo ?? string.Empty}%",
            GeneroId = filtro.GeneroId
        };

        return await connection.ExecuteScalarAsync<int>(
            sql,
            parametros);
    }

    /// <summary>
    /// Retorna todos os vídeos ativos de um filme.
    /// </summary>
    /// <![CDATA[20/11/2026]]>
    public async Task<IEnumerable<FilmeCompactVideo>> FindVideosAsync(int filmeId)
    {
        using var connection = _connectionFactory.CreateConnection();

        const string sql = """
        SELECT
            COALESCE(T.nome, '') AS Tipo,
            L.youtube_link AS YoutubeLink,
            COALESCE(I.nome, '') AS Idioma
        FROM techs832_filmoteca.FILME_LINKS L
        LEFT JOIN techs832_filmoteca.F_VIDEO_TIPOS T
            ON T.id = L.tipo_id
        LEFT JOIN techs832_filmoteca.IDIOMAS I
            ON I.idioma_id = L.idioma_id
        WHERE L.filme_id = @FilmeId
          AND L.ativo = 1
        ORDER BY L.id;
        """;

        return await connection.QueryAsync<FilmeCompactVideo>(
            sql,
            new { FilmeId = filmeId });
    }

    /// <summary>
    /// Retorna a ficha técnica de um filme.
    /// </summary>
    /// <![CDATA[20/11/2026]]>
    public async Task<FilmeCompactFicha> FindFichaTecnicaAsync(int filmeId)
    {
        using var connection = _connectionFactory.CreateConnection();

        const string sql = """
        SELECT
            COALESCE(F.sinopse, '') AS Sinopse,
            COALESCE(D.nome, '') AS Diretor,
            COALESCE(E.nome, '') AS Distribuicao,
            COALESCE(P.nome, '') AS Pais
        FROM techs832_filmoteca.FILMES F
        LEFT JOIN techs832_filmoteca.F_PESSOAS D
            ON D.id = F.diretor_id
        LEFT JOIN techs832_filmoteca.F_ESTUDIOS E
            ON E.id = F.estudio_id
        LEFT JOIN techs832_filmoteca.PAISES P
            ON P.pais_id = F.pais_id
        WHERE F.id = @FilmeId
          AND F.ativo = 1;
        """;

        var ficha = await connection.QuerySingleOrDefaultAsync<FilmeCompactFicha>(
            sql,
            new { FilmeId = filmeId });

        if (ficha == null)
            return new FilmeCompactFicha();

        const string sqlElenco = """
        SELECT
            GROUP_CONCAT(P.nome ORDER BY P.nome SEPARATOR ', ')
        FROM techs832_filmoteca.FILME_ELENCO FE
        INNER JOIN techs832_filmoteca.F_PESSOAS P
            ON P.id = FE.pessoa_id
        WHERE FE.filme_id = @FilmeId
          AND FE.ativo = 1;
        """;

        ficha.Elenco = await connection.ExecuteScalarAsync<string>(
            sqlElenco,
            new { FilmeId = filmeId }) ?? string.Empty;

        return ficha;
    }

    /// <summary>
    /// Recupera os gêneros de filme ativos, em ordem alfabética.
    /// </summary>
    /// <remarks>A opção padrão "TODOS" é inserida como o primeiro item da lista.</remarks>
    /// <returns>Uma lista que contém os gêneros ativos e a opção "TODOS" para não filtrar.</returns>
    /// <![CDATA[13/12/2026]]>
    public async Task<List<FilmeFiltroOpcao>> FindGenerosAsync()
    {
        const string sql = """
        SELECT
            id AS Value,
            nome AS Option
        FROM techs832_filmoteca.F_GENEROS
        WHERE ativo = 1
        ORDER BY nome;
        """;

        using var connection = _connectionFactory.CreateConnection();

        var generos = (await connection.QueryAsync<FilmeFiltroOpcao>(sql)).ToList();

        // Opção padrão para não filtrar por gênero.
        generos.Insert(0, new FilmeFiltroOpcao("TODOS", 0));

        return generos;
    }

    /// <summary>
    /// Obtém os filtros disponíveis para consultar filmes.
    /// </summary>
    /// <returns>Um objeto <see cref="FilmeFiltro"/> contendo os gêneros, quantidades de registros e opções de ordenação.</returns>
    /// <![CDATA[13/12/2026]]>
    public async Task<FilmeFiltro> GetFiltrosAsync()
    {
        var result = new FilmeFiltro();

        result.Generos = await FindGenerosAsync();

        result.QtdRegistros.Add(new FilmeFiltroOpcao("15", 15));
        result.QtdRegistros.Add(new FilmeFiltroOpcao("20", 20));
        result.QtdRegistros.Add(new FilmeFiltroOpcao("50", 50));

        //result.Ordenacao.Add(new FilmeFiltroOpcao("Título", 0));
        result.Ordenacao.Add(new FilmeFiltroOpcao("Recentes", 1));
        result.Ordenacao.Add(new FilmeFiltroOpcao("Mais acessados", 2));

        return result;
    }


}
