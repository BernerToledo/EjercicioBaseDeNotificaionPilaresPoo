using System;
using System.Collections.Generic;

namespace PilaresPOO
{
    public class Notificacion
    {
        public virtual void Enviar()
        {
            Console.WriteLine("Enviando notificación genérica...");
        }
    }

    public class NotificacionEmail : Notificacion
    {
        public override void Enviar()
        {
            Console.WriteLine("Enviando correo electrónico...");
        }
    }

    public class NotificacionSMS : Notificacion
    {
        public override void Enviar()
        {
            Console.WriteLine("Enviando SMS...");
        }
    }

    public class NotificacionPush : Notificacion
    {
        public override void Enviar()
        {
            Console.WriteLine("Enviando notificación push...");
        }
    }

    public abstract class ComandoVoz
    {
        public abstract void Ejecutar();
    }

    public class EncenderLuces : ComandoVoz
    {
        public override void Ejecutar()
        {
            Console.WriteLine("Luces encendidas.");
        }
    }

    public class ReproducirMusica : ComandoVoz
    {
        public override void Ejecutar()
        {
            Console.WriteLine("Reproduciendo música.");
        }
    }

    public class MostrarClima : ComandoVoz
    {
        public override void Ejecutar()
        {
            Console.WriteLine("El clima actual es soleado con 25°C.");
        }
    }

    public static class AsistenteVoz
    {
        public static void EjecutarComandos(List<ComandoVoz> comandos)
        {
            foreach (var comando in comandos)
            {
                comando.Ejecutar();
            }
        }
    }

    public class Pago
    {
        public virtual void ProcesarPago()
        {
            Console.WriteLine("Procesando pago genérico...");
        }
    }

    public class PagoConTarjeta : Pago
    {
        public override void ProcesarPago()
        {
            Console.WriteLine("Procesando pago con tarjeta...");
        }
    }

    public class PagoConEfectivo : Pago
    {
        public override void ProcesarPago()
        {
            Console.WriteLine("Recibiendo efectivo...");
        }
    }

    public class PagoConTransferencia : Pago
    {
        public override void ProcesarPago()
        {
            Console.WriteLine("Iniciando transferencia bancaria...");
        }
    }

    public class CajaRegistradora
    {
        public void ProcesarPagos(List<Pago> pagos)
        {
            foreach (var pago in pagos)
            {
                pago.ProcesarPago();
            }
        }
    }

    class Program
    {
        static void Main()
        {
            var notificaciones = new List<Notificacion>
            {
                new NotificacionEmail(),
                new NotificacionSMS(),
                new NotificacionPush()
            };
            foreach (var n in notificaciones)
            {
                n.Enviar();
            }

            var comandos = new List<ComandoVoz>
            {
                new EncenderLuces(),
                new ReproducirMusica(),
                new MostrarClima()
            };
            AsistenteVoz.EjecutarComandos(comandos);

            var pagos = new List<Pago>
            {
                new PagoConTarjeta(),
                new PagoConEfectivo(),
                new PagoConTransferencia()
            };
            var caja = new CajaRegistradora();
            caja.ProcesarPagos(pagos);

            Console.ReadKey();
        }
    }
}
