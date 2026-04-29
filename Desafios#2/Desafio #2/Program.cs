interface Inotificable
{
    void Notificar();
}
class NotificacionEmail: Inotificable
{
    public string DireccionCorreo;
        public NotificacionEmail (string correo)
    {
        DireccionCorreo = correo;
    }
   public void Notificar()
    {
        Console.WriteLine($"Enviando notificacion por email a: {DireccionCorreo};");
    }
}

class NotificacionWhatsapp : Inotificable
{
    public string NumeroTelefono;

    public NotificacionWhatsapp (string numero)
    {
        NumeroTelefono = numero;
    }
    public void Notificar()
    {
        Console.WriteLine($"Enviando notificacion por Whatsapp al numero: {NumeroTelefono}");

    }
}
class NotificacionSMS : Inotificable
{
    public string NumeroTelefono;
    public NotificacionSMS (string numero)
    {
        NumeroTelefono = numero;
    }
    public void Notificar()
    {
        Console.WriteLine($"Enviando notificacion por SMS al numero: {NumeroTelefono}");
    }
}
class Program
{
    static void Main()
    {
        NotificacionEmail email = new NotificacionEmail("usuario@ejemplo.com");
        NotificacionWhatsapp whatsapp = new NotificacionWhatsapp("+502 1234-5678");
        NotificacionSMS sms = new NotificacionSMS("+502 8765-4321");

        email.Notificar();
        whatsapp.Notificar();
        sms.Notificar();
    }
}
