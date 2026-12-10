using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CriandoUmaAplicacaoEmCSharp
{
    public partial class FrmPrincipal : Form
    {
        // Variaveis Global
        float n1, n2, n3, n4, media;

        public FrmPrincipal()
        {
            InitializeComponent();
        }

        private void FrnPrincipal_Load(object sender, EventArgs e)
        {
            dtData.Text = DateTime.Today.ToString();

            //dtData.Text = DateTime.Now.ToString;

            lblNome.Text = Program.usuario;

        }

        public void resultado()
        {

            string equacao1 = txtNota1.Text.Replace(",", ".");
            string equacao2 = txtNota2.Text.Replace(",", ".");
            string equacao3 = txtNota3.Text.Replace(",", ".");
            string equacao4 = txtNota4.Text.Replace(",", ".");


            n1 = float.Parse(txtNota1.Text);
            n2 = float.Parse(txtNota2.Text);
            n3 = float.Parse(txtNota3.Text);
            n4 = float.Parse(txtNota4.Text);


            media = (n1 + n2 + n3 + n4) / 4;

            lblMedia.Text = media.ToString();

        }

        public void mediaAluno()
        {
            if (media < 7)
            {
                lblSituacao.Text = "Reprovado";
            }
            else if (media == 7)
            {
                lblSituacao.Text = "Aprovado";
            }
            else 
            {
                lblSituacao.Text = "Aprovado, Parabéns ";
            }

        }

        private void btnExecutar_Click(object sender, EventArgs e)
        {
            resultado();
            mediaAluno();
        }



    }
}
