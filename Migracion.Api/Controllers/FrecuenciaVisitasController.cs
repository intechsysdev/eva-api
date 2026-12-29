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
    /// <summary>Catálogo de frecuencias de visita.</summary>
    [Authorize]
    [Route("api/v1/[controller]")]
    [ApiController]
    public class FrecuenciaVisitasController : ControllerBase
    {
        private readonly IFrecuenciaVisitaQueries _frecuenciaQueries;

        public FrecuenciaVisitasController(IFrecuenciaVisitaQueries frecuenciaQueries)
        {
            _frecuenciaQueries = frecuenciaQueries;
        }

        /// <summary>Listar las frecuencias de visita</summary>
        /// <remarks>
        /// Devuelve cada cuánto se puede programar la visita a un cliente.
        /// </remarks>
        [HttpGet]
        [Route("GetList/{cmpy}")]
        public async Task<List<mob_rfrecuenciavisitaE>> GetList(string cmpy)
        {
            return await _frecuenciaQueries.GetList(cmpy);
            
        }
    }
}
