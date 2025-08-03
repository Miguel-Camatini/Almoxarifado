using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using System;

namespace Almoxarifado
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
            this.FormClosed += Form2_FormClosed;
            panel1.AutoScroll = true;
            this.WindowState = FormWindowState.Maximized;

            List<string> nomes = DatabaseHelper.ObterNomesSalas();
            foreach (string nome in nomes)
            {
                AdicionarBotaoSala(nome);
            }
        }


        private void AdicionarBotaoSala(string nomeSala)
        {
            Button btnSala = new Button()
            {
                Text = nomeSala,
                AutoSize = false,
                Height = 30,
                Width = panel1.Width - 18,
                Left = 10,
                Top = 20 + panel1.Controls.Count * 35,
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(240, 240, 240),
                ForeColor = Color.Black,
                Font = new Font("Segoe UI", 9),
                TextAlign = ContentAlignment.MiddleLeft
            };

            // Estilização básica (pode personalizar)
            btnSala.FlatAppearance.BorderSize = 1;
            btnSala.FlatAppearance.BorderColor = Color.Silver;

            // Método para abrir a sala selecionada
            btnSala.Click += (sender, e) =>
            {
                string localizacao;
                int capacidade;
                int idSala;
                try
                {
                    (localizacao, capacidade, idSala) = DatabaseHelper.ObterDadosSala(nomeSala);
                    if (idSala == -1)
                    {
                        MessageBox.Show("Sala não encontrada.");
                        return;
                    }
                    panel2.Controls.Clear();
                    panel2.Controls.Add(new DashboardUC(nomeSala, localizacao, capacidade, idSala));
                }
                catch (Exception ex)
                {
                    // Trate o erro de forma centralizada
                    MessageBox.Show($"Erro: {ex.Message}");
                }


            };

            panel1.Controls.Add(btnSala);
            panel1.ScrollControlIntoView(btnSala);
        }

        private void Form2_Load(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Maximized;
        }

        private void Form2_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }

        private void btnAddSala_Click(object sender, EventArgs e)
        {
            List<string> salasExistentes = DatabaseHelper.ObterNomesSalas();

            panel1.AutoScrollPosition = new Point(0, 0);
            panel1.VerticalScroll.Value = 0;
            panel1.PerformLayout();
            btnAddSala.Enabled = false;
            panel1.Enabled = false;

            CriarSala criarSalaUC = new CriarSala();
            criarSalaUC.Location = new Point(
                (this.ClientSize.Width - criarSalaUC.Width) / 2,
                (this.ClientSize.Height - criarSalaUC.Height) / 2);

            this.Controls.Add(criarSalaUC);
            criarSalaUC.BringToFront();

            criarSalaUC.SalaCriada += (NomeSala) =>
            {
                // Agora usando o método de criação de botão estilizado
                AdicionarBotaoSala(NomeSala);

                btnAddSala.Enabled = true;
                panel1.Enabled = true;
                MessageBox.Show($"Sala '{NomeSala}' adicionada!");
                this.Controls.Remove(criarSalaUC);
            };

            criarSalaUC.Cancelado += () =>
            {
                this.Controls.Remove(criarSalaUC);
                btnAddSala.Enabled = true;
                panel1.Enabled = true;
            };
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                 "Deseja realmente deslogar?\n" +
                 "Para voltar a essa tela precisará relogar novamente.",
                 "Confirmar Exclusão",
                 MessageBoxButtons.YesNo,
                 MessageBoxIcon.Warning,
                 MessageBoxDefaultButton.Button2);

            if (result == DialogResult.Yes)
            {
                Form1 formLogin = new Form1();
                formLogin.Show();
                this.Hide();
            }
        }
    }
}