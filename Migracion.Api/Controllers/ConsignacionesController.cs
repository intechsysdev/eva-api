using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Migracion.Models;
using Migracion.Persistence.DataBase;
using Migracion.Service.Queries;
using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.RegularExpressions;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace Migracion.Api.Controllers
{
    /// <summary>Consignaciones bancarias hechas por los vendedores.</summary>
    [Authorize]
    [Route("api/v1/[controller]")]
    [ApiController]
    public class ConsignacionesController : ControllerBase
    {
        private readonly IConsignacionesQueries _consignacionesQueries;

        public ConsignacionesController(IConsignacionesQueries consignacionesQueries)
        {
            _consignacionesQueries = consignacionesQueries;
        }

        /// <summary>Consultar una consignación</summary>
        /// <remarks>
        /// Busca por región, territorio y consecutivo.
        /// </remarks>
        [HttpGet]
        [Route("GetList/{cmpy}/{reg}/{consec}/{teri}")]
        public async Task<List<mob_rconsignacionE>> GetList(string cmpy, string reg, int consec, string teri)
        {
            return await _consignacionesQueries.GetList(cmpy, reg, consec, teri);
            
        }

        /// <summary>Consultar una consignación por fecha</summary>
        /// <remarks>
        /// Igual que la anterior, confirmando además la fecha en que se registró.
        /// </remarks>
        [HttpGet]
        [Route("GetListByFec/{cmpy}/{reg}/{consec}/{teri}/{feceva}")]
        public async Task<List<mob_rconsignacionE>> GetListByFec(string cmpy, string reg, int consec, string teri, string feceva)
        {
            return await _consignacionesQueries.GetListByFec(cmpy, reg, consec, teri, feceva);
            
        }

        /// <summary>Registrar una consignación</summary>
        /// <remarks>
        /// Si ya existe un registro con la misma clave (compañía, territorio, consecutivo y fecha), no lo
        /// modifica y responde `0`. Devuelve `1` cuando lo guardó.
        /// </remarks>
        [HttpPost]
        [Route("Insert")]
        public int Insert(mob_rconsignacionE consignacion)
        {
            return _consignacionesQueries.Insert(consignacion);
        }

        /// <summary>Actualizar una consignación</summary>
        /// <remarks>
        /// Busca el registro por compañía, región, territorio, consecutivo y fecha. Devuelve las filas
        /// actualizadas: `0` significa que no existía.
        /// </remarks>
        [HttpPut]
        [Route("Update")]
        public int Update(mob_rconsignacionE consignacion)
        {
            return _consignacionesQueries.Update(consignacion);
        }

        /// <summary>Borrar una consignación</summary>
        /// <remarks>
        /// Devuelve las filas borradas: `0` significa que no había nada que borrar. No se puede deshacer.
        /// </remarks>
        [HttpDelete]
        [Route("Delete/{cmpy}/{consec}/{reg}/{teri}")]
        public int Delete(string cmpy, string consec, string reg, string teri)
        {
            return _consignacionesQueries.Delete(cmpy, consec, reg, teri);
        }
    }
}
