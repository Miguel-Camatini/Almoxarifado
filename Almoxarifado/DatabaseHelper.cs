using MySql.Data.MySqlClient;
using System.Windows.Forms;
using System;
using System.Collections.Generic;
using Almoxarifado;
public class DatabaseHelper
{
    private static string connectionString = "server=localhost;database=salas_e_almoxarifado;uid=root;pwd=;";

    public static List<string> ObterNomesSalas()
    {
        List<string> nomes = new List<string>();

        using (MySqlConnection connection = new MySqlConnection(connectionString))
        {
            int idUsuario = Usuario.idUsuario();

            string query = "SELECT Nome FROM Salas WHERE IdCriador = @idCriador ORDER BY Nome";

            try
            {
                connection.Open();
                using (MySqlCommand command = new MySqlCommand(query, connection))
                {
                    // Adiciona o parâmetro de forma segura
                    command.Parameters.AddWithValue("@idCriador", idUsuario);

                    using (MySqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            if (!reader.IsDBNull(reader.GetOrdinal("Nome")))
                            {
                                nomes.Add(reader.GetString("Nome"));
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao carregar salas: {ex.Message}");
            }
        }

        return nomes;
    }

    public static (string localizacao, int capacidade, int id) ObterDadosSala(string nomeSala)
    {
        using (MySqlConnection connection = new MySqlConnection(connectionString))
        {
            string query = "SELECT Id, Localizacao, Capacidade FROM Salas WHERE Nome = @Nome";
            try
            {
                connection.Open();
                using (MySqlCommand command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Nome", nomeSala);
                    using (MySqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            string localizacao = reader.IsDBNull(reader.GetOrdinal("Localizacao")) ? "Desconhecida" : reader.GetString("Localizacao");
                            int capacidade = reader.IsDBNull(reader.GetOrdinal("Capacidade")) ? 0 : reader.GetInt32("Capacidade");
                            int id = reader.IsDBNull(reader.GetOrdinal("Id")) ? -1 : reader.GetInt32("Id");
                            return (localizacao, capacidade, id);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao obter dados da sala: {ex.Message}");
            }
            MessageBox.Show("Sala não encontrada.");
            return ("Desconhecida", 0, -1);
        }
    }

    public static void AdicionarItem(string nome, int quantidade, string fornecedor, int salaId)
    {
        using (MySqlConnection connection = new MySqlConnection(connectionString))
        {
            string query = "INSERT INTO Itens (Nome, Quantidade, Fornecedor, SalaId) VALUES (@Nome, @Quantidade, @Fornecedor, @SalaId)";
            try
            {
                connection.Open();
                using (MySqlCommand command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Nome", nome);
                    command.Parameters.AddWithValue("@Quantidade", quantidade);
                    command.Parameters.AddWithValue("@Fornecedor", fornecedor);
                    command.Parameters.AddWithValue("@SalaId", salaId);
                    command.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao adicionar item: {ex.Message}");
            }
        }
    }

    public static void ExcluirItem(int itemId)
    {
        try
        {
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                connection.Open();

                string query = "DELETE FROM Itens WHERE Id = @Id";

                using (MySqlCommand command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Id", itemId);

                    int rowsAffected = command.ExecuteNonQuery();

                    // Retorna true se pelo menos uma linha foi afetada

                }
            }
        }
        catch (Exception ex)
        {
            // Log do erro (em produção, use um sistema de logging)
            Console.WriteLine($"Erro ao excluir item: {ex.Message}");

        }
    }

    public static bool AddTransferencia(int idItem, string motivo, int idSalaAntiga, int idSalaNova)
    {
        if (idSalaAntiga == idSalaNova)
        {
            MessageBox.Show("A sala de origem e destino são iguais.");
            return false;
        }

        using (MySqlConnection connection = new MySqlConnection(connectionString))
        {
            connection.Open();
            using (MySqlTransaction transaction = connection.BeginTransaction())
            {
                try
                {
                    // 1. Atualiza a sala do item
                    if (!AtualizarSalaItem(connection, transaction, idItem, idSalaNova))
                    {
                        transaction.Rollback();
                        MessageBox.Show("Falha ao atualizar sala do item.");
                        return false;
                    }

                    // 2. Registra a transferência (SEM enviar a data)
                    string query = @"INSERT INTO TransferenciaDeItem 
                               (IdItem, Motivo, IdSalaAntiga, IdSalaNova) 
                               VALUES (@IdItem, @Motivo, @IdSalaAntiga, @IdSalaNova)";

                    using (MySqlCommand command = new MySqlCommand(query, connection, transaction))
                    {
                        command.Parameters.AddWithValue("@IdItem", idItem);
                        command.Parameters.AddWithValue("@Motivo", motivo);
                        command.Parameters.AddWithValue("@IdSalaAntiga", idSalaAntiga);
                        command.Parameters.AddWithValue("@IdSalaNova", idSalaNova);
                        command.ExecuteNonQuery();
                    }

                    transaction.Commit();
                    return true;
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    MessageBox.Show($"Erro na transferência: {ex.Message}");
                    return false;
                }
            }
        }
    }

    // Método auxiliar ajustado para receber conexão e transação
    private static bool AtualizarSalaItem(MySqlConnection connection, MySqlTransaction transaction,
                                        int id_item, int IdSalaNovo)
    {
        using (MySqlCommand command = new MySqlCommand(
            "UPDATE Itens SET SalaId = @IdSalaNovo WHERE Id = @id_item",
            connection, transaction))
        {
            command.Parameters.AddWithValue("@IdSalaNovo", IdSalaNovo);
            command.Parameters.AddWithValue("@id_item", id_item);
            return command.ExecuteNonQuery() > 0;
        }
    }

    public static (int id, string nome) ObterDadosUsuario(string email)
    {
        using (MySqlConnection connection = new MySqlConnection(connectionString))
        {
            string query = "SELECT id, nome FROM usuarios WHERE email = @email";
            try
            {
                connection.Open();
                using (MySqlCommand command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@email", email);
                    using (MySqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            int id = reader.IsDBNull(reader.GetOrdinal("id")) ? -1 : reader.GetInt32("id");
                            string nome = reader.IsDBNull(reader.GetOrdinal("nome")) ? "Desconhecido" : reader.GetString("nome");
                            return (id, nome);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao buscar usuário: {ex.Message}");
            }

            MessageBox.Show("Usuário não encontrado.");
            return (-1, "Desconhecido"); // Retorno padrão quando não encontra
        }
    }
}