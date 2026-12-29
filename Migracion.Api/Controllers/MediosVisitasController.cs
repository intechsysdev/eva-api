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
    /// <summary>Catálogo de medios de visita.</summary>
    [Authorize]
    [Route("api/v1/[controller]")]
    [ApiController]
    public class MediosVisitasController : ControllerBase
    {
        private readonly IMediosVisitasQueries _mediosVisitaQueries;

        public MediosVisitasController(IMediosVisitasQueries mediosVisitaQueries)
        {
            _mediosVisitaQueries = mediosVisitaQueries;
        }

        /// <summary>Listar los medios de visita</summary>
        /// <remarks>
        /// Devuelve las formas de atender una visita, por ejemplo la presencial.
        /// </remarks>
        [HttpGet]
        [Route("GetList/{cmpy}")]
        public async Task<List<mob_rmediovisitaE>> GetList(string cmpy)
        {
            return await _mediosVisitaQueries.GetList(cmpy);
            
        }
    }
}
