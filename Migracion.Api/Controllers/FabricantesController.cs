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
    /// <summary>Catálogo de fabricantes para el chequeo de precios.</summary>
    [Authorize]
    [Route("api/v1/[controller]")]
    [ApiController]
    public class FabricantesController : ControllerBase
    {
        private readonly IFabricantesQueries _fabricantesQueries;

        public FabricantesController(IFabricantesQueries fabricantesQueries)
        {
            _fabricantesQueries = fabricantesQueries;
        }

        /// <summary>Listar los fabricantes</summary>
        /// <remarks>
        /// Devuelve los fabricantes que se pueden elegir en un chequeo.
        /// </remarks>
        [HttpGet]
        [Route("GetList/{cmpy}")]
        public async Task<List<mob_rfabricanteE>> GetList(string cmpy)
        {
            return await _fabricantesQueries.GetList(cmpy);
            
        }
    }
}
