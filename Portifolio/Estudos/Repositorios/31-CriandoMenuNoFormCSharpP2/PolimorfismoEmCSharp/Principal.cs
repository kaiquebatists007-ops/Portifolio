using ClasseVirtualCSharp;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CriandoMenuNoFormCSharpP2
{
    public partial class Principal : Form
    {
        public Principal()
        {
            InitializeComponent();
        }

        private void Principal_Load(object sender, EventArgs e)
        {
            menuCombo.Items.Add("Dia");

            menuCombo.Items.Add("Mês");

            menuCombo.Items.Add("Ano");
        }

        private void button1_Click(object sender, EventArgs e)
        {
            
         
        }

        private void button3_Click(object sender, EventArgs e)
        {
            FrmCadastro FCD = new FrmCadastro();
            FCD.ShowDialog();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            FrmVendas FV = new FrmVendas();
            FV.ShowDialog();
        }

        private void button4_Click(object sender, EventArgs e)
        {

            // É pode acontecer de precisar apontar aonde esta a pasta do projeto, para que o programa consiga localizar o Formulário.

            FrmProdutos FP = new FrmProdutos();
            FP.ShowDialog();
        }

        private void menuCalc_Click(object sender, EventArgs e)
        {
            FrmCalculadora FC = new FrmCalculadora();
            FC.ShowDialog();
        }

        private void menuProdutos_Click(object sender, EventArgs e)
        {
            FrmProdutos FP = new FrmProdutos();
            FP.ShowDialog();
        }

        private void menuVendas_Click(object sender, EventArgs e)
        {
            FrmVendas FV = new FrmVendas();
            FV.ShowDialog();
        }

        private void menuCadastro_Click(object sender, EventArgs e)
        {
            FrmCadastro FCD = new FrmCadastro();
            FCD.ShowDialog();
        }

        private void toolStripTextBox1_Click(object sender, EventArgs e)
        {
            FrmVendas FV = new FrmVendas();
            FV.ShowDialog();
        }

        private void fecharToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //this.Close(); // Fecha apenas o formulário atual.
            Application.Exit(); // Fecha toda a aplicação.
        }
    }
}
