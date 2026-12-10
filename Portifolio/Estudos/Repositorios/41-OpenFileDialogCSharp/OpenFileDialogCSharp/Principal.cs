using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace OpenFileDialogCSharp
{
    public partial class FrmPrincipal : Form
    {
        public FrmPrincipal()
        {
            InitializeComponent();
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            OpenFileDialog Of = new OpenFileDialog();

            Of.InitialDirectory = @"C:\backup\";

            Of.Title = "Busca de Arquivo de Imagem";

            //Of.Filter = "Arquivo texto(*.txt)|*.txt";

            Of.Filter = "Imagem (*.jpg) |*.jpg |bmp (*.bmp)|*.bmp |png (*png)|*.png";

            Of.ShowDialog();

            if (Of.ShowDialog() == DialogResult.Cancel)
                return;
            // MessageBox.Show(Of.FileName);

            pictureBox1.BackgroundImage = Image.FromFile(Of.FileName);


            Of.Dispose();

        }
    }
}
