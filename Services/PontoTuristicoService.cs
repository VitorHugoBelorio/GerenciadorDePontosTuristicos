using GerenciadorDePontosTuristicos.Models;
using GerenciadorDePontosTuristicos.Repositorios;
using GerenciadorDePontosTuristicos.ViewModels;

namespace GerenciadorDePontosTuristicos.Services
{
    // Implementacao da logica da aplicacao para ponto turistico, ou seja,
    // o service decide como tratar os dados e fica no meio do caminho entre o controller e o repositorio.
    public class PontoTuristicoService : IPontoTuristicoService
    {
        private readonly IPontoTuristicoRepositorio _pontoTuristicoRepositorio;

        public PontoTuristicoService(IPontoTuristicoRepositorio pontoTuristicoRepositorio)
        {
            _pontoTuristicoRepositorio = pontoTuristicoRepositorio;
        }

        public async Task<bool> AtualizarAsync(SalvarPontoTuristicoRequest request, CancellationToken cancellationToken = default)
        {
            var pontoTuristico = await _pontoTuristicoRepositorio.GetByIdAsync(request.Id, cancellationToken);

            if (pontoTuristico is null)
            {
                return false;
            }

            pontoTuristico.Nome = request.Nome.Trim();
            pontoTuristico.Descricao = request.Descricao.Trim();
            pontoTuristico.Cidade = request.Cidade.Trim();
            pontoTuristico.Estado = request.Estado.Trim();
            pontoTuristico.Endereco = request.Endereco.Trim();

            await _pontoTuristicoRepositorio.UpdateAsync(pontoTuristico, cancellationToken);

            return true;
        }

        public async Task CadastrarAsync(SalvarPontoTuristicoRequest request, CancellationToken cancellationToken = default)
        {
            var pontoTuristico = new PontoTuristico
            {
                Nome = request.Nome.Trim(),
                Descricao = request.Descricao.Trim(),
                Cidade = request.Cidade.Trim(),
                Estado = request.Estado.Trim(),
                Endereco = request.Endereco.Trim(),
                DataInclusao = DateTime.UtcNow
            };

            await _pontoTuristicoRepositorio.AddAsync(pontoTuristico, cancellationToken);
        }

        public async Task<bool> ExcluirAsync(int id, CancellationToken cancellationToken = default)
        {
            return await _pontoTuristicoRepositorio.DeleteAsync(id, cancellationToken);
        }

        public async Task<PontosTuristicosListagemViewModel> ListarAsync(
            string? termoBusca,
            int paginaAtual,
            int tamanhoPagina,
            CancellationToken cancellationToken = default)
        {
            var resultado = await _pontoTuristicoRepositorio.SearchAsync(
                termoBusca,
                paginaAtual,
                tamanhoPagina,
                cancellationToken);

            return new PontosTuristicosListagemViewModel
            {
                TermoBusca = termoBusca,
                PaginaAtual = resultado.CurrentPage,
                TamanhoPagina = resultado.PageSize,
                TotalItens = resultado.TotalItems,
                TotalPaginas = resultado.TotalPages,
                Itens = resultado.Items
                    .Select(MapearItem)
                    .ToList()
            };
        }

        public async Task<PontoTuristicoDetalhesViewModel?> ObterDetalhesAsync(int id, CancellationToken cancellationToken = default)
        {
            var pontoTuristico = await _pontoTuristicoRepositorio.GetByIdAsync(id, cancellationToken);

            if (pontoTuristico is null)
            {
                return null;
            }

            return new PontoTuristicoDetalhesViewModel
            {
                Id = pontoTuristico.Id,
                Nome = pontoTuristico.Nome,
                Descricao = pontoTuristico.Descricao,
                Cidade = pontoTuristico.Cidade,
                Estado = pontoTuristico.Estado,
                Endereco = pontoTuristico.Endereco,
                DataInclusao = pontoTuristico.DataInclusao
            };
        }

        public async Task<PontoTuristicoFormViewModel?> ObterParaEdicaoAsync(int id, CancellationToken cancellationToken = default)
        {
            var pontoTuristico = await _pontoTuristicoRepositorio.GetByIdAsync(id, cancellationToken);

            if (pontoTuristico is null)
            {
                return null;
            }

            return new PontoTuristicoFormViewModel
            {
                Id = pontoTuristico.Id,
                Nome = pontoTuristico.Nome,
                Descricao = pontoTuristico.Descricao,
                Cidade = pontoTuristico.Cidade,
                Estado = pontoTuristico.Estado,
                Endereco = pontoTuristico.Endereco
            };
        }

        private static PontoTuristicoListItemViewModel MapearItem(PontoTuristico pontoTuristico)
        {
            return new PontoTuristicoListItemViewModel
            {
                Id = pontoTuristico.Id,
                Nome = pontoTuristico.Nome,
                Descricao = pontoTuristico.Descricao,
                Cidade = pontoTuristico.Cidade,
                Estado = pontoTuristico.Estado,
                Endereco = pontoTuristico.Endereco,
                DataInclusao = pontoTuristico.DataInclusao
            };
        }
    }
}
