using System;
using System.Drawing;
using System.Windows.Forms;

namespace Almoxarifado
{
    public partial class DashboardUC : UserControl
    {
        public DashboardUC(string nomeSala, string localizacao, int capacidade, int agendamentosHoje, int idSala)
        {
            InitializeComponent();
            this.Dock = DockStyle.Fill;
            // Preenche os dados nos controles do Designer
            lblNomeSala.Text = nomeSala;
            lblLocalizacao.Text = $"📍 {localizacao}";
            lblCapacidade.Text = $"👥 Capacidade: {capacidade}";
            lblAgendamentos.Text = $"📅 Agendamentos hoje: {agendamentosHoje}";

            // Configura eventos dos botões
            btnAgendar.Click += (sender, e) =>
            {                // Limpa o painel de conteúdo e adiciona o UserControl de agendamento
                panelConteudo.Controls.Clear();
                panelConteudo.Controls.Add(new AgendarSalaUC());
            };

            btnItens.Click += (sender, e) =>
            {
                panelConteudo.Controls.Clear();
                panelConteudo.Controls.Add(new ItensSalaUC(idSala));
            };

            // Efeitos hover nos botões
            btnAgendar.MouseEnter += (s, e) => btnAgendar.BackColor = Color.FromArgb(90, 150, 200);
            btnAgendar.MouseLeave += (s, e) => btnAgendar.BackColor = Color.FromArgb(70, 130, 180);

            btnItens.MouseEnter += (s, e) => btnItens.BackColor = Color.FromArgb(54, 159, 54);
            btnItens.MouseLeave += (s, e) => btnItens.BackColor = Color.FromArgb(34, 139, 34);
        }

        private void lblCapacidade_Click(object sender, System.EventArgs e)
        {

        }
    }
}