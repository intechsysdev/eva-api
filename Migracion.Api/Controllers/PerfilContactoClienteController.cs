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
    /// <summary>Perfil que cumple cada contacto dentro de un cliente.</summary>
    [Authorize]
    [Route("api/v1/[controller]")]
    [ApiController]
    public class PerfilContactoClienteController : ControllerBase
    {
        private readonly IConPerClienteQueries _conperClientesQueries;

        public PerfilContactoClienteController(IConPerClienteQueries conperClientesQueries)
        {
            _conperClientesQueries = conperClientesQueries;
        }

        /// <summary>Listar los perfiles de contacto de los clientes de un usuario</summary>
        /// <remarks>
        /// Devuelve qué perfil tiene cada contacto en cada sucursal. Aunque la ruta dice `Reg`, el filtro es
        /// por **usuario**.
        /// </remarks>
        [HttpGet]
        [Route("GetListByReg/{cmpy}/{codUsu}")]
        public async Task<List<mob_rconperclienteE>> GetList(string cmpy, string codUsu)
        {
            return await _conperClientesQueries.GetList(cmpy, codUsu);
        }

        /// <summary>Asignar un perfil a un contacto</summary>
        /// <remarks>
        /// Si ya existe un registro con la misma clave (compañía, contacto, cliente, sucursal y perfil), no lo
        /// modifica y responde `0`. Devuelve `1` cuando lo guardó.
        /// </remarks>
        [HttpPost]
        [Route("Insert")]
        public int Insert(mob_rconperclienteCommand contacto)
        {
            return _conperClientesQueries.Insert(contacto);
        }

        /// <summary>Quitar todos los perfiles de un cliente</summary>
        /// <remarks>
        /// Borra los perfiles de todos los contactos de la sucursal. Devuelve las filas borradas: `0` significa
        /// que no había nada que borrar. No se puede deshacer.
        /// </remarks>
        [HttpDelete]
        [Route("Delete/{cmpy}/{cus}/{succli}")]
        public int Delete(string cmpy, string cus, string succli)
        {
            return _conperClientesQueries.Delete(cmpy, cus, succli);
        }

        /// <summary>Quitar los perfiles de un contacto</summary>
        /// <remarks>
        /// Borra todos los perfiles que tiene el contacto en la sucursal. Devuelve las filas borradas: `0`
        /// significa que no había nada que borrar. No se puede deshacer.
        /// </remarks>
        [HttpDelete]
        [Route("DeleteByContacto/{cmpy}/{cus}/{succli}/{codcon}")]
        public int DeleteByContacto(string cmpy, string cus, string succli, string codcon)
        {
            return _conperClientesQueries.DeleteByContacto(cmpy, cus, succli, codcon);
        }

        /// <summary>Quitar un perfil de un contacto</summary>
        /// <remarks>
        /// Borra ese perfil del contacto en todas las sucursales del cliente. Devuelve las filas borradas: `0`
        /// significa que no había nada que borrar. No se puede deshacer.
        /// </remarks>
        [HttpDelete]
        [Route("DeleteByPerfil/{cmpy}/{cus}/{codcon}/{codper}")]
        public int DeleteByPerfil(string cmpy, string cus, string codcon, string codper)
        {
            return _conperClientesQueries.DeleteByPerfil(cmpy, cus, codcon, codper);
        }
    }
}
