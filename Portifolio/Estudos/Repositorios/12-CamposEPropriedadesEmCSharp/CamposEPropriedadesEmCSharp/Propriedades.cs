using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CamposEPropriedadesEmCSharp
{
    class Propriedades
    {

        string _nome;
        string _sobre;

        public string NOME
        {
            set 
            {
                if (value == "leo")
                    _nome = "Este nome não é permitido!";
                else
                    _nome = value;
                
            }

            get 
            {
                return _nome;
            }
        
        }
        public void Mostrar() 
        {
            System.Windows.Forms.MessageBox.Show(_nome);
        }

       
    }
}
