using System;
using System.Collections.Generic;
using System.Net.Mail;
using System.Text;

namespace RegistroUsuario.data
{
    internal class Correo
    {

        public void EnviarCorreo(string to, string subject, string nombre, string contraseña)
        {
            string from = "mvarela@itpfp.com"; 
            string password = "uyaktjjtwkxiugnm"; 
            string alias = "ITP";

            //Cuerpo del correo electrónico
            string body;
            string filePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data\\HTMLPage1.html");

            using (StreamReader reader = new StreamReader(filePath))
            {
                body = reader.ReadToEnd();
            }

            // Reemplazar el texto (usa los marcadores que tengas en el HTML)
            body = body.Replace("{{NOMBRE}}", nombre)
                .Replace("{{USUARIO}}", nombre)
                .Replace("{{PASSWORD}}", contraseña);

            MailMessage mail = new MailMessage();
            mail.From = new MailAddress(from, alias);
            mail.To.Add(to);
            mail.Subject = subject;
            mail.Body = body;
            mail.IsBodyHtml = true;

            // Configurar el cliente SMTP
            SmtpClient smtp = new SmtpClient("smtp.gmail.com", 587);
            smtp.Credentials = new System.Net.NetworkCredential(from, password);
            smtp.EnableSsl = true;

            try
            {
                smtp.Send(mail);
                MessageBox.Show("Correo enviado correctamente.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al enviar el correo electrónico: " + ex.Message);
            }
        }
    }



}