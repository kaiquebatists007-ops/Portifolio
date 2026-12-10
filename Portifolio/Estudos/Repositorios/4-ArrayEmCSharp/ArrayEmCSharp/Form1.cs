using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Schema;

namespace ArrayEmCSharp
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnOK_Click(object sender, EventArgs e)
        {

            //// arrays
            ////10,20,30,40,50
            //
            //
            //int[] valores;
            //valores = new int[5]; // instancia/ índice 5(cabe 5 elementos)
            //
            //// ATENÇÃO índice sempre começa com o zero!!!
            //valores[0] = 10;
            //valores[1] = 20;
            //valores[2] = 30;
            //valores[3] = 40;
            //valores[4] = 50;
            //
            //listaBox.Items.Add(valores[1] + valores[2]);




            //int[] valores = new int[] { 10, 20, 30, 40, 50, 60, 70 };
            //
            //foreach (int valor in valores)
            //{
            //    listaBox.Items.Add(valor);
            //}




            //int[] valores = new int[] { 10, 20, 30, 40, 50, 60, 70 }; // 0 a 6
            //for (int indice = 0; indice < 7; indice++)
            //    listaBox.Items.Add(valores[indice]);




            int[] valores = new int[] { 10, 20, 30, 40, 50, 60, 70, 80, 90, 100, 110, 120, 130, 140, 150, 10, 20, 30, 40, 50, 60, 70, 80, 90, 100, 110, 120, 130, 140, 150 }; // 0 a 6
            for (int indice = 0; indice < valores.Length; indice++) // Dessa forma ele ira pega o comprimento inteiro
                listaBox.Items.Add(valores[indice]);
        }
    }
}

