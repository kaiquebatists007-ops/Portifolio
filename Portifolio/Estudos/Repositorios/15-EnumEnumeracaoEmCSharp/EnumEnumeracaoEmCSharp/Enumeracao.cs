using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EnumEnumeracaoEmCSharp
{
    class Enumeracao
    {
        //Enumeradores
        public enum meses 
        {
            jan, fev, mar, abr, mai, jun, jul, ago, set, outu, nov, dez
        }

        public enum mov{cima, baixo, esq, dir}

        public void MostrarMes(meses mes)
        {
            MessageBox.Show("O mês selecionado foi: " + mes);
        }

        public void Movimento(mov direcao)
        {
            MessageBox.Show("Movimentou para : " + direcao);
        }


    }
}
