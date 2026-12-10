using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LoopForEmCsharp
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnLista_Click(object sender, EventArgs e)
        {
            /*
            
            Modelos 

            lista.Itens.add(1);
            lista.Itens.add(2);
            lista.Itens.add(3);
            lista.Itens.add("quarto");

            for (int valor = 0; valor <= 50; valor++) ++ incremento 
            {
                lista.Items.Add(valor);
            }

            for (int valor = 1000; valor >= 100; valor--) -- decremento
            {
                lista.Items.Add(valor);
            }

            
            for (int valor = 1; valor <= 100; valor+=2) Aqui ele mostra apenas os numero impares
            {
                lista.Items.Add(valor);
            }
            */

            for (int i = 0; i < 10; i++)
            {
                lista.Items.Add(i);
            }

        }
    }
}
