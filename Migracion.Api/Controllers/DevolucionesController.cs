using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Migracion.Models;
using Migracion.Persistence.DataBase;
using Migracion.Service.Queries;
using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace Migracion.Api.Controllers
{
    /// <summary>Solicitudes de devolución de mercancía.</summary>
    [Authorize]
    [Route("api/v1/[controller]")]
    [ApiController]
    public class DevolucionesController : ControllerBase
    {

        private readonly IDevolucionesQueries _devolucionesQueries;

        public DevolucionesController(IDevolucionesQueries devolucionesQueries)
        {
            _devolucionesQueries = devolucionesQueries;
        }

        /// <summary>Consultar una devolución de un cliente</summary>
        /// <remarks>
        /// Devuelve el encabezado de la devolución.
        /// </remarks>
        [HttpGet]
        [Route("GetByReg/{cmpy}/{teri}/{reg}/{cust}/{ship}/{num}")]
        public async Task<List<mob_rrmaheadE>> GetByReg(string cmpy, string teri, string reg, string cust, string ship, string num)
        {
            return await _devolucionesQueries.GetByReg(cmpy, teri, reg, cust, ship, num);
            
        }

        /// <summary>Consultar una devolución por número y fecha</summary>
        /// <remarks>
        /// Devuelve el encabezado que coincide en número y fecha de entrada.
        /// </remarks>
        [HttpGet]
        [Route("GetByDate/{cmpy}/{teri}/{reg}/{num}/{date}")]
        public async Task<List<mob_rrmaheadE>> GetByDate(string cmpy, string teri, string reg, string num, string date)
        {
            return await _devolucionesQueries.GetByDate(cmpy, teri, reg, num, date);
            
        }

        /// <summary>Consultar una devolución por número</summary>
        /// <remarks>
        /// Devuelve el encabezado de la devolución.
        /// </remarks>
        [HttpGet]
        [Route("GetByConsec/{cmpy}/{teri}/{reg}/{num}")]
        public async Task<List<mob_rrmaheadE>> GetByConsec(string cmpy, string teri, string reg, string num)
        {
            return await _devolucionesQueries.GetByConsec(cmpy, teri, reg, num);
            
        }

        /// <summary>Consultar una línea exacta de una devolución</summary>
        /// <remarks>
        /// Busca por producto, nivel y fecha.
        /// </remarks>
        [HttpGet]
        [Route("GetDetail/{cmpy}/{reg}/{teri}/{num}/{part}/{level}/{entdt}")]
        public async Task<List<mob_rrmalineE>> GetDetail(string cmpy, string reg, string teri, string num, string part, string level, string entdt)
        {
            return await _devolucionesQueries.GetDetail(cmpy, reg, teri, num, part, level, entdt);
            
        }

        /// <summary>Consultar un producto dentro de una devolución</summary>
        /// <remarks>
        /// Devuelve todas las líneas de ese producto en la devolución.
        /// </remarks>
        [HttpGet]
        [Route("GetDetailByProduct/{cmpy}/{reg}/{teri}/{num}/{part}")]
        public async Task<List<mob_rrmalineE>> GetDetailByProduct(string cmpy, string reg, string teri, string num, string part)
        {
            return await _devolucionesQueries.GetDetailByProduct(cmpy, reg, teri, num, part);
            
        }

        /// <summary>Guardar el encabezado de una devolución</summary>
        /// <remarks>
        /// Los productos se envían aparte con `InsertDetail`. Si ya existe un registro con la misma clave
        /// (compañía, territorio, número y fecha), no lo modifica y responde `0`. Devuelve `1` cuando lo
        /// guardó.
        /// </remarks>
        [HttpPost]
        [Route("Insert")]
        public int Insert(mob_rrmaheadE devolucion)
        {
            return _devolucionesQueries.Insert(devolucion);
        }

        /// <summary>Agregar un producto a una devolución</summary>
        /// <remarks>
        /// Si ya existe un registro con la misma clave (compañía, territorio, número, producto, nivel y fecha),
        /// no lo modifica y responde `0`. Devuelve `1` cuando lo guardó.
        /// </remarks>
        [HttpPost]
        [Route("InsertDetail")]
        public int InsertDetail(mob_rrmalineE detalle)
        {
            return _devolucionesQueries.InsertDetail(detalle);
        }

        /// <summary>Actualizar el encabezado de una devolución</summary>
        /// <remarks>
        /// Busca el registro por compañía, región, territorio, número y fecha. Devuelve las filas actualizadas:
        /// `0` significa que no existía.
        /// </remarks>
        [HttpPut]
        [Route("Update")]
        public int Update(mob_rrmaheadE item)
        {
            return _devolucionesQueries.Update(item);
        }

        /// <summary>Actualizar un producto de una devolución</summary>
        /// <remarks>
        /// Busca el registro por compañía, región, territorio, número y producto. Devuelve las filas
        /// actualizadas: `0` significa que no existía.
        /// </remarks>
        [HttpPut]
        [Route("UpdateDetail")]
        public int UpdateDetail(mob_rrmalineE item)
        {
            return _devolucionesQueries.UpdateDetail(item);
        }

        /// <summary>Borrar el encabezado de una devolución</summary>
        /// <remarks>
        /// Borra solo el encabezado; los productos se borran con `DeleteDetail`. Devuelve las filas borradas:
        /// `0` significa que no había nada que borrar. No se puede deshacer.
        /// </remarks>
        [HttpDelete]
        [Route("Delete/{cmpy}/{num}/{reg}/{teri}")]
        public int Delete(string cmpy, string num, string reg, string teri)
        {
            return _devolucionesQueries.Delete(cmpy, num, reg, teri);
        }

        /// <summary>Quitar un producto de una devolución</summary>
        /// <remarks>
        /// Devuelve las filas borradas: `0` significa que no había nada que borrar. No se puede deshacer.
        /// </remarks>
        [HttpDelete]
        [Route("DeleteDetailByProd/{cmpy}/{num}/{reg}/{teri}/{part}")]
        public int DeleteDetailByProd(string cmpy, string num, string reg, string teri, string part)
        {
            return _devolucionesQueries.DeleteDetailByProd(cmpy, num, reg, teri, part);
        }

        /// <summary>Borrar todos los productos de una devolución</summary>
        /// <remarks>
        /// Deja el encabezado. Devuelve las filas borradas: `0` significa que no había nada que borrar. No se
        /// puede deshacer.
        /// </remarks>
        [HttpDelete]
        [Route("DeleteDetail/{cmpy}/{num}/{reg}/{teri}")]
        public int DeleteDetail(string cmpy, string num, string reg, string teri)
        {
            return _devolucionesQueries.DeleteDetail(cmpy, num, reg, teri);
        }

    }
}

