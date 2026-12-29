using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Migracion.Models;
using Migracion.Persistence.DataBase;
using Migracion.Service.Queries;
using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.RegularExpressions;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace Migracion.Api.Controllers
{
    /// <summary>Notas crédito aplicadas a facturas en un recaudo.</summary>
    [Authorize]
    [Route("api/v1/[controller]")]
    [ApiController]
    public class NotasCreditosController : ControllerBase
    {
        private readonly INotasCreditosQueries _notasCreditosQueries;

        public NotasCreditosController(INotasCreditosQueries notasCreditosQueries)
        {
            _notasCreditosQueries = notasCreditosQueries;
        }

        /// <summary>Consultar una nota crédito aplicada</summary>
        /// <remarks>
        /// Busca por factura, número de recibo y fecha.
        /// </remarks>
        [HttpGet]
        [Route("GetList/{cmpy}/{reg}/{inv}/{num}/{teri}/{date}")]
        public async Task<List<mob_rcredapplE>> GetList(string cmpy, string reg, string inv, string num, string teri, string date)
        {
            return await _notasCreditosQueries.GetList(cmpy, reg, inv, num, teri, date);
            
        }

        /// <summary>Aplicar una nota crédito a una factura</summary>
        /// <remarks>
        /// Si ya existe un registro con la misma clave (compañía, factura, número, territorio y fecha), no lo
        /// modifica y responde `0`. Devuelve `1` cuando lo guardó.
        /// </remarks>
        [HttpPost]
        [Route("Insert")]
        public int Insert(mob_rcredapplE notaCredito)
        {
            return _notasCreditosQueries.Insert(notaCredito);
        }
    }
}
