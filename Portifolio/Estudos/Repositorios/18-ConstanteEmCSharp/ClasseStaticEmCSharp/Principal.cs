using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ConstanteEmCSharp
{
    
   public partial class Principal : Form
   {

        const string Nome = "Versão do Sistema v1.0";
        public Principal()
        {
            InitializeComponent();
        }
        private void Principal_Load(object sender, EventArgs e)
        {
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            //ClasseNormal cn = new ClasseNormal();
       


            MessageBox.Show(ClasseEstatica.Nome);
        }
       

      
    }
}
