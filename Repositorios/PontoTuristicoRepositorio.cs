using GerenciadorDePontosTuristicos.Data;
using GerenciadorDePontosTuristicos.Models;
using Microsoft.EntityFrameworkCore;

namespace GerenciadorDePontosTuristicos.Repositorios
{
    // No PontoTuristicoRepositorio eu concentro tudo que e operacao de banco em um lugar
    // e cumpro o que defini no contrato do arquivo IPontoTuristicoRepositorio.
    public class PontoTuristicoRepositorio : IPontoTuristicoRepositorio
    {
        private readonly ApplicationDbContext _context;

        public PontoTuristicoRepositorio(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(PontoTuristico pontoTuristico, CancellationToken cancellationToken = default)
        {
            _context.PontosTuristicos.Add(pontoTuristico);
            await _context.SaveChangesAsync(cancellationToken);
        }

        public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
        {
            var pontoTuristico = await _context.PontosTuristicos
                .FirstOrDefaultAsync(item => item.Id == id, cancellationToken);

            if (pontoTuristico is null)
            {
                return false;
            }

            _context.PontosTuristicos.Remove(pontoTuristico);
            await _context.SaveChangesAsync(cancellationToken);

            return true;
        }

        public async Task<PontoTuristico?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            return await _context.PontosTuristicos
                .FirstOrDefaultAsync(item => item.Id == id, cancellationToken);
        }

        public async Task<PagedResult<PontoTuristico>> SearchAsync(
            string? termoBusca,
            int paginaAtual,
            int tamanhoPagina,
            CancellationToken cancellationToken = default)
        {
            IQueryable<PontoTuristico> query = _context.PontosTuristicos.AsNoTracking();

            if (!string.IsNullOrWhiteSpace(termoBusca))
            {
                var termoNormalizado = termoBusca.Trim();
                var filtro = $"%{termoNormalizado}%";

                query = query.Where(pontoTuristico =>
                    EF.Functions.Like(pontoTuristico.Nome, filtro) ||
                    EF.Functions.Like(pontoTuristico.Descricao, filtro) ||
                    EF.Functions.Like(pontoTuristico.Cidade, filtro) ||
                    EF.Functions.Like(pontoTuristico.Estado, filtro) ||
                    EF.Functions.Like(pontoTuristico.Endereco, filtro));
            }

            var totalItens = await query.CountAsync(cancellationToken);
            var totalPaginas = totalItens == 0 ? 1 : (int)Math.Ceiling(totalItens / (double)tamanhoPagina);
            var paginaAjustada = Math.Min(Math.Max(paginaAtual, 1), totalPaginas);

            var items = await query
                .OrderByDescending(pontoTuristico => pontoTuristico.DataInclusao)
                .Skip((paginaAjustada - 1) * tamanhoPagina)
                .Take(tamanhoPagina)
                .ToListAsync(cancellationToken);

            return new PagedResult<PontoTuristico>(items, totalItens, paginaAjustada, tamanhoPagina);
        }

        public async Task UpdateAsync(PontoTuristico pontoTuristico, CancellationToken cancellationToken = default)
        {
            _context.PontosTuristicos.Update(pontoTuristico);
            await _context.SaveChangesAsync(cancellationToken);
        }
    }
}
