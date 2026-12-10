using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MetodosEparametroEmCSharp2
{
    class NomeCompleto
    {
        
        public int solucao(int v1, int v2, string op)
        {
            int res = 0;

            //if (op == "adicao")
            //{

            //    res = v1 + v2;
            //    return res;
            //}

            switch (op)
            {
                case "adicao":
                    res = v1 + v2;
                    break;

                case "subtracao":
                    res = v1 - v2;
                    break;

                case "mult":
                    res = v1 * v2;
                    break;

                case "div":
                    res = v1 / v2;
                    break;

                default:
                    res = 8000;
                    break;
            }

            return res;
        }

    }
}
