using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace carlos_classes
{
    public class Extrato
    {
        public DateOnly DataInicio { get; set; }
        public DateOnly DataFim { get; set; }
        public List<string> ListaTransacoes { get; set; }
        public float SaldoAnterior { get; set; }
        public float SaldoAtual { get; set;  }

    }
}
