class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Seleccione un personaje:");
        Console.WriteLine("1. Guerrero");
        Console.WriteLine("2. Mago");
        Console.WriteLine("3. Arquero");

        string opcion = Console.ReadLine();
        string tipo = "";

        switch (opcion)
        {
            case "1":
                tipo = "guerrero";
                break;
            case "2":
                tipo = "mago";
                break;
            case "3":
                tipo = "arquero";
                break;
            default:
                Console.WriteLine("Opción inválida");
                return;
        }

        Personaje personaje = PersonajeFactory.CrearPersonaje(tipo);
        personaje.Atacar();

        Console.ReadKey();
    }
}
