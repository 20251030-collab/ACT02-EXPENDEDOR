using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

//Utlice decimal porque hablamos de dinero y int para las existencias.
//puse las existencias en privado para que no se modifiquen directamente
//desde el programa principal.

namespace ACT02_EXPENDEDOR
{
    internal class Producto
    {
        public string Nombre;

        public decimal Precio;

        public int Existencia;

        //creamos nuestro constructor
        public Producto(string nombre, decimal precio, int existencia)
        {
            Nombre = nombre;
            Precio = precio;
            Existencia = existencia;
        }

        //creamos el primer metodo que es para hacer una compra
        public void Comprar(int cantidad)
        {
            if (cantidad <= 0)
            {
                Console.WriteLine("Cantidad no válida");
            }

            else if (cantidad > Existencia)
            {
                Console.WriteLine("No hay suficientes");
            }

            else
            {
                decimal total = cantidad * Precio;

                Existencia = Existencia - cantidad;

                Console.WriteLine("Compra procesada");
                Console.WriteLine("Total a pagar: $" + total);
            }
        }

        //con este metodo abastecemos el inventario
        public void Abastecer(int cantidad)
        {
            if (cantidad > 0)
            {
                Existencia = Existencia + cantidad;

                Console.WriteLine("Inventario listo");
            }

            else
            {
                Console.WriteLine("Cantidad no válida");
            }
        }

        //con esto podemos mostrar los datos de cada producto
        public void MostrarProducto()
        {
            Console.WriteLine(Nombre + " - Precio: $" + Precio + " - Existencias: " + Existencia);
        }
    }
}
