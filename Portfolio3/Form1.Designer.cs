namespace WindowsFormApp1
{
    partial class FormClientes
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

        #region Código gerado pelo Windows Form Designer

        /// <summary>
        /// Método necessário para suporte ao Designer - não modifique 
        /// o conteúdo deste método com o editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.ID = new System.Windows.Forms.Label();
            this.textID = new System.Windows.Forms.TextBox();
            this.textNome = new System.Windows.Forms.TextBox();
            this.Nome = new System.Windows.Forms.Label();
            this.textEndereco = new System.Windows.Forms.TextBox();
            this.txtEndereço = new System.Windows.Forms.Label();
            this.textTelefone = new System.Windows.Forms.TextBox();
            this.Telefone = new System.Windows.Forms.Label();
            this.btnInserir = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // ID
            // 
            this.ID.AutoSize = true;
            this.ID.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ID.Location = new System.Drawing.Point(107, 130);
            this.ID.Name = "ID";
            this.ID.Size = new System.Drawing.Size(22, 18);
            this.ID.TabIndex = 0;
            this.ID.Text = "ID";
            // 
            // textID
            // 
            this.textID.Location = new System.Drawing.Point(194, 127);
            this.textID.Name = "textID";
            this.textID.Size = new System.Drawing.Size(231, 20);
            this.textID.TabIndex = 1;
            // 
            // textNome
            // 
            this.textNome.Location = new System.Drawing.Point(194, 185);
            this.textNome.Name = "textNome";
            this.textNome.Size = new System.Drawing.Size(231, 20);
            this.textNome.TabIndex = 3;
            // 
            // Nome
            // 
            this.Nome.AutoSize = true;
            this.Nome.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Nome.Location = new System.Drawing.Point(107, 188);
            this.Nome.Name = "Nome";
            this.Nome.Size = new System.Drawing.Size(49, 18);
            this.Nome.TabIndex = 2;
            this.Nome.Text = "Nome";
            // 
            // textEndereco
            // 
            this.textEndereco.Location = new System.Drawing.Point(194, 246);
            this.textEndereco.Name = "textEndereco";
            this.textEndereco.Size = new System.Drawing.Size(231, 20);
            this.textEndereco.TabIndex = 5;
            // 
            // txtEndereço
            // 
            this.txtEndereço.AutoSize = true;
            this.txtEndereço.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtEndereço.Location = new System.Drawing.Point(107, 249);
            this.txtEndereço.Name = "txtEndereço";
            this.txtEndereço.Size = new System.Drawing.Size(72, 18);
            this.txtEndereço.TabIndex = 4;
            this.txtEndereço.Text = "Endereço";
            // 
            // textTelefone
            // 
            this.textTelefone.Location = new System.Drawing.Point(194, 312);
            this.textTelefone.Name = "textTelefone";
            this.textTelefone.Size = new System.Drawing.Size(231, 20);
            this.textTelefone.TabIndex = 7;
            // 
            // Telefone
            // 
            this.Telefone.AutoSize = true;
            this.Telefone.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Telefone.Location = new System.Drawing.Point(107, 315);
            this.Telefone.Name = "Telefone";
            this.Telefone.Size = new System.Drawing.Size(65, 18);
            this.Telefone.TabIndex = 6;
            this.Telefone.Text = "Telefone";
            // 
            // btnInserir
            // 
            this.btnInserir.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnInserir.Location = new System.Drawing.Point(493, 144);
            this.btnInserir.Name = "btnInserir";
            this.btnInserir.Size = new System.Drawing.Size(155, 52);
            this.btnInserir.TabIndex = 8;
            this.btnInserir.Text = "Inserir";
            this.btnInserir.UseVisualStyleBackColor = true;
            this.btnInserir.Click += new System.EventHandler(this.btnInserir_Click);
            // 
            // FormClientes
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btnInserir);
            this.Controls.Add(this.textTelefone);
            this.Controls.Add(this.Telefone);
            this.Controls.Add(this.textEndereco);
            this.Controls.Add(this.txtEndereço);
            this.Controls.Add(this.textNome);
            this.Controls.Add(this.Nome);
            this.Controls.Add(this.textID);
            this.Controls.Add(this.ID);
            this.Name = "FormClientes";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label ID;
        private System.Windows.Forms.TextBox textID;
        private System.Windows.Forms.TextBox textNome;
        private System.Windows.Forms.Label Nome;
        private System.Windows.Forms.TextBox textEndereco;
        private System.Windows.Forms.Label txtEndereço;
        private System.Windows.Forms.TextBox textTelefone;
        private System.Windows.Forms.Label Telefone;
        private System.Windows.Forms.Button btnInserir;
    }
}

