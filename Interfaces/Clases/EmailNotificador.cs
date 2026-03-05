using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ProyectoInterfaces.Interfaces;

namespace Interfaces.Clases
{
    /// <summary>
    /// DEGM
    /// 05/03/2026
    /// Esta clase EmailNotificador implementa la interfaz INotificable para enviar correos electrónicos como método de notificación.
    /// </summary>
    public class EmailNotificador : INotificable
    {
        public string DireccionEmail { get; }
        public EmailNotificador(string direccionEmail)
        {
            DireccionEmail = direccionEmail ?? string.Empty;
        }
        public void EnviarMensaje(string mensaje)
        {
            Console.WriteLine($"[EMAIL] Para: {DireccionEmail} - Mensaje: {mensaje}");
        }
        public void EnviarConfirmacion()
        {
            Console.WriteLine($"[EMAIL] Confirmación enviada a {DireccionEmail}");
        }
    }
}


