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
    public partial class Filho : Form
    {
        public Filho(/*Form Pai*/)
        {
            InitializeComponent();

            //this.MdiParent = Pai; // Desta forma o formulário filho será exibido dentro do formulário pai
        }
    }
}
