namespace GerenciadorDePontosTuristicos.Support
{
    // Esse helper carrega as variaveis do arquivo .env para o ambiente da aplicacao.
    public static class DotEnvLoader
    {
        public static void Load(string caminho)
        {
            if (!File.Exists(caminho))
            {
                return;
            }

            foreach (var linhaBruta in File.ReadAllLines(caminho))
            {
                var linha = linhaBruta.Trim();

                if (string.IsNullOrWhiteSpace(linha) || linha.StartsWith('#'))
                {
                    continue;
                }

                var indiceSeparador = linha.IndexOf('=');

                if (indiceSeparador <= 0)
                {
                    continue;
                }

                var chave = linha[..indiceSeparador].Trim();
                var valor = linha[(indiceSeparador + 1)..].Trim().Trim('"');

                if (string.IsNullOrWhiteSpace(chave))
                {
                    continue;
                }

                Environment.SetEnvironmentVariable(chave, valor);
            }
        }
    }
}
