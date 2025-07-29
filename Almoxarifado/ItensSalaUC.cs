using MySql.Data.MySqlClient;
using System.Collections.Generic;
using System.Windows.Forms;
using System;

namespace Almoxarifado
{
    public partial class ItensSalaUC : UserControl
    {
        private static string connectionString = "server=localhost;database=salas_e_almoxarifado;uid=root;pwd=;";

        int idSala;

        public ItensSalaUC(int idSala)
        {
            this.Dock = DockStyle.Fill;
            InitializeComponent();
            this.idSala = idSala;
            ConfigurarListView();
            CarregarItensDaSala();
            foreach (string nome in DatabaseHelper.ObterNomesSalas())
            {
                comboSalas.Items.Add(nome);
            }
            comboSalas.SelectedIndex = 0;
        }

        private void ConfigurarListView()
        {
            listViewItens.View = View.Details;
            listViewItens.FullRowSelect = true;
            listViewItens.GridLines = true;

            // Adiciona colunas
            listViewItens.Columns.Add("ID", 50);
            listViewItens.Columns.Add("Nome", 150);
            listViewItens.Columns.Add("Quantidade", 80);
            listViewItens.Columns.Add("Fornecedor", 150);
        }

        private void CarregarItensDaSala()
        {
            listViewItens.Items.Clear();

            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    connection.Open();
                    string query = "SELECT Id, Nome, Quantidade, Fornecedor FROM Itens WHERE SalaId = @SalaId";

                    using (MySqlCommand command = new MySqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@SalaId", idSala);

                        using (MySqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                ListViewItem item = new ListViewItem(reader["Id"].ToString());
                                item.SubItems.Add(reader["Nome"].ToString());
                                item.SubItems.Add(reader["Quantidade"].ToString());
                                item.SubItems.Add(reader["Fornecedor"].ToString());
                                listViewItens.Items.Add(item);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao carregar itens: {ex.Message}", "Erro",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        //

        private void picSetaEsquerda_Click(object sender, EventArgs e)
        {
            if (!(Convert.ToInt16(labelQuantidade.Text) == 1))
            {
                int quantidade = Convert.ToInt16(labelQuantidade.Text) - 1;
                labelQuantidade.Text = $"{quantidade}";
            }
        }

        private void picSetaDireita_Click(object sender, EventArgs e)
        {
            int quantidade = Convert.ToInt16(labelQuantidade.Text) + 1;
            labelQuantidade.Text = $"{quantidade}";
        }

        private void btnAddItem_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtFornecedor.Text) || string.IsNullOrWhiteSpace(txtNomeItem.Text))
            {
                MessageBox.Show("Por favor, preencha todos os campos.", "Aviso",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            else
            {
                for (int i = 0; i < Convert.ToInt16(labelQuantidade.Text); i++)
                {
                    DatabaseHelper.AdicionarItem(
                        txtNomeItem.Text,
                        1,
                        txtFornecedor.Text,
                        idSala
                    );
                }
                CarregarItensDaSala();
            }
        }

        private void picDelete_Click(object sender, EventArgs e)
        {
            if (listViewItens.SelectedItems.Count == 0)
            {
                MessageBox.Show("Selecione ao menos um item para excluir.", "Aviso",
                               MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // MessageBox de confirmação
            DialogResult result = MessageBox.Show(
                 $"Deseja realmente excluir os {listViewItens.SelectedItems.Count} itens selecionados?\n" +
                 "Esta ação não pode ser desfeita.",
                 "Confirmar Exclusão",
                 MessageBoxButtons.YesNo,
                 MessageBoxIcon.Warning,
                 MessageBoxDefaultButton.Button2);

            if (result == DialogResult.Yes)
            {
                try
                {
                    foreach (ListViewItem item in listViewItens.SelectedItems)
                    {
                        int itemId = Convert.ToInt32(item.SubItems[0].Text);
                        DatabaseHelper.ExcluirItem(itemId);
                    }
                    CarregarItensDaSala();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Erro ao excluir itens: {ex.Message}", "Erro",
                                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                }

            }
        }

        private void comboSalas_SelectedIndexChanged(object sender, EventArgs e) { }

        private void btnTransferirItem_Click(object sender, EventArgs e)
        {
            // AddTransferencia(int idItem, string motivo, int idSalaAntiga, int idSalaNova)
            if (listViewItens.SelectedItems.Count == 0)
            {
                MessageBox.Show("Selecione um item para transferir.", "Aviso",
                               MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtMotivo.Text))
            {
                MessageBox.Show("Por favor, preencha o motivo da transferência.", "Aviso",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            int idSalaNova = DatabaseHelper.ObterDadosSala(comboSalas.Text).id;

            List<int> idsSelecionados = new List<int>();

            if (idSalaNova == -1)
            {
                MessageBox.Show("Sala de destino não encontrada.", "Erro",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (idSalaNova == idSala)
            {
                MessageBox.Show("A sala de origem e destino são iguais.", "Aviso",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            DialogResult result = MessageBox.Show(
                 $"Deseja realmente transferir os {listViewItens.SelectedItems.Count} itens selecionados?",
                 "Confirmar Exclusão",
                 MessageBoxButtons.YesNo,
                 MessageBoxIcon.Warning,
            MessageBoxDefaultButton.Button2);

            if (result == DialogResult.Yes)
            {
                foreach (ListViewItem item in listViewItens.SelectedItems)
                {
                    DatabaseHelper.AddTransferencia(Convert.ToInt32(item.SubItems[0].Text), txtMotivo.Text, idSala, idSalaNova);
                }
                CarregarItensDaSala();
            }
        }
    }
}
