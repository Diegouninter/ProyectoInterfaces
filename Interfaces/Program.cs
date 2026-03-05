using Interfaces.Clases;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ProyectoInterfaces.Interfaces;

namespace Interfaces
{
    internal class Program
    {
        static void Main(string[] args)
        {
            bool salir = false;

            while (!salir)
            {
                MostrarMenu();
                Console.Write("Seleccione una opción (1-3): ");
                string opcion = Console.ReadLine();
                Console.WriteLine(); 

                switch (opcion)
                {
                    case "1":
                        ProcesarEmail();
                        break;
                    case "2":
                        ProcesarSMS();
                        break;
                    case "3":
                        Console.WriteLine("¡Gracias por usar el sistema de notificaciones! Hasta pronto.");
                        salir = true;
                        break;
                    default:
                        Console.WriteLine("Opción inválida. Por favor, intente nuevamente.\n");
                        break;
                }
            }
        }

        static void MostrarMenu()
        {
            Console.WriteLine("====================================");
            Console.WriteLine("         MENÚ DE NOTIFICACIONES     ");
            Console.WriteLine("====================================");
            Console.WriteLine("1) Enviar notificación mail");
            Console.WriteLine("2) Engiar notificación sms");
            Console.WriteLine("3) Salir");
            Console.WriteLine("====================================");
        }

        static void ProcesarEmail()
        {
            Console.Write("Ingrese la dirección de email: ");
            string direccion = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(direccion))
            {
                Console.WriteLine("La dirección de email no puede estar vacía.\n");
                return;
            }

            Console.Write("Ingrese el mensaje a enviar: ");
            string mensaje = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(mensaje))
            {
                Console.WriteLine("El mensaje no puede estar vacío.\n");
                return;
            }

            INotificable notificador = new EmailNotificador(direccion);
            notificador.EnviarMensaje(mensaje);
            notificador.EnviarConfirmacion();

            Console.WriteLine("Operación completada.\n");
        }

        static void ProcesarSMS()
        {
            Console.Write("Ingrese el número de teléfono: ");
            string numero = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(numero))
            {
                Console.WriteLine("El número de teléfono no puede estar vacío.\n");
                return;
            }

            Console.Write("Ingrese el mensaje a enviar: ");
            string mensaje = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(mensaje))
            {
                Console.WriteLine("El mensaje no puede estar vacío.\n");
                return;
            }

            INotificable notificador = new SMSNotificador(numero);
            notificador.EnviarMensaje(mensaje);
            notificador.EnviarConfirmacion();

            Console.WriteLine("Operación completada.\n");
        }
    }
}



