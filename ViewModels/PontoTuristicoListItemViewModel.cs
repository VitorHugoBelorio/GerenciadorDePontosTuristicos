namespace GerenciadorDePontosTuristicos.ViewModels
{
    // Esse ViewModel representa um item resumido da listagem principal.
    public class PontoTuristicoListItemViewModel
    {
        public int Id { get; init; }

        public string Nome { get; init; } = string.Empty;

        public string Descricao { get; init; } = string.Empty;

        public string Cidade { get; init; } = string.Empty;

        public string Estado { get; init; } = string.Empty;

        public string Endereco { get; init; } = string.Empty;

        public DateTime DataInclusao { get; init; }
    }
}
