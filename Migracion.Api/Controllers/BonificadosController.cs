using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Migracion.Models.Bonificados;
using Migracion.Service.Bonificados;

namespace Migracion.Api.Controllers
{
    /// <summary>Campañas y reglas de productos bonificados: administración desde el portal, descarga para la app y validación de pedidos.</summary>
    // Administración de bonificados para seguimiento-online: campañas, reglas
    // y los catálogos del formulario. La lógica vive en BonificadosService.
    // Los errores de negocio salen como { "mensaje": "..." } con su código
    // (400 datos inválidos, 404 no existe, 409 conflicto con datos en uso).
    [Authorize]
    [Route("api/v1/[controller]")]
    [ApiController]
    public class BonificadosController : ControllerBase
    {
        private readonly IBonificadosService _servicio;
        private readonly IBonificadosPedidoService _pedidos;

        public BonificadosController(IBonificadosService servicio, IBonificadosPedidoService pedidos)
        {
            _servicio = servicio;
            _pedidos = pedidos;
        }

        // ---- App: descarga y validación en línea ----

        /// <summary>Descargar las reglas vigentes para la app</summary>
        /// <remarks>
        /// Devuelve las campañas y reglas que le aplican al vendedor, listas para guardar en la base local de
        /// la app y calcular bonificados sin conexión.
        /// </remarks>
        // Tablas espejo para la sincronización de la app (reglas vigentes del vendedor).
        [HttpGet("Sync/{cmpy}/{codusu}/{reg}/{teri}")]
        public Task<ActionResult<BonSyncDto>> Sync(string cmpy, string codusu, string reg, string teri) =>
            Ejecutar(() => _pedidos.SyncAsync(cmpy, codusu, reg, teri));

        /// <summary>Validar los bonificados de un pedido sin guardarlo</summary>
        /// <remarks>
        /// Es una consulta: no guarda nada. Revisa los bonificados con datos al día (vigencia, mínimos, cupos,
        /// frecuencia) y responde si son válidos.
        ///
        /// Cuando algo no cumple, `violaciones` trae el código (`V-01` a `V-10`), el mensaje y cómo corregirlo.
        /// </remarks>
        // Valida bonificados sin guardar nada (V-01..V-10 con datos frescos).
        [HttpPost("Validar")]
        public Task<ActionResult<BonResultadoDto>> Validar([FromBody] BonPedidoDto pedido) =>
            Ejecutar(() => _pedidos.ValidarAsync(pedido));

        // ---- Grupos mixtos ----

        /// <summary>Listar los grupos mixtos</summary>
        /// <remarks>
        /// Un grupo mixto junta líneas, sublíneas o referencias para usarlas como una sola condición. Cada
        /// grupo indica qué reglas lo usan.
        /// </remarks>
        [HttpGet("Grupos/{cmpy}")]
        public Task<ActionResult<List<BonGrupoEditarDto>>> Grupos(string cmpy) =>
            Ejecutar(() => _servicio.GruposAsync(cmpy));

        /// <summary>Consultar un grupo mixto</summary>
        /// <remarks>
        /// Devuelve el grupo con sus elementos. Responde 404 si no existe.
        /// </remarks>
        [HttpGet("Grupo/{cmpy}/{codigo}")]
        public Task<ActionResult<BonGrupoEditarDto>> Grupo(string cmpy, string codigo) =>
            Ejecutar(() => _servicio.GrupoAsync(cmpy, codigo));

        /// <summary>Crear un grupo mixto</summary>
        /// <remarks>
        /// El código lo asigna el API. Requiere nombre y entre 1 y 999 elementos que existan en el catálogo.
        /// </remarks>
        [HttpPost("Grupo")]
        public Task<ActionResult<BonGrupoEditarDto>> CrearGrupo([FromBody] BonGrupoEditarDto datos) =>
            Ejecutar(() => _servicio.CrearGrupoAsync(datos));

        /// <summary>Actualizar un grupo mixto</summary>
        /// <remarks>
        /// Reemplaza el nombre, el estado y **todos** los elementos por los que se envían.
        /// </remarks>
        [HttpPut("Grupo")]
        public Task<ActionResult<BonGrupoEditarDto>> ActualizarGrupo([FromBody] BonGrupoEditarDto datos) =>
            Ejecutar(() => _servicio.ActualizarGrupoAsync(datos));

        /// <summary>Eliminar un grupo mixto</summary>
        /// <remarks>
        /// Responde 409 si alguna regla lo está usando: primero hay que quitarlo de la regla. `usuario` queda
        /// en la auditoría.
        /// </remarks>
        [HttpDelete("Grupo/{cmpy}/{codigo}")]
        public Task<ActionResult<bool>> EliminarGrupo(string cmpy, string codigo, [FromQuery] string? usuario) =>
            Ejecutar(async () =>
            {
                await _servicio.EliminarGrupoAsync(cmpy, codigo, usuario);
                return true;
            });

        /// <summary>Consultar los catálogos del formulario de reglas</summary>
        /// <remarks>
        /// Devuelve en una sola llamada las listas que necesita el formulario del portal para armar una regla.
        /// </remarks>
        [HttpGet("Catalogos/{cmpy}")]
        public Task<ActionResult<BonCatalogosDto>> Catalogos(string cmpy) =>
            Ejecutar(() => _servicio.CatalogosAsync(cmpy));

        // ---- Campañas ----

