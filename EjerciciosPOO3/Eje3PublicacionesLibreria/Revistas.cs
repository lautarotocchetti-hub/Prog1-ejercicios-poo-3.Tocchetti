namespace EjerciciosPOO3.Eje3PublicacionesLibreria;

public enum Periodicidad{
    Mensual,
    Quincenal,
    Semanal,
}
public class Revista : Publicacion
{
    public int NumeEdicion{get;set;}
    public Periodicidad Periodicidad {get;set;}


public Revista(string titulo,decimal precio,int anio, int numEdicion, Periodicidad periodicidad) : base(titulo, precio, anio)
    {
        NumeEdicion = numEdicion;
        Periodicidad = periodicidad;
    }

    public override string Describir()
    {
        return ($"Revista: {Titulo}, Precio: {Precio}, Año: {Anio}, Edición: {NumeEdicion}, Periodicidad: {Periodicidad}");
    }
}
