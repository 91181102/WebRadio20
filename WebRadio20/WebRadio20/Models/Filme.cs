using System.Data;
using System.Reflection.Emit;
using System.Text.Json.Serialization;

namespace WebRadio20.Models
{
    /// <summary>
    /// Dados do filme.
    /// </summary>
    /// <![CDATA[20/12/2025]]>
    public class Filme
    {
        #region: membros da classe
        /// <summary>
        /// ID da tabela techs832_radiodj16.FILMES.
        /// </summary>
        [JsonPropertyName("id")]
        public int Id { get; set; }
        /// <summary>
        /// Título do filme.
        /// </summary>
        [JsonPropertyName("titulo")]
        public string Titulo { get; set; }
        /// <summary>
        /// Título original do filme.
        /// </summary>
        [JsonPropertyName("t_original")]
        public string Titulo_Original { get; set; }
        /// <summary>
        /// ID da tabela techs832_radiodj16.F_GENEROS.
        /// </summary>
        [JsonPropertyName("genero_id")]
        public int GeneroId { get; set; }
        /// <summary>
        /// Descrição do gênero.
        /// </summary>
        [JsonPropertyName("genero")]
        public string Genero { get; set; }
        /// <summary>
        /// ID da tabela techs832_radiodj16.PAISES.
        /// </summary>
        [JsonPropertyName("pais_id")]
        public int PaisId { get; set; }
        /// <summary>
        /// País de produção.
        /// </summary>
        [JsonPropertyName("pais")]
        public string Pais { get; set; }
        /// <summary>
        /// Ano de lançamento.
        /// </summary>
        [JsonPropertyName("ano")]
        public int Ano { get; set; }
        /// <summary>
        /// Sinopse do filme.
        /// </summary>
        [JsonPropertyName("sinopse")]
        public string Sinopse { get; set; }
        /// <summary>
        /// ID da tabela techs832_radiodj16.F_ESTUDIOS.
        /// </summary>
        [JsonPropertyName("estudio_id")]
        public int EstudioId { get; set; }
        /// <summary>
        /// Estúdio de produção do filme.
        /// </summary>
        [JsonPropertyName("estudio")]
        public string Estudio { get; set; }
        /// <summary>
        /// ID da tabela techs832_radiodj16.F_PESSOAS.
        /// </summary>
        [JsonPropertyName("diretor_id")]
        public int DiretorId { get; set; }
        /// <summary>
        /// Nome do diretor.
        /// </summary>
        [JsonPropertyName("diretor")]
        public string Diretor { get; set; }
        /// <summary>
        /// Link da arte do poster.
        /// </summary>
        [JsonPropertyName("arte_link")]
        public string ArteLink { get; set; }
        /// <summary>
        /// Define se o registro está ativo.
        /// </summary>
        [JsonPropertyName("ativo")]
        public bool Ativo    { get; set; }
        /// <summary>
        /// Sub generos do filme.
        /// </summary>
        [JsonPropertyName("generos")]
        public List<FGenero> Generos { get; set; }
        /// <summary>
        /// Elenco do filme.
        /// </summary>
        [JsonPropertyName("elenco")]
        public List<FilmeElenco> Elenco { get; set; }
        /// <summary>
        /// Link dos vídeos relacionados do filme.
        /// </summary>
        [JsonPropertyName("videos")]
        public List<FilmeLink> Videos { get; set; }        
        #endregion

        #region: construtor
        /// <summary>
        /// Cria uma nova instância da classe Filme.
        /// </summary>
        public Filme()
        {
            this.Id = -1;
            this.Titulo = string.Empty;
            this.Titulo_Original = string.Empty;
            this.GeneroId = 1;
            this.Genero = string.Empty;
            this.PaisId = 1;
            this.Pais = string.Empty;
            this.Ano = DateTime.Now.Year;
            this.Sinopse = string.Empty;
            this.EstudioId = 1;
            this.Estudio = string.Empty;
            this.DiretorId = 1;
            this.Diretor = string.Empty;
            this.ArteLink = string.Empty;
            this.Ativo = false;
            this.Generos = [];
            this.Elenco = [];
            this.Videos = [];
        }

