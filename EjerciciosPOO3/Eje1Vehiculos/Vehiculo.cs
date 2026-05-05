using System.Runtime.InteropServices.Marshalling;

namespace EjerciciosPOO3.Eje1Vehiculos;

public class Vehiculo
{
    public string Marca{get;set;}
    public string Modelo {get;set;}

    public int Anio{get;set;}

    public Vehiculo (string marca, string modelo, int anio)
    {
        if (anio < 1900)
        {
            throw new ArgumentException("El año no puede ser menor a 1900");

        }
        Marca = marca;
        Modelo = modelo;
        Anio = anio;
    }
    public virtual string Describir()
    {
        return $"{Marca} {Modelo} ({Anio})";
    }
}