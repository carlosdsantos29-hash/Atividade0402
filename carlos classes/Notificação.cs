using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace carlos_classes
{
    public class Notificação
    {
        public string Mensagem {  get; set; }
        public DateTime DataHora { get; set; }
        public DateOnly DataFim { get; set; }
        public string Destinatario { get; set; }

    
    }
}
