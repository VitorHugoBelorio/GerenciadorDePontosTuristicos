using GerenciadorDePontosTuristicos.Models;

namespace GerenciadorDePontosTuristicos.Repositorios
{
    // Nessa interface eu defini o que o acesso ao banco consegue fazer, ou seja,
    // as operacoes que o sistema precisa conseguir executar no banco para trabalhar com ponto turistico.
    public interface IPontoTuristicoRepositorio
    {
        Task AddAsync(PontoTuristico pontoTuristico, CancellationToken cancellationToken = default);

        Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);

        Task<PontoTuristico?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

        Task<PagedResult<PontoTuristico>> SearchAsync(
            string? termoBusca,
            int paginaAtual,
            int tamanhoPagina,
            CancellationToken cancellationToken = default);

        Task UpdateAsync(PontoTuristico pontoTuristico, CancellationToken cancellationToken = default);
    }
}
