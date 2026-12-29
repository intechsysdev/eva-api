using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Migracion.Models;
using Migracion.Persistence.DataBase;
using Migracion.Service.Queries;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Migracion.Api.Controllers
{
    /// <summary>Catálogo de documentos que se pueden generar en una visita.</summary>
    [Authorize]
    [Route("api/v1/[controller]")]
    [ApiController]
    public class TiposMovimientosController : ControllerBase
    {
        private readonly ITipoMovimientoQueries _tipoMovimientosQueries;

        public TiposMovimientosController(ITipoMovimientoQueries tipoMovimientosQueries)
        {
            _tipoMovimientosQueries = tipoMovimientosQueries;
        }

        /// <summary>Listar los tipos de movimiento</summary>
        /// <remarks>
        /// Devuelve los tipos de documento con los que se clasifica cada movimiento de una visita. No recibe
        /// parámetros.
        /// </remarks>
        [HttpGet]
        [Route("GetList")]
        public async Task<List<mob_docvisitaE>> GetList()
        {
            return await _tipoMovimientosQueries.GetList();
        }
    }
}
