using System;
using System.Drawing;
using System.Windows.Forms;

namespace Almoxarifado
{
    public partial class DashboardUC : UserControl
    {
        public DashboardUC(string nomeSala, string localizacao, int capacidade, int idSala)
        {
            InitializeComponent();
            this.Dock = DockStyle.Fill;

            lblNomeSala.Text = nomeSala;
            lblLocalizacao.Text = $"📍 {localizacao}";
            lblCapacidade.Text = $"👥 Capacidade: {capacidade}";

            panelConteudo.Controls.Clear();
            panelConteudo.Controls.Add(new ItensSalaUC(idSala));
            
        }

        private void lblCapacidade_Click(object sender, System.EventArgs e)
        {

        }

        private void lblMensagemInicial_Click(object sender, EventArgs e)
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