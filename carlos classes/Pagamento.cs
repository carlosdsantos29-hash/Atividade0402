using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace carlos_classes
{
    public class Pagamento
    {
        public float Valor { get; set; }
        public string ValorInvestimetno { get; set; }
        public float ValorInvestido { get; set; }
        public decimal Rendimento { get; set; }
        public DateOnly Prazo { get; set; }

    }
}
