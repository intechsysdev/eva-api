using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Migracion.Models.Command;
using Migracion.Models.Dtos;
using Migracion.Persistence.DataBase;
using Migracion.Service.Queries;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace Migracion.Api.Controllers
{
    /// <summary>Cartera de clientes de los transferencistas (perfil 1).</summary>
    [Authorize]
    [Route("api/v1/[controller]")]
    [ApiController]
    public class ClientesTransferencistasController : ControllerBase
    {
        private readonly ITransferencistasQueries _clientestranferencistasQueries;

        public ClientesTransferencistasController(ITransferencistasQueries clientestranferencistasQueries)
        {
            _clientestranferencistasQueries = clientestranferencistasQueries;
        }

        /// <summary>Listar los clientes de un transferencista</summary>
        /// <remarks>
        /// Devuelve la cartera completa del transferencista.
        /// </remarks>
        [HttpGet]
        [Route("GetListByCodUsu/{cmpy}/{codUsu}")]
        public async Task<List<mob_rcustransDto>> GetListByCodUsu(string cmpy, string codUsu)
        {
            return await _clientestranferencistasQueries.GetListByCodUsu(cmpy, codUsu);
            
        }

        /// <summary>Listar los clientes de un transferencista en una ruta</summary>
        /// <remarks>
        /// Igual que la lista completa, limitada a una ruta.
        /// </remarks>
        [HttpGet]
        [Route("GetListByRuta/{cmpy}/{codUsu}/{codRuta}")]
        public async Task<List<mob_rcustransDto>> GetListByRuta(string cmpy, string codUsu, string codRuta)
        {
            return await _clientestranferencistasQueries.GetListByRuta(cmpy, codUsu, codRuta);
            
        }

        /// <summary>Consultar la ficha de un cliente del transferencista</summary>
        /// <remarks>
        /// Devuelve la ficha de una sucursal por cliente y tipo de documento.
        /// </remarks>
        [HttpGet]
        [Route("GetListByTipoDoc/{cmpy}/{cus}/{succli}/{tipoDoc}")]
        public async Task<List<mob_rcustransDto>> GetListByTipoDoc(string cmpy, string cus, string succli, string tipoDoc)
        {
            return await _clientestranferencistasQueries.GetListByTipoDoc(cmpy, cus, succli, tipoDoc);
            
        }

        /// <summary>Asignar un cliente a un transferencista</summary>
        /// <remarks>
        /// Si ya existe un registro con la misma clave (cliente y sucursal), no lo modifica y responde `0`.
        /// Devuelve `1` cuando lo guardó.
        /// </remarks>
        [HttpPost]
        [Route("Insert")]
        public int Insert(mob_rcustransCommand item)
        {
            return _clientestranferencistasQueries.Insert(item);
        }

        /// <summary>Actualizar un cliente del transferencista</summary>
        /// <remarks>
        /// Busca el registro por compañía, cliente y sucursal. Devuelve las filas actualizadas: `0` significa
        /// que no existía.
        /// </remarks>
        [HttpPut]
        [Route("Update")]
        public int Update(mob_rcustransCommand client)
        {
            return _clientestranferencistasQueries.Update(client);
        }

        /// <summary>Quitar un cliente de un transferencista</summary>
        /// <remarks>
        /// Recibe los datos como parámetros de consulta (`?cmpy=...&amp;cust=...`), no en la ruta. Devuelve las
        /// filas borradas: `0` significa que no había nada que borrar. No se puede deshacer.
        /// </remarks>
        [HttpDelete]
        [Route("Delete")]
        public int Delete(string cmpy, string cust, string succli, string codusu)
        {
            return _clientestranferencistasQueries.Delete(cmpy, cust, succli, codusu);
        }
    }
}
