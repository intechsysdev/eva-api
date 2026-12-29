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
    /// <summary>Bancos y cuentas para recibir pagos.</summary>
    [Authorize]
    [Route("api/v1/[controller]")]
    [ApiController]
    public class BancosController : ControllerBase
    {
        private readonly IBancoQueries _BancosQueries;

        public BancosController(IBancoQueries BancosQueries)
        {
            _BancosQueries = BancosQueries;
        }

        /// <summary>Listar los bancos</summary>
        /// <remarks>
        /// Devuelve los bancos que se pueden elegir al registrar un pago.
        /// </remarks>
        [HttpGet]
        [Route("GetList/{cmpy}")]
        public async Task<List<mob_rbancosE>> GetList(string cmpy)
        {
            return await _BancosQueries.GetList(cmpy);
        }

        /// <summary>Listar las cuentas para consignar</summary>
        /// <remarks>
        /// Devuelve las cuentas bancarias de la compañía donde se puede consignar.
        /// </remarks>
        [HttpGet]
        [Route("GetListConsignaciones/{cmpy}")]
        public async Task<List<mob_bankacctE>> GetListConsignaciones(string cmpy)
        {
            return await _BancosQueries.GetListConsignaciones(cmpy);
            
        }
    }
}
