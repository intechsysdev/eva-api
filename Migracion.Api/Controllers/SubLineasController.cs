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
    /// <summary>Catálogo de sublíneas de producto.</summary>
    [Authorize]
    [Route("api/v1/[controller]")]
    [ApiController]
    public class SubLineasController : ControllerBase
    {
        private readonly ISubLineasQueries _sublineasQueries;

        public SubLineasController(ISubLineasQueries sublineasQueries)
        {
            _sublineasQueries = sublineasQueries;
        }

        /// <summary>Listar las sublíneas</summary>
        /// <remarks>
        /// Devuelve todas las sublíneas de la compañía, con la línea a la que pertenecen.
        /// </remarks>
        [HttpGet]
        [Route("GetList/{cmpy}")]
        public async Task<List<mob_rsublineasE>> GetList(string cmpy)
        {
            return await _sublineasQueries.GetList(cmpy);
            
        }

        /// <summary>Listar las sublíneas de una línea</summary>
        /// <remarks>
        /// Úselo para llenar un filtro de sublínea cuando ya se eligió la línea.
        /// </remarks>
        [HttpGet]
        [Route("GetListByLinea/{cmpy}/{linea}")]
        public async Task<List<mob_rsublineasE>> GetListByLinea(string cmpy, string linea)
        {
            return await _sublineasQueries.GetListByLinea(cmpy, linea);
        }

    }
}

