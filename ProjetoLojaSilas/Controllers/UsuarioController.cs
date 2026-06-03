using Microsoft.AspNetCore.Mvc;

namespace ProjetoLojaSilas.Controllers
{
    using System.Security.Claims;
    using Microsoft.AspNetCore.Authentication;
    using Microsoft.AspNetCore.Authentication.Cookies;
    using Microsoft.AspNetCore.Mvc;
    using ProjetoLojaSilas.Interfaces;
    using ProjetoLojaSilas.Models;
    using ProjetoLojaSilas.Interfaces;
    using ProjetoLojaSilas.Models;
    namespace NomeDoProjeto.Controllers
    {
        public class UsuarioController : Controller
        {

            private readonly IUsuarioRepositorio _usuarioRepositorio;
            public UsuarioController(IUsuarioRepositorio usuarioRepositorio)
            {
                _usuarioRepositorio = usuarioRepositorio;
            }
            [HttpGet]
            public IActionResult Login()
            {
                return View();
            }
            [HttpPost]
            public async Task<IActionResult> Login(LoginViewModel usermodel)
            {
                if (!ModelState.IsValid) return View(usermodel);
                var usuario = _usuarioRepositorio.Validar(usermodel.Email, usermodel.Senha);
                /* 
                ModelArmazena o valor bruto (ex: "Operador"). 
                Claim Transforma o valor da Model em uma "identidade" oficial. 
                Controller Empacota essa identidade em um cookie seguro e envia ao usuário.  Salvar o ID no Claim evita que você precise consultar o banco de dados toda vez que quiser  saber quem é o usuário logado, pois o ID já estará "carimbado" no cookie dele 
                */
                /*Verifica se o objeto usuario (geralmente retornado do banco de dados) não é nulo, ou seja,  * se as credenciais foram validadas com sucesso.*/
                if (usuario != null)
                {
                    /* 
                    Inicia a criação de uma lista de Claims (declarações). Pense nelas como as informações   que compõem o "crachá" do usuário. 
                    */
                    var claims = new List<Claim>
            { 
                //Armazena o nome do usuário na identidade. 
                new Claim(ClaimTypes.Name, usuario.Nome), 
                //Armazena o e-mail do usuário. 
                new Claim(ClaimTypes.Email, usuario.Email),
                //Cria uma claim personalizada para controlar permissões baseadas no nível de acesso.  new Claim("NivelAcesso", usuario.Nivel), 
            //Armazena o ID único do usuário (convertido para string) para facilitar consultas futuras.  new Claim("UsuarioId",usuario.Id.ToString()) 
             };
                    /* 
                    Cria a Identidade propriamente dita, agrupando as claims e definindo que o esquema de  autenticação será via Cookie. 
                    */
                    var identidade = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
                    //Comando assíncrono que efetivamente cria o cookie de autenticação no navegador do  usuário. 
                    await HttpContext.SignInAsync(
                    //Informa ao sistema para usar a configuração padrão de Cookies definida no Program.cs.  CookieAuthenticationDefaults.AuthenticationScheme, 
                    //Cria o Principal (o "portador" das identidades). Um usuário pode ter várias identidades, e  aqui você entrega a que acabou de criar. 
                    new ClaimsPrincipal(identidade),
                    //Define propriedades do cookie. IsPersistent = false significa que o login é de sessão (expira  ao fechar o navegador) e não um "Lembrar-me". 
                    new AuthenticationProperties { IsPersistent = false });
                    //Após o login bem-sucedido, redireciona o usuário para a página inicial do sistema.  return RedirectToAction("Index", "Home"); 
                }
                //Caso o if inicial falhe (usuário nulo), adiciona uma mensagem de erro que será exibida na tela  de login. 
                ModelState.AddModelError("", "Email ou Senha Inválidos");
                //Retorna o usuário para a mesma tela de login para que ele possa tentar novamente, mantendo  os dados que ele já digitou. 
                return View(usermodel);
                /* 
                Para facilitar a visualização de como o ASP.NET organiza isso: 
                1-Claim: Os dados (Nome: "João", ID: "1"). 
                2-Identity: O documento (O "RG" ou "Passaporte" que contém essas fotos/dados).  3-Principal: A pessoa (O indivíduo que carrega um ou mais documentos). 
                */
            }
            public async Task<IActionResult> Sair()
            {
                await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme); return RedirectToAction("Login");
            }
        }
    }

}
