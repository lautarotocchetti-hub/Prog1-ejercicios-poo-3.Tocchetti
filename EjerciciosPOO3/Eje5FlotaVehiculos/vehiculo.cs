namespace EjerciciosPOO3.Eje5FlotaVehiculos;
public enum Estado
{
    mantenimietno,
    activo,
}
public class Vehiculo
{
    public int Patente {get;set;}
    public int AñoFabricacion {get;set;}
    public Estado EstadoVehiculo{get;set;}

    public Vehiculo(int patente, int añoFabricacion, Estado estado)
    {
        Patente = patente;
        AñoFabricacion = añoFabricacion;
        EstadoVehiculo = estado;
    }

}