namespace GerenciadorDePontosTuristicos.ViewModels
{
    // Esse ViewModel concentra tudo que a tela principal precisa para montar a listagem paginada.
    public class PontosTuristicosListagemViewModel
    {
        public string? TermoBusca { get; init; }

        public IReadOnlyCollection<PontoTuristicoListItemViewModel> Itens { get; init; } =
            Array.Empty<PontoTuristicoListItemViewModel>();

        public int PaginaAtual { get; init; }

        public int TotalPaginas { get; init; }

        public int TotalItens { get; init; }

        public int TamanhoPagina { get; init; }

        // Essas propriedades calculadas ajudam a view a montar a navegacao entre paginas.
        public bool TemPaginaAnterior => PaginaAtual > 1;

        public bool TemProximaPagina => PaginaAtual < TotalPaginas;

        // Essas propriedades deixam a mensagem "exibindo X ate Y" pronta para a tela.
        public int PrimeiroItemExibido => TotalItens == 0 ? 0 : ((PaginaAtual - 1) * TamanhoPagina) + 1;

        public int UltimoItemExibido => Math.Min(PaginaAtual * TamanhoPagina, TotalItens);
    }
}
