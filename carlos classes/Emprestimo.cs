using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace carlos_classes
{
    public class Emprestimo
    {
       public float Valor {  get; set; }
        public DateOnly DataJuros { get; set; }
       public decimal TaxaJuros { get; set; }
        public int Parcelas { get; set; }
        public DateOnly DataContrato { get; set; }

    }
}   
