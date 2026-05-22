namespace ACT02_EXPENDEDOR
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Producto pro1 = new Producto("Jugo", 20, 10);
            Producto pro2 = new Producto("Doritos", 18, 15);
            Producto pro3 = new Producto("Donas", 15, 20);
            Producto pro4 = new Producto("Cacahuates", 12, 25);

            int opcion = 0;

            // creamos el menu que se va a estar mostrando
            while (opcion != 3)
            {
                Console.Clear();

                Console.WriteLine("MAQUINA EXPENDEDORA");
                Console.WriteLine();

                Console.Write("1. ");
                pro1.MostrarProducto();

                Console.Write("2. ");
                pro2.MostrarProducto();

                Console.Write("3. ");
                pro3.MostrarProducto();

                Console.Write("4. ");
                pro4.MostrarProducto();

                Console.WriteLine();
                Console.WriteLine("1. Comprar");
                Console.WriteLine("2. Abastecer");
                Console.WriteLine("3. Salir");
                Console.WriteLine();

                Console.Write("Seleccione una opción: ");
                opcion = Convert.ToInt32(Console.ReadLine());

                // con esta condicion podemos comprar si se elije 1
                if (opcion == 1)
                {
                    Console.WriteLine();

                    Console.Write("Seleccione producto: ");
                    int seleccion = Convert.ToInt32(Console.ReadLine());

                    Console.Write("Cantidad: ");
                    int cantidad = Convert.ToInt32(Console.ReadLine());

                    Console.WriteLine();

                    if (seleccion == 1)
                    {
                        pro1.Comprar(cantidad);
                    }

                    else if (seleccion == 2)
                    {
                        pro2.Comprar(cantidad);
                    }

                    else if (seleccion == 3)
                    {
                        pro3.Comprar(cantidad);
                    }

                    else if (seleccion == 4)
                    {
                        pro4.Comprar(cantidad);
                    }

                    else
                    {
                        Console.WriteLine("no existe");
                    }
                }

                //esta parte nos sirve para abastecer la maquina
                else if (opcion == 2)
                {
                    Console.WriteLine();

                    Console.Write("Seleccione producto: ");
                    int seleccion = Convert.ToInt32(Console.ReadLine());

                    Console.Write("Cantidad a agregar: ");
                    int cantidad = Convert.ToInt32(Console.ReadLine());

                    Console.WriteLine();

                    if (seleccion == 1)
                    {
                        pro1.Abastecer(cantidad);
                    }

                    else if (seleccion == 2)
                    {
                        pro2.Abastecer(cantidad);
                    }

                    else if (seleccion == 3)
                    {
                        pro3.Abastecer(cantidad);
                    }

                    else if (seleccion == 4)
                    {
                        pro4.Abastecer(cantidad);
                    }

                    else
                    {
                        Console.WriteLine("no existe");
                    }
                }

                //opcion de salida
                else if (opcion == 3)
                {
                    Console.WriteLine("Fin de Programa");
                }

                else
                {
                    Console.WriteLine("no existe");
                }

                Console.WriteLine("Presione para continuar...");
                Console.ReadKey();
            }
        }
    }
}
