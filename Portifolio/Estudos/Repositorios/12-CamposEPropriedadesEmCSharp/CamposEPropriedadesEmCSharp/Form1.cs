using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CamposEPropriedadesEmCSharp
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Propriedades p = new Propriedades();

            p.NOME = textBox1.Text;





            //p.NOME = "Alex Rodrigues";  // Define

            //string outroNome = p.NOME;  // Busca

            p.Mostrar();
        }
    }
}
