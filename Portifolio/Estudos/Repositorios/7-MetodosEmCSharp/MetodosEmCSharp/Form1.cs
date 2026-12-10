using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MetodosEmCSharp
{
    public partial class Form1 : Form
    {
        int V = 30;

        public Form1()
        {
            InitializeComponent();
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            ////Instanciar

            //    Pessoas p1 = new Pessoas();

            //p1.nome = "Leo";
            //    p1.idade = 23;
            //    p1.altura = 2;
            //    p1.nacionalidade = "PT";

            //    lblNome.Text = p1.nome = "Fábio";//Dessa maneira posso alterar o nome //lblNome.Text = p1.nome;
            //    lblIdade.Text = p1.idade.ToString();
            //    //lblAltura.Text = p1.altura.ToString();

            //    Pessoas p2 = new Pessoas();
            //lblAltura.Text = p2.nacionalidade ="BR";

            //metodo

            Pessoas p = new Pessoas();

            p.nome = "Pedro";
            p.idade = 23;
            p.falar();
            //pular();
          
        }

        //public void pular()
        //{
        //    Pessoas p1 = new Pessoas();
        //    p1.idade = V + 20;
        //    p1.nome = "Pedro";
        //    MessageBox.Show("Olá! sou " + p1.nome + " e tenho " + p1.idade + " anos ");
        //}

    }
}
