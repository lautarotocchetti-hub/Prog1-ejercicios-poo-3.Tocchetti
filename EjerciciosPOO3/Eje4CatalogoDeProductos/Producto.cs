namespace EjerciciosPOO3.Eje4CatalogoDeProdctos;

public class Producto : Idescribible
{
    public string Nombre{get;set;}
    public decimal Precio {get;set;}
    public string Categoria {get;set;}

    public Producto (string nombre, decimal precio, string categoria)
    {
        Nombre = nombre;
        Precio = precio;
        Categoria = categoria;
    }
    public string Describir(){
       return $"Producto{Nombre} | Categoria: {Categoria} | Precio: ${Precio: f2} ";
    }
}