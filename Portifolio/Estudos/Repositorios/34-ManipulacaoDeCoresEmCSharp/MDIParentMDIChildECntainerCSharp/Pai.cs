using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ManipulacaoDeCoresEmCSharp
{ 
    public partial class Form1 : Form
    {

        Color cor = Color.Black; // Variável para armazenar a cor selecionada
        int dtIn = 0;

        public Form1()
        {
            InitializeComponent();
        }

    
        /////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
       
        private void filhoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Filho f = new Filho(/*this*/);
            f.MdiParent = this; // Desta forma o formulário filho será exibido dentro do formulário pai
                                //f.ShowDialog();   // Ele não pode ser ShowDialog, pois o formulário pai ficaria bloqueado e não permitiria abrir outros filhos.
            f.Show(); // Desta forma o formulário filho será exibido dentro do formulário pai
        }

        private void Pai_Load(object sender, EventArgs e)
        {
            lblAtual.Text = DateTime.Now.ToString(); // Exibe a data e hora atual no formato dd/MM/yyyy HH:mm:ss
            dtIn++; // Incrementa o valor do dia do ano em 1
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            int d = int.Parse(txtd.Text); // Obtém o valor do dia digitado pelo usuário
            int m = int.Parse(txtm.Text); // Obtém o valor do dia digitado pelo usuário
            int a = int.Parse(txta.Text); // Obtém o valor do dia digitado pelo usuário

            //lblData.Text = DateTime.Today.ToString("yyyy"); // Exibe a data atual no formato dd/MM/yyyy
            DateTime dt = new DateTime( a, m, d);

            //DateTime dt = new DateTime(2001, 09, 25);
            //dtIn = dt.DayOfYear; // Obtém o dia do ano da data especificada (25 de setembro de 2001)
           

            lblData.Text = dt.DayOfYear.ToString(); // Exibe o dia do ano da data especificada (25 de setembro de 2001)

            //lblData.Text = dt.DayOfYear

            //lblData.Text = dt.ToString("dd/MM/yyyy"); // Exibe a data atual no formato dd/MM/yyyy

        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            lblAtual.Text = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss"); // Exibe a data e hora atual no formato dd/MM/yyyy HH:mm:ss
        }





        ///////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////


        private void btnOK1_Click(object sender, EventArgs e)
        {
            //retangulo.BackColor = Color.Red; // Altera a cor de fundo do retângulo para vermelho

            //retangulo.BackColor = Color.FromArgb(0, 255, 0); // Altera a cor de fundo do retângulo para verde usando o método FromArgb

            panel1.BackColor = Color.FromArgb(150,55,65);

        }

        private void Exibir()
        {
            retangulo.BackColor = cor; // Altera a cor de fundo do retângulo para a cor selecionada

            cor = Color.FromArgb(trackBar1.Value,trackBar2.Value, trackBar3.Value); 
            // Altera a cor de fundo do retângulo para a cor selecionada usando o método FromArgb com os valores dos trackBars

            label4.Text = "RGB(" + trackBar1.Value + ", " + trackBar2.Value + ", " + trackBar3.Value + ")";
        }

        private void trackBar1_Scroll(object sender, EventArgs e)
        {
            label1.Text = trackBar1.Value.ToString(); // Exibe o valor do trackBar1 no label1
            Exibir(); // Chama o método Exibir para atualizar a cor do retângulo
        }

        private void trackBar2_Scroll(object sender, EventArgs e)
        {
            label2.Text = trackBar2.Value.ToString(); // Exibe o valor do trackBar2 no label2
            Exibir(); // Chama o método Exibir para atualizar a cor do retângulo
        }   
      
        private void trackBar3_Scroll(object sender, EventArgs e)
        {
            label3.Text = trackBar3.Value.ToString(); // Exibe o valor do trackBar3 no label3
            Exibir();
        }
    }
}
