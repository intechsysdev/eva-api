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
    /// <summary>Agrupación de canales de venta.</summary>
    [Authorize]
    [Route("api/v1/[controller]")]
    [ApiController]
    public class GruposCanalController : ControllerBase
    {
        private readonly IGruposCanalQueries _gruposCanalQueries;

        public GruposCanalController(IGruposCanalQueries gruposCanalQueries)
        {
            _gruposCanalQueries = gruposCanalQueries;
        }
        /// <summary>Listar los grupos de canal</summary>
        /// <remarks>
        /// Devuelve los grupos de canal de la compañía.
        /// </remarks>
        [HttpGet]
        [Route("GetList/{cmpy}")]
        public async Task<List<grupo_canalE>> GetList(string cmpy)
        {
            return await _gruposCanalQueries.GetList(cmpy);
            

        }

        /// <summary>Listar los grupos de canal de un empleado</summary>
        /// <remarks>
        /// Devuelve los grupos de canal a los que pertenecen los clientes del empleado.
        /// </remarks>
        [HttpGet]
        [Route("GetListByIdentity/{code}")]
        public async Task<List<grupo_canalE>> GetListByIdentity(string code)
        {
            return await _gruposCanalQueries.GetListByIdentity(code);
        }


    }
}
