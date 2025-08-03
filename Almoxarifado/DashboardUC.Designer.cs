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
            this.panelConteudo = new System.Windows.Forms.Panel();
            this.lblMensagemInicial = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.panelCabecalho.SuspendLayout();
            this.panelEstatisticas.SuspendLayout();
            this.panelConteudo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // panelCabecalho
            // 
            this.panelCabecalho.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(240)))), ((int)(((byte)(240)))));
            this.panelCabecalho.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelCabecalho.Controls.Add(this.pictureBox1);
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
            // panelConteudo
            // 
            this.panelConteudo.BackColor = System.Drawing.Color.White;
            this.panelConteudo.Controls.Add(this.lblMensagemInicial);
            this.panelConteudo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelConteudo.Location = new System.Drawing.Point(0, 160);
            this.panelConteudo.Name = "panelConteudo";
            this.panelConteudo.Size = new System.Drawing.Size(1096, 530);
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
            this.lblMensagemInicial.Size = new System.Drawing.Size(1096, 530);
            this.lblMensagemInicial.TabIndex = 0;
            this.lblMensagemInicial.Text = "Selecione uma ação abaixo para começar.";
            this.lblMensagemInicial.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblMensagemInicial.Click += new System.EventHandler(this.lblMensagemInicial_Click);
            // 
            // pictureBox1
            // 
            this.pictureBox1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.pictureBox1.Image = global::Almoxarifado.Properties.Resources.exit_to_app_50dp_000000_FILL0_wght400_GRAD0_opsz48;
            this.pictureBox1.Location = new System.Drawing.Point(1046, -1);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(49, 50);
            this.pictureBox1.TabIndex = 4;
            this.pictureBox1.TabStop = false;
            this.pictureBox1.Click += new System.EventHandler(this.pictureBox1_Click);
            // 
            // DashboardUC
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.panelConteudo);
            this.Controls.Add(this.panelEstatisticas);
            this.Controls.Add(this.panelCabecalho);
            this.Name = "DashboardUC";
            this.Size = new System.Drawing.Size(1096, 690);
            this.panelCabecalho.ResumeLayout(false);
            this.panelCabecalho.PerformLayout();
            this.panelEstatisticas.ResumeLayout(false);
            this.panelConteudo.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);

        }

        private System.Windows.Forms.Panel panelCabecalho;
        private System.Windows.Forms.Label lblIconeSala;
        private System.Windows.Forms.Label lblNomeSala;
        private System.Windows.Forms.Label lblLocalizacao;
        private System.Windows.Forms.Panel panelEstatisticas;
        private System.Windows.Forms.Label lblCapacidade;
        private System.Windows.Forms.Panel panelConteudo;
        private System.Windows.Forms.Label lblMensagemInicial;
        private System.Windows.Forms.PictureBox pictureBox1;
    }
}