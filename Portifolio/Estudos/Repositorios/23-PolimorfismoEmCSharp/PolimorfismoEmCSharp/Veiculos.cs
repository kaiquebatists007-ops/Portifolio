using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PolimorfismoEmCSharp
{
    abstract class Veiculos //Classe abstrata não pode ser instanciada, pois virou uma superclasse
    {
        public string cor { get; set; }
        public string Modelo { get; set; }

        abstract public void acelerar(); 
        // Método abstrato não tem corpo, pois não é implementado na superclasse, mas sim nas subclasses

    }
}
