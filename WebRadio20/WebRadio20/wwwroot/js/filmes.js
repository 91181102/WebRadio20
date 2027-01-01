// filmes.js - Versão Completa com Player de Vídeo e Detalhes

(function() {
    // Configurações
    const API_URL = '/api/Filme';
    const NO_COVER_URL = 'https://blogger.googleusercontent.com/img/b/R29vZ2xl/AVvXsEj17zoJ6YZ0uKPrpi-Og28pOYDy4J3V7FgXcZ546IF2wMhBVuz2h85nS8wLessuR3-dRhDuLJcqEU9EX5kZX-BumTM8ApZ5IsnhFNFpUCiCoY7zeATJ4Q-DMtjolTwCAl_t-zucXrARJyTr_gqTflXvRjTOtAgFoTXSxZSQTebh4hLPCsQVVLGYpYb8X14/s680/no_cover_available.jpg';

    const filtersContainerId = 'filmoteca-filters';
    const listContainerId = 'filmoteca-list';
    const paginationContainerId = 'filmoteca-pagination';
    const detailsContainerId = 'filmoteca-details';


    // Estado Global
    let state = {
        title: '',
        genre_id: 0,
        order: 0,
        per_page: 15,
        page: 1,
        currentFilmId: null
    };

    let filtersContainer = null;
    let listContainer = null;
    let paginationContainer = null;
    let detailsContainer = null;

    // Inicialização
    async function initFilmoteca() {
        filtersContainer = document.getElementById(filtersContainerId);
        listContainer = document.getElementById(listContainerId);
        paginationContainer = document.getElementById(paginationContainerId);
        detailsContainer = document.getElementById(detailsContainerId);
        const filterToggle = document.getElementById('filmoteca-filter-toggle');

        if (filterToggle) {
            filterToggle.addEventListener('click', () => {
                filtersContainer.classList.toggle('open');

                const isOpen = filtersContainer.classList.contains('open');

                filterToggle.setAttribute('aria-expanded', isOpen);
                filterToggle.setAttribute(
                    'aria-label',
                    isOpen ? 'Fechar filtros' : 'Abrir filtros'
                );
            });
        }

        if (!filtersContainer || !listContainer || !paginationContainer || !detailsContainer) {
            console.error('Containers da Filmoteca não encontrados!');
            return;
        }

        detailsContainer.style.display = 'none';
        await fetchFilters();
    }

    // 1. Buscar Filtros
    async function fetchFilters() {
        try {
            const response = await fetch(API_URL + '/opcoes');
            if (!response.ok) throw new Error('Erro ao carregar filtros: ' + response.status);

            const rawData = await response.json();
            if (!rawData.status || !rawData.data) throw new Error('Dados inválidos da API');

            const filterData = rawData.data;
            renderFilters(filterData);
            fetchFilmes();

        } catch (error) {
            console.error('Erro ao carregar filtros:', error);
            filtersContainer.innerHTML = '<p class="error-msg">Erro ao carregar filtros.</p>';
            listContainer.innerHTML = '<p class="error-msg">Não foi possível carregar a filmoteca.</p>';
        }
    }

    // Renderizar Filtros (Mesmo código anterior)
    function renderFilters(data) {
        let html = '<div class="filter-row">';

        html += `<div class="filter-group">
            <label>Busca por Título:</label>
            <input type="text" id="filter-title" class="filter-input" placeholder="Digite o nome do filme...">
        </div>`;

        html += `<div class="filter-group">
            <label>Gênero:</label>
            <select id="filter-genre" class="filter-select">`;
        if (data.generos && data.generos.length > 0) {
            data.generos.forEach(genre => {
                html += `<option value="${genre.value}">${genre.option}</option>`;
            });
        }
        html += `</select></div>`;

        html += `<div class="filter-group">
            <label>Ordenar por:</label>
            <select id="filter-order" class="filter-select">
                <option value="0">Título</option>`;
        if (data.ordenacao && data.ordenacao.length > 0) {
            data.ordenacao.forEach(ord => {
                html += `<option value="${ord.value}">${ord.option}</option>`;
            });
        }
        html += `</select></div>`;

        html += `<div class="filter-group">
            <label>Registros:</label>
            <select id="filter-per_page" class="filter-select">`;
                //<option value="10" ${state.per_page === 10 ? 'selected' : ''}>10</option>`;
        if (data.qtd_registros && data.qtd_registros.length > 0) {
            data.qtd_registros.forEach(reg => {
                html += `<option value="${reg.value}" ${state.per_page === reg.value ? 'selected' : ''}>${reg.option}</option>`;
            });
        }
        html += `</select></div>`;

        /*html += `<div class="filter-group">
            <label style="display:flex; align-items:center; gap:10px;">
                <input type="checkbox" id="filter-only_complete" ${state.only_complete ? 'checked' : ''}>
                <span>Somente Filme Completo</span>
            </label>
        </div>`;*/

        html += `<div class="filter-group filter-action">
            <button id="btn-search" class="filter-btn-primary">Buscar</button>
            <button id="btn-reset" class="filter-btn-secondary">Limpar</button>
        </div>`;

        html += '</div>';
        filtersContainer.innerHTML = html;

        // Listeners
        document.getElementById('filter-title').addEventListener('input', (e) => state.title = e.target.value);
        document.getElementById('filter-genre').addEventListener('change', (e) => { state.genre_id = parseInt(e.target.value); state.page = 1; fetchFilmes(); });
        document.getElementById('filter-order').addEventListener('change', (e) => { state.order = parseInt(e.target.value); state.page = 1; fetchFilmes(); });
        document.getElementById('filter-per_page').addEventListener('change', (e) => { state.per_page = parseInt(e.target.value); state.page = 1; fetchFilmes(); });
        //document.getElementById('filter-only_complete').addEventListener('change', (e) => { state.only_complete = e.target.checked; state.page = 1; fetchFilmes(); });
        
        document.getElementById('btn-search').addEventListener('click', () => { state.page = 1; fetchFilmes(); });
        document.getElementById('btn-reset').addEventListener('click', () => {
            state.title = ''; state.genre_id = 0; state.order = 0; state.per_page = 12; state.page = 1;
            document.getElementById('filter-title').value = '';
            document.getElementById('filter-genre').value = '0';
            document.getElementById('filter-order').value = '0';
            document.getElementById('filter-per_page').value = '12';
            //document.getElementById('filter-only_complete').checked = false;
            fetchFilmes();
        });
    }

    // 2. Buscar Filmes (Lista)
    async function fetchFilmes() {
        if (!listContainer) return;
        if (detailsContainer.style.display !== 'none') showFilmesView();

        listContainer.innerHTML = '<div class="loading-spinner">Carregando filmes...</div>';
        if (paginationContainer) paginationContainer.innerHTML = '';

        try {
            let params = new URLSearchParams();
            params.append('Titulo', state.title);
            params.append('GeneroId', state.genre_id);
            params.append('Ordenacao', state.order);
            params.append('Page.Page', state.page);
            params.append('Page.PerPage', state.per_page);

            const url = `${API_URL}?${params.toString() }`;
            const response = await fetch(url);
            if (!response.ok) throw new Error('Erro ao carregar filmes: ' + response.status);

            const rawData = await response.json();
            if (!rawData.status) throw new Error(rawData.message || 'Erro desconhecido');

            let filmesList = Array.isArray(rawData.data) ? rawData.data : [];
            renderFilmes(filmesList);
            //if (rawData.page) renderPagination(rawData.page);
            if (rawData.pagination) renderPagination(rawData.pagination);

        } catch (error) {
            console.error('Erro ao carregar filmes:', error);
            listContainer.innerHTML = `<p class="error-msg">Erro ao carregar os filmes. ${error.message}</p>`;
        }
    }

    // Renderizar Cards de Filmes (Lista)
    function renderFilmes(filmesData) {
        if (!filmesData || filmesData.length === 0) {
            listContainer.innerHTML = '<p class="empty-msg">Nenhum filme encontrado para este filtro.</p>';
            return;
        }

        let html = '';
        filmesData.forEach(film => {
            const title = film.title || 'Sem título';
            const originalTitle = film.t_original || '';
            const genre = film.genre || 'Gênero desconhecido';
            const year = film.year || '';
            const cover = (film.cover_art && film.cover_art.trim() !== '') ? film.cover_art : NO_COVER_URL;
            const filmId = film.id;

            html += `
                <article class="film-card">
                  <div class="film-cover">
                    <img src="${cover}" alt="${title}" onerror="this.src='${NO_COVER_URL}'">
                    ${year ? `<span class="film-year">${year}</span>` : ''}
                  </div>
                  <div class="film-info">
                    <h3 class="film-title">${title}</h3>
                    ${originalTitle ? `<p class="film-original">${originalTitle}</p>` : ''}
                    <p class="film-genre">${genre}</p>
                    <button class="view-details-btn" onclick="showFilmDetails(${filmId})">Assistir</button>
                  </div>
                </article>
            `;
        });

        listContainer.innerHTML = html;
    }

    // Renderizar Paginação
    function renderPagination(pageData) {
        const currentPage = pageData.page;
        const totalPages = pageData.all_page;
        if (totalPages <= 1) return;

        let html = '<div class="filmoteca-pagination-controls">';
        html += `<button class="filmoteca-page-btn" ${currentPage === 1 ? 'disabled' : ''} onclick="changeFilmPage(${currentPage - 1})">< Anterior</button>`;
        
        let startPage = Math.max(1, currentPage - 3);
        let endPage = Math.min(totalPages, currentPage + 3);

        if (startPage > 1) {
            html += `<button class="filmoteca-page-btn" onclick="changeFilmPage(1)">1</button>`;
            if (startPage > 2) html += `<span class="filmoteca-page-dots">...</span>`;
        }

        for (let i = startPage; i <= endPage; i++) {
            html += `<button class="filmoteca-page-btn ${i === currentPage ? 'active' : ''}" onclick="changeFilmPage(${i})">${i}</button>`;
        }

        if (endPage < totalPages) {
            if (endPage < totalPages - 1) html += `<span class="page-dots">...</span>`;
            html += `<button class="filmoteca-page-btn" onclick="changeFilmPage(${totalPages})">${totalPages}</button>`;
        }

        html += `<button class="filmoteca-page-btn" ${currentPage === totalPages ? 'disabled' : ''} onclick="changeFilmPage(${currentPage + 1})">Próximo ></button>`;
        html += '</div>';
        paginationContainer.innerHTML = html;
    }

    // --- NOVA FUNÇÃO: Carregar Detalhes e Player ---
    async function showFilmDetails(filmId) {
        state.currentFilmId = filmId;
        //console.log('Carregando filme: ' + filmId);
        // Troca de tela
        listContainer.style.display = 'none';
        if (paginationContainer) paginationContainer.style.display = 'none';
        if (filtersContainer) filtersContainer.style.display = 'none';

        detailsContainer.style.display = 'block';
        detailsContainer.innerHTML = '<div class="loading-spinner">Carregando detalhes do filme...</div>';

        try {
            //const url = `${API_BASE}${API_URL}?id=${filmId}`;
            //const response = await fetch(url);
            const response = await fetch(`${API_URL}/${filmId}`);
            
            if (!response.ok) throw new Error('Erro ao carregar detalhes: ' + response.status);

            const rawData = await response.json();
            if (!rawData.status || !rawData.data) throw new Error('Filme não encontrado.');

            const film = rawData.data;
            renderFilmDetails(film);

        } catch (error) {
            console.error('Erro ao carregar detalhes:', error);
            detailsContainer.innerHTML = `<p class="error-msg">Erro ao carregar o filme. ${error.message}</p>
                <button class="back-btn" onclick="showFilmesView()">Voltar</button>`;
        }
    }

    // Renderizar Detalhes do Filme
    function renderFilmDetails(film) {
        const title = film.title || 'Sem título';
        const originalTitle = film.t_original || '';
        const genre = film.genre || '';
        const year = film.year || '';
        const cover = (film.cover_art && film.cover_art.trim() !== '') ? film.cover_art : NO_COVER_URL;
        
        const ficha = film.ficha_tecnica || {};
        const sinopse = ficha.sinopse || 'Sem sinopse.';
        const diretor = ficha.diretor || 'Desconhecido';
        const distribuicao = ficha.distribuicao || 'N/A';
        const pais = ficha.pais || 'N/A';
        const elenco = ficha.elenco || 'N/A';
        
        const videos = film.videos || [];

        // Montar HTML
        let html = `
            <div class="film-detail-header">
                <button class="back-btn" onclick="showFilmesView()">← Voltar à Lista</button>
            </div>

            <div class="film-detail-content">
                <!-- Coluna Esquerda: Capa e Player -->
                <div class="film-detail-left">
                    <div class="film-detail-cover">
                        <img src="${cover}" alt="${title}" onerror="this.src='${NO_COVER_URL}'">
                    </div>
                    
                    <div class="film-player-container">
                        <div id="video-placeholder" class="video-placeholder">
                            <div class="placeholder-text">Selecione um vídeo abaixo</div>
                        </div>
                        <div id="video-player" style="display:none; width:100%; max-width:800px; margin:0 auto;">
                            <iframe width="100%" height="450" id="youtube-iframe" 
                                    src="" frameborder="0" 
                                    allow="accelerometer; autoplay; clipboard-write; encrypted-media; gyroscope; picture-in-picture" 
                                    allowfullscreen>
                            </iframe>
                        </div>
                    </div>
                </div>

                <!-- Coluna Direita: Informações e Lista de Vídeos -->
                <div class="film-detail-right">
                    <h2 class="detail-title">${title}</h2>
                    ${originalTitle ? `<p class="detail-original">${originalTitle}</p>` : ''}
                    
                    <div class="detail-meta">
                        <span class="meta-tag">${genre}</span>
                        <span class="meta-tag">${year}</span>
                    </div>

                    <div class="detail-synopsis">
                        <h3>Sinopse</h3>
                        <p>${sinopse}</p>
                    </div>

                    <div class="detail-cast">
                        <h3>Ficha Técnica</h3>
                        <ul>
                            <li><strong>Diretor:</strong> ${diretor}</li>
                            <li><strong>Distribuição:</strong> ${distribuicao}</li>
                            <li><strong>País:</strong> ${pais}</li>
                            <li><strong>Elenco:</strong> ${elenco}</li>
                        </ul>
                    </div>

                    ${videos.length > 0 ? `
                    <div class="film-videos-list">
                        <h3>Vídeos Disponíveis</h3>
                        <div class="video-cards-container">
                    ` : ''}
        `;

        // Gerar Cards de Vídeo
        if (videos.length > 0) {
            videos.forEach((video, index) => {
                const tipo = video.tipo || 'Vídeo';
                const idioma = video.idioma || 'Sem idioma';
                const youtubeId = video.youtube_link || '';
                // Define o ID único para o botão
                const btnId = `video-btn-${index}`;

                html += `
                    <div class="video-card" onclick="loadVideo('${youtubeId}', '${tipo}', '${idioma}')">
                        <div class="video-card-icon">▶</div>
                        <div class="video-card-info">
                            <div class="video-card-type">${tipo}</div>
                            <div class="video-card-lang">${idioma}</div>
                        </div>
                    </div>
                `;
            });
            html += `</div></div>`; // Fecha container de cards e lista
        } else {
            html += `<div class="no-videos-msg"><p>Nenhum vídeo disponível para este filme.</p></div>`;
        }

        html += `</div>`; // Fecha coluna direita
        html += `</div>`; // Fecha conteúdo principal

        detailsContainer.innerHTML = html;

        // Se houver vídeos, carrega o primeiro automaticamente (opcional)
        if (videos.length > 0) {
            const firstVideo = videos[0];
            if (firstVideo.youtube_link) {
                loadVideo(firstVideo.youtube_link, firstVideo.tipo, firstVideo.idioma);
            }
        }
    }

    // Função para carregar o vídeo no player (Lazy Load)
    window.loadVideo = function(youtubeId, tipo, idioma) {
        if (!youtubeId) return;

        const placeholder = document.getElementById('video-placeholder');
        const playerContainer = document.getElementById('video-player');
        const iframe = document.getElementById('youtube-iframe');

        if (placeholder && playerContainer && iframe) {
            // Esconde o placeholder e mostra o player
            placeholder.style.display = 'none';
            playerContainer.style.display = 'block';

            // Define o src do iframe (usando embed com autoplay opcional)
            // Nota: Removemos o autoplay para não assustar o usuário, mas pode adicionar se quiser.
            iframe.src = `https://www.youtube.com/embed/${youtubeId}?autoplay=0`;
        }
    };

    // Função para voltar à lista de filmes
    function showFilmesView() {
        // Limpa o player (para parar o áudio)
        const iframe = document.getElementById('youtube-iframe');
        if (iframe) iframe.src = '';

        detailsContainer.style.display = 'none';
        listContainer.style.display = 'grid';
        if (paginationContainer) paginationContainer.style.display = 'flex';
        if (filtersContainer) filtersContainer.style.display = 'grid';
        state.currentFilmId = null;
    }

    // Função global para mudança de página
    window.changeFilmPage = function(page) {
        state.page = page;
        fetchFilmes();
    };

    // --- CORREÇÃO: Expor a função showFilmDetails para o HTML ---
    window.showFilmDetails = showFilmDetails;
    window.showFilmesView = showFilmesView;
    // Expor função
    window.loadFilmoteca = initFilmoteca;
    // Inicializar ao carregar a página
    document.addEventListener('DOMContentLoaded', initFilmoteca);
})();