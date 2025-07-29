namespace Almoxarifado
{
    using BCrypt.Net;
    using MySql.Data.MySqlClient;
    using System;

    public static class Autenticacao
    {

        private static string connectionString = "server=localhost;database=salas_e_almoxarifado;uid=root;pwd=;";

        public static (bool sucesso, string mensagem) VerificarLogin(string email, string senha)
        {
            try
            {
                using (var connection = new MySqlConnection(connectionString))
                {
                    connection.Open();

                    string query = "SELECT senha FROM usuarios WHERE email = @Email";

                    using (var command = new MySqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@Email", email);

                        var senhaHash = command.ExecuteScalar()?.ToString();

                        if (senhaHash == null)
                            return (false, "Usuário não encontrado");

                        if (BCrypt.Verify(senha, senhaHash))
                            return (true, "Login bem-sucedido");

                        return (false, "Senha incorreta");
                    }
                }
            }
            catch (MySqlException ex)
            {
                Console.WriteLine($"Erro MySQL: {ex.Message}");
                return (false, "Erro ao acessar o banco de dados");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erro geral: {ex.Message}");
                return (false, "Erro inesperado durante o login");
            }
        }
    }
}