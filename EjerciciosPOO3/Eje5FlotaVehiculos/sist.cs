using EjerciciosPOO3.Eje5FlotaVehiculos;

namespace EjerciciosPOO3.Eje5FlotaVehiculos;

public class sist
{
    public List<Vehiculo> vehiculos {get;set;} = new List<Vehiculo>();

    public void RegistrarVehiculo (Vehiculo vehiculo)
    {
     if (vehiculo.Patente != 0){
            vehiculos.Add(vehiculo);
        }   
    }

    public Estado cambiarEstado(Vehiculo vehiculo)
    {
        if (vehiculo.EstadoVehiculo == Estado.activo){
            return vehiculo.EstadoVehiculo = Estado.mantenimietno;
        }else
        {
            return vehiculo.EstadoVehiculo = Estado.activo;
        }
    }
}