namespace EjerciciosPOO3.Eje5FlotaVehiculos;

public class furgoneta : Vehiculo
{
    public int Volumencarga {get;set;}

public furgoneta(int patente, int añoFabricacion, Estado estado, int volumencarga): base(patente, añoFabricacion, estado)
    {
        Volumencarga=volumencarga;
    }
}