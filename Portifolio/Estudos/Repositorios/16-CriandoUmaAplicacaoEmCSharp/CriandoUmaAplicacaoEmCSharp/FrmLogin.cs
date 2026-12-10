using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CriandoUmaAplicacaoEmCSharp
{
    public partial class FrmLogin : Form
    {
        public FrmLogin()
        {
            InitializeComponent();
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            if (txtNome.Text.Trim() == "") // Trim evita o usuario digita espaço
            {
                MessageBox.Show("Digite um nome");
                return; 
            }
            if (txtSenha.Text != "123")
            {
                MessageBox.Show("Digite a senha");
                return;
            }

            Program.usuario = txtNome.Text;

            FrmPrincipal frm = new FrmPrincipal();
            frm.ShowDialog();

            this.Close(); // Fecha a tela apos abrir a proxima
        }
    }
}
