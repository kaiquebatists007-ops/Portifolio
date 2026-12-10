using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PassandoInformacoesEntreFormulariosCSharp
{
    class Moto : Veiculos 

        //Herança, pois a classe Moto herda da classe Veiculos, mas não é possível instanciar a 
        //classe Veiculos, pois ela é abstrata
    {
        public string corrente { get; set; }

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
            System.Windows.Forms.MessageBox.Show("A moto acelerou a 200k/h");
        }

        public override void buzinar() // Override, pois o método buzinar é virtual e pode ser sobrescrito na subclasse
        {
            base.buzinar(); // Chama o método buzinar da classe base (Veiculos) 
        }


    }
}
