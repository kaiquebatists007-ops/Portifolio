using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EventosWindowsFormsCSharp
{
    public partial class Principal : Form
    {
        public Principal()
        {
            InitializeComponent();
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            //Veiculos v = new Veiculos(); //Não é possível instanciar uma classe abstrata

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void Principal_Load(object sender, EventArgs e)
        {
            lblNome.Visible = false;
        }

        private void cbNome_CheckedChanged(object sender, EventArgs e)
        {

            if (cbNome.Checked)
            {
                lblNome.Visible = true;
            }
            else if (cbNome.Checked == false)
            { 
                lblNome.Visible = false;
            }
        }

        private void btnOK_Click_1(object sender, EventArgs e)
        {
            lblNome.Text = txtBox.Text; //Texto do label

            lblNome.ForeColor = Color.Black; //Cor da fonte do label

            lblNome.BackColor = Color.DarkRed; //Cor de fundo do label

            lblNome.Size = new Size(200, 50); //Tamanho do label


        }

        private void btnOK_Enter(object sender, EventArgs e)
        {

        }

        private void txtBox_TextChanged(object sender, EventArgs e)
        {
            lblNome.Text = "Eu digitei";  
            button1.Visible = true;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            lblNome.Text = " ";
            txtBox.Text = " ";
        }

        private void txtBox_Leave(object sender, EventArgs e)
        {
            lblNome.Text = "(...)";
        }

        private void panel1_DoubleClick(object sender, EventArgs e)
        {
            lblNome.Text = "Você clicou duas vezes";
        }
    }
}
