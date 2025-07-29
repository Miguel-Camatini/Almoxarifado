namespace Almoxarifado
{
    partial class ItensSalaUC
    {
        /// <summary> 
        /// Variável de designer necessária.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Limpar os recursos que estão sendo usados.
        /// </summary>
        /// <param name="disposing">true se for necessário descartar os recursos gerenciados; caso contrário, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código gerado pelo Designer de Componentes

        /// <summary> 
        /// Método necessário para suporte ao Designer - não modifique 
        /// o conteúdo deste método com o editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.listViewItens = new System.Windows.Forms.ListView();
            this.panel1 = new System.Windows.Forms.Panel();
            this.btnAddItem = new System.Windows.Forms.Button();
            this.labelQuantidade = new System.Windows.Forms.Label();
            this.txtNomeItem = new System.Windows.Forms.TextBox();
            this.txtFornecedor = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this.btnTransferirItem = new System.Windows.Forms.Button();
            this.txtMotivo = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.comboSalas = new System.Windows.Forms.ComboBox();
            this.label7 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.picDelete = new System.Windows.Forms.PictureBox();
            this.picSetaDireita = new System.Windows.Forms.PictureBox();
            this.picSetaEsquerda = new System.Windows.Forms.PictureBox();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picDelete)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picSetaDireita)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picSetaEsquerda)).BeginInit();
            this.SuspendLayout();
            // 
            // listViewItens
            // 
            this.listViewItens.Dock = System.Windows.Forms.DockStyle.Left;
            this.listViewItens.HideSelection = false;
            this.listViewItens.Location = new System.Drawing.Point(0, 0);
            this.listViewItens.Name = "listViewItens";
            this.listViewItens.Size = new System.Drawing.Size(431, 526);
            this.listViewItens.TabIndex = 0;
            this.listViewItens.UseCompatibleStateImageBehavior = false;
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.SystemColors.ButtonFace;
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel1.Controls.Add(this.btnAddItem);
            this.panel1.Controls.Add(this.labelQuantidade);
            this.panel1.Controls.Add(this.picSetaDireita);
            this.panel1.Controls.Add(this.picSetaEsquerda);
            this.panel1.Controls.Add(this.txtNomeItem);
            this.panel1.Controls.Add(this.txtFornecedor);
            this.panel1.Controls.Add(this.label3);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Location = new System.Drawing.Point(507, 82);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(243, 327);
            this.panel1.TabIndex = 3;
            // 
            // btnAddItem
            // 
            this.btnAddItem.BackColor = System.Drawing.Color.Black;
            this.btnAddItem.FlatAppearance.BorderSize = 0;
            this.btnAddItem.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddItem.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnAddItem.ForeColor = System.Drawing.Color.White;
            this.btnAddItem.Location = new System.Drawing.Point(41, 243);
            this.btnAddItem.Name = "btnAddItem";
            this.btnAddItem.Size = new System.Drawing.Size(159, 45);
            this.btnAddItem.TabIndex = 4;
            this.btnAddItem.Text = "Criar Item";
            this.btnAddItem.UseVisualStyleBackColor = false;
            this.btnAddItem.Click += new System.EventHandler(this.btnAddItem_Click);
            // 
            // labelQuantidade
            // 
            this.labelQuantidade.AutoSize = true;
            this.labelQuantidade.Font = new System.Drawing.Font("Impact", 16F);
            this.labelQuantidade.Location = new System.Drawing.Point(55, 173);
            this.labelQuantidade.Name = "labelQuantidade";
            this.labelQuantidade.Size = new System.Drawing.Size(20, 27);
            this.labelQuantidade.TabIndex = 7;
            this.labelQuantidade.Text = "1";
            // 
            // txtNomeItem
            // 
            this.txtNomeItem.Location = new System.Drawing.Point(29, 45);
            this.txtNomeItem.Name = "txtNomeItem";
            this.txtNomeItem.Size = new System.Drawing.Size(180, 20);
            this.txtNomeItem.TabIndex = 4;
            // 
            // txtFornecedor
            // 
            this.txtFornecedor.Location = new System.Drawing.Point(29, 108);
            this.txtFornecedor.Name = "txtFornecedor";
            this.txtFornecedor.Size = new System.Drawing.Size(180, 20);
            this.txtFornecedor.TabIndex = 3;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Sitka Small", 12F);
            this.label3.Location = new System.Drawing.Point(26, 140);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(102, 24);
            this.label3.TabIndex = 2;
            this.label3.Text = "Quantidade";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Sitka Small", 12F);
            this.label2.Location = new System.Drawing.Point(26, 81);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(101, 24);
            this.label2.TabIndex = 1;
            this.label2.Text = "Fornecedor";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Sitka Small", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(26, 21);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(125, 24);
            this.label1.TabIndex = 0;
            this.label1.Text = "Nome do Item";
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.SystemColors.ButtonFace;
            this.panel2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel2.Controls.Add(this.btnTransferirItem);
            this.panel2.Controls.Add(this.txtMotivo);
            this.panel2.Controls.Add(this.label4);
            this.panel2.Controls.Add(this.comboSalas);
            this.panel2.Controls.Add(this.label7);
            this.panel2.Location = new System.Drawing.Point(843, 82);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(243, 327);
            this.panel2.TabIndex = 8;
            // 
            // btnTransferirItem
            // 
            this.btnTransferirItem.BackColor = System.Drawing.Color.Black;
            this.btnTransferirItem.FlatAppearance.BorderSize = 0;
            this.btnTransferirItem.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTransferirItem.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnTransferirItem.ForeColor = System.Drawing.Color.White;
            this.btnTransferirItem.Location = new System.Drawing.Point(37, 243);
            this.btnTransferirItem.Name = "btnTransferirItem";
            this.btnTransferirItem.Size = new System.Drawing.Size(164, 45);
            this.btnTransferirItem.TabIndex = 8;
            this.btnTransferirItem.Text = "Transferir Item";
            this.btnTransferirItem.UseVisualStyleBackColor = false;
            this.btnTransferirItem.Click += new System.EventHandler(this.btnTransferirItem_Click);
            // 
            // txtMotivo
            // 
            this.txtMotivo.Location = new System.Drawing.Point(29, 108);
            this.txtMotivo.Multiline = true;
            this.txtMotivo.Name = "txtMotivo";
            this.txtMotivo.Size = new System.Drawing.Size(180, 116);
            this.txtMotivo.TabIndex = 8;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Sitka Small", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(25, 81);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(68, 24);
            this.label4.TabIndex = 2;
            this.label4.Text = "Motivo";
            // 
            // comboSalas
            // 
            this.comboSalas.BackColor = System.Drawing.SystemColors.Window;
            this.comboSalas.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboSalas.FormattingEnabled = true;
            this.comboSalas.Location = new System.Drawing.Point(29, 44);
            this.comboSalas.Name = "comboSalas";
            this.comboSalas.Size = new System.Drawing.Size(180, 21);
            this.comboSalas.TabIndex = 1;
            this.comboSalas.SelectedIndexChanged += new System.EventHandler(this.comboSalas_SelectedIndexChanged);
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Sitka Small", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(25, 21);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(110, 24);
            this.label7.TabIndex = 0;
            this.label7.Text = "Enviar para:";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.label5.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label5.Font = new System.Drawing.Font("Myanmar Text", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(544, 54);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(168, 39);
            this.label5.TabIndex = 9;
            this.label5.Text = "Criação de Itens";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.label6.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label6.Font = new System.Drawing.Font("Myanmar Text", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(853, 54);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(223, 39);
            this.label6.TabIndex = 10;
            this.label6.Text = "Transferência de Itens";
            // 
            // picDelete
            // 
            this.picDelete.Image = global::Almoxarifado.Properties.Resources.lixo;
            this.picDelete.Location = new System.Drawing.Point(437, 0);
            this.picDelete.Name = "picDelete";
            this.picDelete.Size = new System.Drawing.Size(40, 38);
            this.picDelete.TabIndex = 4;
            this.picDelete.TabStop = false;
            this.picDelete.Click += new System.EventHandler(this.picDelete_Click);
            // 
            // picSetaDireita
            // 
            this.picSetaDireita.Image = global::Almoxarifado.Properties.Resources.seta_direita;
            this.picSetaDireita.Location = new System.Drawing.Point(97, 173);
            this.picSetaDireita.Name = "picSetaDireita";
            this.picSetaDireita.Size = new System.Drawing.Size(30, 32);
            this.picSetaDireita.TabIndex = 6;
            this.picSetaDireita.TabStop = false;
            this.picSetaDireita.Click += new System.EventHandler(this.picSetaDireita_Click);
            // 
            // picSetaEsquerda
            // 
            this.picSetaEsquerda.Image = global::Almoxarifado.Properties.Resources.seta_esquerda;
            this.picSetaEsquerda.Location = new System.Drawing.Point(19, 173);
            this.picSetaEsquerda.Name = "picSetaEsquerda";
            this.picSetaEsquerda.Size = new System.Drawing.Size(30, 32);
            this.picSetaEsquerda.TabIndex = 5;
            this.picSetaEsquerda.TabStop = false;
            this.picSetaEsquerda.Click += new System.EventHandler(this.picSetaEsquerda_Click);
            // 
            // ItensSalaUC
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.InactiveBorder;
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.picDelete);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.listViewItens);
            this.Name = "ItensSalaUC";
            this.Size = new System.Drawing.Size(1245, 526);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picDelete)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picSetaDireita)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picSetaEsquerda)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ListView listViewItens;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtNomeItem;
        private System.Windows.Forms.TextBox txtFornecedor;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label labelQuantidade;
        private System.Windows.Forms.PictureBox picSetaDireita;
        private System.Windows.Forms.PictureBox picSetaEsquerda;
        private System.Windows.Forms.Button btnAddItem;
        private System.Windows.Forms.PictureBox picDelete;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.ComboBox comboSalas;
        private System.Windows.Forms.Button btnTransferirItem;
        private System.Windows.Forms.TextBox txtMotivo;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
    }
}
