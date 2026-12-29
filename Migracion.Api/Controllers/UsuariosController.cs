using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Migracion.Models;
using Migracion.Persistence.DataBase;
using Migracion.Service.Queries;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.RegularExpressions;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace Migracion.Api.Controllers
{
    /// <summary>Vendedores y demás usuarios de EVA: inicio de sesión, consulta y directorio por compañía.</summary>
    [Authorize]
    [Route("api/v1/[controller]")]
    [ApiController]
    public class UsuariosController : ControllerBase
    {
        private readonly IUsuariosQueries _usuariosQueries;

        public UsuariosController(IUsuariosQueries usuariosQueries)
        {
            _usuariosQueries = usuariosQueries;
        }

        /// <summary>Validar usuario y clave (inicio de sesión)</summary>
        /// <remarks>
        /// Busca el usuario que coincide exactamente en código, clave y perfil. Es el que usa la app EVA para
        /// iniciar sesión: una lista con un elemento significa credenciales correctas y una lista vacía,
        /// incorrectas.
        ///
        /// La clave viaja en la dirección, así que hay que codificarla (`encodeURIComponent` o equivalente) y
        /// no compartir ni registrar la URL completa.
        /// </remarks>
        [HttpGet]
        [Route("GetList/{codusu}/{passwd}/{codper}")]
        public async Task<List<mob_rusuariosE>> GetList(string codusu, string passwd, string codper)
        {
            return await _usuariosQueries.GetList(codusu, passwd, codper);
            
        }

        /// <summary>Consultar un usuario por código y perfil</summary>
        /// <remarks>
        /// Devuelve el usuario sin pedir su clave. La app lo usa durante la sincronización para refrescar
        /// región, territorio y demás datos del vendedor.
        /// </remarks>
        [HttpGet]
        [Route("GetListCmpy/{cmpy}/{codusu}/{codper}")]
        public async Task<List<mob_rusuariosE>> GetListCmpy(string cmpy, string codusu, string codper)
        {
            return await _usuariosQueries.GetListCmpy(cmpy, codusu, codper);
            
        }

        /// <summary>Actualizar los datos de un usuario</summary>
        /// <remarks>
        /// Actualiza nombre, correo y región del usuario que coincide en compañía, código, clave y perfil. No
        /// sirve para cambiar la clave, porque la clave es parte de la búsqueda.
        /// </remarks>
        [HttpPut]
        [Route("UpdateDetail")]
        public int UpdateDetail(mob_rusuariosE usuario)
        {
            return _usuariosQueries.Update(usuario);
        }

        /// <summary>Listar los usuarios de una compañía</summary>
        /// <remarks>
        /// Devuelve todos los usuarios de la compañía con el perfil indicado. Es la lista de vendedores que usa
        /// el portal en sus filtros.
        /// </remarks>
        [HttpGet]
        [Route("GetListAll/{cmpy}/{codper}")]
        public async Task<List<mob_rusuariosE>> GetListAll(string cmpy, string codper)
        {
            return await _usuariosQueries.GetListAll(cmpy, codper);
            
        }

        /// <summary>Buscar un usuario por cédula</summary>
        /// <remarks>
        /// Devuelve el usuario que tiene ese número de cédula dentro de la compañía.
        /// </remarks>
        [HttpGet]
        [Route("GetCodUsuByCed/{cmpy}/{ced}")]
        public async Task<mob_rusuariosE> GetCodUsuByCed(string cmpy, string ced)
        {
            return await _usuariosQueries.GetCodUsuByCed(cmpy, ced);
        }
    }
}
