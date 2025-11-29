using Libreria.BST;
using Libreria.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Libreria.Services
{
    public class TicketService
    {
        public BinarySearchTree<int, Ticket> Arbol { get; }

        public TicketService()
        {
            Arbol = new BinarySearchTree<int, Ticket>();
        }

        public void RegistrarTicket(int numero, string usuario, string categoria, string urgencia)
        {
            Arbol.Insert(numero, new Ticket
            {
                Usuario = usuario,
                Categoria = categoria,
                Urgencia = urgencia
            });
        }

        public void EliminarTicket(int numero)
        {
            Arbol.Delete(numero);
        }
    }
}
