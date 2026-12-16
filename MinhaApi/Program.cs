using MinhaApi;
using MinhaApi.Models;
using MinhaApi.Repositories;
using MinhaApi.Services;
using MinhaApi.Hubs;
using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;

var builder = WebApplication.CreateBuilder(args);

// Registra os controllers e a documentação do Swagger
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Ativa o SignalR para envio de atualizações em tempo real
builder.Services.AddSignalR();

// Configura a validação do token JWT usado após o login
var jwtKey = builder.Configuration["Jwt:Key"]!;

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(opt =>
    {
        opt.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(jwtKey)),

            ValidateIssuer = true,
            ValidIssuer = builder.Configuration["Jwt:Issuer"],

            ValidateAudience = true,
            ValidAudience = builder.Configuration["Jwt:Audience"],

            ValidateLifetime = true
        };
    });

builder.Services.AddAuthorization();

// Libera o acesso do frontend (React) para fazer requisições e conectar ao SignalR
builder.Services.AddCors(options =>
{
    options.AddPolicy("FrontendPolicy", policy =>
    {
        policy.WithOrigins("http://localhost:5173")
              .AllowAnyHeader()
              .AllowAnyMethod()
              .AllowCredentials();
    });
});

// Registra os serviços e repositórios da aplicação
builder.Services.AddScoped<IUsuarioRepository, UsuarioRepository>();
builder.Services.AddScoped<IAuthService, AuthService>();

builder.Services.AddScoped<IProdutoRepository, ProdutoRepository>();
builder.Services.AddScoped<IProdutoService, ProdutoService>();

builder.Services.AddScoped<IClienteRepository, ClienteRepository>();
builder.Services.AddScoped<IClienteService, ClienteService>();

builder.Services.AddScoped<IVendaRepository, VendaRepository>();
builder.Services.AddScoped<IVendaService, VendaService>();

builder.Services.AddScoped<IDepartamentoRepository, DepartamentoRepository>();
builder.Services.AddScoped<IDepartamentoService, DepartamentoService>();

builder.Services.AddScoped<IDashboardRepository, DashboardRepository>();
builder.Services.AddScoped<IDashboardService, DashboardService>();

builder.Services.AddScoped<IFotoService, FotoService>();

// Serviços de envio de e-mail (usado no 2FA) e geração de descrições com IA
builder.Services.AddScoped<MinhaApi.Services.IEmailService, MinhaApi.Services.EmailService>();
builder.Services.AddScoped<IAService>();

var app = builder.Build();

// Cria o banco de dados, as tabelas e os dados iniciais caso ainda não existam
DbInitializer.Inicializar(app.Configuration);

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Ordem de execução das requisições: libera CORS, valida login e verifica permissões
app.UseCors("FrontendPolicy");

app.UseAuthentication();
app.UseAuthorization();

// Mapeia as rotas da API e o canal em tempo real das vendas
app.MapControllers();
app.MapHub<VendaHub>("/hubs/vendas");

app.Run();