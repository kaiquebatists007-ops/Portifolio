using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MetodoEParametrosEmCSharp
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            NomeCompleto m = new NomeCompleto();

            //txtNome.Text = m.Adicao(4,8).ToString();

            //m.Adicao(4,8);

            //txtNome.Text = m.subtrair(4,8).ToString();

            //txtNome.Text = m.multi(4, 8).ToString();
        
            txtNome.Text = m.div(8,2).ToString();
        }
    }
}
