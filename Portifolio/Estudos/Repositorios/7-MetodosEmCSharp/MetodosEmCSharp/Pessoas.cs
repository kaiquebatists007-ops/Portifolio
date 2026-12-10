using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MetodosEmCSharp
{
    class Pessoas
    {
        public string nome;
        public int idade;
        public int altura;
        public string nacionalidade;

        //metodo

        public void falar()
        {

            MessageBox.Show("Olá! sou " + nome + " e tenho " + idade + " anos ");
            // MessageBox.Show("Olá! sou a pessoa que você criou");

        }


    }
}
