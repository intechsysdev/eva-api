using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Migracion.Models;
using Migracion.Models.Dtos;
using Migracion.Persistence.DataBase;
using Migracion.Service.Queries;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.RegularExpressions;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace Migracion.Api.Controllers
{
    /// <summary>Inventario tomado en el punto de venta y existencias en bodega.</summary>
    [Authorize]
    [Route("api/v1/[controller]")]
    [ApiController]
    public class InventariosController : ControllerBase
    {
        private readonly IInventariosQueries _inventariosQueries;

        public InventariosController(IInventariosQueries inventariosQueries)
        {
            _inventariosQueries = inventariosQueries;
        }

        /// <summary>Consultar una toma de inventario</summary>
        /// <remarks>
        /// Devuelve el encabezado de la toma hecha en la sucursal.
        /// </remarks>
        [HttpGet]
        [Route("GetListByConsec/{cmpy}/{cust}/{succli}/{consec}")]
        public async Task<List<mob_rcheqinventariosE>> GetListByConsec(string cmpy, string cust, string succli, int consec)
        {
            return await _inventariosQueries.GetListByConsec(cmpy, cust, succli, consec);
            
        }

        /// <summary>Listar las tomas de inventario de un cliente</summary>
        /// <remarks>
        /// Devuelve los encabezados de todas las tomas de la sucursal.
        /// </remarks>
        [HttpGet]
        [Route("GetListByCliente/{cmpy}/{cust}/{succli}")]
        public async Task<List<mob_rcheqinventariosE>> GetListByCliente(string cmpy, string cust, string succli)
        {
            return await _inventariosQueries.GetListByCliente(cmpy, cust, succli);
        }

        /// <summary>Consultar una toma de inventario de un vendedor</summary>
        /// <remarks>
        /// Igual que la consulta por consecutivo, confirmando además quién la hizo.
        /// </remarks>
        [HttpGet]
        [Route("GetListByCodUsu/{cmpy}/{codusu}/{consec}/{cust}/{succli}")]
        public async Task<List<mob_rcheqinventariosE>> GetListByCodUsu(string cmpy, string codusu, int consec, string cust, string succli)
        {
            return await _inventariosQueries.GetListByCodUsu(cmpy, codusu, consec, cust, succli);
            
        }

        /// <summary>Consultar los productos de una toma de inventario</summary>
        /// <remarks>
        /// Devuelve las cantidades contadas en lineal y en bodega.
        /// </remarks>
        [HttpGet]
        [Route("GetDetail/{cmpy}/{codusu}/{consec}")]
        public async Task<List<mob_rcheqinvdetalleE>> GetDetail(string cmpy, string codusu, int consec)
        {
            return await _inventariosQueries.GetDetail(cmpy, codusu, consec);
            
        }

        /// <summary>Consultar un producto de una toma de inventario</summary>
        /// <remarks>
        /// Devuelve lo contado para un solo producto.
        /// </remarks>
        [HttpGet]
        [Route("GetDetailById/{cmpy}/{codusu}/{consec}/{id}")]
        public async Task<List<mob_rcheqinvdetalleE>> GetDetailById(string cmpy, string codusu, int consec, string id)
        {
            return await _inventariosQueries.GetDetailById(cmpy, codusu, consec, id);
            
        }

        /// <summary>Listar las existencias en bodega</summary>
        /// <remarks>
        /// Devuelve por producto el inventario total, el estado del stock y la disponibilidad. No es lo contado
        /// en el punto de venta.
        /// </remarks>
        [HttpGet]
        [Route("GetListByCompany/{cmpy}")]
        public async Task<List<InventarioStockDto>> GetListByCompany(string cmpy)
        {
            return await _inventariosQueries.GetListByCompany(cmpy);
        }

        /// <summary>Consultar las existencias de un producto</summary>
        /// <remarks>
        /// Devuelve el inventario disponible de un solo producto.
        /// </remarks>
        [HttpGet]
        [Route("GetByProducto/{cmpy}/{codProducto}")]
        public async Task<InventarioStockDto> GetByProducto(string cmpy, string codProducto)
        {
            return await _inventariosQueries.GetByProducto(cmpy, codProducto);
        }

        /// <summary>Guardar el encabezado de una toma de inventario</summary>
        /// <remarks>
        /// Los productos se envían aparte con `InsertDetail`. Si ya existe un registro con la misma clave
        /// (compañía, usuario, consecutivo y fecha), no lo modifica y responde `0`. Devuelve `1` cuando lo
        /// guardó.
        /// </remarks>
        [HttpPost]
        [Route("Insert")]
        public int Insert(mob_rcheqinventariosE inventario)
        {
            return _inventariosQueries.Insert(inventario);
        }

        /// <summary>Agregar un producto a una toma de inventario</summary>
        /// <remarks>
        /// Si ya existe un registro con la misma clave (compañía, consecutivo, usuario y producto), no lo
        /// modifica y responde `0`. Devuelve `1` cuando lo guardó.
        /// </remarks>
        [HttpPost]
        [Route("InsertDetail")]
        public int InsertDetail(mob_rcheqinvdetalleE detalle)
        {
            return _inventariosQueries.InsertDetail(detalle);
        }

        /// <summary>Actualizar el encabezado de una toma de inventario</summary>
        /// <remarks>
        /// Busca el registro por compañía, usuario, consecutivo, cliente y sucursal. Devuelve las filas
        /// actualizadas: `0` significa que no existía.
        /// </remarks>
        [HttpPut]
        [Route("Update")]
        public int Update(mob_rcheqinventariosE item)
        {
            return _inventariosQueries.Update(item);
        }

        /// <summary>Actualizar un producto de una toma de inventario</summary>
        /// <remarks>
        /// Actualiza las cantidades en lineal y bodega y la observación. Busca el registro por compañía,
        /// usuario, consecutivo y producto. Devuelve las filas actualizadas: `0` significa que no existía.
        /// </remarks>
        [HttpPut]
        [Route("UpdateDetail")]
        public int UpdateDetail(mob_rcheqinvdetalleE item)
        {
            return _inventariosQueries.UpdateDetail(item);
        }

        /// <summary>Borrar el encabezado de una toma de inventario</summary>
        /// <remarks>
        /// Borra solo el encabezado; los productos se borran con `DeleteDetail`. Devuelve las filas borradas:
        /// `0` significa que no había nada que borrar. No se puede deshacer.
        /// </remarks>
        [HttpDelete]
        [Route("Delete/{cmpy}/{consec}/{codUsu}")]
        public int Delete(string cmpy, string consec, string codUsu)
        {
            return _inventariosQueries.Delete(cmpy, consec, codUsu);
        }

        /// <summary>Borrar todos los productos de una toma de inventario</summary>
        /// <remarks>
        /// Deja el encabezado. Devuelve las filas borradas: `0` significa que no había nada que borrar. No se
        /// puede deshacer.
        /// </remarks>
        [HttpDelete]
        [Route("DeleteDetail/{cmpy}/{consec}/{codUsu}")]
        public int DeleteDetail(string cmpy, string consec, string codUsu)
        {
            return _inventariosQueries.DeleteDetail(cmpy, consec, codUsu);
        }

        /// <summary>Quitar un producto de una toma de inventario</summary>
        /// <remarks>
        /// Devuelve las filas borradas: `0` significa que no había nada que borrar. No se puede deshacer.
        /// </remarks>
        [HttpDelete]
        [Route("DeleteDetailByProd/{cmpy}/{consec}/{codUsu}/{id}")]
        public int DeleteDetailByProd(string cmpy, string consec, string codUsu, string id)
        {
            return _inventariosQueries.DeleteDetailByProd(cmpy, consec, codUsu, id);
        }

    }
}
