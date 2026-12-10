using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;

namespace CreateDirectoryCriandoPastaEArquivoEmCSharp
{
    public partial class FrmPrincipal : Form
    {
        //var
        string caminho = @"C:\configuração\sistema\"; // caso n coloque a \ no fim do caminho pode juntar em sistema
        string Nomedoc = "Config.dat";
        public FrmPrincipal()
        {
            InitializeComponent();
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            //Directory dc = new Directory(); // Não é possivel ser instanciada

            // Criar pasta
            //if (!Directory.Exists(caminho)) // Desta forma esta negando a frase

            //          ||

            if (Directory.Exists(caminho) == false) // Desta tambem esta negando
            {
                Directory.CreateDirectory(caminho);

                StreamWriter Arquivo = new StreamWriter(caminho + Nomedoc, false, Encoding.UTF8);

                Arquivo.WriteLine(txtNome.Text);
                Arquivo.WriteLine(dt.Value.ToShortDateString());

                Arquivo.Dispose();

                MessageBox.Show("Criado com sucesso!!!");
            }
            else 
            {
                MessageBox.Show("Diretório existente");
            }

        }
    }
}
