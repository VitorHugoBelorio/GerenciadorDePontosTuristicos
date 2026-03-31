# Gerenciador de Pontos Turisticos

Aplicacao web monolitica desenvolvida em ASP.NET Core MVC para cadastro, listagem, busca, edicao e exclusao de pontos turisticos do Brasil.

## Visao Geral

O sistema permite:

- cadastrar pontos turisticos
- listar registros com ordenacao por data de inclusao
- buscar por nome, descricao, cidade, estado e endereco
- paginar os resultados
- visualizar detalhes de um ponto turistico
- editar e excluir registros

Cada cadastro possui:

- nome
- descricao com limite de 100 caracteres
- cidade
- estado
- endereco
- data de inclusao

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

Tambem garanta que a porta `1433` esteja livre para o SQL Server do container.

## Como Executar

### 1. Clonar o repositorio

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

O arquivo `.env` concentra as configuracoes locais da aplicacao e do banco:

```env
DB_SERVER=localhost
DB_PORT=1433
DB_NAME=GerenciadorPontosTuristicosDb
DB_USER=sa
DB_PASSWORD=GerenciadorPontoTuristico@123
```

O `.env` esta no `.gitignore`, entao ele nao deve ser enviado para o GitHub.

### 3. Subir o banco de dados

Na raiz do projeto, execute:

```bash
docker compose up -d
```

Isso inicia um SQL Server com a configuracao usada pela aplicacao.

### 4. Restaurar e executar a aplicacao

```bash
dotnet restore
dotnet run
```

Na primeira execucao, a aplicacao cria automaticamente o banco e a tabela necessarios.

## Acesso

Com a aplicacao em execucao, acesse uma das URLs:

- `http://localhost:5124`
- `https://localhost:7054`

A rota inicial abre a listagem de pontos turisticos.

## Estrutura do Projeto

- `Controllers`: fluxo HTTP e navegacao das telas
- `Data`: `DbContext` e configuracoes de mapeamento
- `Models`: entidades e modelos de apoio
- `Repositorios`: acesso ao banco de dados
- `Services`: regras de aplicacao
- `Support`: estruturas auxiliares
- `ViewModels`: modelos usados pelas views
- `Views`: paginas MVC
- `wwwroot`: arquivos estaticos
- `database`: script SQL para apoio manual

## Banco de Dados

Configuracao padrao definida no `.env`:

- servidor: `localhost,1433`
- banco: `GerenciadorPontosTuristicosDb`
- usuario: `sa`
- senha: definida em `DB_PASSWORD`

Arquivo de apoio:

- `database/manual-setup.sql`

Esse script pode ser usado para criacao manual da base em um SQL Server compativel, se necessario.

## Roteiro Rapido de Teste

Para validar o sistema manualmente:

1. suba o banco com `docker compose up -d`
2. rode a aplicacao com `dotnet run`
3. cadastre um ponto turistico
4. confira a listagem, busca e paginacao
5. abra a tela de detalhes
6. edite o cadastro
7. exclua o registro

## Observacoes

Se a porta `1433` estiver em uso:

- pare a instancia que ja esta usando a porta
- ou altere o valor de `DB_PORT` no `.env`

Se voce ja tiver subido o container antes de mudar a senha do SQL Server, recrie o ambiente para aplicar a nova configuracao:

```bash
docker compose down -v
docker compose up -d
```

O comando `docker compose down -v` remove os containers e tambem o volume do banco, o que faz o SQL Server iniciar do zero na proxima subida.

Se preferir nao usar Docker, voce pode apontar o projeto para qualquer SQL Server compativel ajustando os valores do `.env`.
