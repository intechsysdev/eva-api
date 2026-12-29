using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Migracion.Api.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;

namespace Migracion.Api.Controllers
{
    /// <summary>Carga de fotos y documentos al servidor.</summary>
    [Authorize]
    [Route("api/v1/[controller]")]
    [ApiController]
    public class FileUploadController : ControllerBase
    {
        FileSettings _settings;
        IWebHostEnvironment _hostEnvironment;
        private readonly ILogger<FileUploadController> _logger;

        public FileUploadController(IOptions<FileSettings> settings, IWebHostEnvironment hostEnvironment,
            ILogger<FileUploadController> logger) {
            _settings = settings.Value;
            _hostEnvironment = hostEnvironment;
            _logger = logger;
        }

        /// <summary>Subir un archivo</summary>
        /// <remarks>
        /// **Es la forma recomendada de subir archivos.** Se envía como formulario (`multipart/form-data`) con
        /// el campo `file`. `folder` es la subcarpeta de destino; se crea si no existe. Si ya hay un archivo
        /// con ese nombre, lo reemplaza.
        ///
        /// Responde `"1"` solo cuando quedó escrito. Cualquier otra respuesta es un error: 400 si el archivo
        /// falta, está vacío o el nombre no es válido; 500 si no se pudo escribir en el disco.
        /// </remarks>
        // Guarda el archivo en FileSettings.UrlPath/{folder}. Responde "1" solo
        // cuando quedó escrito: antes cualquier error salía con 200 y el texto
        // de la excepción, y la app daba la foto por enviada aunque se perdiera.
        // 400 = el pedido no sirve (sin archivo, vacío, ruta inválida);
        // 500 = no se pudo escribir en el disco.
        [HttpPost]
        [Route("Upload")]
        public ActionResult<string> Upload(IFormFile file, string folder = "")
        {
            if (file == null) return BadRequest("No llegó ningún archivo.");
            if (file.Length == 0) return BadRequest($"El archivo {file.FileName} llegó vacío.");

            // Solo el nombre: un nombre con ruta o una carpeta con ".." escribirían
            // fuera de la carpeta de archivos.
            var nombre = Path.GetFileName(file.FileName ?? "");
            folder = (folder ?? "").Trim().Replace('\\', '/').Trim('/');
            if (string.IsNullOrWhiteSpace(nombre) || nombre.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0)
                return BadRequest($"Nombre de archivo no válido: {file.FileName}");
            if (folder.Split('/').Any(parte => parte == "..") || folder.Contains(':'))
                return BadRequest($"Carpeta no válida: {folder}");

            try
            {
                var carpeta = folder.Length == 0 ? _settings.UrlPath : Path.Combine(_settings.UrlPath, folder);
                Directory.CreateDirectory(carpeta);
                var filePath = Path.Combine(carpeta, nombre);

                using (Stream fileStream = new FileStream(filePath, FileMode.Create))
                {
                    file.CopyTo(fileStream);
                }
                return Ok("1");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "FileUpload: no se pudo guardar {Archivo} en {Carpeta} ({Bytes} bytes)",
                    nombre, folder, file.Length);
                return StatusCode(StatusCodes.Status500InternalServerError,
                    $"No se pudo guardar {nombre}: {ex.Message}");
            }
        }

        /// <summary>Subir un archivo (versión anterior)</summary>
        /// <remarks>
        /// Se conserva por compatibilidad; en desarrollos nuevos use `Upload`. Responde 200 aunque falle: solo
        /// `"1"` significa éxito y cualquier otro texto es el error.
        /// </remarks>
        [HttpPost]
        [Route("UploadWeb")]
        public string UploadWeb(IFormFile file, string folder = "")
        {

            string result = "";
            try
            {
                if (file != null)
                {

                    String hostName = Dns.GetHostName();


                    string uploads = Path.Combine(_hostEnvironment.ContentRootPath, "FilesEva");
                    if (file.Length > 0)
                    {
                        //string filePathWeb = "https://sync1.recamier.com:8452/FilesEva/";
                        string filePathWeb = "/FilesEva/";


                        string filePath = Path.Combine(uploads, file.FileName);
                        using (Stream fileStream = new FileStream(filePath, FileMode.Create))
                        {

                            file.CopyTo(fileStream);
                            
                        }
                        WebClient myWebClient = new WebClient();
                        if (folder == string.Empty)
                        {
                            // filePath = Path.Combine(_settings.UrlPath, file.FileName);
                            myWebClient.UploadFile(filePathWeb, filePath);
                        }
                        else
                        {
                            myWebClient.UploadFile($"{filePathWeb}/{folder}", filePath);
                        }

                    }

                    // result = "Carga Exitosa";
                    result = "1";
                }
            }
            catch (Exception ex)
            {

                result = ex.Message;
                // result = "-1";
            }

            return result;
        }

        /// <summary>Reenviar un archivo del servidor (versión anterior)</summary>
        /// <remarks>
        /// Se conserva por compatibilidad; en desarrollos nuevos use `Upload`. No recibe el contenido del
        /// archivo, sino la ruta de uno que ya está en el servidor.
        /// </remarks>
        [HttpPost]
        [Route("UploadWebV2")]
        public Task<HttpResponseMessage> UploadWebV2(FileInfo fileInfo)
        {
            try
            {

                


                var httpClient = new HttpClient();
                var multipartFormDataContent = new MultipartFormDataContent();
                httpClient.BaseAddress = new Uri(_settings.UrlPath);
                var fileContent = new ByteArrayContent(System.IO.File.ReadAllBytes(fileInfo.FullName));
                multipartFormDataContent.Add(fileContent, "file", fileInfo.Name);
                return httpClient.PostAsync("upload", multipartFormDataContent);
            }
            catch
            {
                return null;
            }
        }

    }
}
