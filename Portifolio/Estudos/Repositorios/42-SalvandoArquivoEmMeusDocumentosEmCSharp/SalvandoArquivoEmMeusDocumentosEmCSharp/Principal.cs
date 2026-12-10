using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SalvandoArquivoEmMeusDocumentosEmCSharp
{
    public partial class Principal : Form
    {
        public Principal()
        {
            InitializeComponent();
        }

        
        private void btnOK_Click(object sender, EventArgs e)
        {
            SaveFileDialog salvar = new SaveFileDialog();
            salvar.Title = "Gravar arquivos";

            salvar.InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);

            salvar.Filter = "File (*.txt) | *.txt";

            if (salvar.ShowDialog() == DialogResult.Cancel)
            {
                return;

                //string caminho = salvar.FileName;

                StreamWriter stream = new StreamWriter(salvar.FileName,false,Encoding.UTF8);
                //StreamWriter stream = new StreamWriter(caminho,false,Encoding.Default);

                stream.WriteLine(textBox1.Text);


                stream.Dispose();
            }
           





            //OpenFileDialog Of = new OpenFileDialog();
            //
            //Of.InitialDirectory = @"C:\backup\";
            //
            //Of.Title = "Busca de Arquivo de Imagem";
            //
            ////Of.Filter = "Arquivo texto(*.txt)|*.txt";
            //
            ////Of.Filter = "Imagem (*.jpg) |*.jpg |bmp (*.bmp)|*.bmp |png (*png)|*.png";
            //
            //Of.Filter = "Todos (*.*) | *.*";
            //
            ////Of.ShowDialog();
            //
            //if (Of.ShowDialog() == DialogResult.Cancel)
            //    return;
            //// MessageBox.Show(Of.FileName);
            //
            //pictureBox1.BackgroundImage = Image.FromFile(Of.FileName);



        }
    }
}
