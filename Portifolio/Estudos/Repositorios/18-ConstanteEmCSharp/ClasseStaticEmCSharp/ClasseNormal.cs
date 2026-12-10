using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ConstanteEmCSharp
{
    class ClasseNormal
    {
        public const string _nome = "V1.0";

        public string Nome
        {
            //set { }
            get { return _nome; }
        }
    }
}
