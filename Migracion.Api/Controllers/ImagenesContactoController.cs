using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Migracion.Models;
using Migracion.Models.Command;
using Migracion.Persistence.DataBase;
using Migracion.Service.Queries;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace Migracion.Api.Controllers
{
    /// <summary>Fotos y documentos asociados a un contacto.</summary>
    [Authorize]
    [Route("api/v1/[controller]")]
    [ApiController]
    public class ImagenesContactoController : ControllerBase
    {
        private readonly IContactImageQueries _contactImageQueries;

        public ImagenesContactoController(IContactImageQueries contactImageQueries)
        {
            _contactImageQueries = contactImageQueries;
        }

        /// <summary>Listar las imágenes de los contactos de un usuario</summary>
        /// <remarks>
        /// Devuelve las imágenes registradas para los contactos del usuario.
        /// </remarks>
        [HttpGet]
        [Route("GetList/{cmpy}/{codUsu}")]
        public async Task<List<mob_rcontacimageE>> GetList(string cmpy, string codUsu)
        {
            return await _contactImageQueries.GetList(cmpy, codUsu);
            
        }

        /// <summary>Registrar una imagen de un contacto</summary>
        /// <remarks>
        /// Guarda la referencia de la imagen; el archivo se sube aparte con `FileUpload/Upload`. Si ya existe
        /// un registro con la misma clave (compañía, contacto y tipo de imagen), no lo modifica y responde `0`.
        /// Devuelve `1` cuando lo guardó.
        /// </remarks>
        [HttpPost]
        [Route("Insert")]
        public int Insert(mob_rcontacimageCommand contacto)
        {
            return _contactImageQueries.Insert(contacto);
        }

        /// <summary>Borrar una imagen de un contacto</summary>
        /// <remarks>
        /// Borra la referencia, no el archivo. Devuelve las filas borradas: `0` significa que no había nada que
        /// borrar. No se puede deshacer.
        /// </remarks>
        [HttpDelete]
        [Route("Delete/{cmpy}/{codtip}/{codcon}")]
        public int Delete(string cmpy, string codtip, string codcon)
        {
            return _contactImageQueries.Delete(cmpy, codtip, codcon);
        }
    }
}
