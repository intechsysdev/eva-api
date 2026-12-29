using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Migracion.Models;
using Migracion.Models.Command;
using Migracion.Models.Dtos;
using Migracion.Persistence.DataBase;
using Migracion.Service.Queries;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace Migracion.Api.Controllers
{
    /// <summary>Pedidos que el transferencista toma para que los despache un depósito.</summary>
    [Authorize]
    [Route("api/v1/[controller]")]
    [ApiController]
    public class TransferenciasController : ControllerBase
    {
        private readonly ITransferenciasQueries _transferenciasQueries;

        public TransferenciasController(ITransferenciasQueries transferenciasQueries)
        {
            _transferenciasQueries = transferenciasQueries;
        }

        /// <summary>Consultar un producto de una transferencia</summary>
        /// <remarks>
        /// Devuelve la línea del producto dentro de la transferencia.
        /// </remarks>
        [HttpGet]
        [Route("GetListDetail/{cmpy}/{codUsu}/{tipo}/{id}/{num}")]
        public async Task<List<mob_rtransdetE>> GetListDetail(string cmpy, string codUsu, string tipo, string id, string num)
        {
            return await _transferenciasQueries.GetListDetail(cmpy, codUsu, tipo, id, num);
            
        }

        /// <summary>Consultar los productos de una transferencia</summary>
        /// <remarks>
        /// Devuelve todas las líneas de la transferencia.
        /// </remarks>
        [HttpGet]
        [Route("GetListDetailHis/{cmpy}/{codUsu}/{num}/{tipo}")]
        public async Task<List<mob_rtransdet_hisE>> GetListDetailHis(string cmpy, string codUsu, string num, string tipo)
        {
            return await _transferenciasQueries.GetListDetailHis(cmpy, codUsu, num, tipo);
            
        }

        /// <summary>Consultar el encabezado de una transferencia</summary>
        /// <remarks>
        /// Busca por usuario, tipo y número.
        /// </remarks>
        [HttpGet]
        [Route("GetList/{cmpy}/{codUsu}/{tipo}/{num}")]
        public async Task<List<mob_rtransferenciaE>> GetList(string cmpy, string codUsu, string tipo, string num)
        {
            return await _transferenciasQueries.GetList(cmpy, codUsu, tipo, num);
            
        }

        /// <summary>Listar las últimas transferencias de un cliente</summary>
        /// <remarks>
        /// Devuelve los encabezados más recientes de la sucursal con un depósito, del más nuevo al más antiguo.
        /// `numero` indica cuántos traer.
        /// </remarks>
        [HttpGet]
        [Route("GetListHis/{numero}/{cmpy}/{codUsu}/{tipo}/{cus}/{succli}/{dep}")]
        public async Task<List<mob_rtransferencia_hisE>> GetListHis(string numero,string cmpy, string codUsu, string tipo, string cus, string succli, string dep)
        {
            return await _transferenciasQueries.GetListHis(numero, cmpy, codUsu, tipo, cus, succli, dep);
            
        }

        /// <summary>Listar las últimas transferencias de un cliente con sus productos</summary>
        /// <remarks>
        /// Une en una sola llamada el encabezado y las líneas de cada transferencia.
        /// </remarks>
        [HttpGet]
        [Route("GetFullListHis/{numero}/{cmpy}/{codUsu}/{tipo}/{cus}/{succli}/{dep}")]
        public async Task<List<mob_transferencia_full_dto>> GetFullListHis(string numero, string cmpy, string codUsu, string tipo, string cus, string succli, string dep)
        {
            return await _transferenciasQueries.GetFullHis(numero, cmpy, codUsu, tipo, cus, succli, dep);

        }

        /// <summary>Listar los depósitos usados por cliente</summary>
        /// <remarks>
        /// Devuelve, sin repetir, con qué depósito y tipo ha hecho transferencias cada cliente del usuario.
        /// </remarks>
        [HttpGet]
        [Route("GetListDeposito/{codUsu}")]
        public async Task<List<mob_rtransferenciahisE>> GetListDeposito(string codUsu)
        {
            return await _transferenciasQueries.GetListHisDeposit(codUsu);
            
        }

        /// <summary>Agregar un producto a una transferencia</summary>
        /// <remarks>
        /// Si ya existe un registro con la misma clave (compañía, usuario, tipo, producto y número), no lo
        /// modifica y responde `0`. Devuelve `1` cuando lo guardó.
        /// </remarks>
        [HttpPost]
        [Route("InsertDetail")]
        public int InsertDetalle(mob_rtransdetCommand detalle)
        {
            return _transferenciasQueries.InsertDetail(detalle);
        }

        /// <summary>Guardar el encabezado de una transferencia</summary>
        /// <remarks>
        /// Los productos se envían aparte con `InsertDetail`. Si ya existe un registro con la misma clave
        /// (compañía, usuario, tipo y número), no lo modifica y responde `0`. Devuelve `1` cuando lo guardó.
        /// </remarks>
        [HttpPost]
        [Route("Insert")]
        public int Insert(mob_rtransferenciaE transferencia)
        {
            return _transferenciasQueries.Insert(transferencia);
        }

        /// <summary>Actualizar un producto de una transferencia</summary>
        /// <remarks>
        /// Busca el registro por compañía, usuario, tipo, producto y número. Devuelve las filas actualizadas:
        /// `0` significa que no existía.
        /// </remarks>
        [HttpPut]
        [Route("UpdateDetail")]
        public int UpdateDetalle(mob_rtransdetCommand detalle)
        {
            return _transferenciasQueries.UpdateDetail(detalle);
        }

        /// <summary>Actualizar los totales de una transferencia</summary>
        /// <remarks>
        /// Actualiza fechas, valores, descuento, IVA, total y observación. Busca el registro por compañía,
        /// usuario, tipo, número, cliente y sucursal. Devuelve las filas actualizadas: `0` significa que no
        /// existía.
        /// </remarks>
        [HttpPut]
        [Route("Update")]
        public int Update(mob_rtransferenciaE transferencia)
        {
            return _transferenciasQueries.Update(transferencia);
        }

        /// <summary>Borrar el encabezado de una transferencia</summary>
        /// <remarks>
        /// Borra solo el encabezado; los productos se borran con `DeleteDetail`. Devuelve las filas borradas:
        /// `0` significa que no había nada que borrar. No se puede deshacer.
        /// </remarks>
        [HttpDelete]
        [Route("Delete/{cmpy}/{num}/{tipo}/{codUsu}")]
        public int Delete(string cmpy, string num, string tipo, string codusu)
        {
            return _transferenciasQueries.Delete(cmpy, num, tipo, codusu);
        }


        /// <summary>Quitar un producto de una transferencia</summary>
        /// <remarks>
        /// Devuelve las filas borradas: `0` significa que no había nada que borrar. No se puede deshacer.
        /// </remarks>
        [HttpDelete]
        [Route("DeleteDetailByProd/{cmpy}/{num}/{tipo}/{codUsu}/{id}")]
        public int DeleteDetailByProd(string cmpy, string num, string tipo, string codusu, string id)
        {
            return _transferenciasQueries.DeleteDetailByProd(cmpy, num, tipo, codusu, id);
        }

        /// <summary>Borrar todos los productos de una transferencia</summary>
        /// <remarks>
        /// Deja el encabezado. Devuelve las filas borradas: `0` significa que no había nada que borrar. No se
        /// puede deshacer.
        /// </remarks>
        [HttpDelete]
        [Route("DeleteDetail/{cmpy}/{num}/{tipo}/{codUsu}")]
        public int DeleteDetail(string cmpy, string num, string tipo, string codusu)
        {
            return _transferenciasQueries.DeleteDetail(cmpy, num, tipo, codusu);
        }
    }
}
