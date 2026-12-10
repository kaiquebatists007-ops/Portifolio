namespace DateTimeEstruturaEmCSharp
{
    partial class Form1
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
            this.components = new System.ComponentModel.Container();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.abrirToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.filhoToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.lblAtual = new System.Windows.Forms.Label();
            this.lblData = new System.Windows.Forms.Label();
            this.btnOK = new System.Windows.Forms.Button();
            this.txtd = new System.Windows.Forms.TextBox();
            this.txtm = new System.Windows.Forms.TextBox();
            this.txta = new System.Windows.Forms.TextBox();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.menuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.abrirToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(800, 24);
            this.menuStrip1.TabIndex = 1;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // abrirToolStripMenuItem
            // 
            this.abrirToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.filhoToolStripMenuItem});
            this.abrirToolStripMenuItem.Name = "abrirToolStripMenuItem";
            this.abrirToolStripMenuItem.Size = new System.Drawing.Size(45, 20);
            this.abrirToolStripMenuItem.Text = "Abrir";
            // 
            // filhoToolStripMenuItem
            // 
            this.filhoToolStripMenuItem.Name = "filhoToolStripMenuItem";
            this.filhoToolStripMenuItem.Size = new System.Drawing.Size(100, 22);
            this.filhoToolStripMenuItem.Text = "Filho";
            // 
            // lblAtual
            // 
            this.lblAtual.AutoSize = true;
            this.lblAtual.Location = new System.Drawing.Point(645, 60);
            this.lblAtual.Name = "lblAtual";
            this.lblAtual.Size = new System.Drawing.Size(65, 13);
            this.lblAtual.TabIndex = 3;
            this.lblAtual.Text = "00/00/0000";
            // 
            // lblData
            // 
            this.lblData.AutoSize = true;
            this.lblData.Location = new System.Drawing.Point(309, 245);
            this.lblData.Name = "lblData";
            this.lblData.Size = new System.Drawing.Size(65, 13);
            this.lblData.TabIndex = 4;
            this.lblData.Text = "00/00/0000";
            // 
            // btnOK
            // 
            this.btnOK.Location = new System.Drawing.Point(312, 176);
            this.btnOK.Name = "btnOK";
            this.btnOK.Size = new System.Drawing.Size(75, 23);
            this.btnOK.TabIndex = 5;
            this.btnOK.Text = "OK";
            this.btnOK.UseVisualStyleBackColor = true;
            this.btnOK.Click += new System.EventHandler(this.btnOK_Click);
            // 
            // txtd
            // 
            this.txtd.Location = new System.Drawing.Point(74, 57);
            this.txtd.Name = "txtd";
            this.txtd.Size = new System.Drawing.Size(91, 20);
            this.txtd.TabIndex = 6;
            // 
            // txtm
            // 
            this.txtm.Location = new System.Drawing.Point(74, 99);
            this.txtm.Name = "txtm";
            this.txtm.Size = new System.Drawing.Size(91, 20);
            this.txtm.TabIndex = 7;
            // 
            // txta
            // 
            this.txta.Location = new System.Drawing.Point(74, 137);
            this.txta.Name = "txta";
            this.txta.Size = new System.Drawing.Size(91, 20);
            this.txta.TabIndex = 8;
            // 
            // timer1
            // 
            this.timer1.Enabled = true;
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.txta);
            this.Controls.Add(this.txtm);
            this.Controls.Add(this.txtd);
            this.Controls.Add(this.btnOK);
            this.Controls.Add(this.lblData);
            this.Controls.Add(this.lblAtual);
            this.Controls.Add(this.menuStrip1);
            this.IsMdiContainer = true;
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "Form1";
            this.Text = "Principal";
            this.Load += new System.EventHandler(this.Pai_Load);
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem abrirToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem filhoToolStripMenuItem;
        private System.Windows.Forms.Label lblAtual;
        private System.Windows.Forms.Label lblData;
        private System.Windows.Forms.Button btnOK;
        private System.Windows.Forms.TextBox txtd;
        private System.Windows.Forms.TextBox txtm;
        private System.Windows.Forms.TextBox txta;
        private System.Windows.Forms.Timer timer1;
    }
}

