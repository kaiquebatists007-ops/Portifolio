using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EnumEnumeracaoEmCSharp
{
    public partial class Form1 : Form
    {
        //global

        Enumeracao pessoa;
        public Form1()
        {
            InitializeComponent();
            pessoa = new Enumeracao();
        }

        private void btnExecutar_Click(object sender, EventArgs e)
        {
            Enumeracao en = new Enumeracao();

            en.MostrarMes(Enumeracao.meses.dez);

        }

        private void button2_Click(object sender, EventArgs e)
        {
            pessoa.Movimento(Enumeracao.mov.cima);
        }

        private void button3_Click(object sender, EventArgs e)
        {
            pessoa.Movimento(Enumeracao.mov.dir);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            pessoa.Movimento(Enumeracao.mov.esq);
        }

        private void button4_Click(object sender, EventArgs e)
        {
            pessoa.Movimento(Enumeracao.mov.baixo);
        }
    }
}
