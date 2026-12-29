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
    /// <summary>Catálogo de novedades al chequear un precio.</summary>
    [Authorize]
    [Route("api/v1/[controller]")]
    [ApiController]
    public class NovedadesPreciosController : ControllerBase
    {
        private readonly INovedadesPreciosQueries _novedadesPreciosQueries;

        public NovedadesPreciosController(INovedadesPreciosQueries novedadesPreciosQueries)
        {
            _novedadesPreciosQueries = novedadesPreciosQueries;
        }

        /// <summary>Listar las novedades de precio</summary>
        /// <remarks>
        /// Devuelve las novedades que se pueden marcar en un producto al hacer un chequeo.
        /// </remarks>
        [HttpGet]
        [Route("GetList/{cmpy}")]
        public async Task<List<mob_novedadpreciosE>> GetList(string cmpy)
        {
            return await _novedadesPreciosQueries.GetList(cmpy);
            
        }
    }
}
