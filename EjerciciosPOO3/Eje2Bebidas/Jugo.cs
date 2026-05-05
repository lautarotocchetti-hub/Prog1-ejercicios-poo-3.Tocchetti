namespace EjerciciosPOO3.Eje2Bebidas;

public class Jugo: Bebida
{
    public string Fruta{get;set;}

    public Jugo(string nombre, decimal precio, string fruta) : base(nombre, precio)
    {
        Fruta = fruta;
    }
    public override string Preparar()
    {
        return $"Jugo de {Fruta}";
    }
}