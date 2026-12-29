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
    /// <summary>Cartera de clientes de los asesores (perfil 3).</summary>
    [Authorize]
    [Route("api/v1/[controller]")]
    [ApiController]
    public class ClientesAsesoresController : ControllerBase
    {
        private readonly IClientesAsesoresQueries _clientesAsesoresQueries;

        public ClientesAsesoresController(IClientesAsesoresQueries clientesAsesoresQueries)
        {
            _clientesAsesoresQueries = clientesAsesoresQueries;
        }

        /// <summary>Listar los clientes de un asesor en una ruta</summary>
        /// <remarks>
        /// Devuelve los clientes asignados al asesor dentro de la ruta.
        /// </remarks>
        [HttpGet]
        [Route("GetList/{cmpy}/{codusu}/{ruta}")]
        public async Task<List<mob_rcustasesE>> GetList(string cmpy, string codusu, string ruta)
        {
            return await _clientesAsesoresQueries.GetList(cmpy, codusu, ruta);
            
        }

        /// <summary>Asignar un cliente a un asesor</summary>
        /// <remarks>
        /// Si ya existe un registro con la misma clave (compañía, cliente, tipo de documento y sucursal), no lo
        /// modifica y responde `0`. Devuelve `1` cuando lo guardó.
        /// </remarks>
        [HttpPost]
        [Route("Insert")]
        public int Insert(mob_rcustasesE asesor)
        {
            return _clientesAsesoresQueries.Insert(asesor);
        }
    }
}
