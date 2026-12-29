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
    /// <summary>Pedidos tomados en la app: envío, consulta, histórico y borrado.</summary>
    [Authorize]
    [Route("api/v1/[controller]")]
    [ApiController]
    public class PedidosController : ControllerBase
    {
        private readonly IPedidosQueries _pedidosQueries;
        private readonly Migracion.Service.Bonificados.IBonificadosPedidoService _bonificados;
        private readonly ILogger<PedidosController> _logger;

        public PedidosController(IPedidosQueries pedidosQueries,
            Migracion.Service.Bonificados.IBonificadosPedidoService bonificados,
            ILogger<PedidosController> logger)
        {
            _pedidosQueries = pedidosQueries;
            _bonificados = bonificados;
            _logger = logger;
        }

        /// <summary>Listar los clientes de un vendedor que tienen pedidos</summary>
        /// <remarks>
        /// Devuelve cliente y sucursal, sin repetir, de quienes tienen al menos un pedido en ese territorio.
        /// Devuelve los clientes, no los pedidos.
        /// </remarks>
        [HttpGet]
        [Route("GetByUser/{cmpy}/{codUsu}/{reg}/{teri}")]
        public async Task<List<mob_rcustmainSimp>> GetByUser(string cmpy, string codUsu, string reg, string teri)
        {
            return await _pedidosQueries.GetByUser(cmpy, codUsu, reg, teri);
            
        }

        /// <summary>Consultar un pedido de un cliente</summary>
        /// <remarks>
        /// Devuelve el encabezado del pedido. Sirve para confirmar que un pedido llegó y ver si ya fue
        /// procesado (`orh_marca` en `S`).
        /// </remarks>
        [HttpGet]
        [Route("GetByClient/{cmpy}/{teri}/{reg}/{cust}/{ship}/{num}")]
        public async Task<List<mob_rordheadE>> GetByClient(string cmpy, string teri, string reg, string cust, string ship, string num)
        {
            return await _pedidosQueries.GetByClient(cmpy, teri, reg, cust, ship, num);
            
        }

        /// <summary>Consultar la factura de un pedido en el ERP</summary>
        /// <remarks>
        /// Cruza el pedido de EVA con el pedido del ERP para saber en qué estado va y si ya se facturó.
        /// </remarks>
        [HttpGet]
        [Route("GetByFactIbes/{cmpy}/{teri}/{reg}/{cust}/{ship}/{num}")]
        public async Task<List<mob_fact_pedido_eva_Dto>> GetByFactIbes(string cmpy, string teri, string reg, string cust, string ship, string num)
        {
            return await _pedidosQueries.GetByFactIbes(cmpy, teri, reg, cust, ship, num);
        }

        /// <summary>Consultar un pedido por número y fecha</summary>
        /// <remarks>
        /// Devuelve el encabezado que coincide en número y fecha de entrada.
        /// </remarks>
        [HttpGet]
        [Route("GetByDate/{cmpy}/{reg}/{teri}/{num}/{entdt}")]
        public async Task<List<mob_rordheadE>> GetByDate(string cmpy, string reg, string teri, string num, string entdt)
        {
            return await _pedidosQueries.GetByDate(cmpy, reg, teri, num, entdt);
            
        }

        /// <summary>Consultar un pedido por número</summary>
        /// <remarks>
        /// Devuelve el encabezado del pedido.
        /// </remarks>
        [HttpGet]
        [Route("GetByReg/{cmpy}/{reg}/{teri}/{num}")]
        public async Task<List<mob_rordheadE>> GetByReg(string cmpy, string reg, string teri, string num)
        {
            return await _pedidosQueries.GetByReg(cmpy, reg, teri, num);
            
        }

        /// <summary>Consultar los productos de un pedido</summary>
        /// <remarks>
        /// Devuelve todas las líneas del pedido.
        /// </remarks>
        [HttpGet]
        [Route("GetDetail/{cmpy}/{reg}/{teri}/{num}")]
        public async Task<List<mob_rordlineE>> GetDetail(string cmpy, string reg, string teri, string num)
        {
            return await _pedidosQueries.GetDetail(cmpy, reg, teri, num);
            
        }

        /// <summary>Consultar una línea exacta de un pedido</summary>
        /// <remarks>
        /// Busca por producto, nivel y fecha. El nivel distingue las líneas repetidas de un mismo producto, por
        /// ejemplo la vendida y la bonificada.
        /// </remarks>
        [HttpGet]
        [Route("GetDetailByProduct/{cmpy}/{reg}/{teri}/{num}/{part}/{level}/{endtdt}")]
        public async Task<List<mob_rordlineE>> GetDetailByProduct(string cmpy, string reg, string teri, string num, string part, string level, string endtdt)
        {
            return await _pedidosQueries.GetDetailByProduct(cmpy, reg, teri, num, part, level, endtdt);
            
        }

        /// <summary>Consultar un producto dentro de un pedido</summary>
        /// <remarks>
        /// Devuelve todas las líneas de ese producto en el pedido, de cualquier nivel.
        /// </remarks>
        [HttpGet]
        [Route("GetDetailByPart/{cmpy}/{reg}/{teri}/{num}/{part}")]
        public async Task<List<mob_rordlineE>> GetDetailByPart(string cmpy, string reg, string teri, string num, string part)
        {
            return await _pedidosQueries.GetDetailByPart(cmpy, reg, teri, num, part);
            
        }

        /// <summary>Listar los últimos pedidos de un cliente</summary>
        /// <remarks>
        /// Devuelve los encabezados de los pedidos más recientes de la sucursal, del más nuevo al más antiguo.
        /// `numero` indica cuántos traer.
        /// </remarks>
        [HttpGet]
        [Route("GetHis/{numero}/{cmpy}/{reg}/{teri}/{cust}/{ship}")]
        public async Task<List<mob_rordhead_hisE>> GetHis(int numero, string cmpy, string reg, string teri, string cust, string ship)
        {
            return await _pedidosQueries.GetHis(numero,cmpy,reg,teri,cust,ship);
        }

        /// <summary>Consultar los productos de un pedido histórico</summary>
        /// <remarks>
        /// Devuelve las líneas de un pedido que se obtuvo con `GetHis`.
        /// </remarks>
        [HttpGet]
        [Route("GetDetailHis/{cmpy}/{reg}/{teri}/{num}")]
        public async Task<List<mob_rordline_hisE>> GetDetailHis(string cmpy, string reg, string teri, string num)
        {
            return await _pedidosQueries.GetDetailHis(cmpy, reg, teri, num);
        }

        /// <summary>Listar los últimos pedidos de un cliente con sus productos</summary>
        /// <remarks>
        /// Une `GetHis` y `GetDetailHis` en una sola llamada: cada elemento trae `encabezado` y `list_detail`.
        /// Omite los pedidos sin productos. Con `numero` en 0 responde una lista vacía.
        /// </remarks>
        [HttpGet]
        [Route("GetFullHis/{numero}/{cmpy}/{reg}/{teri}/{cust}/{ship}")]
        public async Task<List<mob_pedido_full_Dto>> GetFullHis(int numero, string cmpy, string reg, string teri, string cust, string ship)
        {
            return await _pedidosQueries.GetFull(numero, cmpy, reg, teri, cust, ship);
        }

        /// <summary>Guardar solo el encabezado de un pedido</summary>
        /// <remarks>
        /// Para enviar un pedido completo use `InsertFull`, que lo guarda en un solo paso. Si ya existe un
        /// registro con la misma clave (compañía, territorio, número y fecha), no lo modifica y responde `0`.
        /// Devuelve `1` cuando lo guardó.
        /// </remarks>
        [HttpPost]
        [Route("Insert")]
        public int Insert(mob_rordheadE pedido)
        {
            return _pedidosQueries.Insert(pedido);
        }

        /// <summary>Guardar una línea de un pedido</summary>
        /// <remarks>
        /// Para enviar un pedido completo use `InsertFull`. Si ya existe un registro con la misma clave
        /// (compañía, territorio, número, producto, nivel y fecha), no lo modifica y responde `0`. Devuelve `1`
        /// cuando lo guardó.
        /// </remarks>
        [HttpPost]
        [Route("InsertDetail")]
        public int InsertDetail(mob_rordlineE detalle)
        {
            return _pedidosQueries.InsertDetail(detalle);
        }

        /// <summary>Enviar un pedido completo</summary>
        /// <remarks>
        /// **Es la forma recomendada de enviar un pedido.** Recibe el encabezado y todas las líneas, y guarda
        /// todo o nada.
        ///
        /// Qué pasa si el número ya existe:
        ///
        /// - Si el ERP ya lo procesó (`orh_marca` en `S`), no cambia nada y responde `1`.
        /// - Si aún no se ha procesado, lo reemplaza por el que llega.
        ///
        /// Por eso se puede reintentar sin duplicar, siempre que se conserve el mismo número. `1` significa que
        /// el pedido quedó guardado.
        ///
        /// El bloque `bonificacion` es opcional. Se revisa después de guardar el pedido: si un bonificado no
        /// cumple, se rechaza el bonificado, pero el pedido queda guardado.
        ///
        /// Los campos llave se envían con el prefijo `KEY_`. Ejemplo mínimo:
        ///
        /// ```json
        /// {
        ///   "encabezado": {
        ///     "KEY_orh_cmpy": "RE",
        ///     "KEY_orh_reg": "10",
        ///     "KEY_orh_teri": "1001",
        ///     "KEY_orh_num": "1",
        ///     "orh_entdt": "12/29/2026",
        ///     "orh_time": "10:30:00",
        ///     "orh_shpdt": "12/30/2026",
        ///     "orh_cust": "900123456",
        ///     "orh_ship": "1",
        ///     "orh_num2": 0,
        ///     "orh_marca": "N",
        ///     "orh_date": "12/29/2026"
        ///   },
        ///   "detalle": [
        ///     {
        ///       "KEY_orl_cmpy": "RE",
        ///       "KEY_orl_reg": "10",
        ///       "KEY_orl_teri": "1001",
        ///       "KEY_orl_num": "1",
        ///       "KEY_orl_entdt": "12/29/2026",
        ///       "orl_time": "10:30:00",
        ///       "orl_part": "PROD001",
        ///       "orl_qord": 12,
        ///       "orl_level": "1",
        ///       "orl_marca": "N",
        ///       "orl_date": "12/29/2026"
        ///     }
        ///   ]
        /// }
        /// ```
        /// </remarks>
        [HttpPost]
        [Route("InsertFull")]
        public async Task<int> InsertFull(mob_rordDto item)
        {
            var resultado = _pedidosQueries.InsertFull(item);

            // Bonificados: solo las versiones de la app que mandan el bloque
            // (una lista vacía quita los del envío anterior). Va después del
            // pedido y en su propia transacción: si falla, el pedido ya quedó
            // guardado y la app no lo reintenta por esto.
            if (item.bonificacion != null && item.encabezado != null)
            {
                try
                {
                    var revision = await _bonificados.RegistrarAsync(item.encabezado, item.bonificacion);
                    if (revision is { Valido: false })
                    {
                        _logger.LogWarning("Pedido {Num} ({Cmpy}): bonificados rechazados {Codigos}.",
                            item.encabezado.orh_num, item.encabezado.orh_cmpy,
                            string.Join(", ", revision.Violaciones.Select(v => $"{v.Regla} {v.Codigo}")));
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "No se registraron los bonificados del pedido {Num} ({Cmpy}).",
                        item.encabezado.orh_num, item.encabezado.orh_cmpy);
                }
            }

            return resultado;
        }




        /// <summary>Actualizar el encabezado de un pedido</summary>
        /// <remarks>
        /// No revisa si el ERP ya procesó el pedido. Busca el registro por compañía, región, territorio, número
        /// y fecha. Devuelve las filas actualizadas: `0` significa que no existía.
        /// </remarks>
        [HttpPut]
        [Route("Update")]
        public int Update(mob_rordheadE item)
        {
            return _pedidosQueries.Update(item);
        }

        /// <summary>Actualizar una línea de un pedido</summary>
        /// <remarks>
        /// Busca el registro por compañía, región, territorio, número, producto, nivel y fecha. Devuelve las
        /// filas actualizadas: `0` significa que no existía.
        /// </remarks>
        [HttpPut]
        [Route("UpdateDetail")]
        public int UpdateDetail(mob_rordlineE item)
        {
            return _pedidosQueries.UpdateDetail(item);
        }

        /// <summary>Borrar el encabezado de un pedido</summary>
        /// <remarks>
        /// Borra solo el encabezado; las líneas quedan. Para borrar el pedido completo use `DeleteFull`.
        /// Devuelve las filas borradas: `0` significa que no había nada que borrar. No se puede deshacer.
        /// </remarks>
        [HttpDelete]
        [Route("Delete/{cmpy}/{num}/{reg}/{teri}")]
        public int Delete(string cmpy, string num, string reg, string teri)
        {
            return _pedidosQueries.Delete(cmpy, num, reg, teri);
        }

        /// <summary>Borrar el encabezado de un pedido si existe</summary>
        /// <remarks>
        /// Hace lo mismo que `Delete`, revisando antes que exista. Las líneas quedan. Devuelve las filas
        /// borradas: `0` significa que no había nada que borrar. No se puede deshacer.
        /// </remarks>
        [HttpDelete]
        [Route("DeleteByReg/{cmpy}/{num}/{reg}/{teri}")]
        public int DeleteByReg(string cmpy, string num, string reg, string teri)
        {
            return _pedidosQueries.DeleteByReg(cmpy, num, reg, teri);
        }

        /// <summary>Quitar un producto de un pedido</summary>
        /// <remarks>
        /// Borra todas las líneas de ese producto en el pedido. Devuelve las filas borradas: `0` significa que
        /// no había nada que borrar. No se puede deshacer.
        /// </remarks>
        [HttpDelete]
        [Route("DeleteDetailByProd/{cmpy}/{num}/{reg}/{teri}/{part}")]
        public int DeleteDetailByProd(string cmpy, string num, string reg, string teri, string part)
        {
            return _pedidosQueries.DeleteDetailByProd(cmpy, num, reg, teri, part);
        }

        /// <summary>Borrar todas las líneas de un pedido</summary>
        /// <remarks>
        /// Borra los productos y deja el encabezado. Devuelve las filas borradas: `0` significa que no había
        /// nada que borrar. No se puede deshacer.
        /// </remarks>
        [HttpDelete]
        [Route("DeleteDetail/{cmpy}/{num}/{reg}/{teri}")]
        public int DeleteDetail(string cmpy, string num, string reg, string teri)
        {
            return _pedidosQueries.DeleteDetail(cmpy, num, reg, teri);
        }

        /// <summary>Borrar un pedido completo</summary>
        /// <remarks>
        /// Borra el encabezado y todas sus líneas en un solo paso. No revisa si el ERP ya lo procesó. Devuelve
        /// los encabezados borrados: `0` significa que no existía. No se puede deshacer.
        /// </remarks>
        [HttpDelete]
        [Route("DeleteFull/{cmpy}/{num}/{reg}/{teri}")]
        public int DeleteFull(string cmpy, string num, string reg, string teri)
        {
            return _pedidosQueries.DeleteFull(cmpy, num, reg, teri);
        }
    }
}
