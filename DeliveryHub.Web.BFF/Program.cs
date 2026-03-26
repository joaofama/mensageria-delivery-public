using DeliveryHub.Web.BFF.Integrations;
using DeliveryHub.Web.BFF.Integrations.Interfaces;
using DeliveryHub.Web.BFF.Services;
using DeliveryHub.Web.BFF.Services.Interfaces;
using Polly;
using Polly.Extensions.Http;

var builder = WebApplication.CreateBuilder(args);


// Adicione este bloco:
builder.Services.AddCors(options =>
{
    options.AddPolicy("AngularApp", policy =>
    {
        policy.WithOrigins("http://localhost:4200") // Origem do seu Angular
              .AllowAnyMethod()                     // Permite GET, POST, PUT, etc.
              .AllowAnyHeader()                     // Permite headers como 'Content-Type'
              .AllowCredentials();                  // Importante se você usar Cookies ou Auth
    });
});

// Adiciona suporte a Controllers e JSON
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// =================================================================
// FUNÇÃO AUXILIAR DE VALIDAÇÃO (FAIL FAST)
// Garante que o container nem suba se faltar configuração
// =================================================================
string GetRequiredUrl(IConfiguration config, string key)
{
    var url = config[key];

    // Se estiver vazio OU for o placeholder do JSON, lança erro
    if (string.IsNullOrWhiteSpace(url) || url.Contains("VALOR_INJETADO"))
    {
        throw new InvalidOperationException($"ERRO FATAL: A URL para '{key}' não foi fornecida nas variáveis de ambiente do Docker.");
    }
    return url;
}

// =================================================================
// DEFINIÇÃO DAS POLÍTICAS DE RESILIÊNCIA (POLLY)
// =================================================================
var retryPolicy = HttpPolicyExtensions
    .HandleTransientHttpError()
    .WaitAndRetryAsync(3, retryAttempt => TimeSpan.FromSeconds(Math.Pow(2, retryAttempt)));

var circuitBreakerPolicy = HttpPolicyExtensions
    .HandleTransientHttpError()
    .CircuitBreakerAsync(5, TimeSpan.FromSeconds(30));

// =================================================================
// REGISTRO DOS CLIENTS HTTP (Com Validação e Políticas)
// =================================================================

// 1. PEDIDOS
builder.Services.AddHttpClient<IPedidoClient, PedidoClient>(c =>
{
    // Recupera a URL vinda do Docker Compose (Services__PedidosApi)
    c.BaseAddress = new Uri(GetRequiredUrl(builder.Configuration, "Services:PedidosApi"));
})
.AddPolicyHandler(retryPolicy)
.AddPolicyHandler(circuitBreakerPolicy);

// 2. PAGAMENTOS
builder.Services.AddHttpClient<IPagamentoClient, PagamentoClient>(c =>
{
    c.BaseAddress = new Uri(GetRequiredUrl(builder.Configuration, "Services:PagamentoApi"));
})
.AddPolicyHandler(retryPolicy)
.AddPolicyHandler(circuitBreakerPolicy);

// 3. COZINHA
builder.Services.AddHttpClient<ICozinhaClient, CozinhaClient>(c =>
{
    c.BaseAddress = new Uri(GetRequiredUrl(builder.Configuration, "Services:CozinhaApi"));
})
.AddPolicyHandler(retryPolicy)
.AddPolicyHandler(circuitBreakerPolicy);

// 4. LOGÍSTICA
builder.Services.AddHttpClient<ILogisticaClient, LogisticaClient>(c =>
{
    c.BaseAddress = new Uri(GetRequiredUrl(builder.Configuration, "Services:LogisticaApi"));
})
.AddPolicyHandler(retryPolicy)
.AddPolicyHandler(circuitBreakerPolicy);

// =================================================================
// INJEÇÃO DE DEPENDÊNCIA DOS SERVIÇOS
// =================================================================
builder.Services.AddScoped<IPedidoService, PedidoService>();
builder.Services.AddScoped<IPagamentoService, PagamentoService>();
builder.Services.AddScoped<ICozinhaService, CozinhaService>();
builder.Services.AddScoped<ILogisticaService, LogisticaService>();
builder.Services.AddScoped<IDashboardService, DashboardService>();

var app = builder.Build();

// 1. Swagger (apenas em desenvolvimento ou conforme sua regra)
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// 2. Routing (Obrigatório vir antes do CORS em versões recentes)
app.UseRouting();

// 3. CORS (Deve vir obrigatoriamente ANTES da Autorização)
app.UseCors("AngularApp");

// 4. Autorização e Autenticação (Sempre depois do CORS)
app.UseAuthorization();

// 5. Mapeamento dos endpoints
app.MapControllers();

app.Run();