using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace carlos_classes
{
    public class Transação
    {
        public float Valor {  get; set; }
        public string Agencia { get; set; }
        public string TipoTransacao { get; set; }
        public DateTime DataHora { get; set; }
        public string Status {get; set; }

    }
}
