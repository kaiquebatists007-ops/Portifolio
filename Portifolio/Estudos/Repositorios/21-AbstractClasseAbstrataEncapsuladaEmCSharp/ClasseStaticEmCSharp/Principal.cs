using ClasseStaticEmCSharp;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AbstractClasseAbstrataEncapsuladaEmCSharp
{
   public partial class Principal : Form
   {
        public Principal()
        {
            InitializeComponent();
        }
        private void Principal_Load(object sender, EventArgs e)
        {
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            Calculo c = new Calculo();
            //int preçoInicial = int.Parse(txtPreco.Text);

            int precoInicial = Convert.ToInt32(txtPreco.Text);

            int tipoProduto = precoInicial; 
            
            if (rdSuco.Checked)
            {
                tipoProduto = 1;
            }
            else if (rdTV.Checked)
            {
                tipoProduto = 2;
            }
            else if (rdBatom.Checked)
            {
                tipoProduto = 3;
            }

            MessageBox.Show("O preço final é : " + c.MostrarPreco(precoInicial, tipoProduto));
          
        }
    }
}
