namespace EjerciciosPOO3.Eje2Bebidas;

public class Cafe : Bebida
{
    public bool TieneLeche{get;set;}

    public Cafe(string nombre, decimal precio, bool tieneLeche): base(nombre, precio)
    {
        TieneLeche = tieneLeche;
    }
    public override string Preparar()
    {
        if (TieneLeche)
        {
            return $"Cafe con leche";
        }
        else
        {
            return $"Cafe sin leche";
        }
    }

}