        /// <summary>
        /// Converte para um objeto FilmeCompact.
        /// </summary>
        /// <returns></returns>
        /// <![CDATA[15/08/2026]]>
        public FilmeCompact ToFilmeCompact()
        {
            FilmeCompact c = new()
            {
                CoverArt = this.ArteLink,
                Genre = this.GetGeneros(),
                Id = this.Id,
                Title = this.Titulo,
                Titulo_Original = this.Titulo_Original,
                Year = this.Ano,
                Videos = this.GetVideos().ToArray()
            };

            if (c.FichaTecnica == null)
                c.FichaTecnica = new FilmeCompactFicha()
                {
                    Diretor = this.Diretor,
                    Distribuicao = this.Estudio,
                    Pais = this.Pais,
                    Sinopse = this.Sinopse,
                    Elenco = this.GetElenco()
                };
            
            return c;
        }

        /// <summary>
        /// Retorna os gêneros.
        /// </summary>
        /// <returns></returns>
        /// <![CDATA[15/08/2026]]>
        private string GetGeneros()
        {
            string g = string.Empty;
            var query = from row in this.Generos
                        select row.Nome;

            if (query.Any())
                g = string.Join(",", query.ToList());

            return g;
        }

        /// <summary>
        /// Retorna o elenco.
        /// </summary>
        /// <returns></returns>
        /// <![CDATA[15/08/2026]]>
        private string GetElenco()
        {
            string g = string.Empty;
            var query = from row in this.Elenco
                        select row.Artista;

            if (query.Any())
                g = string.Join(",", query.ToList());

            return g;
        }

        /// <summary>
        /// Retorna os videos do filme.
        /// </summary>
        /// <returns></returns>
        /// <![CDATA[15/08/2026]]>
        private List<FilmeCompactVideo> GetVideos()
        {
            var lista = new List<FilmeCompactVideo>();
            FilmeCompactVideo video;

            if (this.Videos.Any())
                foreach (var item in this.Videos)
                {
                    video = new FilmeCompactVideo()
                    {
                        Idioma = item.Idioma,
                        Tipo = item.Tipo,
                        YoutubeLink = item.YoutubeLink
                    };
                    lista.Add(video);
                }
            return lista;
        }
        #endregion
    }

    /// <summary>
    /// Estúdio ou distribuição do filme.
    /// </summary>
    public partial class Estudio
    {
        #region: membros da classe
        /// <summary>
        /// ID da tabela techs832_radiodj16.F_ESTUDIOS.
        /// </summary>
        [JsonPropertyName("id")]
        public int Id { get; set; }
        /// <summary>
        /// Nome do estúdio.
        /// </summary>
        [JsonPropertyName("nome")]
        public string Nome { get; set; }
        /// <summary>
        /// Define se o cadastro está ativo.
        /// </summary>
        [JsonPropertyName("ativo")]
        public bool Ativo { get; set; }
        #endregion

        #region: construtor
        /// <summary>
        /// Cria uma nova instância da classe.
        /// </summary>
        public Estudio()
        {
            this.Id = -1;
            this.Nome = string.Empty;
            this.Ativo = true;
        }

        /// <summary>
        /// Retorna o objeto para valor padrão.
        /// </summary>
        /// <![CDATA[24/12/2025]]>
        public void SetDefaultValues()
        {
            this.Id = -1;
            this.Nome = string.Empty;
            this.Ativo = true;
        }
        #endregion
    }

    /// <summary>
    /// Cria uma nova instância da classe Pessoa.
    /// </summary>
    /// <![CDATA[20/12/2025]]>
    public partial class FPessoa
    {
        #region: membros da classe
        /// <summary>
        /// ID da tabela techs832_radiodj16.F_PESSOAS.
        /// </summary>
        [JsonPropertyName("id")]
        public int Id { get; set; }
        /// <summary>
        /// Nome da pessoa.
        /// </summary>
        [JsonPropertyName("nome")]
        public string Nome { get; set; }
        /// <summary>
        /// Define se o cadastro está ativo.
        /// </summary>
        [JsonPropertyName("ativo")]
        public bool Ativo { get; set; }
        #endregion

        #region: construtor
        /// <summary>
        /// Cria uma nova instância da classe.
        /// </summary>
        public FPessoa()
        {
            this.Id = -1;
            this.Nome = string.Empty;
            this.Ativo = true;
        }
        #endregion
    }

