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
    /// <summary>Cuotas de venta por cliente y producto.</summary>
    [Authorize]
    [Route("api/v1/[controller]")]
    [ApiController]
    public class CuotaVentasController : ControllerBase
    {
        private readonly ICuotasAsesoriasQueries _cuotasAsesoriasQueries;

        public CuotaVentasController(ICuotasAsesoriasQueries cuotasAsesoriasQueries)
        {
            _cuotasAsesoriasQueries = cuotasAsesoriasQueries;
        }

        /// <summary>Listar las cuotas de un usuario</summary>
        /// <remarks>
        /// Devuelve las cuotas por cliente y producto asignadas al usuario.
        /// </remarks>
        [HttpGet]
        [Route("GetList/{cmpy}/{codusu}")]
        public async Task<List<mob_rcliproE>> GetList(string cmpy, string codusu)
        {
            return await _cuotasAsesoriasQueries.GetList(cmpy, codusu);
            
        }
    }
}
