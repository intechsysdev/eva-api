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
    /// <summary>Fecha en que se refrescaron los datos de cada compañía.</summary>
    [Authorize]
    [Route("api/v1/[controller]")]
    public class ActualizacionController : ControllerBase
    {
        private readonly IActualizacionQueries _actualizacionQueries;

        public ActualizacionController(IActualizacionQueries actualizacionQueries)
        {
            _actualizacionQueries = actualizacionQueries;
        }

        /// <summary>Consultar la última actualización de datos</summary>
        /// <remarks>
        /// Devuelve, por compañía, la fecha y la hora de la última carga de datos. La app la compara con su
        /// última sincronización para saber si debe descargar de nuevo. No recibe parámetros.
        /// </remarks>
        [HttpGet]
        [Route("GetList")]
        public async Task<List<mob_ractualiza>> GetList()
        {
            return await _actualizacionQueries.GetList();
            
        }
    }
}
