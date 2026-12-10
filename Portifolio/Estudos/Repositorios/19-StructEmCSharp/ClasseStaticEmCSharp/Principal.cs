using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace StructEmCSharp
{
    
   public partial class Principal : Form
   {

        struct EstruturaPessoa
        {

            public string Nome;
            public string Sobre;
        
        }
        public Principal()
        {
            InitializeComponent();
        }
        private void Principal_Load(object sender, EventArgs e)
        {
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            EstruturaPessoa ep = new EstruturaPessoa()
            //ep.Nome = "Alex";
            //ep.Sobre = "Rodrigue";
            {

                Nome = "Alex",
                Sobre = "Rodrigue"

            };

            MessageBox.Show("Sou " + ep.Nome + " " + ep.Sobre);
        }
       

      
    }
}
