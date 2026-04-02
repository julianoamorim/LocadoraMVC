using System.Text;
using LocadoraMVC.Controllers;
using LocadoraMVC.Data;
using LocadoraMVC.Models;
using LocadoraMVC.Repository;
using LocadoraMVC.Repository.Interfaces;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Mvc.Authorization;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews(options =>
{
    // Exige autenticação em TODOS os controllers por padrão
    options.Filters.Add(new AuthorizeFilter());
});
builder.Services.AddDbContext<LocadoraDBContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DataBase"))); //usa a configuracao do banco de dados em appsetings
builder.Services.AddScoped<IRepository<Filme>, FilmeRepository>(); //Qdo Interface e chamada a classe tb e chamada
builder.Services.AddScoped<IRepository<Cliente>, ClienteRepository>();
builder.Services.AddScoped<IRepository<Locacao>, LocacaoRepository>();
builder.Services.AddScoped<SeedingService>(); //registra o servico na injecao de dependencia da aplicacao
builder.Services.AddScoped<Auth2Controller>(); //gera token JWT SHA256

//CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("OrigensLiberadas", policy => 
    {
        policy.WithOrigins("http://localhost:3000")
            .AllowAnyHeader()  //permite qq headers
            .AllowAnyMethod()  //permite qq metodo
            .AllowCredentials();
    });
});


//Token de autorizacao

var jwtKey = builder.Configuration["Jwt:Key"] ?? throw new InvalidOperationException("Chave é inválida ou nula.");
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
                .AddJwtBearer(options =>
                {
                    options.TokenValidationParameters = new TokenValidationParameters
                    {
                        ValidateIssuer = true,
                        ValidateAudience = true,
                        ValidateLifetime = true,
                        ValidateIssuerSigningKey = true,

                        ValidIssuer = builder.Configuration["Jwt:Issuer"],
                        ValidAudience = builder.Configuration["Jwt:Audience"],
                        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey))                        
                    };
                    // Lê o JWT do cookie "jwt_token" quando não há header Authorization, permite que a autenticação funcione em páginas Razor normais
                    options.Events = new JwtBearerEvents
                    {
                        OnMessageReceived = context =>
                        {
                            if (string.IsNullOrEmpty(context.Token)
                            && context.Request.Cookies.TryGetValue("jwt_token", out var cookieToken))
                            {
                            context.Token = cookieToken;
                            }
                            return Task.CompletedTask;
                        },

                        // Redireciona para login ao invés de retornar 401 nas páginas MVC
                        OnChallenge = context =>
                        {
                            if (!context.Response.HasStarted
                            && !context.Request.Path.StartsWithSegments("/Auth/api"))
                            {
                            context.HandleResponse();
                            context.Response.Redirect("/Auth/Login");
                            }
                            return Task.CompletedTask;
                        }
                    };
                });


builder.Services.AddAuthorization();

var app = builder.Build();

// Configure the HTTP request pipeline.
if(app.Environment.IsDevelopment()) //Perfil de desenvolvimento
{
    using var scope = app.Services.CreateScope();
    var seeder = scope.ServiceProvider.GetRequiredService<SeedingService>();
    seeder.Seed(); //Popula a Base de Dados Caso nao esteja
}
else
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}


//app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();
app.UseCors("OrigensLiberadas");

app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
