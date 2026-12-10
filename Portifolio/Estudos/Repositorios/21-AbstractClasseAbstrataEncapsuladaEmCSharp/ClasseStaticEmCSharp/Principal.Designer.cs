namespace AbstractClasseAbstrataEncapsuladaEmCSharp
{
    partial class Principal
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
            this.btnOK = new System.Windows.Forms.Button();
            this.rdTV = new System.Windows.Forms.RadioButton();
            this.rdSuco = new System.Windows.Forms.RadioButton();
            this.rdBatom = new System.Windows.Forms.RadioButton();
            this.txtPreco = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // btnOK
            // 
            this.btnOK.Location = new System.Drawing.Point(65, 228);
            this.btnOK.Name = "btnOK";
            this.btnOK.Size = new System.Drawing.Size(75, 23);
            this.btnOK.TabIndex = 0;
            this.btnOK.Text = "OK";
            this.btnOK.UseVisualStyleBackColor = true;
            this.btnOK.Click += new System.EventHandler(this.btnOK_Click);
            // 
            // rdTV
            // 
            this.rdTV.AutoSize = true;
            this.rdTV.Location = new System.Drawing.Point(21, 67);
            this.rdTV.Name = "rdTV";
            this.rdTV.Size = new System.Drawing.Size(39, 17);
            this.rdTV.TabIndex = 1;
            this.rdTV.Text = "TV";
            this.rdTV.UseVisualStyleBackColor = true;
            // 
            // rdSuco
            // 
            this.rdSuco.AutoSize = true;
            this.rdSuco.Checked = true;
            this.rdSuco.Location = new System.Drawing.Point(21, 26);
            this.rdSuco.Name = "rdSuco";
            this.rdSuco.Size = new System.Drawing.Size(50, 17);
            this.rdSuco.TabIndex = 2;
            this.rdSuco.TabStop = true;
            this.rdSuco.Text = "Suco";
            this.rdSuco.UseVisualStyleBackColor = true;
            // 
            // rdBatom
            // 
            this.rdBatom.AutoSize = true;
            this.rdBatom.Location = new System.Drawing.Point(21, 110);
            this.rdBatom.Name = "rdBatom";
            this.rdBatom.Size = new System.Drawing.Size(55, 17);
            this.rdBatom.TabIndex = 3;
            this.rdBatom.Text = "Batom";
            this.rdBatom.UseVisualStyleBackColor = true;
            // 
            // txtPreco
            // 
            this.txtPreco.Location = new System.Drawing.Point(21, 156);
            this.txtPreco.Name = "txtPreco";
            this.txtPreco.Size = new System.Drawing.Size(100, 20);
            this.txtPreco.TabIndex = 4;
            // 
            // Principal
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(185, 288);
            this.Controls.Add(this.txtPreco);
            this.Controls.Add(this.rdBatom);
            this.Controls.Add(this.rdSuco);
            this.Controls.Add(this.rdTV);
            this.Controls.Add(this.btnOK);
            this.Name = "Principal";
            this.Text = "Titulo";
            this.Load += new System.EventHandler(this.Principal_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnOK;
        private System.Windows.Forms.RadioButton rdTV;
        private System.Windows.Forms.RadioButton rdSuco;
        private System.Windows.Forms.RadioButton rdBatom;
        private System.Windows.Forms.TextBox txtPreco;
    }
}

