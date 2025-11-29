using Libreria.BST;
using Libreria.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Libreria.Services
{
    public class LibroService
    {
        public BinarySearchTree<int, Libro> Arbol { get; }

        public LibroService()
        {
            Arbol = new BinarySearchTree<int, Libro>();
        }

        public void InsertarLibro(int codigo, string titulo, string autor, decimal precio)
        {
            Arbol.Insert(codigo, new Libro
            {
                Titulo = titulo,
                Autor = autor,
                Precio = precio
            });
        }

        public void EliminarLibro(int codigo)
        {
            Arbol.Delete(codigo);
        }

        public void MostrarInOrden()
        {
            foreach (var n in Arbol.InOrder())
                Console.WriteLine($"{n.Key}: {n.Value}");
        }
    }
}
