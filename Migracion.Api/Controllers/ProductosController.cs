using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Migracion.Api.Models;
using Migracion.Models;
using Migracion.Persistence.DataBase;
using Migracion.Service.Queries;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace Migracion.Api.Controllers
{
    /// <summary>Catálogo de productos: listas por vendedor, línea y sublínea, fotos y recomendados.</summary>
    [Authorize]
    [Route("api/v1/[controller]")]
    [ApiController]
    public class ProductosController : ControllerBase
    {
        private readonly IProductosQueries _productosQueries;

        public ProductosController(IProductosQueries productosQueries)
        {
            _productosQueries = productosQueries;
        }

        /// <summary>Cambiar la foto de un producto</summary>
        /// <remarks>
        /// Guarda la dirección de la foto en el producto. El archivo se sube antes con `FileUpload/Upload`. La
        /// URL admite hasta 100 caracteres.
        ///
        /// Responde 400 si falta un dato o la URL es muy larga, y 404 si el producto no existe.
        /// </remarks>
        // Apunta rpr_urlimagen al archivo recien cargado.
        // La URL llega armada desde el SPA, que la deduce de las fotos que ya
        // se muestran. No se compone aqui con FileSettings.UrlPath porque esa
        // configuracion es la carpeta de disco donde FileUpload escribe
        // (C:\Imagenes\eva), no la direccion web de las imagenes.
        [HttpPost]
        [Route("UpdateImagen")]
        public ActionResult<int> UpdateImagen([FromBody] ActualizarImagenDto datos)
        {
            if (datos == null || string.IsNullOrWhiteSpace(datos.cmpy) ||
                string.IsNullOrWhiteSpace(datos.id) || string.IsNullOrWhiteSpace(datos.url))
            {
                return BadRequest("cmpy, id y url son obligatorios.");
            }

            var url = datos.url.Trim();

            // rpr_urlimagen esta declarada con 100 caracteres: si se pasa, DB2
            // truncaria la URL en silencio y la foto quedaria inalcanzable.
            if (url.Length > 100)
            {
                return BadRequest($"La URL resultante tiene {url.Length} caracteres y el campo admite 100: {url}");
            }

            var filas = _productosQueries.UpdateImagen(datos.cmpy, datos.id, url);
            if (filas == 0) return NotFound("No se encontró el producto.");
            return filas;
        }

        /// <summary>Listar los puntos por producto</summary>
        /// <remarks>
        /// Devuelve los puntos que otorga cada producto.
        /// </remarks>
        [HttpGet]
        [Route("GetListPoints/{cmpy}")]
        public async Task<List<mob_rprodpuntoE>> GetListPoints(string cmpy)
        {
            return await _productosQueries.GetProdPuntosLis(cmpy);

        }

        /// <summary>Listar los productos de un depósito</summary>
        /// <remarks>
        /// Devuelve los productos que maneja el depósito.
        /// </remarks>
        [HttpGet]
        [Route("GetListDeposits/{cmpy}/{custdep}")]
        public async Task<List<mob_rproddepositoE>> GetListDeposits(string cmpy, string custdep)
        {
            return await _productosQueries.GetListDeposits(cmpy, custdep);
            
        }

        /// <summary>Listar los productos de una línea</summary>
        /// <remarks>
        /// Devuelve el catálogo de la línea, sin importar qué vendedor los tenga asignados.
        /// </remarks>
        [HttpGet]
        [Route("GetList/{cmpy}/{linea}")]
        public async Task<List<mob_rproductosE>> GetList(string cmpy, string linea)
        {
            return await _productosQueries.GetList(cmpy, linea);
            
        }

        /// <summary>Listar los productos de una sublínea</summary>
        /// <remarks>
        /// Devuelve el catálogo de la sublínea, sin importar qué vendedor los tenga asignados.
        /// </remarks>
        [HttpGet]
        [Route("GetListBySubL/{cmpy}/{linea}/{subl}")]
        public async Task<List<mob_rproductosE>> GetListBySubL(string cmpy, string linea, string subl)
        {
            return await _productosQueries.GetListBySubL(cmpy, linea, subl);
            
        }

        /// <summary>Listar los productos de un vendedor</summary>
        /// <remarks>
        /// Devuelve solo los productos que el vendedor tiene asignados. Es la consulta que usa la
        /// sincronización de la app.
        /// </remarks>
        [HttpGet]
        [Route("GetListByVendedor/{cmpy}/{codUsu}")]
        public async Task<List<mob_rprodvendedorE>> GetListByVendedor(string cmpy, string codUsu)
        {
            return await _productosQueries.GetListByVendedor(cmpy, codUsu);
            
        }

        /// <summary>Listar todos los productos de la compañía</summary>
        /// <remarks>
        /// Devuelve el catálogo completo. Es la consulta que usa el portal; la respuesta puede ser grande.
        /// </remarks>
        [HttpGet]
        [Route("GetListAll/{cmpy}")]
        public async Task<List<mob_rprodvendedorE>> GetListAll(string cmpy)
        {
            return await _productosQueries.GetListAll(cmpy);

        }


        /// <summary>Listar los productos de un vendedor en una línea</summary>
        /// <remarks>
        /// Productos asignados al vendedor, limitados a una línea.
        /// </remarks>
        [HttpGet]
        [Route("GetListByVendedorLinea/{cmpy}/{codUsu}/{linea}")]
        public async Task<List<mob_rprodvendedorE>> GetListByVendedorLinea(string cmpy, string codUsu, string linea)
        {
            return await _productosQueries.GetListByVendedorLinea(cmpy, codUsu, linea);
            
        }

        /// <summary>Listar los productos de un vendedor en una sublínea</summary>
        /// <remarks>
        /// Productos asignados al vendedor, limitados a una sublínea.
        /// </remarks>
        [HttpGet]
        [Route("GetListByVendedorSubLinea/{cmpy}/{codUsu}/{linea}/{subl}")]
        public async Task<List<mob_rprodvendedorE>> GetListByVendedorLinea(string cmpy, string codUsu, string linea, string subl)
        {
            return await _productosQueries.GetListByVendedorSubLinea(cmpy, codUsu, linea, subl);
            
        }

        /// <summary>Listar las sublíneas de la compañía</summary>
        /// <remarks>
        /// Devuelve lo mismo que `SubLineas/GetList`.
        /// </remarks>
        [HttpGet]
        [Route("GetListSubLines/{cmpy}")]
        public async Task<List<mob_rsublineasE>> GetListSubLines(string cmpy)
        {
            return await _productosQueries.GetListSubLines(cmpy);
            
        }

        /// <summary>Listar las sublíneas que maneja un vendedor</summary>
        /// <remarks>
        /// Solo trae las sublíneas en las que el vendedor tiene productos asignados.
        /// </remarks>
        [HttpGet]
        [Route("GetListSubLinesByCodUsu/{cmpy}/{codUsu}")]
        public async Task<List<mob_rsublineasE>> GetListSubLinesByCodUsu(string cmpy, string codUsu)
        {
            return await _productosQueries.GetListSubLinesByCodUsu(cmpy, codUsu);
            
        }

        /// <summary>Consultar los productos gancho de un cliente</summary>
        /// <remarks>
        /// Devuelve los productos recomendados para ofrecerle a esa sucursal.
        /// </remarks>
        [HttpGet]
        [Route("GetProdGancho/{cmpy}/{reg}/{teri}/{cust}/{succli}")]
        public async Task<List<mob_prodganchoE>> GetProdGancho(string cmpy, string reg, string teri, string cust, string succli)
        {
            return await _productosQueries.GetProdGancho(cmpy, reg, teri, cust, succli);
            
        }
    }
}
