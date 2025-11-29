using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Libreria.Models
{
    public class Ticket
    {
        public string Usuario { get; set; }
        public string Categoria { get; set; }
        public string Urgencia { get; set; }

        public override string ToString()
            => $"{Usuario} - {Categoria} - {Urgencia}";
    }
}
