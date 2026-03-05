using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace ProyectoInterfaces.Interfaces
{ 
    /// <summary>
    /// DEGM
    /// 05/03/2026
    /// Esta es la interfaz INotificable que define el contrato para enviar mensajes de notificación a través de diferentes canales (Email, SMS, etc.).
    /// </summary>
    public interface INotificable
    {
        void EnviarMensaje(string mensaje);


        void EnviarConfirmacion();
    }

}

