using Microsoft.AspNetCore.Mvc;
using VendaERP.Core;
using VendaERP.Core.Security;

var builder = WebApplication.CreateBuilder(args);


// Conexão usada só no seu computador. Ela fica no appsettings.Local.json, que o Git ignora e que não vai
// para o servidor. No servidor a conexão vem da licença de quem abriu o app.
if (builder.Environment.IsDevelopment())
    builder.Configuration.AddJsonFile("appsettings.Local.json", optional: true, reloadOnChange: true);

builder.Services.Configure<DBSettings>(builder.Configuration.GetSection("MongoConnection"));

// Uma conexão por licença. O DBAccess de cada requisição recebe o banco da licença que está na sessão.
builder.Services.AddHttpContextAccessor();
builder.Services.AddHttpClient();
builder.Services.AddSingleton<ConexoesPorLicenca>();
builder.Services.AddSingleton<VisualDoParceiro>();
builder.Services.AddScoped(servicos => new DBAccess(LicencaMiddleware.BancoAtual(servicos.GetRequiredService<IHttpContextAccessor>().HttpContext)));

// Add services to the container.
// DADOS_DE_EXEMPLO=1, só em desenvolvimento: dados na memória, sem licença, e a página abre dentro da
// prévia do VS Code (que não manda cookie). Nada vai ao banco.
var modoExemplo = builder.Environment.IsDevelopment()
    && Environment.GetEnvironmentVariable("DADOS_DE_EXEMPLO") == "1";

// Todo envio que não seja GET precisa do código antifalsificação que os formulários do app carregam.
builder.Services.AddControllersWithViews(opcoes =>
{
    // No modo de exemplo não há cookie, então não há como conferir o código.
    if (!modoExemplo)
        opcoes.Filters.Add(new AutoValidateAntiforgeryTokenAttribute());
    // Campo de valor aceita "1.234,56".
    opcoes.ModelBinderProviders.Insert(0, new NumeroBrasileiroBinderProvider());
})
    .ConfigureApplicationPartManager(partes => partes.FeatureProviders.Add(new App.SomenteAvaliacao()));

builder.Services.AddSingleton(new App.Models.ModoDoApp(modoExemplo));
if (modoExemplo)
    builder.Services.AddSingleton<App.Models.IRepositorio, App.Models.RepositorioEmMemoria>();
else
    builder.Services.AddScoped<App.Models.IRepositorio, App.Models.RepositorioErp>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/erro");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

// No modo de exemplo a página precisa abrir em um quadro (a prévia do VS Code).
if (!modoExemplo)
    app.UseMiddleware<CabecalhosDeSeguranca>();

app.UseHttpsRedirection();
app.UseStaticFiles();

// Precisa ficar antes do UseRouting: é aqui que a requisição ganha a licença, ou vira a tela de aviso.
// Só no modo de exemplo o app abre sem licença.
if (!modoExemplo)
    app.UseMiddleware<LicencaMiddleware>();

app.UseRouting();

app.UseAuthorization();

app.MapControllers();
// Tela de aviso e renovação de sessão do modelo.
app.MapControllerRoute(name: "licenca", pattern: "Licenca/{action=Aviso}", defaults: new { controller = "Licenca" });

await app.RunAsync();
