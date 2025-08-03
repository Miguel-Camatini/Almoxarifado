using MySql.Data.MySqlClient;
using System.Collections.Generic;
using System.Windows.Forms;
using System;
using Microsoft.EntityFrameworkCore.Update.Internal;

namespace Almoxarifado
{
    public partial class CriarSala : UserControl
    {
        private string connectionString = "server=localhost;database=salas_e_almoxarifado;uid=root;pwd=;";

        public event Action<string> SalaCriada;
        public event Action Cancelado;

        public int id_global;
        public CriarSala()
        {
            InitializeComponent();
            txtCapSala.KeyPress += txtCapSala_KeyPress;
        }
        private bool ValidarNome(string nome)
        {
            if ((string.IsNullOrWhiteSpace(nome)))
            {
                MessageBox.Show(
                    "O Nome/Fornecedor não podem estar vazios",  // Mensagem
                    "Aviso",                                    // Título
                    MessageBoxButtons.OK,                       // Botão OK
                    MessageBoxIcon.Warning                      // Ícone de aviso
                );
                return false;
            }else if (nome.Contains("="))
            {
                MessageBox.Show(
                    "O Nome/Fornecedor não podem ter o caractere '='",  // Mensagem
                    "Aviso",                                    // Título
                    MessageBoxButtons.OK,                       // Botão OK
                    MessageBoxIcon.Warning                      // Ícone de aviso
                );
                return false;
            }
            return true;
        }

        private bool ValidarQuant(string quantidade)
        {
            return int.TryParse(quantidade, out _) ? true : false;
        }

        private void txtNomeSala_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtLocSala_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtCapPessoas_TextChanged(object sender, EventArgs e)
        {

        }
        private void txtNomeNaoID_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtNomeID_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtQuantNaoID_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtFornecedor_TextChanged(object sender, EventArgs e)
        {

        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void txtQuantID_TextChanged(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void dataItens_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            Cancelado?.Invoke();
        }

        private void btnSalvar_Click(object sender, EventArgs e)
        {
            if (ValidarSala(txtNomeSala.Text, txtCapSala.Text, txtLocSala.Text))
            {
                if (!SalaExiste(txtNomeSala.Text))
                {
                    int id = addSalaAoBancoDeDados(Usuario.idUsuario());
                    SalaCriada?.Invoke(txtNomeSala.Text);
                }
                else
                {
                    MessageBox.Show("Já existe uma sala com esse nome. Por favor, escolha outro nome.");
                }
            }
            else
            {
                MessageBox.Show("Alguma informação sobre a sala não foi preenchida corretamente.");
            }
        }

        private void txtCapSala_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }
            if (txtCapSala.Text.Length == 0 && e.KeyChar == '0')
            {
                e.Handled = true;
            }
        }

        private void txtQuantItem_KeyPress_1(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }
        }


        private int GerarProximoIDItem()
        {
            id_global = id_global + 1;
            return id_global;
        }


        private void panel3_Paint(object sender, PaintEventArgs e)
        {

        }

        private bool ValidarSala(string nome, string capacidade, string localizacao)
        {
            return ValidarNome(nome) && ValidarNome(localizacao) && ValidarQuant(capacidade);
        }

        private int addSalaAoBancoDeDados(int IdCriador)
        {
            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    try
                    {
                        connection.Open();
                    }
                    catch (MySqlException ex)
                    {
                        MostrarErro("conectar ao banco de dados", ex);
                        return -1;
                    }
                    string query = @"INSERT INTO Salas (Nome, Localizacao, Capacidade, IdCriador) 
                                     VALUES (@nome, @loc, @cap, @IdCriador); SELECT LAST_INSERT_ID();";
                    using (MySqlCommand command = new MySqlCommand(query, connection))
                    {
                        try
                        {
                            command.Parameters.AddWithValue("@nome", txtNomeSala.Text);
                            command.Parameters.AddWithValue("@loc", txtLocSala.Text);
                            command.Parameters.AddWithValue("@cap", Convert.ToInt32(txtCapSala.Text));
                            command.Parameters.AddWithValue("@IdCriador", IdCriador);
                            int idGerado = Convert.ToInt32(command.ExecuteScalar());
                            return idGerado;
                        }
                        catch (MySqlException ex)
                        {
                            MostrarErro("inserir os dados no banco", ex);
                        }
                        catch (Exception ex)
                        {
                            MostrarErro("processar a operação", ex);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MostrarErro("executar a operação", ex);
            }
            return -1;
        }

        private void MostrarErro(string acao, Exception ex)
        {
            string mensagemErro = $@"Ocorreu um erro ao {acao}: 
            
            Erro: {ex.Message}

            {(ex.InnerException != null ? "Detalhes: " + ex.InnerException.Message : "")}

            Por favor, tente novamente. Se o problema persistir, contate o suporte técnico.";

            MessageBox.Show(mensagemErro, "Erro no Sistema",
            MessageBoxButtons.OK,
            MessageBoxIcon.Error);
        }

        public bool SalaExiste(string nomeSala)
        {
            string query = "SELECT COUNT(*) FROM Salas WHERE Nome = @nome;";

            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    connection.Open();

                    using (MySqlCommand command = new MySqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@nome", nomeSala);

                        int count = Convert.ToInt32(command.ExecuteScalar());
                        return count > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao verificar sala existente: {ex.Message}");
                return true;
            }
        }
    }
}