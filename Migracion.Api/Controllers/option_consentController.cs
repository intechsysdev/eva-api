using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Migracion.Models;
using Migracion.Service.Queries;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Migracion.Api.Controllers
{
    /// <summary>Autorización de tratamiento de datos (opt-in) para escribirle a un cliente por WhatsApp.</summary>
    [Authorize]
    [Route("api/v1/[controller]")]
    [ApiController]
    public class option_consentController : ControllerBase
    {
        private readonly IOptionConsentQueries _optionConsentQueries;

        public option_consentController(IOptionConsentQueries optionConsentQueries)
        {
            _optionConsentQueries = optionConsentQueries;
        }

        /// <summary>Registrar la autorización de un celular</summary>
        /// <remarks>
        /// Guarda el consentimiento del cliente. Si el celular ya tiene un registro en la compañía no crea otro
        /// y responde con éxito.
        ///
        /// Estados: `P` pendiente, `A` autorizado, `R` rechazado. Si no se envía estado, queda en `A`. La
        /// respuesta del cliente en WhatsApp lo actualiza sola, por medio del callback.
        /// </remarks>
        [HttpPost]
        [Route("Insert")]
        public TResult Insert([FromBody] option_consent item)
        {
            return _optionConsentQueries.Insert(item);
        }

        /// <summary>Listar las autorizaciones de una región</summary>
        /// <remarks>
        /// Devuelve los consentimientos registrados en la región. La app los descarga al sincronizar.
        /// </remarks>
        [HttpGet]
        [Route("GetByReg/{cmpy}/{reg}")]
        public async Task<List<option_consent>> GetByReg(string cmpy, string reg)
        {
            return await _optionConsentQueries.GetByReg(cmpy, reg);
        }

        /// <summary>Consultar la autorización de un celular</summary>
        /// <remarks>
        /// Úselo antes de enviar un WhatsApp para saber si el cliente ya autorizó.
        /// </remarks>
        [HttpGet]
        [Route("GetByCelular/{cmpy}/{celular}")]
        public async Task<List<option_consent>> GetByCelular(string cmpy, string celular)
        {
            return await _optionConsentQueries.GetByCelular(cmpy, celular);
        }
    }
}
