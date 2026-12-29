using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Migracion.Models;
using Migracion.Persistence.DataBase;
using Migracion.Service.Queries;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace Migracion.Api.Controllers
{
    /// <summary>Numeración de los documentos que crea cada vendedor: visitas, pedidos y solicitudes.</summary>
    [Authorize]
    [Route("api/v1/[controller]")]
    [ApiController]
    public class ConsecutivosController : ControllerBase
    {
        private readonly IConsecutivosQueries _consecutivosQueries;

        public ConsecutivosController(IConsecutivosQueries consecutivosQueries)
        {
            _consecutivosQueries = consecutivosQueries;
        }

        /// <summary>Consultar (y corregir) los consecutivos de un vendedor</summary>
        /// <remarks>
        /// Devuelve el último consecutivo de cada tipo de documento del vendedor.
        ///
        /// Antes de responder compara los de visitas (`V`), pedidos (`P`) y solicitudes de cupo o compromiso
        /// (`SC`) contra los documentos ya guardados. Si el contador está atrasado, **lo actualiza** y devuelve
        /// el valor corregido, para que la app no repita números.
        /// </remarks>
        [HttpGet]
        [Route("GetList/{cmpy}/{codUsu}")]
        public async Task<List<mob_rconsecutivosE>> GetList(string cmpy, string codUsu)
        {
            return await _consecutivosQueries.GetList(cmpy, codUsu);
            
        }

        /// <summary>Actualizar un consecutivo</summary>
        /// <remarks>
        /// Guarda el nuevo valor del contador para ese vendedor y tipo de documento.
        /// </remarks>
        [HttpPut]
        [Route("Update")]
        public int Update(mob_rconsecutivosE consecutivo)
        {
            return _consecutivosQueries.Update(consecutivo);
        }

        /// <summary>Consultar el último número usado en un documento</summary>
        /// <remarks>
        /// Devuelve, como texto, el número más alto que ya está guardado. Con `V` busca por usuario; con `P` y
        /// `SC`, por región y territorio. Con cualquier otro tipo responde vacío.
        /// </remarks>
        [HttpGet]
        [Route("GetLastConsecutive/{codDoc}/{codUsu}/{reg}/{teri}")]
        public async Task<string> GetLastConsecutive(string codDoc, string codUsu, string reg, string teri)
        {
            return await _consecutivosQueries.GetLastConsecutive(codDoc, codUsu, reg, teri);
        }
    }
}
