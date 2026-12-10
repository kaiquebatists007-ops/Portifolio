using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClassPartialEmCSharp
{
    partial class ClasseNormal
    {
        //metodos

        public void Mostrar() 
        {
            System.Windows.Forms.MessageBox.Show(Nome + " " + Sobre);
        }

    }
}
   