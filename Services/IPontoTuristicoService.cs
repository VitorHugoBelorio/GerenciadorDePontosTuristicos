using GerenciadorDePontosTuristicos.ViewModels;

namespace GerenciadorDePontosTuristicos.Services
{
    // - SalvarPontoTuristicoRequest -> pacote de dados usado para cadastrar ou atualizar um ponto turístico
    public record SalvarPontoTuristicoRequest(
        int Id,
        string Nome,
        string Descricao,
        string Cidade,
        string Estado,
        string Endereco);

    // Defini os contrato do serviço (quais operações o serviço precisa oferecer, nesse caso a CRUD e listagem)
    public interface IPontoTuristicoService
    {
        Task<bool> AtualizarAsync(SalvarPontoTuristicoRequest request, CancellationToken cancellationToken = default);

        Task CadastrarAsync(SalvarPontoTuristicoRequest request, CancellationToken cancellationToken = default);

        Task<bool> ExcluirAsync(int id, CancellationToken cancellationToken = default);

        Task<PontosTuristicosListagemViewModel> ListarAsync(
            string? termoBusca,
            int paginaAtual,
            int tamanhoPagina,
            CancellationToken cancellationToken = default);

        Task<PontoTuristicoDetalhesViewModel?> ObterDetalhesAsync(int id, CancellationToken cancellationToken = default);

        Task<PontoTuristicoFormViewModel?> ObterParaEdicaoAsync(int id, CancellationToken cancellationToken = default);
    }
}
