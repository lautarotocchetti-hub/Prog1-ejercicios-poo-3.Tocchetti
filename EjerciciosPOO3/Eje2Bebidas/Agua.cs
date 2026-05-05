using System.Security.AccessControl;

namespace EjerciciosPOO3.Eje2Bebidas;

public class Agua: Bebida
{
    public bool EsConGas {get;set;}

    public Agua (string nombre, decimal precio, bool esConGas) :base(nombre, precio)
    {
        EsConGas = esConGas;
    }
    public override string Preparar()
    {
        if (EsConGas)
        {
            return $"Es agua con gas";
        }
        else
        {
            return $"Es agua sin gas";
        }
    }
}