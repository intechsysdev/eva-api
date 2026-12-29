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
    /// <summary>Perfiles de usuario de EVA y perfiles que puede tener un contacto de un cliente.</summary>
    [Authorize]
    [Route("api/v1/[controller]")]
    [ApiController]
    public class PerfilesController : ControllerBase
    {
        private readonly IPerfilesQueries _perfilesQueries;

        public PerfilesController(IPerfilesQueries perfilesQueries)
        {
            _perfilesQueries = perfilesQueries;
        }

        /// <summary>Listar los perfiles de usuario</summary>
        /// <remarks>
        /// Devuelve todos los perfiles que puede tener un usuario. No recibe parámetros.
        /// </remarks>
        [HttpGet]
        [Route("GetList")]
        public async Task<List<mob_rperfilesE>> GetList()
        {
            return await _perfilesQueries.GetList();
        }

        /// <summary>Listar los perfiles de contacto</summary>
        /// <remarks>
        /// Devuelve los perfiles que se pueden asignar a los contactos de los clientes.
        /// </remarks>
        [HttpGet]
        [Route("GetListContacts/{cmpy}")]
        public async Task<List<mob_rperfilcontactoE>> GetListContacts(string cmpy)
        {
            return await _perfilesQueries.GetListContacts(cmpy);
            
        }

    }
}
