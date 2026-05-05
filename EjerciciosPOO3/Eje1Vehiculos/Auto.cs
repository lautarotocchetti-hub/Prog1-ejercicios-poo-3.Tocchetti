
namespace EjerciciosPOO3.Eje1Vehiculos;

public class Auto : Vehiculo
{
    public int Puertas{get;set;}

    public Auto (string marca, string modelo, int anio, int puertas) : base (marca, modelo, anio){
        Puertas = puertas;
}
    public override string Describir()
    {
        return base.Describir() +  $" {Puertas} puertas";
    }
}