    /// <summary>
    /// Cria uma nova instância da classe FilmeElenco.
    /// </summary>
    /// <![CDATA[20/12/2025]]>
    public partial class FilmeElenco
    {
        #region: membros da classe
        /// <summary>
        /// ID da tabela. techs832_radiodj16.FILME_ELENCO.
        /// </summary>
        [JsonPropertyName("id")]
        public int Id { get; set; }
        /// <summary>
        /// ID da tabela techs832_radiodj16.FILMES.
        /// </summary>
        [JsonPropertyName("filme_id")]
        public int FilmeId { get; set; }
        /// <summary>
        /// ID da tabela techs832_radiodj16.F_PESSOAS.
        /// </summary>
        [JsonPropertyName("pessoa_id")]
        public int PessoaId { get; set; }
        /// <summary>
        /// Nome do artista.
        /// </summary>
        [JsonPropertyName("artista")]
        public string Artista { get; set; }
        /// <summary>
        /// Nome do personagem.
        /// </summary>
        [JsonPropertyName("personagem")]
        public string Personagem { get; set; }
        /// <summary>
        /// Define se o registro está ativo.
        /// </summary>
        [JsonPropertyName("ativo")]
        public bool Ativo { get; set; }
        #endregion

        #region: construtor
        /// <summary>
        /// Cria uma nova instância da classe FilmeElenco.
        /// </summary>        
        public FilmeElenco()
        {
            this.Id = -1;
            this.FilmeId = -1;
            this.PessoaId = -1;
            this.Artista = string.Empty;
            this.Personagem = string.Empty;
            this.Ativo = true;
        }
        #endregion
    }

    /// <summary>
    /// Cria uma nova instância da classe FGenero.
    /// </summary>
    /// <![CDATA[20/12/2025]]>
    public partial class FGenero
    {
        #region: membros da classe
        /// <summary>
        /// ID da tabela techs832_radiodj16.F_GENEROS.
        /// </summary>
        [JsonPropertyName("id")]
        public int Id { get; set; }
        /// <summary>
        /// Descrição do gênero.
        /// </summary>
        [JsonPropertyName("nome")]
        public string Nome { get; set; }
        /// <summary>
        /// Define se o cadastro está ativo.
        /// </summary>
        [JsonPropertyName("ativo")]
        public bool Ativo { get; set; }
        #endregion

        #region: construtor
        /// <summary>
        /// Cria uma nova instância da classe.
        /// </summary>
        public FGenero()
        {
            this.Id = -1;
            this.Nome = string.Empty;
            this.Ativo = true;
        }

        /// <summary>
        /// Retorna o objeto para valor padrão.
        /// </summary>
        /// <![CDATA[24/12/2025]]>
        public void SetDefaultValues()
        {
            this.Id = -1;
            this.Nome = string.Empty;
            this.Ativo = true;
        }                
        #endregion
    }

    /// <summary>
    /// Cria uma nova instância da classe
    /// </summary>
    /// <![CDATA[20/12/2025]]>
    public partial class FilmeLinkVideoTipo
    {
        #region: membros da classe
        /// <summary>
        /// ID da tabela techs832_radiodj16.F_VIDEO_TIPOS.
        /// </summary>
        [JsonPropertyName("id")]
        public int Id { get; set; }
        /// <summary>
        /// Descrição do tipo de vídeo.
        /// </summary>
        [JsonPropertyName("nome")]
        public string Nome { get; set; }
        /// <summary>
        /// Define se o cadastro está ativo.
        /// </summary>
        [JsonPropertyName("ativo")]
        public bool Ativo { get; set; }
        #endregion

        #region: construtor
        /// <summary>
        /// Cria uma nova instância da classe.
        /// </summary>
        public FilmeLinkVideoTipo()
        {
            this.Id = -1;
            this.Nome = string.Empty;
            this.Ativo = true;
        }
        #endregion
    }

