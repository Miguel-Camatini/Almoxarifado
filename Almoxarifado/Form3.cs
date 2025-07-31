using MySql.Data.MySqlClient;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using System;
using static Mysqlx.Datatypes.Scalar.Types;

namespace Almoxarifado
{
    public partial class Form3 : Form
    {
        private string connectionString = "server=localhost;database=salas_e_almoxarifado;uid=root;pwd=;";
        public Form3()
        {
            InitializeComponent();
            txtSenha.PasswordChar = '●';
            txtConfSenha.PasswordChar = '●';
            label6.ForeColor = Color.Red;
            label7.ForeColor = Color.Red;
            label8.ForeColor = Color.Red;
            label9.ForeColor = Color.Red;
            label10.ForeColor = Color.Red;
            label10.Visible = false;
            label6.Visible = false;
            label7.Visible = false;
            label8.Visible = false;
            label9.Visible = false;
            txtNome.BringToFront();
            txtSenha.BringToFront();
            txtConfSenha.BringToFront();
            txtEmail.BringToFront();

            this.FormClosed += Form3_FormClosed;
        }
        private void txtNome_TextChanged(object sender, EventArgs e) { }
        private void txtEmail_TextChanged(object sender, EventArgs e) { }
        private void txtSenha_TextChanged(object sender, EventArgs e) { }
        private void txtConfSenha_TextChanged(object sender, EventArgs e) { }
        private void btnCadastrar_Click(object sender, EventArgs e)
        {
            label10.Visible = false;
            
            if (txtSenha.Text.Trim() != txtConfSenha.Text.Trim())
            {
                label9.Visible = true;
            }
            else
            {
                label9.Visible= false;
            }
            bool nomeCerto = ValidarNome(txtNome.Text.Trim());
            bool senhaCerta = ValidarSenha(txtSenha.Text.Trim());
            bool emailCerto = ValidarEmail(txtEmail.Text.Trim());

            if ( txtSenha.Text.Trim() == txtConfSenha.Text.Trim() && nomeCerto && senhaCerta && emailCerto)
            {
                switch (EmailExiste(txtEmail.Text.Replace(" ", "")))
                {
                    case 1:
                        Usuario novoUsuario = new Usuario(
                            txtNome.Text,
                            txtEmail.Text,
                            BCrypt.Net.BCrypt.HashPassword(txtSenha.Text)
                        );
                        Usuario.Logar(novoUsuario);
                        AddBancoDeDados(novoUsuario);
                        Form2 formCadastro = new Form2();
                        formCadastro.Show();
                        this.Hide();
                        Limpar();
                        break;

                    case 2:
                        label10.Visible = true;
                        break;
                }
            }
        }
        private bool ValidarNome(string nome)
        {
            if (string.IsNullOrWhiteSpace(nome)) 
            {
                label6.Visible = true;
                label6.Text = "O nome não pode estar vazio";
                return false; 
            }
            
            else if (nome.Contains("=")) 
            {  
                label6.Visible = true;
                label6.Text = "O nome não pode conter o caractere '='";
                return false; 
            }//
            else 
            {  
                label6.Visible = false;
                return true; 
            }
        }
        private bool ValidarSenha(string senha)
        {
            if (string.IsNullOrWhiteSpace(senha))
            {
                label8.Visible = true;
                label8.Text = "A senha não pode ser vazia";
                return false;
            }
            else if (senha.Length < 8)
            {
                label6.Visible = true;
                label6.Text = "A senha tem que ter ao menos 8 letras";
                return false;
            }
            else if (senha.Length > 255)
            {
                label8.Visible = true;
                label8.Text = "A senha não pode ultrapassar 255 caracteres";
                return false;
            }
            else if (senha.Contains("="))
            {
                label8.Visible = true;
                label8.Text = "A senha não pode conter o caractere '='";
                return false;
            }
            else
            {
                label8.Visible = false;
                return true;
            }
        }
        private bool ValidarEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
            {
                label7.Text = "O e-mail não pode estar vazio";
                label7.Visible = true;
                return false;
            }
            else if (email.Contains('@') && (email.EndsWith(".com") || email.EndsWith(".br") || email.EndsWith(".gov") || email.EndsWith(".pr") || email.EndsWith(".org")) && email == email.Replace(" ", "") && !email.StartsWith("@"))
            {
                label7.Visible = false;
                return true;

            }
            else
            {
                label7.Text = "Formato de email inválido";
                label7.Visible = true;
                return false;
            }
        }
        private void Limpar()
        {
            txtEmail.Text = "";
            txtNome.Text = "";
            txtSenha.Text = "";
            txtConfSenha.Text = "";
        }
        private void Form3_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }
        private void pictureBox1_Click(object sender, EventArgs e)
        {
            Form1 formLogin = new Form1();
            formLogin.Show();
            this.Hide();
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
        private int EmailExiste(string email)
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
                    return 3;
                }

                string query = "SELECT COUNT(*) FROM usuarios WHERE email = @email";
                using (MySqlCommand comando = new MySqlCommand(query, connection))
                {
                    comando.Parameters.AddWithValue("@email", email);
                    try
                    {
                        return Convert.ToInt32(comando.ExecuteScalar()) > 0 ? 2 : 1;
                    }
                    catch (MySqlException ex)
                    {
                        MostrarErro("inserir os dados no banco", ex);
                        return 3;
                    }
                    catch (Exception ex)
                    {
                        MostrarErro("processar a operação", ex);
                        return 3;
                    }
                }
            }
        }
        private void AddBancoDeDados(Usuario usuario)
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
                        return;
                    }
                    string query = @"INSERT INTO usuarios (nome, email, senha, data_cadastro) 
                             VALUES (@nome, @email, @senha, @data_cadastro)";
                    using (MySqlCommand command = new MySqlCommand(query, connection))
                    {
                        try
                        {
                            command.Parameters.AddWithValue("@nome", usuario.Nome);
                            command.Parameters.AddWithValue("@email", usuario.Email);
                            command.Parameters.AddWithValue("@senha", usuario.SenhaHash);
                            command.Parameters.AddWithValue("@data_cadastro", DateTime.Now);
                            int newId = Convert.ToInt32(command.ExecuteScalar());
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
        }
        private void Centralizar(Control panel)
        {
            panel.Left = (this.ClientSize.Width - panel.Width) / 2;
            panel.Top = (this.ClientSize.Width - panel.Height) / 6;
        }
        private void Form3_SizeChanged(object sender, EventArgs e)
        {
            Centralizar(panelCadastro);
        }
        private void Form3_Load(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Maximized;
        }
        private void panelCadastro_Paint(object sender, PaintEventArgs e) { }
    }
}