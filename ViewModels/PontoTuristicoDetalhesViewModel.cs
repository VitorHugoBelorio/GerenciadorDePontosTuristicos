namespace GerenciadorDePontosTuristicos.ViewModels
{
    // Esse ViewModel representa os dados completos que a tela de detalhes precisa mostrar.
    public class PontoTuristicoDetalhesViewModel
    {
        public int Id { get; init; }

        public string Nome { get; init; } = string.Empty;

        public string Descricao { get; init; } = string.Empty;

        public string Cidade { get; init; } = string.Empty;

        public string Estado { get; init; } = string.Empty;

        public string Endereco { get; init; } = string.Empty;

        public DateTime DataInclusao { get; init; }

        // Essa propriedade pronta evita repetir a formatacao de cidade e estado na view.
        public string Localizacao => $"{Cidade} - {Estado}";
    }
}
