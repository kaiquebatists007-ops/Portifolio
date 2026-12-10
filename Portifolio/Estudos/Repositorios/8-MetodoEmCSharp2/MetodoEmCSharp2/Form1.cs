using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MetodoEmCSharp2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            NomeCompleto nc = new NomeCompleto();
            nc.nome = txtNome.Text;
            nc.sobreNome = txtSobre.Text;

            nc.NomeInteiro();
            

        }






    }
}
