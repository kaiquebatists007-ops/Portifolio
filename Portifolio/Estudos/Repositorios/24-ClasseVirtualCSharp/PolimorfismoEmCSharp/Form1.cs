using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ClasseVirtualCSharp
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
            c.buzinar();
            m.buzinar();

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            mm();
        }

        public void mm()
        { 
            MessageBox.Show("Olá, Seja Bem-vindo!");
        }
        //public void mm() 
        //// Método local do form principal, não é preciso estanciar a classe Form1 para chamar este método, 
        //// pois ele é local do form principal
        //{ 
        //    MessageBox.Show("Este metodo é local do seu form principal");
        //}


    }
}
