using ProdutosLibrary.Repositories;
using ProdutosLibrary.Services;
using Microsoft.OpenApi.Models;
using System.Reflection;
using Serilog;
using Serilog.Formatting.Compact;


var logFolder =
    Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "logs");
Directory.CreateDirectory(logFolder);


Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Error()
    .WriteTo.File(new CompactJsonFormatter(),
           Path.Combine(logFolder, ".json"),
            retainedFileCountLimit: 10,
            rollingInterval: RollingInterval.Day)
    .WriteTo.File(Path.Combine(logFolder, ".log"),
            retainedFileCountLimit: 1,
            rollingInterval: RollingInterval.Day)
    .CreateLogger();

var builder = WebApplication.CreateBuilder(args);

//Habilitar o uso do serilog.
//builder.Host.UseSerilog();

builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Gerenciamento da API de Produtos",
        Version = "v1",
        Description = $@"<h3>Prova de LP1 <b>da API</b></h3>
                                      <p>
                                          Solução Arthur Liberato
                                      </p>",
        Contact = new OpenApiContact
        {
            Name = "Suporte Unoeste",
            Email = string.Empty,
            Url = new Uri("https://www.unoeste.br"),
        },
    });

    // Set the comments path for the Swagger JSON and UI.
    var xmlFilename = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
    c.IncludeXmlComments(Path.Combine(AppContext.BaseDirectory, xmlFilename));
});

// Add services to the container.
builder.Services.AddControllers();





// Acessando o valor diretamente pelo builder.Configuration
Environment.SetEnvironmentVariable("STRING_CONEXAO", builder.Configuration["StringConexao"]);


//tem que adicionar no program.cs os repositórios e serviços 
builder.Services.AddScoped<ProdutoRepository>();
builder.Services.AddScoped<ProdutosService>();

DbContext dbContext = new DbContext();
builder.Services.AddSingleton(dbContext);




var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "v1");
    c.RoutePrefix = ""; //habilitar a página inicial da API ser a doc.
    c.DocumentTitle = "Gerenciamento de Produtos - API V1";
});


// Add services to the container.



// Configure the HTTP request pipeline.

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
