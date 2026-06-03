using Microsoft.AspNetCore.Authentication.Cookies;
using ProjetoLojaSilas.Interfaces;
using ProjetoLojaSilas.Repositorio;


var builder = WebApplication.CreateBuilder(args);
//Habilita a infraestrutura necessária para que o sistema saiba quem é o usuário logado.
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
 //Configura o middleware que vai ler o cookie enviado pelo navegador em cada requisição
 //e transformar esses dados em um objeto User (ClaimsPrincipal) dentro do seu código.
 .AddCookie(options =>
 {
     //Se um usuário tentar acessar uma página protegida (com o atributo [Authorize]) e não estiver logado
     
 //o .NET automaticamente o redirecionará para esta URL.
 options.LoginPath = "/Usuario/Logar";
     //Se o usuário está logado, mas tenta acessar uma página que exige um nível de acesso que
     //ele não possui (ex: um usuário comum tentando acessar o painel de Admin), ele é enviado para cá.
     options.AccessDeniedPath = "/Usuario/AcessoNegado";
 });
builder.Services.AddScoped<IUsuarioRepositorio, UsuarioRepositorio>();
// Add services to the container.
builder.Services.AddControllersWithViews();
var app = builder.Build();
// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
}
app.UseStaticFiles();
app.UseRouting();
//Autentica o usuario com as credenciais corretas a logar
app.UseAuthentication();
app.UseAuthorization();
app.MapControllerRoute(
 name: "default",
 pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
