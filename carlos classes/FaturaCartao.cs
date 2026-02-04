using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace carlos_classes
{
    public class FaturaCartao
    {
        public string MesRefeicao { get; set; }
        public float ValorFatura { get; set; }
        public DateOnly DataInicial { get; set; }
        public float ValorPago { get; set; }
        public string Status { get; set; }
    }
}
