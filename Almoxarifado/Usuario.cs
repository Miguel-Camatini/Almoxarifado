namespace Almoxarifado
{

    public class Usuario
    {

        public static Usuario usuarioLogado;


        public string Nome { get; set; }
        public string Email { get; set; }
        public string SenhaHash { get; set; }

        public Usuario()
        {
            Nome = string.Empty;
            Email = string.Empty;
            SenhaHash = string.Empty;
        }

        public Usuario(string nome, string email, string senhaHash)
        {
            Nome = nome;
            Email = email;
            SenhaHash = senhaHash;
        }

        public static void Logar(Usuario user)
        {
            usuarioLogado = user;
        }
    }
}