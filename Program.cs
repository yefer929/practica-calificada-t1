using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ejercicio_PCT1
{
    internal class Program
    {
        static void Main(string[] args)
  
            {
                // --- Declaración de variables ---
                string nombreProducto, info_descuento = "";
                decimal precioBase, descuento = 0, precioConDescuento, igv, precioFinal;
                int tipoCliente;

                Console.WriteLine("--- Sistema de Facturación ---");

                Console.WriteLine("Ingrese el nombre del producto: ");
                nombreProducto = Console.ReadLine();

                Console.WriteLine("Ingrese el precio base del producto: ");
                precioBase = decimal.Parse(Console.ReadLine());

                Console.WriteLine("Ingrese el tipo de cliente (1=Frecuente, 2=Nuevo, 3=Corporativo): ");
                tipoCliente = int.Parse(Console.ReadLine());

                // --- Condicional múltiple con switch ---
                switch (tipoCliente)
                {
                    case 1: // Cliente frecuente
                        descuento = 0.10m;
                        info_descuento = "10%";
                        break;

                    case 2: // Cliente nuevo
                        descuento = 0.00m;
                        info_descuento = "0%";
                        break;

                    case 3: // Cliente corporativo
                        descuento = 0.15m;
                        info_descuento = "15%";
                        break;

                    default: // Ninguno de los anteriores
                        Console.WriteLine("Error: tipo de cliente no válido");
                        return;
                }

                // --- Cálculos ---
                precioConDescuento = precioBase - (precioBase * descuento);
                igv = precioConDescuento * 0.18m;
                precioFinal = precioConDescuento + igv;

                // --- Resumen ---
                Console.WriteLine("\n Resumen de Compra ");
                Console.WriteLine("Producto: " + nombreProducto);
                Console.WriteLine("Precio base: S/ " + precioBase.ToString("F2"));
                Console.WriteLine("Descuento aplicado: " + info_descuento);
                Console.WriteLine("Precio con descuento: S/ " + precioConDescuento.ToString("F2"));
                Console.WriteLine("IGV (18%): S/ " + igv.ToString("F2"));
                Console.WriteLine("Precio final: S/ " + precioFinal.ToString("F2"));
            }
        }
    }

