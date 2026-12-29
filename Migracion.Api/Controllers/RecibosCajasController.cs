using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Migracion.Models;
using Migracion.Persistence.DataBase;
using Migracion.Service.Queries;
using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Migracion.Api.Controllers
{
    /// <summary>Recibos de caja, descuentos por pronto pago y su PDF.</summary>
    [Authorize]
    [Route("api/v1/[controller]")]
    [ApiController]
    public class RecibosCajasController : ControllerBase
    {
        private readonly IRecibosCajasQueries _recibosCajasQueries;

        public RecibosCajasController(IRecibosCajasQueries recibosCajasQueries)
        {
            _recibosCajasQueries = recibosCajasQueries;
        }

        /// <summary>Consultar el encabezado de un recibo de caja</summary>
        /// <remarks>
        /// Devuelve el recibo con sus datos de pronto pago.
        /// </remarks>
        [HttpGet]
        [Route("GetListProntoPago/{cmpy}/{reg}/{teri}/{num}/{entdt}")]
        public async Task<List<mob_rcashrecpE>> GetListProntoPago(string cmpy, string reg, string teri, string num, string entdt)
        {
            return await _recibosCajasQueries.GetListProntoPago(cmpy, reg, teri, num, entdt);
            
        }

        /// <summary>Consultar una factura dentro de un recibo</summary>
        /// <remarks>
        /// Devuelve cuánto se aplicó del recibo a la factura indicada.
        /// </remarks>
        [HttpGet]
        [Route("GetList/{cmpy}/{reg}/{teri}/{num}/{inv}/{entdt}")]
        public async Task<List<mob_rcashapplE>> GetList(string cmpy, string reg, string teri, string num, string inv, string entdt)
        {
            return await _recibosCajasQueries.GetList(cmpy, reg, teri, num, inv, entdt);
            
        }

        /// <summary>Guardar el encabezado de un recibo de caja</summary>
        /// <remarks>
        /// Las facturas se envían aparte con `Insert`. Si ya existe un registro con la misma clave (compañía,
        /// región, territorio, número y fecha), no lo modifica y responde `0`. Devuelve `1` cuando lo guardó.
        /// </remarks>
        [HttpPost]
        [Route("InsertProntoPago")]
        public int InsertProntoPago(mob_rcashrecpE prontoPago)
        {
            return _recibosCajasQueries.InsertProntoPago(prontoPago);
        }

        /// <summary>Aplicar un recibo a una factura</summary>
        /// <remarks>
        /// Guarda una factura pagada con el recibo; se llama una vez por factura. Si ya existe un registro con
        /// la misma clave (compañía, región, territorio, número, factura y fecha), no lo modifica y responde
        /// `0`. Devuelve `1` cuando lo guardó.
        /// </remarks>
        [HttpPost]
        [Route("Insert")]
        public int Insert(mob_rcashapplE recibo)
        {
            return _recibosCajasQueries.Insert(recibo);
        }

        /// <summary>Descargar un recibo de caja en PDF</summary>
        /// <remarks>
        /// Genera el PDF en el momento y lo devuelve como archivo (`application/pdf`). Responde 400 con el
        /// motivo si no se puede generar.
        /// </remarks>
        [HttpGet]
        [Route("GenerarReciboCajaPdf/{cmpy}/{reg}/{teri}/{num}/{cust}/{succli}")]
        public async Task<IActionResult> GenerarReciboCajaPdf(string cmpy, string reg, string teri, string num, string cust, string succli)
        {
            try
            {
                var pdfBytes = await _recibosCajasQueries.GenerarReciboCajaPdf(cmpy, reg, teri, num, cust, succli);
                return File(pdfBytes, "application/pdf", $"ReciboCaja_{cmpy}_{num}_{DateTime.Now:yyyyMMddHHmmss}.pdf");
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }
    }
}
