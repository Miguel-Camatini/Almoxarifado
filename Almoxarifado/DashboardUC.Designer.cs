namespace Almoxarifado
{
    partial class DashboardUC
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.panelCabecalho = new System.Windows.Forms.Panel();
            this.lblIconeSala = new System.Windows.Forms.Label();
            this.lblNomeSala = new System.Windows.Forms.Label();
            this.lblLocalizacao = new System.Windows.Forms.Label();
            this.panelEstatisticas = new System.Windows.Forms.Panel();
            this.lblCapacidade = new System.Windows.Forms.Label();
            this.lblAgendamentos = new System.Windows.Forms.Label();
            this.panelConteudo = new System.Windows.Forms.Panel();
            this.lblMensagemInicial = new System.Windows.Forms.Label();
            this.panelBotoes = new System.Windows.Forms.Panel();
            this.btnAgendar = new System.Windows.Forms.Button();
            this.btnItens = new System.Windows.Forms.Button();
            this.panelCabecalho.SuspendLayout();
            this.panelEstatisticas.SuspendLayout();
            this.panelConteudo.SuspendLayout();
            this.panelBotoes.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelCabecalho
            // 
            this.panelCabecalho.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(240)))), ((int)(((byte)(240)))));
            this.panelCabecalho.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelCabecalho.Controls.Add(this.lblIconeSala);
            this.panelCabecalho.Controls.Add(this.lblNomeSala);
            this.panelCabecalho.Controls.Add(this.lblLocalizacao);
            this.panelCabecalho.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelCabecalho.Location = new System.Drawing.Point(0, 0);
            this.panelCabecalho.Name = "panelCabecalho";
            this.panelCabecalho.Size = new System.Drawing.Size(1096, 100);
            this.panelCabecalho.TabIndex = 0;
            // 
            // lblIconeSala
            // 
            this.lblIconeSala.AutoSize = true;
            this.lblIconeSala.Font = new System.Drawing.Font("Segoe UI", 24F);
            this.lblIconeSala.Location = new System.Drawing.Point(20, 20);
            this.lblIconeSala.Name = "lblIconeSala";
            this.lblIconeSala.Size = new System.Drawing.Size(59, 45);
            this.lblIconeSala.TabIndex = 0;
            this.lblIconeSala.Text = "🏠";
            // 
            // lblNomeSala
            // 
            this.lblNomeSala.AutoSize = true;
            this.lblNomeSala.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblNomeSala.Location = new System.Drawing.Point(84, 20);
            this.lblNomeSala.Name = "lblNomeSala";
            this.lblNomeSala.Size = new System.Drawing.Size(100, 30);
            this.lblNomeSala.TabIndex = 1;
            this.lblNomeSala.Text = "Sala 101";
            // 
            // lblLocalizacao
            // 
            this.lblLocalizacao.AutoSize = true;
            this.lblLocalizacao.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblLocalizacao.ForeColor = System.Drawing.Color.DimGray;
            this.lblLocalizacao.Location = new System.Drawing.Point(85, 50);
            this.lblLocalizacao.Name = "lblLocalizacao";
            this.lblLocalizacao.Size = new System.Drawing.Size(138, 19);
            this.lblLocalizacao.TabIndex = 2;
            this.lblLocalizacao.Text = "📍 Prédio A, 2º Andar";
            // 
            // panelEstatisticas
            // 
            this.panelEstatisticas.BackColor = System.Drawing.Color.White;
            this.panelEstatisticas.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelEstatisticas.Controls.Add(this.lblCapacidade);
            this.panelEstatisticas.Controls.Add(this.lblAgendamentos);
            this.panelEstatisticas.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelEstatisticas.Location = new System.Drawing.Point(0, 100);
            this.panelEstatisticas.Name = "panelEstatisticas";
            this.panelEstatisticas.Size = new System.Drawing.Size(1096, 60);
            this.panelEstatisticas.TabIndex = 1;
            // 
            // lblCapacidade
            // 
            this.lblCapacidade.Dock = System.Windows.Forms.DockStyle.Left;
            this.lblCapacidade.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblCapacidade.Location = new System.Drawing.Point(0, 0);
            this.lblCapacidade.Name = "lblCapacidade";
            this.lblCapacidade.Size = new System.Drawing.Size(223, 58);
            this.lblCapacidade.TabIndex = 0;
            this.lblCapacidade.Text = "👥 Capacidade: 30";
            this.lblCapacidade.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblCapacidade.Click += new System.EventHandler(this.lblCapacidade_Click);
            // 
            // lblAgendamentos
            // 
            this.lblAgendamentos.Dock = System.Windows.Forms.DockStyle.Right;
            this.lblAgendamentos.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblAgendamentos.Location = new System.Drawing.Point(894, 0);
            this.lblAgendamentos.Name = "lblAgendamentos";
            this.lblAgendamentos.Size = new System.Drawing.Size(200, 58);
            this.lblAgendamentos.TabIndex = 1;
            this.lblAgendamentos.Text = "📅 Agendamentos hoje: 3";
            this.lblAgendamentos.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // panelConteudo
            // 
            this.panelConteudo.BackColor = System.Drawing.Color.White;
            this.panelConteudo.Controls.Add(this.lblMensagemInicial);
            this.panelConteudo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelConteudo.Location = new System.Drawing.Point(0, 160);
            this.panelConteudo.Name = "panelConteudo";
            this.panelConteudo.Size = new System.Drawing.Size(1096, 440);
            this.panelConteudo.TabIndex = 2;
            // 
            // lblMensagemInicial
            // 
            this.lblMensagemInicial.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblMensagemInicial.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblMensagemInicial.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Italic);
            this.lblMensagemInicial.ForeColor = System.Drawing.Color.Gray;
            this.lblMensagemInicial.Location = new System.Drawing.Point(0, 0);
            this.lblMensagemInicial.Name = "lblMensagemInicial";
            this.lblMensagemInicial.Size = new System.Drawing.Size(1096, 440);
            this.lblMensagemInicial.TabIndex = 0;
            this.lblMensagemInicial.Text = "Selecione uma ação abaixo para começar.";
            this.lblMensagemInicial.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // panelBotoes
            // 
            this.panelBotoes.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(248)))), ((int)(((byte)(248)))));
            this.panelBotoes.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelBotoes.Controls.Add(this.btnAgendar);
            this.panelBotoes.Controls.Add(this.btnItens);
            this.panelBotoes.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelBotoes.Location = new System.Drawing.Point(0, 600);
            this.panelBotoes.Name = "panelBotoes";
            this.panelBotoes.Size = new System.Drawing.Size(1096, 90);
            this.panelBotoes.TabIndex = 3;
            // 
            // btnAgendar
            // 
            this.btnAgendar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(130)))), ((int)(((byte)(180)))));
            this.btnAgendar.FlatAppearance.BorderSize = 0;
            this.btnAgendar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAgendar.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnAgendar.ForeColor = System.Drawing.Color.White;
            this.btnAgendar.Location = new System.Drawing.Point(20, 20);
            this.btnAgendar.Name = "btnAgendar";
            this.btnAgendar.Size = new System.Drawing.Size(180, 50);
            this.btnAgendar.TabIndex = 0;
            this.btnAgendar.Text = "📅 Agendar Sala";
            this.btnAgendar.UseVisualStyleBackColor = false;
            // 
            // btnItens
            // 
            this.btnItens.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(139)))), ((int)(((byte)(34)))));
            this.btnItens.FlatAppearance.BorderSize = 0;
            this.btnItens.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnItens.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnItens.ForeColor = System.Drawing.Color.White;
            this.btnItens.Location = new System.Drawing.Point(220, 20);
            this.btnItens.Name = "btnItens";
            this.btnItens.Size = new System.Drawing.Size(180, 50);
            this.btnItens.TabIndex = 1;
            this.btnItens.Text = "📦 Itens da Sala";
            this.btnItens.UseVisualStyleBackColor = false;
            // 
            // DashboardUC
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.panelConteudo);
            this.Controls.Add(this.panelEstatisticas);
            this.Controls.Add(this.panelCabecalho);
            this.Controls.Add(this.panelBotoes);
            this.Name = "DashboardUC";
            this.Size = new System.Drawing.Size(1096, 690);
            this.panelCabecalho.ResumeLayout(false);
            this.panelCabecalho.PerformLayout();
            this.panelEstatisticas.ResumeLayout(false);
            this.panelConteudo.ResumeLayout(false);
            this.panelBotoes.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        private System.Windows.Forms.Panel panelCabecalho;
        private System.Windows.Forms.Label lblIconeSala;
        private System.Windows.Forms.Label lblNomeSala;
        private System.Windows.Forms.Label lblLocalizacao;
        private System.Windows.Forms.Panel panelEstatisticas;
        private System.Windows.Forms.Label lblCapacidade;
        private System.Windows.Forms.Label lblAgendamentos;
        private System.Windows.Forms.Panel panelConteudo;
        private System.Windows.Forms.Label lblMensagemInicial;
        private System.Windows.Forms.Panel panelBotoes;
        private System.Windows.Forms.Button btnAgendar;
        private System.Windows.Forms.Button btnItens;
    }
}