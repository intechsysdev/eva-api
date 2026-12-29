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
    /// <summary>Líneas de producto, completas o por vendedor.</summary>
    [Authorize]
    [Route("api/v1/[controller]")]
    [ApiController]
    public class LineasProductosController : ControllerBase
    {
        private readonly ILineasProductosQueries _lineaProductosQueries;

        public LineasProductosController(ILineasProductosQueries lineaProductosQueries)
        {
            _lineaProductosQueries = lineaProductosQueries;
        }

        /// <summary>Listar las líneas de producto</summary>
        /// <remarks>
        /// Devuelve lo mismo que `Lineas/GetList`.
        /// </remarks>
        [HttpGet]
        [Route("GetList/{cmpy}")]
        public async Task<List<mob_rlineaE>> GetList(string cmpy)
        {
            return await _lineaProductosQueries.GetList(cmpy);
            
        }

        /// <summary>Listar las líneas que maneja un vendedor</summary>
        /// <remarks>
        /// Solo trae las líneas en las que el vendedor tiene productos asignados.
        /// </remarks>
        [HttpGet]
        [Route("GetListByCodUse/{cmpy}/{codUsu}")]
        public async Task<List<mob_rlineaE>> GetListByCodUse(string cmpy, string codUsu)
        {
            return await _lineaProductosQueries.GetListByCodUse(cmpy, codUsu);
            
        }
    }
}
