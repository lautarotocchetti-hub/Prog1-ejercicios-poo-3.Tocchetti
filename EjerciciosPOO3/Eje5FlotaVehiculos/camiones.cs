namespace EjerciciosPOO3.Eje5FlotaVehiculos;

public class camiones: Vehiculo
{
    public int CapacidadCarga {get;set;} 

    public camiones (int patente, int añoFabricacion, Estado estado, int capacidadCarga): base(patente, añoFabricacion, estado)
    {
        CapacidadCarga = capacidadCarga;
    } 
}