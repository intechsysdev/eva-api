using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Migracion.Models;
using Migracion.Persistence.DataBase;
using Migracion.Service.Queries;
using Migracion.Models.Dtos;
using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.RegularExpressions;
using Migracion.Api.Models;
using System.Linq;

namespace Migracion.Api.Controllers
{
    /// <summary>Rutero: qué clientes debe visitar cada vendedor y qué día.</summary>
    [Authorize]
    [Route("api/v1/[controller]")]
    [ApiController]
    public class RutasController : ControllerBase
    {
        private readonly IRutasQueries _rutasQueries;

        public RutasController(IRutasQueries rutasQueries)
        {
            _rutasQueries = rutasQueries;
        }

        /// <summary>Listar el rutero completo de un vendedor</summary>
        /// <remarks>
        /// Devuelve todas las visitas programadas del vendedor, sin límite de fechas.
        /// </remarks>
        [HttpGet]
        [Route("GetList/{cmpy}/{codUsu}")]
        public async Task<List<mob_rrutasE>> GetList(string cmpy, string codUsu)
        {
            return await _rutasQueries.GetList(cmpy, codUsu);
            
        }

        /// <summary>Buscar el rutero con los datos del cliente</summary>
        /// <remarks>
        /// Es una consulta: no modifica nada. Devuelve las visitas programadas con los datos del cliente, la
        /// ciudad, la región y el vendedor. Las listas que no se usan deben ir vacías (`[]`), no omitirse.
        /// </remarks>
        [HttpPost]
        [Route("GetDetailDataCliente")]
        public async Task<List<mob_rrutasDto>> GetDetailDataCliente([FromBody] FiltersRutaDto filters)
        {
            List<mob_rrutasDto> lresult = await _rutasQueries.GetDetailDataCliente(filters.cmpy, filters.codUsu, filters.rruta_ruta, filters.fecRuta);
            
            if (filters.codPer.Length > 0)
            {
                lresult = lresult.Where(x => filters.codPer.Contains(x.rusu_codper)).ToList();
            }
            return lresult;
        }

        /// <summary>Consultar el rutero de un vendedor en un día</summary>
        /// <remarks>
        /// Devuelve los clientes programados para ese día.
        /// </remarks>
        [HttpGet]
        [Route("GetListByFecha/{cmpy}/{fecRuta}/{codUsu}")]
        public async Task<List<mob_rrutasE>> GetListByFecha(string cmpy, string fecRuta, string codUsu)
        {
            return await _rutasQueries.GetListByFecha(cmpy, fecRuta, codUsu);
            
        }

        /// <summary>Listar los números de ruta</summary>
        /// <remarks>
        /// Devuelve los números de ruta que existen en la compañía, ordenados y sin repetir. Sirve para llenar
        /// un filtro.
        /// </remarks>
        [HttpGet]
        [Route("GetListDistinct/{cmpy}")]
        public List<int> GetListDistinct(string cmpy)
        {
            var responseJson = (Regex.Replace(Regex.Replace(JsonSerializer.Serialize(_rutasQueries.GetListDistinct(cmpy)), Constants.MATCHPATTERN, Constants.REPLACEMENTPATTERN), Constants.MATCHPATTERNNULLS, Constants.REPLACEMENTPATTERNNULLS));
            return JsonSerializer.Deserialize<List<int>>(responseJson);
        }

        /// <summary>Programar un cliente en el rutero</summary>
        /// <remarks>
        /// Si ya existe un registro con la misma clave (compañía, cliente, sucursal y ruta), no lo modifica y
        /// responde `0`. Devuelve `1` cuando lo guardó.
        /// </remarks>
        [HttpPost]
        [Route("Insert")]
        public int Insert(mob_rrutasE ruta)
        {
            return _rutasQueries.Insert(ruta);
        }

        /// <summary>Quitar un cliente del rutero de un vendedor</summary>
        /// <remarks>
        /// Borra todas las programaciones de esa sucursal para el vendedor. Devuelve las filas borradas: `0`
        /// significa que no había nada que borrar. No se puede deshacer.
        /// </remarks>
        [HttpDelete]
        [Route("Delete/{cmpy}/{cus}/{succli}/{codUsu}")]
        public int Delete(string cmpy, string cus, string succli, string codUsu)
        {
            return _rutasQueries.Delete(cmpy, cus, succli, codUsu);
        }
    }
}
