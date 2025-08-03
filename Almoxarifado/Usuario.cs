namespace Almoxarifado
{

    public class Usuario
    {

        public static Usuario usuarioLogado;


        public int Id {  get; set; }
        public string Nome { get; set; }
        public string Email { get; set; }
        public string SenhaHash { get; set; }

        public Usuario()
        {
            Id = -1;
            Nome = string.Empty;
            Email = string.Empty;
            SenhaHash = string.Empty;
        }

        public Usuario(int id, string nome, string email, string senhaHash)
        {
            Id = id;
            Nome = nome;
            Email = email;
            SenhaHash = senhaHash;
        }

        public static void Logar(Usuario user)
        {
            usuarioLogado = user;
        }

        public static void Deslogar()
        {
            usuarioLogado = null;
        }

        public static int idUsuario()
        {
            return usuarioLogado.Id;
        }
    }
}