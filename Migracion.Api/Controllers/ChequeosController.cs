using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Migracion.Models;
using Migracion.Models.Command;
using Migracion.Persistence.DataBase;
using Migracion.Service.Queries;
using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace Migracion.Api.Controllers
{
    /// <summary>Chequeo de precios de productos en el punto de venta.</summary>
    [Authorize]
    [Route("api/v1/[controller]")]
    [ApiController]
    public class ChequeosController : ControllerBase
    {
        private readonly IRCheDetalleQueries _rCheDetalleQueries;

        public ChequeosController(IRCheDetalleQueries rCheDetalleQueries)
        {
            _rCheDetalleQueries = rCheDetalleQueries;
        }

        /// <summary>Consultar los productos de un chequeo de precios</summary>
        /// <remarks>
        /// Devuelve los precios encontrados, con la descripción del producto, la imagen y el fabricante.
        /// </remarks>
        [HttpGet]
        [Route("GetListDetail/{cmpy}/{codusu}/{consec}")]
        public async Task<List<mob_rcheqdetalleE>> GetList(string cmpy, string codusu, string consec)
        {
            return await _rCheDetalleQueries.GetList(cmpy, codusu, consec);
            
        }

        /// <summary>Listar los productos chequeados entre dos fechas</summary>
        /// <remarks>
        /// Devuelve los precios encontrados en todos los chequeos del usuario en ese periodo.
        /// </remarks>
        [HttpGet]
        [Route("GetListDetailByDate/{cmpy}/{codusu}/{fechaIni}/{fechaFin}")]
        public async Task<List<mob_rcheqdetalleE>> GetListDetailByDate(string cmpy, string codusu, string fechaIni, string fechaFin)
        {
            return await _rCheDetalleQueries.GetListDetailByDate(cmpy, codusu, fechaIni, fechaFin);
            
        }

        /// <summary>Consultar el chequeo de un cliente</summary>
        /// <remarks>
        /// Devuelve el encabezado del chequeo hecho en la sucursal.
        /// </remarks>
        [HttpGet]
        [Route("GetListChequeos/{cmpy}/{cust}/{succli}/{consec}")]
        public async Task<List<mob_rchequeoE>> GetListChequeos(string cmpy, string cust, string succli, string consec)
        {
            return await _rCheDetalleQueries.GetListChequeos(cmpy, cust, succli, consec);
            
        }

        /// <summary>Listar los chequeos de un usuario entre dos fechas</summary>
        /// <remarks>
        /// Devuelve solo los encabezados.
        /// </remarks>
        [HttpGet]
        [Route("GetListChequeosByDate/{cmpy}/{codusu}/{fechaIni}/{fechaFin}")]
        public async Task<List<mob_rchequeoE>> GetListChequeosByDate(string cmpy, string codusu, string fechaIni, string fechaFin)
        {
            return await _rCheDetalleQueries.GetListByDate(cmpy, codusu, fechaIni, fechaFin);
            
        }

        /// <summary>Agregar un producto a un chequeo</summary>
        /// <remarks>
        /// Guarda el precio encontrado. Si el producto ya está en el chequeo no lo modifica y responde `0`.
        /// </remarks>
        [HttpPost]
        [Route("InsertDetail")]
        public int InsertDetail(mob_rcheqdetalleCommand chequedetalle)
        {
            return _rCheDetalleQueries.InsertDetail(chequedetalle);
        }

        /// <summary>Guardar el encabezado de un chequeo</summary>
        /// <remarks>
        /// Los productos se envían aparte con `InsertDetail`. Si ya existe un registro con la misma clave
        /// (compañía, usuario y consecutivo), no lo modifica y responde `0`. Devuelve `1` cuando lo guardó.
        /// </remarks>
        [HttpPost]
        [Route("Insert")]
        public int Insert(mob_rchequeoCommand chequeo)
        {
            return _rCheDetalleQueries.Insert(chequeo);
        }

        /// <summary>Actualizar un producto de un chequeo</summary>
        /// <remarks>
        /// La compañía y el usuario van en la ruta; el resto, en el cuerpo. Busca el registro por compañía,
        /// usuario, consecutivo, fabricante y producto. Devuelve las filas actualizadas: `0` significa que no
        /// existía.
        /// </remarks>
        [HttpPut]
        [Route("UpdateDetail/{cmpy}/{codusu}")]
        public int UpdateDetail(mob_rcheqdetalleCommand chequedetalle, string cmpy, string codusu)
        {
            return _rCheDetalleQueries.UpdateDetail(chequedetalle, codusu, cmpy);
        }

        /// <summary>Actualizar el encabezado de un chequeo</summary>
        /// <remarks>
        /// Busca el registro por compañía, usuario, consecutivo, cliente y sucursal. Devuelve las filas
        /// actualizadas: `0` significa que no existía.
        /// </remarks>
        [HttpPut]
        [Route("Update")]
        public int Update(mob_rchequeoCommand chequeo)
        {
            return _rCheDetalleQueries.Update(chequeo);
        }

        /// <summary>Quitar un producto de un chequeo</summary>
        /// <remarks>
        /// Devuelve las filas borradas: `0` significa que no había nada que borrar. No se puede deshacer.
        /// </remarks>
        [HttpDelete]
        [Route("DeleteDetailFabricante/{cmpy}/{consec}/{codusu}/{codprofab}")]
        public int DeleteDetailFabricante(string cmpy, string consec, string codusu, string codprofab)
        {
            return _rCheDetalleQueries.DeleteDetailFabricante(cmpy, consec, codusu, codprofab);
        }

        /// <summary>Borrar todos los productos de un chequeo</summary>
        /// <remarks>
        /// Deja el encabezado. Devuelve las filas borradas: `0` significa que no había nada que borrar. No se
        /// puede deshacer.
        /// </remarks>
        [HttpDelete]
        [Route("DeleteDetail/{cmpy}/{consec}/{codusu}")]
        public int DeleteDetail(string cmpy, string consec, string codusu)
        {
            return _rCheDetalleQueries.DeleteDetail(cmpy, consec, codusu);
        }

        /// <summary>Borrar el encabezado de un chequeo</summary>
        /// <remarks>
        /// Borra solo el encabezado; los productos se borran con `DeleteDetail`. Devuelve las filas borradas:
        /// `0` significa que no había nada que borrar. No se puede deshacer.
        /// </remarks>
        [HttpDelete]
        [Route("Delete/{cmpy}/{consec}/{codusu}")]
        public int Delete(string cmpy, string consec, string codusu)
        {
            return _rCheDetalleQueries.Delete(cmpy, consec, codusu);
        }

    }
}
