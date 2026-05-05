namespace EjerciciosPOO3.Eje4CatalogoDeProdctos;

public class Servicio: Idescribible
{
    public string Nombre {get;set;}
    public decimal PrecioHora{get;set;}
    public int DuracionHora {get;set;}

    public Servicio( string nombre, decimal precioHora, int duracionHora)
    {
        Nombre = nombre;
        PrecioHora = precioHora;
        DuracionHora = duracionHora;
    }
    public string Describir()
    {
        return ( $"Servicio {Nombre} | Duracion: {DuracionHora}| Total: ${PrecioHora * DuracionHora: f2}");
    }
}
