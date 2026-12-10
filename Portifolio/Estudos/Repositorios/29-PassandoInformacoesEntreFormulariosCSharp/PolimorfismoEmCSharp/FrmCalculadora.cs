using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PassandoInformacoesEntreFormulariosCSharp
{
    public partial class FrmCalculadora : Form
    {
        public FrmCalculadora(string nome) 
        // Construtor do Formulário, que recebe o valor do TextBox do Formulário Principal.
        {
            InitializeComponent();
            lblNome.Text = nome.ToUpper();
        // Atribuindo o valor recebido do TextBox do Formulário Principal, para o Label do Formulário FrmCalculadora.
        }
        
    }
}
