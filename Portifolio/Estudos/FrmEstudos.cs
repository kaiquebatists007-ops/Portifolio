using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;

namespace Portifolio
{
    public partial class FrmEstudos : Form
    {
        public FrmEstudos()
        {
            InitializeComponent();
        }

        private void btnExecutar_Click(object sender, EventArgs e)
        {
            if (cbConteudo.SelectedItem == null)
            {
                MessageBox.Show("Selecione um conteúdo antes de executar.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

        }
    }
}
