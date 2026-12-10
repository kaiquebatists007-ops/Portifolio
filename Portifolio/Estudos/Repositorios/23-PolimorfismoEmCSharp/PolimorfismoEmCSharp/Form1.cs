using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PolimorfismoEmCSharp
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            //Veiculos v = new Veiculos(); //Não é possível instanciar uma classe abstrata

            Carro c = new Carro();
            
            Moto m = new Moto();

            c.acelerar();
            m.acelerar();

        }
    }
}
