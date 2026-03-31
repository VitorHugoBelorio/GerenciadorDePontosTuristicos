namespace GerenciadorDePontosTuristicos.Models
{
    public class PontoTuristico
    {
        public int Id { get; set; }

        public string Nome { get; set; } = string.Empty;

        public string Descricao { get; set; } = string.Empty;

        public string Cidade { get; set; } = string.Empty;

        public string Estado { get; set; } = string.Empty;

        public string Endereco { get; set; } = string.Empty;

        public DateTime DataInclusao { get; set; }
    }
}
