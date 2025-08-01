using System;
using System.Drawing;
using System.Windows.Forms;
namespace Almoxarifado
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            this.FormClosed += Form1_FormClosed;
            label5.Visible = false;
            txtEmail.BringToFront();
            txtSenha.BringToFront();
            txtSenha.PasswordChar = '●';
            label5.ForeColor = Color.Red;
        }
        private void Form1_Load(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Maximized;
        }
        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }
        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }
        private void label2_Click(object sender, EventArgs e)
        {

        }
        private void btnLogar_Click(object sender, EventArgs e)
        {
            try
            {
                var (sucesso, mensagem) = Autenticacao.VerificarLogin(txtEmail.Text.Replace(" ", ""), txtSenha.Text.Replace(" ", ""));

                if (sucesso)
                {
                    (int id, string nome) = DatabaseHelper.ObterDadosUsuario(txtEmail.Text.Trim());
                    Usuario usuarioLogado = new Usuario
                    (
                        id,
                        nome,
                        txtEmail.Text,
                        BCrypt.Net.BCrypt.HashPassword(txtSenha.Text.Trim())
                    );
                    Usuario.Logar(usuarioLogado);

                    label5.Visible = false;
                    Form2 formCadastro = new Form2();
                    formCadastro.Show();
                    this.Hide();
                }
                else
                {
                    label5.Text = mensagem;
                    label5.Visible = true;
                }
            }
            catch (Exception ex)
            {
                MostrarErro("realizar login", ex);
            }
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Form3 formCadastro = new Form3();
            formCadastro.Show();
            this.Hide();
        }
        private void Form1_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }
        private void Centralizar(Control panel)
        {
            panel.Left = (this.ClientSize.Width - panel.Width) / 2;
            panel.Top = (this.ClientSize.Width - panel.Height) / 6;
        }
        private void Form1_SizeChanged(object sender, EventArgs e)
        {
            Centralizar(panelLogin);
        }
        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }
        private void label1_Click(object sender, EventArgs e)
        {

        }
        private void MostrarErro(string acao, Exception ex)
        {
            string mensagemErro = $@"Ocorreu um erro ao {acao}: 
            Erro: {ex.Message}

            {(ex.InnerException != null ? "Detalhes: " + ex.InnerException.Message : "")}

            Por favor, tente novamente. Se o problema persistir, contate o
            suporte técnico.";

            MessageBox.Show(mensagemErro, "Erro no Sistema",
            MessageBoxButtons.OK,
            MessageBoxIcon.Error);
        }

    }
}