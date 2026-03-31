namespace GerenciadorDePontosTuristicos.Support
{
    public static class EstadoBrasileiroProvider
    {
        private static readonly IReadOnlyCollection<EstadoBrasileiro> Estados = new[]
        {
            new EstadoBrasileiro("AC", "Acre"),
            new EstadoBrasileiro("AL", "Alagoas"),
            new EstadoBrasileiro("AP", "Amapa"),
            new EstadoBrasileiro("AM", "Amazonas"),
            new EstadoBrasileiro("BA", "Bahia"),
            new EstadoBrasileiro("CE", "Ceara"),
            new EstadoBrasileiro("DF", "Distrito Federal"),
            new EstadoBrasileiro("ES", "Espirito Santo"),
            new EstadoBrasileiro("GO", "Goias"),
            new EstadoBrasileiro("MA", "Maranhao"),
            new EstadoBrasileiro("MT", "Mato Grosso"),
            new EstadoBrasileiro("MS", "Mato Grosso do Sul"),
            new EstadoBrasileiro("MG", "Minas Gerais"),
            new EstadoBrasileiro("PA", "Para"),
            new EstadoBrasileiro("PB", "Paraiba"),
            new EstadoBrasileiro("PR", "Parana"),
            new EstadoBrasileiro("PE", "Pernambuco"),
            new EstadoBrasileiro("PI", "Piaui"),
            new EstadoBrasileiro("RJ", "Rio de Janeiro"),
            new EstadoBrasileiro("RN", "Rio Grande do Norte"),
            new EstadoBrasileiro("RS", "Rio Grande do Sul"),
            new EstadoBrasileiro("RO", "Rondonia"),
            new EstadoBrasileiro("RR", "Roraima"),
            new EstadoBrasileiro("SC", "Santa Catarina"),
            new EstadoBrasileiro("SP", "Sao Paulo"),
            new EstadoBrasileiro("SE", "Sergipe"),
            new EstadoBrasileiro("TO", "Tocantins")
        };

        public static IReadOnlyCollection<EstadoBrasileiro> ObterTodos()
        {
            return Estados;
        }
    }

    public record EstadoBrasileiro(string Sigla, string Nome);
}
