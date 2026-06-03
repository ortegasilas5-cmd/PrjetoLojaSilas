using ProjetoLojaSilas.Models;

namespace ProjetoLojaSilas.Interfaces
{
    public interface IUsuarioRepositorio
    {
        LoginViewModel Validar(string email, string senha);
    }
}
