using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PolimorfismoEmCSharp
{
    class Carro : Veiculos
    {
        public string Radiador { get; set; }

        // Metodo
        /*
        public void acelerar() 
        // Não se pode fazer dessa forma, pois o método acelerar é abstrato e deve conter override.
        {
            System.Windows.Forms.MessageBox.Show("Acelerando o carro");
        }
        */

        public override void acelerar() // Override, pois o método acelerar é abstrato e deve ser implementado na subclasse
        {
            System.Windows.Forms.MessageBox.Show("O carro acelerou a 120k/h");
        }
    }   
}
