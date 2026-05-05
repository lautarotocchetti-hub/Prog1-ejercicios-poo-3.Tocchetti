namespace EjerciciosPOO3.Eje3PublicacionesLibreria;

public class Libro : Publicacion
{
    public string Autor{get;set;}
    public int NumPaginas {get;set;}

    public Libro(string titulo, decimal precio, int anio, string autor, int numPaginas): base(titulo, precio, anio)
    {
        Autor = autor;
        NumPaginas =numPaginas;
    }
    public override string Describir()
    {
        return $"Titutlo: {Titulo} | Precio: {Precio} | Año de publicacion: {Anio} | Autor:  {Autor} | Numeros de paginas: {NumPaginas} ";
    }
}