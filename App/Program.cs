using VendaERP.Core;

var builder = WebApplication.CreateBuilder(args);


builder.Services.Configure<DBSettings>(builder.Configuration.GetSection("MongoConnection"));

builder.Services.AddSingleton<DBAccess>();

// Add services to the container.
builder.Services.AddControllersWithViews()
    .ConfigureApplicationPartManager(partes => partes.FeatureProviders.Add(new App.SomenteAvaliacao()));

var dadosDeExemplo = builder.Environment.IsDevelopment()
    && Environment.GetEnvironmentVariable("DADOS_DE_EXEMPLO") == "1";
builder.Services.AddSingleton(new App.Models.ModoDoApp(dadosDeExemplo));
if (dadosDeExemplo)
    builder.Services.AddSingleton<App.Models.IRepositorio, App.Models.RepositorioEmMemoria>();
else
    builder.Services.AddSingleton<App.Models.IRepositorio, App.Models.RepositorioErp>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/erro");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllers();

app.Run();
