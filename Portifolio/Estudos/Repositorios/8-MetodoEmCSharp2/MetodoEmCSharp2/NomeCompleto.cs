using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MetodoEmCSharp2
{
    class NomeCompleto
    {

        public string nome;
        public string sobreNome;
        public void NomeInteiro()
        {
            MessageBox.Show(Resposta());
        }

        private string Resposta()
        {
            string completo = nome + " " + sobreNome;
            return completo;
        }

    }
}
