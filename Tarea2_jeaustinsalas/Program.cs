using System;

class Program
{
    static void Main(string[] args)
    {
        //Control de Ventas FCF//

        int cantSol = 0;
        int cantSombra = 0;
        int cantPref = 0;

        double acumSol = 0;
        double acumSombra = 0;
        double acumPref = 0;

        string continuar = "s";

        while (continuar == "s")
        {
            Console.WriteLine("\nventa de entradas");

            Console.Write("numero de factura: ");
            string factura = Console.ReadLine();

            Console.Write("cedula: ");
            string cedula = Console.ReadLine();

            Console.Write("nombre del comprador: ");
            string nombre = Console.ReadLine();

            Console.Write("localidad (1-sol norte/sur, 2-sombra este/oeste, 3-preferencial): ");
            int localidad = int.Parse(Console.ReadLine());

            while (localidad < 1 || localidad > 3)
            {
                Console.WriteLine("localidad incorrecta");
                Console.Write("localidad (1-sol norte/sur, 2-sombra este/oeste, 3-preferencial): ");
                localidad = int.Parse(Console.ReadLine());
            }

            Console.Write("cantidad de entradas (maximo 4): ");
            int cantidad = int.Parse(Console.ReadLine());

            while (cantidad < 1 || cantidad > 4)
            {
                Console.WriteLine("solo puede comprar entre 1 y 4 entradas");
                Console.Write("cantidad de entradas (maximo 4): ");
                cantidad = int.Parse(Console.ReadLine());
            }

            string nomLocalidad = "";
            double precio = 0;

            if (localidad == 1)
            {
              
                nomLocalidad = "sol norte/sur";
                precio = 10500;

                cantSol = cantSol + cantidad;
                acumSol = acumSol + (cantidad * precio);
            }
            else if (localidad == 2)
            {
                nomLocalidad = "sombra este/oeste";
                precio = 20500;

                cantSombra = cantSombra + cantidad;
                acumSombra = acumSombra + (cantidad * precio);
            }
            else
            {
                nomLocalidad = "preferencial";
                precio = 25500;

                cantPref = cantPref + cantidad;
                acumPref = acumPref + (cantidad * precio);
            }

            double subtotal = cantidad * precio;
            double cargoServicio = cantidad * 1000;
            double totalPagar = subtotal + cargoServicio;

            Console.WriteLine("\nfactura");
            Console.WriteLine("numero de factura: " + factura);
            Console.WriteLine("cedula: " + cedula);
            Console.WriteLine("nombre comprador: " + nombre);
            Console.WriteLine("localidad: " + nomLocalidad);
            Console.WriteLine("cantidad de entradas: " + cantidad);
            Console.WriteLine("subtotal: " + subtotal);
            Console.WriteLine("cargos por servicio: " + cargoServicio);
            Console.WriteLine("total a pagar: " + totalPagar);

            Console.Write("\ndesea registrar otra venta? (s/n): ");
            continuar = Console.ReadLine();
        }

        Console.WriteLine("\nestadisticas generales");

        Console.WriteLine("cantidad entradas localidad sol norte/sur: " + cantSol);
        Console.WriteLine("acumulado dinero localidad sol norte/sur: " + acumSol);

        Console.WriteLine("cantidad entradas localidad sombra este/oeste: " + cantSombra);
        Console.WriteLine("acumulado dinero localidad sombra este/oeste: " + acumSombra);

        Console.WriteLine("cantidad entradas localidad preferencial: " + cantPref);
        Console.WriteLine("acumulado dinero localidad preferencial: " + acumPref);

        Console.ReadKey();
    }
}
