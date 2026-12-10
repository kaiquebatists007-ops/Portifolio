using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PassandoInformacoesEntreFormulariosCSharp
{
    abstract class Veiculos //Classe abstrata não pode ser instanciada, pois virou uma superclasse
    {
        public string cor { get; set; }
        public string Modelo { get; set; }

        abstract public void acelerar();
        // Método abstrato não tem corpo, pois não é implementado na superclasse, mas sim nas subclasses

        // Metodo Virtual

        public virtual void buzinar() // Método virtual tem corpo, mas pode ser sobrescrito na subclasse
        {
            System.Windows.Forms.MessageBox.Show("Buzinou"); // Base
        }


    }
}
