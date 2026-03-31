# Gerenciador de Pontos Turísticos

Aplicação web monolítica desenvolvida em ASP.NET Core MVC para cadastro, listagem, busca, edição e exclusão de pontos turísticos do Brasil.

## Visão Geral

O sistema permite:

- cadastrar pontos turísticos;
- listar registros com ordenação por data de inclusão;
- buscar por nome, descrição, cidade, estado e endereço;
- paginar os resultados;
- visualizar os detalhes de um ponto turístico;
- editar e excluir registros.

Cada cadastro possui:

- nome;
- descrição com limite de 100 caracteres;
- cidade;
- estado;
- endereço;
- data de inclusão.

## Tecnologias

- .NET 10
- ASP.NET Core MVC
- Entity Framework Core 10
- SQL Server
- Docker Compose
- Bootstrap

## Requisitos

Antes de executar o projeto, instale:

- .NET SDK 10
- Docker Desktop

Também garanta que a porta `1433` esteja livre para o SQL Server do contêiner.

## Como Executar

### 1. Clonar o repositório

```bash
git clone <url-do-repositorio>
cd GerenciadorDePontosTuristicos
```

### 2. Criar o arquivo `.env`

Use o arquivo de exemplo como base.

No Windows:

```bash
copy .env.example .env
```

No Linux ou macOS:

```bash
cp .env.example .env
```

O arquivo `.env` concentra as configurações locais da aplicação e do banco:

```env
DB_SERVER=localhost
DB_PORT=1433
DB_NAME=GerenciadorPontosTuristicosDb
DB_USER=sa
DB_PASSWORD=GerenciadorPontoTuristico@123
```

O `.env` está no `.gitignore`, então não deve ser enviado para o GitHub.

### 3. Subir o banco de dados

Na raiz do projeto, execute:

```bash
docker compose up -d
```

Isso inicia um SQL Server com a configuração usada pela aplicação.

### 4. Restaurar e executar a aplicação

```bash
dotnet restore
dotnet run
```

Na primeira execução, a aplicação cria automaticamente o banco e a tabela necessários.

## Acesso

Com a aplicação em execução, acesse uma das URLs:

- `http://localhost:5124`
- `https://localhost:7054`

A rota inicial abre a listagem de pontos turísticos.

## Estrutura do Projeto

- `Controllers`: fluxo HTTP e navegação das telas
- `Data`: `DbContext` e configurações de mapeamento
- `Models`: entidades e modelos de apoio
- `Repositorios`: acesso ao banco de dados
- `Services`: regras de aplicação
- `Support`: estruturas auxiliares
- `ViewModels`: modelos usados pelas views
- `Views`: páginas MVC
- `wwwroot`: arquivos estáticos
- `database`: script SQL para apoio manual

## Banco de Dados

Configuração padrão definida no `.env`:

- servidor: `localhost,1433`
- banco: `GerenciadorPontosTuristicosDb`
- usuário: `sa`
- senha: definida em `DB_PASSWORD`

Arquivo de apoio:

- `database/manual-setup.sql`

Esse script pode ser usado para criação manual da base em um SQL Server compatível, se necessário.

## Roteiro Rápido de Teste

Para validar o sistema manualmente:

1. suba o banco com `docker compose up -d`;
2. execute a aplicação com `dotnet run`;
3. cadastre um ponto turístico;
4. confira a listagem, a busca e a paginação;
5. abra a tela de detalhes;
6. edite o cadastro;
7. exclua o registro.

## Observações

Se a porta `1433` estiver em uso:

- pare a instância que já está usando a porta;
- ou altere o valor de `DB_PORT` no `.env`.

Se você já tiver subido o contêiner antes de mudar a senha do SQL Server, recrie o ambiente para aplicar a nova configuração:

```bash
docker compose down -v
docker compose up -d
```

O comando `docker compose down -v` remove os contêineres e também o volume do banco, o que faz o SQL Server iniciar do zero na próxima subida.

Se preferir não usar Docker, você pode apontar o projeto para qualquer SQL Server compatível ajustando os valores do `.env`.
