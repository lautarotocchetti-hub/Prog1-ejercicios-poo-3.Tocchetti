using EjerciciosPOO3.Eje1Vehiculos;
using EjerciciosPOO3.Eje2Bebidas;
using EjerciciosPOO3.Eje3PublicacionesLibreria;
using EjerciciosPOO3.Eje4CatalogoDeProdctos;
using System.Linq;
using System.Runtime.CompilerServices;

class Program{
    static void Main(string[] args)
    {
        Console.WriteLine("Ingrese el num de ejercicio que desea ejecutar:");
        int num = int.Parse(Console.ReadLine());
        switch (num)
        {
            case 1: 
                Eje1Vehiculos();
                break;
            case 2: 
                Eje2Bebidas();
                break;
            case 3: 
                Eje3PublicacionesLibreria();
                break;
            case 4: 
                Eje4CatalogoDeProdctos();
                break;
            default:
                Console.WriteLine("Opcion no valida");
                break;
        }
        static void Eje1Vehiculos()
        {
            List<Vehiculo> vehiculos = new List<Vehiculo>();
            int canAutos = 0;
            int canMotos = 0;

            while (canAutos < 2 || canMotos < 2){

                Console.WriteLine("Ingrese el tipo de vehiculo: ");    
                Console.WriteLine("1: Auto");
                Console.WriteLine("2: Moto");
                int tipo = int.Parse(Console.ReadLine());
                if (tipo == 1)
                {
                    Console.WriteLine("Ingrese Las caracteristicas del auto");
                    Console.WriteLine("Marca:");
                    string marcaAuto = Console.ReadLine();
                    Console.WriteLine("Modelo:");
                    string modelAuto = Console.ReadLine();
                    Console.WriteLine("Año: ");
                    int añoDelAuto = int.Parse(Console.ReadLine());
                    Console.WriteLine("Cantidad de puertas: ");
                    int canPuertasAuto = int.Parse(Console.ReadLine());
                    
                    try
                    {
                        vehiculos.Add(new Auto(marcaAuto,modelAuto,añoDelAuto,canPuertasAuto));
                        canAutos++;
                    }catch(ArgumentException ex)
                    {
                        Console.WriteLine($"\nError: {ex.Message}");
                    }

                }else
                {
                    Console.WriteLine("Ingrese las caracteristicas de la moto");
                    Console.WriteLine("Marca: ");
                    string marcaMoto = Console.ReadLine();
                    Console.WriteLine("Modelo: ");
                    string modelMoto = Console.ReadLine();
                    Console.WriteLine("Año: ");
                    int añoMoto = int.Parse(Console.ReadLine());
                    Console.WriteLine("1 Si tiene Sidecar | 2 Si no lo tiene");
                    int tieneSidecar = int.Parse(Console.ReadLine());
                    bool sidecar;
                        if (tieneSidecar == 1)
                            {
                                sidecar = true;
                            }
                        else
                            {
                                sidecar = false;
                            }
                    try
                    {
                        vehiculos.Add (new Moto (marcaMoto,modelMoto,añoMoto,sidecar));
                        canMotos++;
                    }
                    catch(ArgumentException ex)
                    {
                        Console.WriteLine($"\nErro: {ex.Message}");
                    }
                }
            }

            foreach (var v in vehiculos)
            {
                Console.WriteLine(v.Describir());
            }
        }

        static void Eje2Bebidas()
        {
            List<Bebida> bebidas = new List<Bebida>();
            try
            {
                bebidas.Add(new Agua ("Natura", 1500, true ));
                bebidas.Add(new Jugo("Levite", 3000, "Pomelo"));
                bebidas.Add(new Cafe ("Capuccino", 5000, false));
                
                // sin precio
                bebidas.Add(new Cafe("Latte",0,true));
            }
            catch(ArgumentException ex)
            {
                Console.WriteLine($"\nError: {ex.Message}");
            }

            foreach (var v in bebidas)
            {
                Console.WriteLine(v.Preparar());
                Console.WriteLine(v.MostrarPrecio());
                Console.WriteLine("");
            }
        }
        static void Eje3PublicacionesLibreria()
        {
            List<Publicacion> publicaciones = new List<Publicacion>();

            try
            {
                publicaciones.Add(new Libro("Harry Potter",50000,2000,"J.k",300));
                publicaciones.Add(new Revista("NomRevista",15000,2025,50,Periodicidad.Quincenal));
                // Precio negativo
                publicaciones.Add(new Libro("Maze runner",-2000, 1900,"H.D",355));

            }
            catch(ArgumentException ex)
            {
                Console.WriteLine($"\nError: {ex.Message}");
            }     

           for (int i = 0; i < publicaciones.Count; i++)
            {
                Console.WriteLine($"{i} - {publicaciones[i].Titulo}");
            }

            Console.Write("Ingrese el número de la publicación que desea describir: ");
            int opcion = int.Parse(Console.ReadLine());

            if (opcion >= 0 && opcion < publicaciones.Count)
            {
                Console.WriteLine(publicaciones[opcion].Describir());
            }
            else
            {
                Console.WriteLine("Opción inválida.");
            }

            List<Publicacion> publicacionesOrdenadas = publicaciones.OrderBy(v => v.Precio).ToList();

            foreach (var i in publicacionesOrdenadas)
            {
                Console.WriteLine(i.Describir());
            }
                Console.WriteLine("");
                var libros = publicaciones.OfType<Libro>();

                foreach (var l in libros)
                {
                    Console.WriteLine(l.Describir());
                }
        }
        static void Eje4CatalogoDeProdctos()
        {
            List<Idescribible> describibles = new List<Idescribible>();

            describibles.Add(new Producto("Mouse", 1200m, "Electrónica"));
            describibles.Add(new Producto("Libreta", 250m, "Papelería"));
            describibles.Add(new Servicio("Instalación PC", 350m, 2));
            describibles.Add(new Servicio("Asesoría técnica", 200m, 3));

            Console.WriteLine("Listado completo:");
            foreach (var item in describibles)
            {
                Console.WriteLine(item.Describir());
            }

            Console.WriteLine();
            Console.WriteLine("Elementos con costo total mayor a $500:");
            
             var mayores500 = describibles.Where(item => 
             
             item is Producto p ? p.Precio > 500:
             item is Servicio s && s.PrecioHora * s.DuracionHora > 500
             ).ToList();

            foreach (var item in mayores500)
            {
             Console.WriteLine(item.Describir());   
            }

        }
    }   
}
