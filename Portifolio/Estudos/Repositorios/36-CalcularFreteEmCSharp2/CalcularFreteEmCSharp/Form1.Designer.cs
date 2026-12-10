namespace CalcularFreteEmCSharp2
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
            this.txtAutonomiaCombustivel = new System.Windows.Forms.Panel();
            this.label12 = new System.Windows.Forms.Label();
            this.txtValorCombustivel = new System.Windows.Forms.TextBox();
            this.checkBoxIdaVolta = new System.Windows.Forms.RadioButton();
            this.cbTabela = new System.Windows.Forms.ComboBox();
            this.txtDistancia = new System.Windows.Forms.TextBox();
            this.txtLocalidade = new System.Windows.Forms.TextBox();
            this.txtAutonomia = new System.Windows.Forms.TextBox();
            this.txtVeiculo = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.txtRodadoKM = new System.Windows.Forms.PictureBox();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.txtConsumoDeCombustivel = new System.Windows.Forms.TextBox();
            this.txtRodado = new System.Windows.Forms.TextBox();
            this.txtCustoPorKm = new System.Windows.Forms.TextBox();
            this.txtDepesaCombustivel = new System.Windows.Forms.TextBox();
            this.txtTotal = new System.Windows.Forms.TextBox();
            this.btnConfirmar = new System.Windows.Forms.Button();
            this.label11 = new System.Windows.Forms.Label();
            this.ImgVeiculo = new System.Windows.Forms.PictureBox();
            this.txtAutonomiaCombustivel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.txtRodadoKM)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.ImgVeiculo)).BeginInit();
            this.SuspendLayout();
            // 
            // txtAutonomiaCombustivel
            // 
            this.txtAutonomiaCombustivel.BackColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.txtAutonomiaCombustivel.Controls.Add(this.label12);
            this.txtAutonomiaCombustivel.Controls.Add(this.txtValorCombustivel);
            this.txtAutonomiaCombustivel.Controls.Add(this.checkBoxIdaVolta);
            this.txtAutonomiaCombustivel.Controls.Add(this.cbTabela);
            this.txtAutonomiaCombustivel.Controls.Add(this.txtDistancia);
            this.txtAutonomiaCombustivel.Controls.Add(this.txtLocalidade);
            this.txtAutonomiaCombustivel.Controls.Add(this.txtAutonomia);
            this.txtAutonomiaCombustivel.Controls.Add(this.txtVeiculo);
            this.txtAutonomiaCombustivel.Controls.Add(this.label5);
            this.txtAutonomiaCombustivel.Controls.Add(this.label4);
            this.txtAutonomiaCombustivel.Controls.Add(this.label3);
            this.txtAutonomiaCombustivel.Controls.Add(this.label2);
            this.txtAutonomiaCombustivel.Controls.Add(this.label1);
            this.txtAutonomiaCombustivel.Controls.Add(this.txtRodadoKM);
            this.txtAutonomiaCombustivel.Location = new System.Drawing.Point(12, 44);
            this.txtAutonomiaCombustivel.Name = "txtAutonomiaCombustivel";
            this.txtAutonomiaCombustivel.Size = new System.Drawing.Size(912, 141);
            this.txtAutonomiaCombustivel.TabIndex = 0;
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Location = new System.Drawing.Point(405, 91);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(78, 13);
            this.label12.TabIndex = 8;
            this.label12.Text = "Valor por Litro :";
            // 
            // txtValorCombustivel
            // 
            this.txtValorCombustivel.Location = new System.Drawing.Point(489, 88);
            this.txtValorCombustivel.Name = "txtValorCombustivel";
            this.txtValorCombustivel.Size = new System.Drawing.Size(85, 20);
            this.txtValorCombustivel.TabIndex = 7;
            // 
            // checkBoxIdaVolta
            // 
            this.checkBoxIdaVolta.AutoSize = true;
            this.checkBoxIdaVolta.Location = new System.Drawing.Point(408, 65);
            this.checkBoxIdaVolta.Name = "checkBoxIdaVolta";
            this.checkBoxIdaVolta.Size = new System.Drawing.Size(75, 17);
            this.checkBoxIdaVolta.TabIndex = 6;
            this.checkBoxIdaVolta.TabStop = true;
            this.checkBoxIdaVolta.Text = "Ida / Volta";
            this.checkBoxIdaVolta.UseVisualStyleBackColor = true;
            // 
            // cbTabela
            // 
            this.cbTabela.FormattingEnabled = true;
            this.cbTabela.Items.AddRange(new object[] {
            "1",
            "2",
            "3"});
            this.cbTabela.Location = new System.Drawing.Point(200, 88);
            this.cbTabela.Name = "cbTabela";
            this.cbTabela.Size = new System.Drawing.Size(191, 21);
            this.cbTabela.TabIndex = 5;
            // 
            // txtDistancia
            // 
            this.txtDistancia.Location = new System.Drawing.Point(408, 32);
            this.txtDistancia.Name = "txtDistancia";
            this.txtDistancia.Size = new System.Drawing.Size(166, 20);
            this.txtDistancia.TabIndex = 3;
            // 
            // txtLocalidade
            // 
            this.txtLocalidade.Location = new System.Drawing.Point(200, 32);
            this.txtLocalidade.Name = "txtLocalidade";
            this.txtLocalidade.Size = new System.Drawing.Size(191, 20);
            this.txtLocalidade.TabIndex = 2;
            // 
            // txtAutonomia
            // 
            this.txtAutonomia.Location = new System.Drawing.Point(19, 88);
            this.txtAutonomia.Name = "txtAutonomia";
            this.txtAutonomia.Size = new System.Drawing.Size(155, 20);
            this.txtAutonomia.TabIndex = 4;
            // 
            // txtVeiculo
            // 
            this.txtVeiculo.Location = new System.Drawing.Point(17, 32);
            this.txtVeiculo.Name = "txtVeiculo";
            this.txtVeiculo.Size = new System.Drawing.Size(157, 20);
            this.txtVeiculo.TabIndex = 1;
            this.txtVeiculo.Leave += new System.EventHandler(this.txtVeiculo_Leave);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(405, 16);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(76, 13);
            this.label5.TabIndex = 6;
            this.label5.Text = "Distância KM :";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(197, 72);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(46, 13);
            this.label4.TabIndex = 5;
            this.label4.Text = "Tabela :";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(197, 16);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(65, 13);
            this.label3.TabIndex = 4;
            this.label3.Text = "Localidade :";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(16, 72);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(123, 13);
            this.label2.TabIndex = 3;
            this.label2.Text = "Autonomia Combustivél :";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(16, 16);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(50, 13);
            this.label1.TabIndex = 2;
            this.label1.Text = "Veículo :";
            // 
            // txtRodadoKM
            // 
            this.txtRodadoKM.Image = global::CalcularFreteEmCSharp.Properties.Resources.Fretes;
            this.txtRodadoKM.Location = new System.Drawing.Point(623, 3);
            this.txtRodadoKM.Name = "txtRodadoKM";
            this.txtRodadoKM.Size = new System.Drawing.Size(286, 135);
            this.txtRodadoKM.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.txtRodadoKM.TabIndex = 1;
            this.txtRodadoKM.TabStop = false;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(26, 241);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(132, 13);
            this.label6.TabIndex = 7;
            this.label6.Text = "Consumo de Combustivél :";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(26, 282);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(70, 13);
            this.label7.TabIndex = 8;
            this.label7.Text = "KM Rodado :";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(171, 282);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(77, 13);
            this.label8.TabIndex = 9;
            this.label8.Text = "Custo por KM :";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(350, 241);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(130, 13);
            this.label9.TabIndex = 10;
            this.label9.Text = "Despesa de Combustivél :";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(483, 282);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(37, 13);
            this.label10.TabIndex = 11;
            this.label10.Text = "Total :";
            // 
            // txtConsumoDeCombustivel
            // 
            this.txtConsumoDeCombustivel.Location = new System.Drawing.Point(164, 238);
            this.txtConsumoDeCombustivel.Name = "txtConsumoDeCombustivel";
            this.txtConsumoDeCombustivel.Size = new System.Drawing.Size(150, 20);
            this.txtConsumoDeCombustivel.TabIndex = 7;
            // 
            // txtRodado
            // 
            this.txtRodado.Location = new System.Drawing.Point(29, 298);
            this.txtRodado.Name = "txtRodado";
            this.txtRodado.Size = new System.Drawing.Size(129, 20);
            this.txtRodado.TabIndex = 9;
            // 
            // txtCustoPorKm
            // 
            this.txtCustoPorKm.Location = new System.Drawing.Point(174, 298);
            this.txtCustoPorKm.Name = "txtCustoPorKm";
            this.txtCustoPorKm.Size = new System.Drawing.Size(140, 20);
            this.txtCustoPorKm.TabIndex = 10;
            // 
            // txtDepesaCombustivel
            // 
            this.txtDepesaCombustivel.Location = new System.Drawing.Point(486, 238);
            this.txtDepesaCombustivel.Name = "txtDepesaCombustivel";
            this.txtDepesaCombustivel.Size = new System.Drawing.Size(142, 20);
            this.txtDepesaCombustivel.TabIndex = 8;
            // 
            // txtTotal
            // 
            this.txtTotal.Location = new System.Drawing.Point(486, 298);
            this.txtTotal.Name = "txtTotal";
            this.txtTotal.Size = new System.Drawing.Size(142, 20);
            this.txtTotal.TabIndex = 11;
            // 
            // btnConfirmar
            // 
            this.btnConfirmar.Location = new System.Drawing.Point(12, 191);
            this.btnConfirmar.Name = "btnConfirmar";
            this.btnConfirmar.Size = new System.Drawing.Size(103, 33);
            this.btnConfirmar.TabIndex = 12;
            this.btnConfirmar.Text = "Confirmar";
            this.btnConfirmar.UseVisualStyleBackColor = true;
            this.btnConfirmar.Click += new System.EventHandler(this.btnConfirmar_Click);
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Font = new System.Drawing.Font("Microsoft Sans Serif", 21F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label11.Location = new System.Drawing.Point(236, 9);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(422, 32);
            this.label11.TabIndex = 17;
            this.label11.Text = "SISTEMA CÁLCULO DE FRETE";
            // 
            // ImgVeiculo
            // 
            this.ImgVeiculo.Location = new System.Drawing.Point(663, 191);
            this.ImgVeiculo.Name = "ImgVeiculo";
            this.ImgVeiculo.Size = new System.Drawing.Size(261, 135);
            this.ImgVeiculo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.ImgVeiculo.TabIndex = 2;
            this.ImgVeiculo.TabStop = false;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.ClientSize = new System.Drawing.Size(937, 339);
            this.Controls.Add(this.label11);
            this.Controls.Add(this.btnConfirmar);
            this.Controls.Add(this.txtTotal);
            this.Controls.Add(this.txtDepesaCombustivel);
            this.Controls.Add(this.txtCustoPorKm);
            this.Controls.Add(this.txtRodado);
            this.Controls.Add(this.txtConsumoDeCombustivel);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.label10);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.ImgVeiculo);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.txtAutonomiaCombustivel);
            this.Controls.Add(this.label6);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Principal";
            this.txtAutonomiaCombustivel.ResumeLayout(false);
            this.txtAutonomiaCombustivel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.txtRodadoKM)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.ImgVeiculo)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel txtAutonomiaCombustivel;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.PictureBox txtRodadoKM;
        private System.Windows.Forms.PictureBox ImgVeiculo;
        private System.Windows.Forms.TextBox txtDistancia;
        private System.Windows.Forms.TextBox txtLocalidade;
        private System.Windows.Forms.TextBox txtAutonomia;
        private System.Windows.Forms.TextBox txtVeiculo;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.TextBox txtConsumoDeCombustivel;
        private System.Windows.Forms.TextBox txtRodado;
        private System.Windows.Forms.TextBox txtCustoPorKm;
        private System.Windows.Forms.TextBox txtDepesaCombustivel;
        private System.Windows.Forms.TextBox txtTotal;
        private System.Windows.Forms.RadioButton checkBoxIdaVolta;
        private System.Windows.Forms.ComboBox cbTabela;
        private System.Windows.Forms.Button btnConfirmar;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.TextBox txtValorCombustivel;
    }
}

