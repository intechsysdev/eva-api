using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Migracion.Models;
using Migracion.Models.Dtos;
using Migracion.Persistence.DataBase;
using Migracion.Service.Queries;
using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace Migracion.Api.Controllers
{
    /// <summary>Solicitudes de cupo de crédito y compromisos de pago.</summary>
    [Authorize]
    [Route("api/v1/[controller]")]
    [ApiController]
    public class CuposCompromisoController : ControllerBase
    {
        private readonly ICuposCompromisoQueries _cuposCompromisoQueries;

        public CuposCompromisoController(ICuposCompromisoQueries cuposCompromisoQueries)
        {
            _cuposCompromisoQueries = cuposCompromisoQueries;
        }

        /// <summary>Consultar las solicitudes de un cliente</summary>
        /// <remarks>
        /// Devuelve las solicitudes de cupo y los compromisos de pago, de la más nueva a la más antigua. Con
        /// `num` en `0` trae todas; con otro número, solo esa.
        /// </remarks>
        [HttpGet]
        [Route("GetByClient/{cmpy}/{teri}/{reg}/{cust}/{ship}/{num}")]
        public async Task<List<mob_cupocompromisoE>> GetByClient(string cmpy, string teri, string reg, string cust, string ship, string num)
        {

            return await _cuposCompromisoQueries.GetByClient(cmpy, teri, reg, cust, ship, num);
            
        }

        /// <summary>Registrar una solicitud de cupo o un compromiso</summary>
        /// <remarks>
        /// Si ya existe un registro con la misma clave (compañía, región, territorio y consecutivo), no lo
        /// modifica y responde `0`. Devuelve `1` cuando lo guardó.
        /// </remarks>
        [HttpPost]
        [Route("Insert")]
        public int Insert(mob_cupocompromisoE cupocompromiso)
        {
            return _cuposCompromisoQueries.Insert(cupocompromiso);
        }

        /// <summary>Actualizar una solicitud o compromiso</summary>
        /// <remarks>
        /// Busca el registro por compañía, región, territorio, consecutivo y fecha. Devuelve las filas
        /// actualizadas: `0` significa que no existía.
        /// </remarks>
        [HttpPut]
        [Route("Update")]
        public int Update(mob_cupocompromisoE item)
        {
            return _cuposCompromisoQueries.Update(item);
        }

        /// <summary>Borrar una solicitud o compromiso</summary>
        /// <remarks>
        /// Devuelve las filas borradas: `0` significa que no había nada que borrar. No se puede deshacer.
        /// </remarks>
        [HttpDelete]
        [Route("Delete/{cmpy}/{num}/{reg}/{teri}")]
        public int Delete(string cmpy, string num, string reg, string teri)
        {
            return _cuposCompromisoQueries.Delete(cmpy, num, reg, teri);
        }




    }
}
