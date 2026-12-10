using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ClasseStaticEmCSharp
{
    public partial class Principal : Form
    {
        public Principal()
        {
            InitializeComponent();
            this.Text = ClasseEstatica.TituloDoSistema;
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            ClasseNormal cn = new ClasseNormal();
            cn.Nome = "Leo";
            cn.MostraNome();

            ClasseNormal cn2 = new ClasseNormal();
            cn2.Nome = "Alex";
            cn2.MostraNome();

            //////////////////

            //ClasseEstatica.Sobre = "Rodrigues";
            //ClasseEstatica.ExibirNome();
            //ClasseEstatica.Sobre = "Morais";

        }
    }
}