    /// <summary>
    /// Cria uma nova instância da classe FilmeLink.
    /// </summary>
    /// <![CDATA[20/12/2025]]>
    public partial class FilmeLink
    {
        #region: membros da classe
        /// <summary>
        /// ID da tabela techs832_radiodj16.FILME_LINKS.
        /// </summary>
        [JsonPropertyName("id")]
        public int Id { get; set; }
        /// <summary>
        /// ID da tabela techs832_radiodj16.FILMES.
        /// </summary>
        [JsonPropertyName("filme_id")]
        public int FilmeId { get; set; }
        /// <summary>
        /// Código do link no youtube.
        /// </summary>
        [JsonPropertyName("youtube_link")]
        public string YoutubeLink { get; set; }
        /// <summary>
        /// ID da tabela techs832_radiodj16.IDIOMAS.
        /// </summary>
        [JsonPropertyName("idioma_id")]
        public int IdiomaId { get; set; }
        /// <summary>
        /// Idioma do vídeo.
        /// </summary>
        [JsonPropertyName("idioma")]
        public string Idioma { get; set; }
        /// <summary>
        /// ID do idioma da legenda na tabela techs832_radiodj16.IDIOMAS.
        /// </summary>
        [JsonPropertyName("legenda_id")]
        public int LegendaId { get; set; }
        /// <summary>
        /// Idioma da legenda.
        /// </summary>
        [JsonPropertyName("legenda")]
        public string Legenda { get; set; }
        /// <summary>
        /// ID da tabela techs832_radiodj16.F_VIDEO_TIPOS.
        /// </summary>
        [JsonPropertyName("tipo_id")]
        public int TipoId { get; set; }
        /// <summary>
        /// Tipo do vídeo.
        /// </summary>
        [JsonPropertyName("tipo")]
        public string Tipo { get; set; }
        /// <summary>
        /// Define se o cadastro está ativo.
        /// </summary>
        [JsonPropertyName("ativo")]
        public bool Ativo { get; set; }
        #endregion

        #region: construtor
        /// <summary>
        /// Cria uma nova instância da classe FilmeLink.
        /// </summary>
        public FilmeLink()
        {
            this.Id = -1;
            this.FilmeId = -1;
            this.YoutubeLink = string.Empty;
            this.IdiomaId = -1;
            this.Idioma = string.Empty;
            this.LegendaId = -1;
            this.Legenda = string.Empty;
            this.TipoId = -1;
            this.Tipo = string.Empty;
            this.Ativo = true;
        }
        #endregion
    }

    /// <summary>
    /// Opções de filtros. 
    /// Para modelo Windows Forms.
    /// </summary>
    public class FiltroOpcoes
    {
        #region: Membros da classe
        /// <summary>
        /// Array de estúdios.
        /// </summary>
        [JsonPropertyName("estudios")]
        public List<Estudio> Estudios { get; set; }
        /// <summary>
        /// Array de idiomas.
        /// </summary>
        [JsonPropertyName("idiomas")]
        public List<Idioma> Idiomas { get; set; }
        /// <summary>
        /// Array de países.
        /// </summary>
        [JsonPropertyName("paises")]
        public List<Pais> Paises { get; set; }
        /// <summary>
        /// Array de gêneros.
        /// </summary>
        [JsonPropertyName("generos")]
        public List<FGenero> Generos { get; set; }
        #endregion

        /// <summary>
        /// Cria uma nova instância da classe FiltroBusca.
        /// </summary>
        public FiltroOpcoes()
        {
            this.Estudios = [];
            this.Idiomas = [];
            this.Paises = [];
            this.Generos = [];
        }
    }

    /// <summary>
    /// Objeto filtro de filme.
    /// Para modelo Windows Forms.
    /// </summary>
    /// <![CDATA[25/12/2025]]>
    public class FiltroFilme
    {
        #region: Membros da classe
        /// <summary>
        /// Filtro para nome do filme.
        /// </summary>
        [JsonPropertyName("nome_filme")]
        public string NomeFilme { get; set; }
        /// <summary>
        /// Obtém ou define o id da estúdio. (0) = todas.
        /// </summary>
        [JsonPropertyName("estudio_id")]
        public int EstudioId { get; set; }
        /// <summary>
        /// Obtém ou define o id do artista. (0) = todos.
        /// </summary>
        [JsonPropertyName("artista_id")]
        public int ArtistaId { get; set; }
        /// <summary>
        /// Filtro para idioma. (0) = todos.
        /// </summary>
        [JsonPropertyName("idioma_id")]
        public int IdiomaId { get; set; }
        /// <summary>
        /// FIltro para país. (0) = todos.
        /// </summary>
        [JsonPropertyName("pais_id")]
        public int PaisId { get; set; }
        /// <summary>
        /// Filtro para gênero. (0) = todos.
        /// </summary>
        [JsonPropertyName("genero_id")]
        public int GeneroId { get; set; }
        /// <summary>
        /// Obtém ou define o ano de lançamento. (0) = todos.
        /// </summary>
        [JsonPropertyName("ano")]
        public int Ano { get; set; }
        /// <summary>
        /// Obtém ou define o tipo de busca. S = Secular, G = Gospel.
        /// </summary>
        [JsonPropertyName("type")]
        public string Type { get; set; }
        /// <summary>
        ///  Obtém ou define a paginação.
        /// </summary>
        [JsonPropertyName("page")]
        public Paginacao Page { get; set; }
        #endregion

