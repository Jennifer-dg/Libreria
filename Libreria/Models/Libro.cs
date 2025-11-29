using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Libreria.Models
{
    public class Libro
    {
        public string Titulo { get; set; }
        public string Autor { get; set; }
        public decimal Precio { get; set; }

        public override string ToString()
            => $"{Titulo} - {Autor} - Q{Precio}";
    }
}
