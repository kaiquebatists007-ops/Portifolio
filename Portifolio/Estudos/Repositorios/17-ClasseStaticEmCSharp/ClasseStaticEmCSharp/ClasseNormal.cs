using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ClasseStaticEmCSharp
{
    internal class ClasseNormal
    {

        public string Nome { set; get; }

        public void MostraNome()
        {

            MessageBox.Show(Nome);
        
        }

    }
}
