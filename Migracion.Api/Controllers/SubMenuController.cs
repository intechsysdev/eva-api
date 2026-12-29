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
    /// <summary>Opciones de segundo nivel del menú de la app.</summary>
    [Authorize]
    [Route("api/v1/[controller]")]
    [ApiController]
    public class SubMenuController : ControllerBase
    {
        private readonly ISubMenuQueries _subMenuQueries;

        public SubMenuController(ISubMenuQueries subMenuQueries)
        {
            _subMenuQueries = subMenuQueries;
        }

        /// <summary>Consultar los submenús de un perfil</summary>
        /// <remarks>
        /// Devuelve los submenús habilitados para el perfil, con sus textos en el idioma pedido y su ícono
        /// móvil. Aunque la ruta dice `CodUsu`, el filtro es por **perfil**, no por usuario.
        /// </remarks>
        [HttpGet]
        [Route("GetListByCodUsu/{cmpy}/{codPer}/{idioma}")]
        public async Task<List<mob_rsubmenuE>> GetListByCodUsu(string cmpy, string codPer, string idioma)
        {
            return await _subMenuQueries.GetList(cmpy, codPer, idioma);
        }

    }
}
