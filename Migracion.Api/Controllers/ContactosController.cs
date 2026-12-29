using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Migracion.Models;
using Migracion.Models.Command;
using Migracion.Models.Dtos;
using Migracion.Persistence.DataBase;
using Migracion.Service.Queries;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace Migracion.Api.Controllers
{
    /// <summary>Personas de contacto de los clientes y su relación con cada sucursal.</summary>
    [Authorize]
    [Route("api/v1/[controller]")]
    [ApiController]
    public class ContactosController : ControllerBase
    {
        private readonly IContactosQueries _contactQueries;

        public ContactosController(IContactosQueries contactQueries)
        {
            _contactQueries = contactQueries;
        }

        /// <summary>Listar los contactos de los clientes de un usuario</summary>
        /// <remarks>
        /// Devuelve los datos personales de los contactos de los clientes del transferencista.
        /// </remarks>
        [HttpGet]
        [Route("GetListByCodUsu/{cmpy}/{codUsu}")]
        public async Task<List<mob_rcontactosE>> GetListByCodUsu(string cmpy, string codUsu)
        {
            return await _contactQueries.GetListByCodUsu(cmpy, codUsu);
            
        }

        /// <summary>Consultar un contacto</summary>
        /// <remarks>
        /// Busca un contacto por código y tipo de documento.
        /// </remarks>
        [HttpGet]
        [Route("GetContact/{cmpy}/{codcon}/{tipodoc}")]
        public async Task<List<mob_rcontactosE>> GetContact(string cmpy, string codcon, string tipodoc)
        {
            return await _contactQueries.GetContact(cmpy, codcon, tipodoc);
            
        }
        /// <summary>Listar la relación contacto y cliente de un usuario</summary>
        /// <remarks>
        /// Devuelve qué contacto pertenece a qué sucursal, para los clientes del usuario. Los datos de la
        /// persona salen en la lista de contactos.
        /// </remarks>
        [HttpGet]
        [Route("GetListByClient/{cmpy}/{codUsu}")]
        public async Task<List<mob_rcontactoclienteE>> GetListByClient(string cmpy, string codUsu)
        {
            return await _contactQueries.GetListByClient(cmpy, codUsu);
            
        }

        /// <summary>Asociar un contacto a un cliente</summary>
        /// <remarks>
        /// Si ya existe un registro con la misma clave (compañía, tipo de documento, contacto, cliente y
        /// sucursal), no lo modifica y responde `0`. Devuelve `1` cuando lo guardó.
        /// </remarks>
        [HttpPost]
        [Route("InsertClients")]
        public int InsertClients(mob_rcontactoclienteCommand item)
        {
            return _contactQueries.InsertClients(item);
        }

        /// <summary>Crear un contacto</summary>
        /// <remarks>
        /// Guarda los datos de la persona. Para ligarla a un cliente use después `InsertClients`. Si ya existe
        /// un registro con la misma clave (compañía, tipo de documento y código del contacto), no lo modifica y
        /// responde `0`. Devuelve `1` cuando lo guardó.
        /// </remarks>
        [HttpPost]
        [Route("Insert")]
        public int Insert(mob_rcontactoCommand item)
        {
            return _contactQueries.Insert(item);
        }

        /// <summary>Actualizar la relación contacto y cliente</summary>
        /// <remarks>
        /// Busca el registro por compañía, tipo de documento, contacto, cliente y sucursal. Devuelve las filas
        /// actualizadas: `0` significa que no existía.
        /// </remarks>
        [HttpPut]
        [Route("UpdateCliente")]
        public int UpdateCliente(mob_rcontactoclienteCommand contactoCliente)
        {
            return _contactQueries.UpdateCliente(contactoCliente);
        }

        /// <summary>Actualizar un contacto por tipo de documento</summary>
        /// <remarks>
        /// Busca el registro por compañía, tipo de documento y código del contacto. Devuelve las filas
        /// actualizadas: `0` significa que no existía.
        /// </remarks>
        [HttpPut]
        [Route("UpdateByTipoDoc")]
        public int UpdateByTipoDoc(mob_rcontactoCommand contacto)
        {
            return _contactQueries.UpdateByTipoDoc(contacto);
        }

        /// <summary>Actualizar un contacto por código</summary>
        /// <remarks>
        /// A diferencia de `UpdateByTipoDoc`, no tiene en cuenta el tipo de documento. Busca el registro por
        /// compañía y código del contacto. Devuelve las filas actualizadas: `0` significa que no existía.
        /// </remarks>
        [HttpPut]
        [Route("Update")]
        public int Update(mob_rcontactoCommand contacto)
        {
            return _contactQueries.Update(contacto);
        }

        /// <summary>Quitar todos los contactos de un cliente</summary>
        /// <remarks>
        /// Borra la relación de la sucursal con sus contactos. Las personas siguen existiendo. Devuelve las
        /// filas borradas: `0` significa que no había nada que borrar. No se puede deshacer.
        /// </remarks>
        [HttpDelete]
        [Route("Delete/{cmpy}/{cus}/{succli}")]
        public int Delete(string cmpy, string cus, string succli)
        {
            return _contactQueries.Delete(cmpy, cus, succli);
        }

        /// <summary>Quitar un contacto de un cliente</summary>
        /// <remarks>
        /// Borra solo la relación de ese contacto con la sucursal. La persona sigue existiendo. Devuelve las
        /// filas borradas: `0` significa que no había nada que borrar. No se puede deshacer.
        /// </remarks>
        [HttpDelete]
        [Route("DeleteByContact/{cmpy}/{cus}/{succli}/{codcon}/{tipdoc}")]
        public int DeleteByContact(string cmpy, string cus, string succli, string codcon, string tipdoc)
        {
            return _contactQueries.DeleteByContact(cmpy, cus, succli, codcon, tipdoc);
        }
    }
}