        #region: Construtor
        /// <summary>
        /// Cria uma nova instância da classe FiltroFilme.
        /// </summary>
        /// <![CDATA[25/12/2025]]>
        public FiltroFilme()
        {
            this.NomeFilme = string.Empty;
            this.EstudioId = 0;
            this.ArtistaId = 0;
            this.IdiomaId = 0;
            this.PaisId = 0;
            this.GeneroId = 0;
            this.Ano = 1900;
            this.Type = "G";
            this.Page = new Paginacao();
        }
        #endregion
    }

    /// <summary>
    /// Resumo do filme para exibir na página.
    /// </summary>
    /// <![CDATA[09/08/2026]]>
    public class FilmeCompact
    {
        #region: membros da classe
        /// <summary>
        /// ID do filme.
        /// </summary>
        [JsonPropertyName("id")]
        public int Id { get; set; }
        /// <summary>
        /// Título do filme.
        /// </summary>
        [JsonPropertyName("title")]
        public string Title { get; set; }
        /// <summary>
        /// Título original.
        /// </summary>
        [JsonPropertyName("t_original")]
        public string Titulo_Original { get; set; }
        /// <summary>
        /// Gênero.
        /// </summary>
        [JsonPropertyName("genre")]
        public string Genre { get; set; }
        /// <summary>
        /// Ano de lançamento.
        /// </summary>
        [JsonPropertyName("year")]
        public int Year { get; set; }
        /// <summary>
        /// Endereço da arte da capa.
        /// </summary>
        [JsonPropertyName("cover_art")]
        public string CoverArt { get; set; }
        /// <summary>
        /// Ficha Técnica do filme.
        /// </summary>
        [JsonPropertyName("ficha_tecnica")]
        public FilmeCompactFicha FichaTecnica { get; set; }
        /// <summary>
        /// Array de vídeos.
        /// </summary>
        [JsonPropertyName("videos")]
        public FilmeCompactVideo[] Videos { get; set; }
        #endregion

        #region: construtor
        /// <summary>
        /// Cria uma nova instância da classe FilmeCompact.
        /// </summary>
        public FilmeCompact()
        {
            this.Id = 0;
            this.Title = string.Empty;
            this.Titulo_Original = string.Empty;
            this.Genre = string.Empty;
            this.Year = DateTime.Now.Year;
            this.CoverArt = string.Empty;
            this.FichaTecnica = new FilmeCompactFicha();
            this.Videos = [];
        }
        #endregion
    }

    /// <summary>
    /// Ficha técnica do filme.
    /// </summary>
    /// <![CDATA[15/08/2026]]>
    public partial class FilmeCompactFicha
    {
        #region: membros da classe
        /// <summary>
        /// Sinopse do filme.
        /// </summary>
        [JsonPropertyName("sinopse")]
        public string Sinopse { get; set; }
        /// <summary>
        /// Nome do diretor.
        /// </summary>
        [JsonPropertyName("diretor")]
        public string Diretor { get; set; }
        /// <summary>
        /// Estúdio ou distribuidor do filme.
        /// </summary>
        [JsonPropertyName("distribuicao")]
        public string Distribuicao { get; set; }
        /// <summary>
        /// País de produção.
        /// </summary>
        [JsonPropertyName("pais")]
        public string Pais { get; set; }
        /// <summary>
        /// Artistas participantes do filme
        /// </summary>
        [JsonPropertyName("elenco")]
        public string Elenco { get; set; }
        #endregion