        /// <summary>Listar las campañas</summary>
        /// <remarks>
        /// Devuelve las campañas de bonificados de la compañía.
        /// </remarks>
        [HttpGet("Campanas/{cmpy}")]
        public Task<ActionResult<List<BonCampanaDto>>> Campanas(string cmpy) =>
            Ejecutar(() => _servicio.CampanasAsync(cmpy));

        /// <summary>Consultar una campaña</summary>
        /// <remarks>
        /// Responde 404 si no existe.
        /// </remarks>
        [HttpGet("Campana/{cmpy}/{codigo}")]
        public Task<ActionResult<BonCampanaDto>> Campana(string cmpy, string codigo) =>
            Ejecutar(() => _servicio.CampanaAsync(cmpy, codigo));

        /// <summary>Crear una campaña</summary>
        /// <remarks>
        /// El código lo asigna el API. Requiere nombre y fechas; la fecha de fin no puede ser anterior a la de
        /// inicio. Estados: `A` activa, `I` inactiva, `B` borrador.
        /// </remarks>
        [HttpPost("Campana")]
        public Task<ActionResult<BonCampanaDto>> CrearCampana([FromBody] BonCampanaDto datos) =>
            Ejecutar(() => _servicio.CrearCampanaAsync(datos));

        /// <summary>Actualizar una campaña</summary>
        /// <remarks>
        /// Cambia los datos de la campaña. Sus reglas se administran aparte.
        /// </remarks>
        [HttpPut("Campana")]
        public Task<ActionResult<BonCampanaDto>> ActualizarCampana([FromBody] BonCampanaDto datos) =>
            Ejecutar(() => _servicio.ActualizarCampanaAsync(datos));

        /// <summary>Duplicar una campaña</summary>
        /// <remarks>
        /// Copia la campaña con todas sus reglas. La copia queda en borrador para revisarla antes de activarla.
        /// </remarks>
        // Copia la campaña y todas sus reglas; la copia queda en borrador.
        [HttpPost("Campana/{cmpy}/{codigo}/Duplicar")]
        public Task<ActionResult<BonCampanaDto>> DuplicarCampana(string cmpy, string codigo, [FromQuery] string? usuario) =>
            Ejecutar(() => _servicio.DuplicarCampanaAsync(cmpy, codigo, usuario));

        /// <summary>Eliminar una campaña</summary>
        /// <remarks>
        /// Elimina la campaña y sus reglas. Responde 409 si ya hay pedidos que usaron alguna de ellas: en ese
        /// caso, desactívela.
        /// </remarks>
        [HttpDelete("Campana/{cmpy}/{codigo}")]
        public Task<ActionResult<bool>> EliminarCampana(string cmpy, string codigo, [FromQuery] string? usuario) =>
            Ejecutar(async () =>
            {
                await _servicio.EliminarCampanaAsync(cmpy, codigo, usuario);
                return true;
            });

        // ---- Reglas ----

        /// <summary>Listar las reglas de una campaña</summary>
        /// <remarks>
        /// Devuelve cada regla con sus condiciones, niveles, beneficios, alcance y cupos.
        /// </remarks>
        [HttpGet("Reglas/{cmpy}/{campana}")]
        public Task<ActionResult<List<BonReglaDto>>> Reglas(string cmpy, string campana) =>
            Ejecutar(() => _servicio.ReglasAsync(cmpy, campana));

        /// <summary>Consultar una regla</summary>
        /// <remarks>
        /// Responde 404 si no existe.
        /// </remarks>
        [HttpGet("Regla/{cmpy}/{codigo}")]
        public Task<ActionResult<BonReglaDto>> Regla(string cmpy, string codigo) =>
            Ejecutar(() => _servicio.ReglaAsync(cmpy, codigo));

        /// <summary>Crear una regla</summary>
        /// <remarks>
        /// Define qué hay que comprar y qué se bonifica. El API revisa que todo sea coherente (niveles en
        /// orden, productos que existan, cupos mayores que cero) y responde 400 con el motivo si algo falla.
        /// </remarks>
        [HttpPost("Regla")]
        public Task<ActionResult<BonReglaDto>> CrearRegla([FromBody] BonReglaDto datos) =>
            Ejecutar(() => _servicio.CrearReglaAsync(datos));

        /// <summary>Actualizar una regla</summary>
        /// <remarks>
        /// Reemplaza la regla completa por la que se envía. No permite pasarla a otra campaña.
        /// </remarks>
        [HttpPut("Regla")]
        public Task<ActionResult<BonReglaDto>> ActualizarRegla([FromBody] BonReglaDto datos) =>
            Ejecutar(() => _servicio.ActualizarReglaAsync(datos));

        /// <summary>Eliminar una regla</summary>
        /// <remarks>
        /// Responde 409 si ya hay pedidos que la usaron: en ese caso, desactívela.
        /// </remarks>
        [HttpDelete("Regla/{cmpy}/{codigo}")]
        public Task<ActionResult<bool>> EliminarRegla(string cmpy, string codigo, [FromQuery] string? usuario) =>
            Ejecutar(async () =>
            {
                await _servicio.EliminarReglaAsync(cmpy, codigo, usuario);
                return true;
            });

        private async Task<ActionResult<T>> Ejecutar<T>(Func<Task<T>> accion)
        {
            try
            {
                return await accion();
            }
            catch (BonificadosException ex)
            {
                return StatusCode(ex.Codigo, new { mensaje = ex.Message });
            }
        }
    }
}
