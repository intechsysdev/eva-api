using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Migracion.Models;
using Migracion.Models.Command;
using Migracion.Persistence.DataBase;
using Migracion.Service.Queries;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace Migracion.Api.Controllers
{
    /// <summary>Productos y precios de otros fabricantes, para el chequeo de precios en el punto de venta.</summary>
    [Authorize]
    [Route("api/v1/[controller]")]
    [ApiController]
    public class ProductosPreciosController : ControllerBase
    {
        private readonly IProductosPreciosQueries _productosPreciosQueries;

        public ProductosPreciosController(IProductosPreciosQueries productosPreciosQueries)
        {
            _productosPreciosQueries = productosPreciosQueries;
        }

        /// <summary>Buscar productos por fabricante y marca</summary>
        /// <remarks>
        /// Devuelve los productos registrados de esa marca.
        /// </remarks>
        [HttpGet]
        [Route("GetListByMarca/{cmpy}/{codfab}/{marca}")]
        public async Task<List<mob_rprodpreciosE>> GetListByMarca(string cmpy, string codfab, string marca)
        {
            return await _productosPreciosQueries.GetListByMarca(cmpy, codfab, marca);
            
        }

        /// <summary>Buscar un producto por fabricante y código</summary>
        /// <remarks>
        /// Devuelve el producto con su precio registrado.
        /// </remarks>
        [HttpGet]
        [Route("GetListByCodigo/{cmpy}/{codfab}/{codigo}")]
        public async Task<List<mob_rprodpreciosE>> GetListByCodigo(string cmpy, string codfab, string codigo)

        {
            return await _productosPreciosQueries.GetListByCodigo(cmpy, codfab, codigo);
            
        }

        /// <summary>Buscar un producto por código de barras</summary>
        /// <remarks>
        /// Úselo al leer el código de barras (EAN) con la cámara.
        /// </remarks>
        [HttpGet]
        [Route("GetListByEan/{cmpy}/{ean}")]
        public async Task<List<mob_rprodpreciosE>> GetListByEan(string cmpy, string ean)

        {
            return await _productosPreciosQueries.GetListByEan(cmpy, ean);
            
        }

        /// <summary>Registrar un producto de otro fabricante</summary>
        /// <remarks>
        /// Si ya existe un registro con la misma clave (compañía, fabricante y código), no lo modifica y
        /// responde `0`. Devuelve `1` cuando lo guardó.
        /// </remarks>
        [HttpPost]
        [Route("Insert")]
        public int Insert(mob_rprodpreciosCommand precio)
        {
            return _productosPreciosQueries.Insert(precio);
        }

        /// <summary>Actualizar un producto de otro fabricante</summary>
        /// <remarks>
        /// Busca el registro por compañía, fabricante y código. Devuelve las filas actualizadas: `0` significa
        /// que no existía.
        /// </remarks>
        [HttpPut]
        [Route("Update")]
        public int Update(mob_rprodpreciosCommand item)
        {
            return _productosPreciosQueries.Update(item);
        }
    }
}
