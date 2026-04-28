// ============================================================
// Archivo: Services/CorreoServicio.cs
// Descripción: Servicio de envío de correos electrónicos via SMTP.
//              Usado para confirmación de registro y recuperación
//              de contraseña (HU-001, HU-003).
// ============================================================

using System.Net;
using System.Net.Mail;

namespace ProyectoFinal_AcevedoJoseAndres.Services
{
    /// <summary>
    /// Contrato para el servicio de envío de correos del sistema.
    /// </summary>
    public interface ICorreoServicio
    {
        /// <summary>Envía un correo electrónico.</summary>
        Task EnviarAsync(string destinatario, string asunto, string cuerpoHtml);

        /// <summary>Envía el correo de bienvenida tras el registro (HU-001).</summary>
        Task EnviarBienvenidaAsync(string destinatario, string nombreEstudiante, string carne);

        /// <summary>Envía el enlace de recuperación de contraseña (HU-003).</summary>
        Task EnviarRecuperacionAsync(string destinatario, string enlace);

        /// <summary>Envía el comprobante de matrícula confirmada (HU-017).</summary>
        Task EnviarComprobanteMatriculaAsync(string destinatario, string nombreEstudiante,
            string codigoMatricula, string periodo, decimal total);
    }

    /// <summary>
    /// Implementación del servicio de correo usando SmtpClient.
    /// La configuración SMTP se lee desde appsettings.json sección "Correo".
    /// </summary>
    public class CorreoServicio : ICorreoServicio
    {
        private readonly IConfiguration _config;
        private readonly ILogger<CorreoServicio> _logger;

        // Valores leídos de appsettings.json → sección "Correo"
        private readonly string _host;
        private readonly int _puerto;
        private readonly bool _usarSsl;
        private readonly string _usuario;
        private readonly string _contrasena;
        private readonly string _nombreRemitente;

        public CorreoServicio(IConfiguration config, ILogger<CorreoServicio> logger)
        {
            _config = config;
            _logger = logger;

            _host            = config["Correo:Host"]            ?? "smtp.gmail.com";
            _puerto          = int.Parse(config["Correo:Puerto"] ?? "587");
            _usarSsl         = bool.Parse(config["Correo:UsarSsl"] ?? "true");
            _usuario         = config["Correo:Usuario"]         ?? "";
            _contrasena      = config["Correo:Contrasena"]      ?? "";
            _nombreRemitente = config["Correo:NombreRemitente"] ?? "UniFidé Sistema";
        }

        /// <inheritdoc/>
        public async Task EnviarAsync(string destinatario, string asunto, string cuerpoHtml)
        {
            // Si no hay credenciales configuradas, solo registrar en log (modo desarrollo)
            if (string.IsNullOrWhiteSpace(_usuario) || _usuario.StartsWith("<"))
            {
                _logger.LogWarning(
                    "Correo NO enviado (SMTP no configurado). Para: {Dest} | Asunto: {Asunto}",
                    destinatario, asunto);
                return;
            }

            try
            {
                using var mensaje = new MailMessage
                {
                    From       = new MailAddress(_usuario, _nombreRemitente),
                    Subject    = asunto,
                    Body       = cuerpoHtml,
                    IsBodyHtml = true
                };
                mensaje.To.Add(destinatario);

                using var cliente = new SmtpClient(_host, _puerto)
                {
                    Credentials = new NetworkCredential(_usuario, _contrasena),
                    EnableSsl   = _usarSsl
                };

                await cliente.SendMailAsync(mensaje);
                _logger.LogInformation("Correo enviado a {Dest} | Asunto: {Asunto}", destinatario, asunto);
            }
            catch (Exception ex)
            {
                // Registrar el error pero no lanzar excepción para no interrumpir el flujo
                _logger.LogError(ex, "Error al enviar correo a {Dest}", destinatario);
            }
        }

        /// <inheritdoc/>
        public async Task EnviarBienvenidaAsync(string destinatario, string nombreEstudiante, string carne)
        {
            var asunto = "¡Bienvenido/a a UniFidé! Tu registro fue exitoso";
            var cuerpo = $@"
                <div style='font-family:Inter,sans-serif;max-width:560px;margin:0 auto;'>
                    <div style='background:#4F46E5;padding:28px 32px;border-radius:12px 12px 0 0;'>
                        <h1 style='color:white;margin:0;font-size:22px;'>UniFidé</h1>
                        <p style='color:rgba(255,255,255,0.8);margin:4px 0 0;font-size:13px;'>
                            Sistema de Matrícula Universitaria
                        </p>
                    </div>
                    <div style='background:white;padding:32px;border:1px solid #E5E7EB;border-top:none;border-radius:0 0 12px 12px;'>
                        <h2 style='color:#111827;font-size:18px;margin-bottom:8px;'>
                            ¡Bienvenido/a, {nombreEstudiante}!
                        </h2>
                        <p style='color:#6B7280;font-size:14px;line-height:1.6;'>
                            Tu registro en el sistema UniFidé fue completado exitosamente.
                        </p>
                        <div style='background:#F9FAFB;border:1px solid #E5E7EB;border-radius:8px;
                                    padding:16px 20px;margin:20px 0;'>
                            <p style='margin:0;font-size:13px;color:#6B7280;'>Tu número de carné:</p>
                            <p style='margin:6px 0 0;font-size:22px;font-weight:800;color:#4F46E5;
                                      letter-spacing:1px;'>{carne}</p>
                        </div>
                        <p style='color:#6B7280;font-size:13px;'>
                            Guarda este número — lo necesitarás para identificarte en el sistema.
                        </p>
                        <a href='#' style='display:inline-block;background:#4F46E5;color:white;
                                           padding:12px 24px;border-radius:8px;text-decoration:none;
                                           font-weight:600;font-size:14px;margin-top:8px;'>
                            Ir al sistema
                        </a>
                    </div>
                </div>";

            await EnviarAsync(destinatario, asunto, cuerpo);
        }

