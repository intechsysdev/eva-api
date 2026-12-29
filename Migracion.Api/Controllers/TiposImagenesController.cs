using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Migracion.Models;
using Migracion.Persistence.DataBase;
using Migracion.Service.Queries;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace Migracion.Api.Controllers
{
    /// <summary>Catálogo de tipos de imagen.</summary>
    [Authorize]
    [Route("api/v1/[controller]")]
    [ApiController]
    public class TiposImagenesController : ControllerBase
    {
        private readonly ITiposImagenQueries _tipoImagenesQueries;

        public TiposImagenesController(ITiposImagenQueries tipoImagenesQueries)
        {
            _tipoImagenesQueries = tipoImagenesQueries;
        }

        /// <summary>Listar los tipos de imagen</summary>
        /// <remarks>
        /// Devuelve la clasificación de las imágenes de un contacto.
        /// </remarks>
        [HttpGet]
        [Route("GetList/{cmpy}")]
        public async Task<List<mob_rtipoimagenE>> GetList(string cmpy)
        {
            return await _tipoImagenesQueries.GetList(cmpy);
        }
    }
}
