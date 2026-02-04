using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace carlos_classes
{
    public class Cartao
    {
        public string Numero { get; set; }
        public string NumeroCartao { get; set; }
        public TimeOnly Hora { get; set; }
        public DateOnly Validade { get; set; }
        public string CVV { get; set; }

    }
}
