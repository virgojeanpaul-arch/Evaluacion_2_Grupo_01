using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ejercicio_Propuesto
{
    internal class Program
    {
        static void Main(string[] args)
        {
            double total_Acumulado = 0;
            string producto_mas_Vendido = "";
            int mayor_Cantidad = 0;
            string producto_mas_Caro = "";
            double mayor_Precio = 0;
            string continuar;

            do
            {
                Console.Write("Ingrese el nombre del producto: ");
                string nombre = Console.ReadLine();

                Console.Write("Ingrese la cantidad comprada: ");
                int cantidad = int.Parse(Console.ReadLine());

                Console.Write("Ingrese el precio unitario (S/): ");
                double precio = double.Parse(Console.ReadLine());

                double subtotal = Calcular_Subtotal(cantidad, precio);
                total_Acumulado += subtotal;

                if (cantidad > mayor_Cantidad)
                {
                    mayor_Cantidad = cantidad;
                    producto_mas_Vendido = nombre;
                }

                if (precio > mayor_Precio)
                {
                    mayor_Precio = precio;
                    producto_mas_Caro = nombre;
                }

                Console.Write("¿Desea ingresar otro producto? (s/n): ");
                continuar = Console.ReadLine().ToUpper();
            } while (continuar == "S");

            double descuento = Calcular_Descuento(total_Acumulado);
            double total_Final = total_Acumulado - descuento;
            double total_Dolares = Convertir_a_Dolares(total_Final);
            Mostrar_Reporte(total_Acumulado, descuento, total_Final, total_Dolares, 
                producto_mas_Vendido, producto_mas_Caro);
        }
        static double Calcular_Subtotal(int cantidad, double precio)
        {
            return cantidad * precio;
        }
        static double Calcular_Descuento(double total)
        {
            if (total >= 500)
            {
                return total * 0.10;
            }
            else if (total >= 200)
            {
                return total * 0.05;
            }
            else
            {
                return 0;
            }
        }
        static double Convertir_a_Dolares(double total)
        {
            return total / 3.50;
        }
        static void Mostrar_Reporte(double total, double descuento, double total_Final, 
            double total_Dolares, string producto_mas_Vendido, string producto_mas_Caro)
        {
            Console.WriteLine("==== RESUMEN DE COMPRA ====");
            Console.WriteLine($"Total antes del descuento: S/.{total:F2}");
            Console.WriteLine($"Total con descuento: S/.{descuento:F2}");
            Console.WriteLine($"Total despues del descuento: S/.{total_Final}");
            Console.WriteLine($"Total en dólares: $ {total_Dolares:F2}");
            Console.WriteLine($"Producto más vendido: {producto_mas_Vendido}");
            Console.WriteLine($"Producto más caro: {producto_mas_Caro}");
            Console.ReadKey();
        }
    }
}
