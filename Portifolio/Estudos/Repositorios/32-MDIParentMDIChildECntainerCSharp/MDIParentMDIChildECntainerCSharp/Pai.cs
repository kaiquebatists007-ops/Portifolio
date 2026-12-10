using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MDIParentMDIChildECntainerCSharp
{
    public partial class Pai : Form
    {
        public Pai()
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
    }
}
// DateTimeEstruturaEmCSharp