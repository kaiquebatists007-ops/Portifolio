using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DateTimeEstruturaEmCSharp
{
    public partial class Form1 : Form
    {
        int dtIn = 0;

        public Form1()
        {
            InitializeComponent();
        }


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
    }
}
