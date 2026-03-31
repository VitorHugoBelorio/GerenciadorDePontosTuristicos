using GerenciadorDePontosTuristicos.Data;
using GerenciadorDePontosTuristicos.Repositorios;
using GerenciadorDePontosTuristicos.Services;
using GerenciadorDePontosTuristicos.Support;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

DotEnvLoader.Load(Path.Combine(Directory.GetCurrentDirectory(), ".env"));

var builder = WebApplication.CreateBuilder(args);
var connectionString = MontarConnectionString(builder.Configuration);

builder.Services.AddControllersWithViews();

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(
        connectionString,
        sqlServerOptions => sqlServerOptions.EnableRetryOnFailure(
            maxRetryCount: 5,
            maxRetryDelay: TimeSpan.FromSeconds(10),
            errorNumbersToAdd: null)));
builder.Services.AddScoped<IPontoTuristicoRepositorio, PontoTuristicoRepositorio>();
builder.Services.AddScoped<IPontoTuristicoService, PontoTuristicoService>();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    // Para o teste, o banco e a tabela nascem junto com a aplicacao para reduzir setup manual.
    // Em um projeto com evolucao frequente de schema, migrations seriam a opcao mais segura.
    await GarantirCriacaoDoBancoAsync(dbContext);
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=PontoTuristico}/{action=Index}/{id?}");

app.Run();

static async Task GarantirCriacaoDoBancoAsync(ApplicationDbContext dbContext)
{
    const int totalTentativas = 8;

    for (var tentativa = 1; tentativa <= totalTentativas; tentativa++)
    {
        try
        {
            await dbContext.Database.EnsureCreatedAsync();
            return;
        }
        catch (Exception ex) when (tentativa < totalTentativas && EhFalhaTransitoriaDoSqlServer(ex))
        {
            await Task.Delay(TimeSpan.FromSeconds(5));
        }
    }

    await dbContext.Database.EnsureCreatedAsync();
}

static bool EhFalhaTransitoriaDoSqlServer(Exception exception)
{
    return exception is SqlException ||
           exception is TimeoutException ||
           exception.InnerException is not null && EhFalhaTransitoriaDoSqlServer(exception.InnerException);
}

static string MontarConnectionString(IConfiguration configuration)
{
    var servidor = ObterConfiguracaoObrigatoria(configuration, "DB_SERVER");
    var porta = ObterConfiguracaoObrigatoria(configuration, "DB_PORT");
    var banco = ObterConfiguracaoObrigatoria(configuration, "DB_NAME");
    var usuario = ObterConfiguracaoObrigatoria(configuration, "DB_USER");
    var senha = ObterConfiguracaoObrigatoria(configuration, "DB_PASSWORD");

    return $"Server={servidor},{porta};Database={banco};User Id={usuario};Password={senha};TrustServerCertificate=True;Encrypt=False;";
}

static string ObterConfiguracaoObrigatoria(IConfiguration configuration, string chave)
{
    var valor = configuration[chave];

    if (string.IsNullOrWhiteSpace(valor))
    {
        throw new InvalidOperationException(
            $"A configuracao '{chave}' nao foi encontrada. Crie o arquivo .env com base no .env.example.");
    }

    return valor;
}