        /// <inheritdoc/>
        public async Task EnviarRecuperacionAsync(string destinatario, string enlace)
        {
            var asunto = "Recuperación de contraseña — UniFidé";
            var cuerpo = $@"
                <div style='font-family:Inter,sans-serif;max-width:560px;margin:0 auto;'>
                    <div style='background:#4F46E5;padding:28px 32px;border-radius:12px 12px 0 0;'>
                        <h1 style='color:white;margin:0;font-size:22px;'>UniFidé</h1>
                    </div>
                    <div style='background:white;padding:32px;border:1px solid #E5E7EB;
                                border-top:none;border-radius:0 0 12px 12px;'>
                        <h2 style='color:#111827;font-size:18px;margin-bottom:8px;'>
                            Recuperación de contraseña
                        </h2>
                        <p style='color:#6B7280;font-size:14px;line-height:1.6;'>
                            Recibimos una solicitud para restablecer la contraseña de tu cuenta.
                            Haz clic en el botón para continuar. El enlace es válido por <strong>1 hora</strong>.
                        </p>
                        <a href='{enlace}' style='display:inline-block;background:#4F46E5;color:white;
                                                   padding:12px 24px;border-radius:8px;text-decoration:none;
                                                   font-weight:600;font-size:14px;margin:20px 0;'>
                            Restablecer contraseña
                        </a>
                        <p style='color:#9CA3AF;font-size:12px;margin-top:16px;'>
                            Si no solicitaste este cambio, ignora este correo. Tu contraseña no será modificada.
                        </p>
                    </div>
                </div>";

            await EnviarAsync(destinatario, asunto, cuerpo);
        }

        /// <inheritdoc/>
        public async Task EnviarComprobanteMatriculaAsync(string destinatario, string nombreEstudiante,
            string codigoMatricula, string periodo, decimal total)
        {
            var asunto = $"Comprobante de matrícula {codigoMatricula} — UniFidé";
            var cuerpo = $@"
                <div style='font-family:Inter,sans-serif;max-width:560px;margin:0 auto;'>
                    <div style='background:#4F46E5;padding:28px 32px;border-radius:12px 12px 0 0;'>
                        <h1 style='color:white;margin:0;font-size:22px;'>UniFidé</h1>
                        <p style='color:rgba(255,255,255,0.8);margin:4px 0 0;font-size:13px;'>
                            Comprobante Oficial de Matrícula
                        </p>
                    </div>
                    <div style='background:white;padding:32px;border:1px solid #E5E7EB;
                                border-top:none;border-radius:0 0 12px 12px;'>
                        <div style='text-align:center;margin-bottom:24px;'>
                            <span style='background:#D1FAE5;color:#065F46;padding:4px 16px;
                                         border-radius:20px;font-size:12px;font-weight:700;'>
                                PAGADO
                            </span>
                        </div>
                        <h2 style='color:#111827;font-size:18px;margin-bottom:16px;'>
                            ¡Matrícula confirmada, {nombreEstudiante}!
                        </h2>
                        <table style='width:100%;border-collapse:collapse;font-size:13px;'>
                            <tr style='border-bottom:1px solid #F3F4F6;'>
                                <td style='padding:8px 0;color:#6B7280;'>Código</td>
                                <td style='padding:8px 0;font-weight:700;color:#4F46E5;'>{codigoMatricula}</td>
                            </tr>
                            <tr style='border-bottom:1px solid #F3F4F6;'>
                                <td style='padding:8px 0;color:#6B7280;'>Período</td>
                                <td style='padding:8px 0;font-weight:600;'>{periodo}</td>
                            </tr>
                            <tr>
                                <td style='padding:12px 0 0;color:#6B7280;font-weight:700;'>Total Pagado</td>
                                <td style='padding:12px 0 0;font-size:20px;font-weight:800;color:#111827;'>
                                    ₡{total:N0}
                                </td>
                            </tr>
                        </table>
                        <p style='color:#9CA3AF;font-size:12px;margin-top:24px;'>
                            Conserva este comprobante. Si tienes dudas, contacta a soporte@unifide.edu.cr
                        </p>
                    </div>
                </div>";

            await EnviarAsync(destinatario, asunto, cuerpo);
        }
    }
}
