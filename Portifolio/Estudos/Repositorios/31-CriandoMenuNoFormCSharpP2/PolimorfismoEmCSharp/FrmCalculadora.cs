using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CriandoMenuNoFormCSharpP2
{
    public partial class FrmCalculadora : Form
    {
        public FrmCalculadora() 
        // Construtor do Formulário, que recebe o valor do TextBox do Formulário Principal.
        {
            InitializeComponent();
           
        // Atribuindo o valor recebido do TextBox do Formulário Principal, para o Label do Formulário FrmCalculadora.
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
            //Application.Exit(); // Fecha a aplicação inteira, e não apenas o Formulário.
        }
    }
}
