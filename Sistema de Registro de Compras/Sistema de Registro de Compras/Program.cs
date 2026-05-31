using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sistema_de_Registro_de_Compras
{
    internal class Program
    {
        static double tipoCAmbio = 3.50;
        static double CalcularSubtotal(int cantidad, double precio)
        {
            return cantidad * precio;
        }
        static double CalcularDescuento(double total)
        {
            if (total >= 500)
                return total * 0.10;
            else if (total >= 200)
                return total * 0.05;
            else
                return 0;
        }
        static double ConvertirDolares(double totalsoles)
        {
            return totalsoles / tipoCAmbio;
        }
        static void Main(string[] args)
        {
            string nombreProducto;
            string productoMasVendido="";
            string productoMasCaro="";
            int cantidad, mayorCantidad = 0;
            double precioUnitario, precioMasAlto = 0;
            double subtotalProducto, totalAcumulado = 0;
            string respuesta;

            Console.WriteLine(" ==== SISTEMA DE REGISTRO DE COMPRAS ====");
            do
            {
                Console.Write("\nIngrese nombre del producto: ");
                nombreProducto = Console.ReadLine();

                Console.Write("Ingrese cantidad: ");
                cantidad = int.Parse(Console.ReadLine());

                Console.Write("Ingrese precio unitario: ");
                precioUnitario = double.Parse(Console.ReadLine());

                subtotalProducto = CalcularSubtotal(cantidad, precioUnitario);
                totalAcumulado += subtotalProducto;

                if (cantidad > mayorCantidad)
                {
                    mayorCantidad = cantidad;
                    productoMasVendido = nombreProducto;
                }
                if (precioUnitario > precioMasAlto)
                {
                    precioMasAlto = precioUnitario;
                    productoMasCaro = nombreProducto;
                }

                Console.Write("\n¿Desea registrar otro producto? (S/N): ");
                respuesta = Console.ReadLine().ToUpper();
            } while (respuesta == "S");

            double descuento = CalcularDescuento(totalAcumulado);
            double totalFinal = totalAcumulado - descuento;
            double totalDolares=ConvertirDolares(totalFinal);

            Console.WriteLine("\n === RESUMEN DE COMPRA === ");
            Console.WriteLine($"Total antes del descuento: S/ {totalAcumulado:F2}");
            Console.WriteLine($"Descuento aplicado: S/ {descuento:F2}");
            Console.WriteLine($"Total final en soles: S/ {totalFinal:F2}");
            Console.WriteLine($"Total final en dólares: $ {totalDolares:F2}");
            Console.WriteLine($"\nProducto más vendido: {productoMasVendido}");
            Console.WriteLine($"Producto más caro: {productoMasCaro}");
            Console.WriteLine("\nGracias por utilizar el sistema.");
            Console.ReadLine();
        }
    }
}