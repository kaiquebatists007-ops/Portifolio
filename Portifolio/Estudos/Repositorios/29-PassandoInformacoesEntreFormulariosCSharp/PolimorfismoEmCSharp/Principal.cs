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

namespace PassandoInformacoesEntreFormulariosCSharp
{
    public partial class Principal : Form
    {
        public Principal()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (txtNome.Text.Trim() == "")
            {
                MessageBox.Show("Tem que digitar!!!");
                    return;
            }
            
            FrmCalculadora FC = new FrmCalculadora(txtNome.Text); 
            // Passando o valor do TextBox para o Formulário FrmCalculadora, através do Construtor.
            FC.Show();
         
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
    }
}
