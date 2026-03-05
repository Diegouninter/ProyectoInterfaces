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
    /// Esta clase SMSNotificador implementa la interfaz INotificable para enviar mensajes de texto (SMS) como método de notificación.
    /// </summary>
    internal class SMSNotificador : INotificable
    {
        public string NumeroTelefono { get; }
        public SMSNotificador(string numeroTelefono)
        {
            NumeroTelefono = numeroTelefono ?? string.Empty;
        }
        public void EnviarMensaje(string mensaje)
        {
            Console.WriteLine($"[SMS] Para: {NumeroTelefono} - Mensaje: {mensaje}");
        }
        public void EnviarConfirmacion()
        {
            Console.WriteLine($"[SMS] Confirmación enviada a {NumeroTelefono}");
        }
    }
}
