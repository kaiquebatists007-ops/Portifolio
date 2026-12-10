using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ClasseComHeranca
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            //Conducao c = new Conducao();
            Lancha l = new Lancha(); 
            l.cor = "red";
            l.velocidade = "100";
            l.boia = "sim"; 

            Moto m = new Moto();
            
        }
    }
}
