using Libreria.Services;

class Program
{
    static void Main()
    {
        var libros = new LibroService();

        
        libros.InsertarLibro(50, "A", "Autor1", 100);
        libros.InsertarLibro(15, "B", "Autor2", 80);
        libros.InsertarLibro(80, "C", "Autor3", 120);
        libros.InsertarLibro(15, "Nuevo B", "Autor2", 95); 
        libros.InsertarLibro(40, "D", "Autor4", 110);

        Console.WriteLine("INORDEN LIBROS:");
        libros.MostrarInOrden();

        libros.EliminarLibro(15);

        Console.WriteLine("DESPUÉS DE ELIMINAR 15:");
        libros.MostrarInOrden();


        // Tickets
        var tickets = new TicketService();
        tickets.RegistrarTicket(100, "Ana", "Red", "Alta");
        tickets.RegistrarTicket(75, "Luis", "Software", "Media");
        tickets.RegistrarTicket(75, "Luis", "Software", "Alta"); 
    }
}