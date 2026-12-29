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
    /// <summary>Catálogo de líneas de producto.</summary>
    [Authorize]
    [Route("api/v1/[controller]")]
    [ApiController]
    public class LineasController : ControllerBase
    {
        private readonly ILineasQueries _lineasQueries;

        public LineasController(ILineasQueries lineasQueries)
        {
            _lineasQueries = lineasQueries;
        }

        /// <summary>Listar las líneas de producto</summary>
        /// <remarks>
        /// Devuelve todas las líneas de la compañía.
        /// </remarks>
        [HttpGet]
        [Route("GetList/{cmpy}")]
        public async Task<List<mob_rlineaE>> GetList(string cmpy)
        {
            return await _lineasQueries.GetList(cmpy);
            
        }
    }
}
