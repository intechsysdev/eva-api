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
    /// <summary>Catálogo de territorios.</summary>
    [Authorize]
    [Route("api/v1/[controller]")]
    [ApiController]
    public class TerritoriosController : ControllerBase
    {
        private readonly ITerritorioQueries _territorioQueries;

        public TerritoriosController(ITerritorioQueries territorioQueries)
        {
            _territorioQueries = territorioQueries;
        }

        /// <summary>Listar los territorios</summary>
        /// <remarks>
        /// Devuelve los territorios que tienen usuarios asignados. No recibe parámetros.
        /// </remarks>
        [HttpGet]
        [Route("GetList")]
        public async Task<List<TerritorioE>> GetList()
        {
            return await _territorioQueries.GetList();   
        }
    }
}
