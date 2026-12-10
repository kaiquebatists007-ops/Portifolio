using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConstrutoresEmCSharp
{
    class Propriedades
    {
        
        string _nome;
        int _idade;

        // Construtores
        public Propriedades(string nome, int idade) 
        {
            _nome = nome;
            _idade = idade;
        }

        // Metodo
        public void Mostrar()
        {
            System.Windows.Forms.MessageBox.Show("Sou " + _nome + " e tenho " + _idade);
        }

    }
}
