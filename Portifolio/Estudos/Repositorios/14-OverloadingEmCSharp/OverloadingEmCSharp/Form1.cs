using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace OverloadingEmCSharp
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            Propriedades p = new Propriedades("leo", 42);

            // Exemplo de overloading

            p.Mostrar(); // "Sou " + _nome + " e tenho " + _idade
            p.Mostrar(" com esta idade "); // "Sou " + _nome + separador + _idade
            p.Mostrar("---------", 8000); // "Sou " + _nome + separador + x + _idade
        }
    }
}