        /// <summary>
        /// Cria uma nova instância da classe FilmeCompactFicha.
        /// </summary>
        public FilmeCompactFicha()
        {
            this.Diretor = string.Empty;
            this.Pais = string.Empty;
            this.Sinopse = string.Empty;
            this.Distribuicao = string.Empty;
            this.Elenco = string.Empty;
        }
    }

    /// <summary>
    /// Link do filme no youtube.
    /// </summary>
    /// <![CDATA[15/08/2026]]>
    public partial class FilmeCompactVideo
    {
        #region: membros da classe
        /// <summary>
        /// Tipo de vídeo.
        /// </summary>
        [JsonPropertyName("tipo")]
        public string Tipo { get; set; }
        /// <summary>
        /// ID do filme no youtube.
        /// </summary>
        [JsonPropertyName("youtube_link")]
        public string YoutubeLink { get; set; }
        /// <summary>
        /// Idioma do vídeo.
        /// </summary>
        [JsonPropertyName("idioma")]
        public string Idioma { get; set; }
        #endregion

        #region: construtor
        /// <summary>
        /// Cria uma nova instância da classe FilmeCompactVideo.
        /// </summary>
        public FilmeCompactVideo()
        {
            this.Tipo = string.Empty;
            this.YoutubeLink = string.Empty;
            this.Idioma = string.Empty;
        }
        #endregion
    }

    /// <summary>
    /// Filtro para busca de filmes.
    /// </summary>
    /// <![CDATA[09/08/2026]]>
    public class FilmeCompactFiltro
    {
        #region: membros da classe
        /// <summary>
        /// Título ou título original.
        /// </summary>
        [JsonPropertyName("titulo")]
        public string? Titulo { get; set; }
        /// <summary>
        /// ID do gênero.
        /// </summary>
        [JsonPropertyName("genero_id")]
        public int GeneroId { get; set; }
        /// <summary>
        /// Ordenação do resultado.
        /// 0 - titulo.
        /// 1 - recentes.
        /// 2 - mais acessados.
        /// </summary>
        [JsonPropertyName("ordenacao")]
        public int Ordenacao { get; set; }
        /// <summary>
        ///  Obtém ou define a paginação.
        /// </summary>
        [JsonPropertyName("page")]
        public Paginacao Page { get; set; }
        #endregion

        #region: construtor
        /// <summary>
        /// Cria uma nova instância da classe FilmeCompactFiltro.
        /// </summary>
        public FilmeCompactFiltro()
        {
            this.Titulo = string.Empty;
            this.GeneroId = 0;            
            this.Ordenacao = 0;
            this.Page = new Paginacao();
        }
        #endregion
    }

    /// <summary>
    /// Filtro de opções da página.
    /// </summary>
    /// <![CDATA[11/08/2026]]>
    public partial class FilmeFiltro
    {
        #region: membros da classe
        /// <summary>
        /// Ordenação do resultado.
        /// </summary>
        [JsonPropertyName("ordenacao")]
        public List<FilmeFiltroOpcao> Ordenacao { get; set; }
        /// <summary>
        /// Gênero do filme.
        /// </summary>
        [JsonPropertyName("generos")]
        public List<FilmeFiltroOpcao> Generos { get; set; }
        /// <summary>
        /// Quantidade de retorno por página.
        /// </summary>
        [JsonPropertyName("qtd_registros")]
        public List<FilmeFiltroOpcao> QtdRegistros { get; set; }
        #endregion

        #region: construtor
        /// <summary>
        /// Cria uma nova instância da class FilmeFiltro.
        /// </summary>
        public FilmeFiltro()
        {
            this.Ordenacao = new List<FilmeFiltroOpcao>();
            this.Generos = new List<FilmeFiltroOpcao>();
            this.QtdRegistros = new List<FilmeFiltroOpcao>();
        }
        #endregion
    }

    /// <summary>
    /// Opção de filtro.
    /// </summary>
    /// <![CDATA[11/08/2026]]>
    public partial class FilmeFiltroOpcao
    {
        #region: membros da classe
        /// <summary>
        /// Texto da opção.
        /// </summary>
        [JsonPropertyName("option")]
        public string Option { get; set; }
        /// <summary>
        /// ID da opção.
        /// </summary>
        [JsonPropertyName("value")]
        public int Value { get; set; }
        #endregion

