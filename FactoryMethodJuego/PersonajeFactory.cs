public class PersonajeFactory
{
    public static Personaje CrearPersonaje(string tipo)
    {
        switch (tipo.ToLower())
        {
            case "guerrero":
                return new Guerrero();
            case "mago":
                return new Mago();
            case "arquero":
                return new Arquero();
            default:
                throw new ArgumentException("Tipo no válido");
        }
    }
}