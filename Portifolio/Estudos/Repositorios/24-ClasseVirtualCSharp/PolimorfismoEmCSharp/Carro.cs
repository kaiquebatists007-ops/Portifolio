using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClasseVirtualCSharp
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

        public override void buzinar() // Override, pois o método buzinar é virtual e pode ser sobrescrito na subclasse
        {
            System.Windows.Forms.MessageBox.Show("O carro buzinou "); // Sobrescrevendo o método buzinar da classe base (Veiculos)
        }
    }   
}