        #region: construtor
        /// <summary>
        /// Cria uma nova instância da classe FilmeFiltroOpcao.
        /// </summary>
        public FilmeFiltroOpcao()
        {
            this.Option = string.Empty;
            this.Value = 0;
        }

        /// <summary>
        /// Cria uma nova instância da classe FilmeFiltroOpcao.
        /// </summary>
        /// <param name="option"></param>
        /// <param name="value"></param>
        public FilmeFiltroOpcao(string option, int value)
        {
            this.Option = option;
            this.Value = value;
        }
        #endregion
    }

    /// <summary>
    /// Cadastro de idioma.
    /// </summary>
    public class Idioma
    {
        #region: Atributos da classe
        /// <summary>
        /// Obtém ou define o id da tabela.
        /// </summary> 
        [JsonPropertyName("idioma_id")]
        public int IdiomaId { get; set; }
        /// <summary>
        /// Obtém ou define o nome do idioma.
        /// </summary>        
        [JsonPropertyName("nome")]
        public string Nome { get; set; }
        /// <summary>
        /// Obtém ou define se o cadastro está ativo.
        /// </summary>        
        [JsonPropertyName("ativo")]
        public bool Ativo { get; set; }        
        #endregion

        #region: Construtor
        /// <summary>
        /// Cria uma nova instância da classe Idioma.
        /// </summary>
        public Idioma()
        {
            this.IdiomaId = -1;
            this.Nome = string.Empty;
            this.Ativo = true;
        }
        #endregion
    }

    /// <summary>
    /// Cadastro de País.
    /// </summary>
    public class Pais
    {
        #region: Atributos da classe
        /// <summary>
        /// Obtém ou define o id da tabela.
        /// </summary> 
        [JsonPropertyName("pais_id")]
        public int PaisId { get; set; }
        /// <summary>
        /// Obtém ou define o nome do país.
        /// </summary>        
        [JsonPropertyName("nome")]
        public string Nome { get; set; }
        /// <summary>
        /// Obtém ou define se o cadastro está ativo.
        /// </summary>
        [JsonPropertyName("ativo")]
        public bool Ativo { get; set; }        
        #endregion

        #region: Construtor
        /// <summary>
        /// Cria uma nova instância da classe País.
        /// </summary>
        public Pais()
        {
            this.PaisId = -1;
            this.Nome = string.Empty;
            this.Ativo = true;
        }
        #endregion               
    }

    /// <summary>
    /// Paginação de resultado.
    /// </summary>
    public class Paginacao
    {
        #region: Membros da classe        
        private int per_pageField;

        /// <summary>
        /// Obtém ou define a página atual.
        /// </summary>
        [JsonPropertyName("page")]
        public int Page { get; set; }

        /// <summary>
        /// Obtém ou define a quantidade de registros por página.
        /// </summary>
        [JsonPropertyName("per_page")]
        public int PerPage
        {
            get { return this.per_pageField; }
            set
            {
                this.per_pageField = value;
                this.Offset = (Page * per_pageField) - per_pageField;
                //if (this.offset == 0) offset = 1;
            }
        }

        /// <summary>
        /// Obtém ou define o primeiro registro a ser lido.
        /// </summary>
        [JsonPropertyName("offset")]
        public int Offset { get; private set; }

        /// <summary>
        /// Obtém ou define a quantidade total de páginas.
        /// </summary>                        
        [JsonPropertyName("all_page")]
        public int AllPage { get; set; }
        #endregion

        /// <summary>
        /// Cria uma nova instância da classe Paginacao.
        /// </summary>
        public Paginacao()
        {
            this.Page = 1;
            this.PerPage = 10;
            this.AllPage = 1;
        }

        /// <summary>
        /// Define a quantidade de páginas encontradas.
        /// </summary>
        /// <param name="count"></param>
        public void SetAllPage(int count)
        {
            if (count == 0) return;
            if (PerPage == 0) return;
            this.AllPage = count / PerPage;
            if ((count % PerPage) > 0) this.AllPage += 1;
        }

        /// <summary>
        /// Define a quantidade de páginas encontradas.
        /// </summary>
        /// <param name="count"></param>
        /// <![CDATA[09/08/2026]]>
        public void SetAllPage(object count)
        {
            if (int.TryParse(count.ToString(), out int number))
            {
                number = Convert.ToInt32(count);
            }
            this.SetAllPage(number);
        }

    }
}
