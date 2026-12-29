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
    /// <summary>Relación entre un cliente, el depósito que lo atiende y su contacto.</summary>
    [Authorize]
    [Route("api/v1/[controller]")]
    [ApiController]
    public class AsociadosController : ControllerBase
    {
        private readonly IAsociadoQueries _asociadoQueries;

        public AsociadosController(IAsociadoQueries asociadoQueries)
        {
            _asociadoQueries = asociadoQueries;
        }

        /// <summary>Listar los asociados de un usuario</summary>
        /// <remarks>
        /// Devuelve las relaciones cliente y depósito de los clientes que tiene el transferencista.
        /// </remarks>
        [HttpGet]
        [Route("GetListByCodUsu/{cmpy}/{codUsu}")]
        public async Task<List<mob_rasociadoE>> GetListByCodUsu(string cmpy, string codUsu)
        {
            return await _asociadoQueries.GetListByCodUsu(cmpy, codUsu);
            
        }

        /// <summary>Listar los asociados de una región</summary>
        /// <remarks>
        /// Devuelve las relaciones cliente y depósito de todos los clientes de la región.
        /// </remarks>
        [HttpGet]
        [Route("GetListByReg/{cmpy}/{reg}")]
        public async Task<List<mob_rasociadoE>> GetListByReg(string cmpy, string reg)
        {
            return await _asociadoQueries.GetListByReg(cmpy, reg);
            
        }

        /// <summary>Asociar un cliente a un depósito</summary>
        /// <remarks>
        /// Crea la relación entre la sucursal del cliente, el depósito y el contacto. Devuelve las filas
        /// guardadas.
        /// </remarks>
        [HttpPost]
        [Route("Insert")]
        public int Insert(mob_rasociadoE asociado)
        {
            return _asociadoQueries.InsertAsociado(asociado);
        }

        /// <summary>Actualizar una asociación</summary>
        /// <remarks>
        /// Busca el registro por compañía, contacto, cliente y sucursal. Devuelve las filas actualizadas: `0`
        /// significa que no existía.
        /// </remarks>
        [HttpPut]
        [Route("Update")]
        public int Update(mob_rasociadoE asociado)
        {
            return _asociadoQueries.Update(asociado);
        }

        /// <summary>Borrar las asociaciones de un cliente</summary>
        /// <remarks>
        /// Borra todas las relaciones de la sucursal con sus depósitos. Devuelve las filas borradas: `0`
        /// significa que no había nada que borrar. No se puede deshacer.
        /// </remarks>
        [HttpDelete]
        [Route("Delete/{cmpy}/{cust}/{succli}")]
        public int Delete(string cmpy, string cust, string succli)
        {
            return _asociadoQueries.Delete(cmpy, cust, succli);
        }

        /// <summary>Quitar un contacto de una asociación</summary>
        /// <remarks>
        /// Borra la relación del contacto con el depósito y la sucursal indicados. Devuelve las filas borradas:
        /// `0` significa que no había nada que borrar. No se puede deshacer.
        /// </remarks>
        [HttpDelete]
        [Route("DeleteContact/{cmpy}/{custd}/{succli}/{codcon}")]
        public int DeleteContact(string cmpy, string custd, string succli, string codcon)
        {
            return _asociadoQueries.DeleteContact(cmpy, custd, succli, codcon);
        }

        /// <summary>Quitar un contacto de un depósito</summary>
        /// <remarks>
        /// Borra las relaciones del contacto con el depósito, en todas las sucursales. Devuelve las filas
        /// borradas: `0` significa que no había nada que borrar. No se puede deshacer.
        /// </remarks>
        [HttpDelete]
        [Route("DeleteDepositContact/{cmpy}/{custd}/{codcon}")]
        public int DeleteContact(string cmpy, string custd, string codcon)
        {
            return _asociadoQueries.DeleteDepositContact(cmpy, custd, codcon);
        }

    }
}
