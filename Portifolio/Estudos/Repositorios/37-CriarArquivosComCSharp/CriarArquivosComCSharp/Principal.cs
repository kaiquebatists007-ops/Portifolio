using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO; // Responsavel por entrada e saida        

namespace CriarArquivosComCSharp
{
    public partial class FrmPrincipal : Form
    {
        public FrmPrincipal()
        {
            InitializeComponent();
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            // Desta forma ele cria o arquivo e o texto, porem se executado novamente ele adiciona abaixo da mensagem anterior
            StreamWriter arq = new StreamWriter(@"C:\pasta\Arquivo.txt", true, Encoding.UTF8);

            // Desta forma ele cria o arquivo e o texto, porem se executado novamente ele apaga a msg antiga e coloca a nova
            //StreamWriter arq = new StreamWriter(@"C:\pasta\Arquivo.txt",false,Encoding.UTF8); 

            //int d = 200;
            //
            //arq.WriteLine("Minha primeira linha de texto com ação");
            //arq.WriteLine(d);
            //arq.WriteLine(8000);
            arq.WriteLine(textBox1.Text);

            MessageBox.Show("OK");

            arq.Dispose();
        
        }

    }

}
