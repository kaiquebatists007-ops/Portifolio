using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MetodosEparametroEmCSharp2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            NomeCompleto s = new NomeCompleto();
            //txtNome.Text = s.solucao(7,7,"adicao").ToString();
            //txtNome.Text = s.solucao(16, 7, "subtracao").ToString();
            //txtNome.Text = s.solucao(7, 7, "mult").ToString();
            //txtNome.Text = s.solucao(60, 3, "div").ToString();
            txtNome.Text = s.solucao(7, 7, "multi").ToString();

        }

        private void txtNome_KeyPress(object sender, KeyEventArgs e)
        { 
        
            e.Handled = true;

        }
    }
}
