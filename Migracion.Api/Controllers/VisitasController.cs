using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Migracion.Api.Models;
using Migracion.Models;
using Migracion.Models.Dtos;
using Migracion.Persistence.DataBase;
using Migracion.Service.Queries;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace Migracion.Api.Controllers
{
    /// <summary>Visitas realizadas por los vendedores: registro desde la app y consultas para el portal.</summary>
    [Authorize]
    [Route("api/v1/[controller]")]
    [ApiController]
    public class VisitasController : ControllerBase
    {
        private readonly IVisitasQueries _visitasQueries;

        public VisitasController(IVisitasQueries visitasQueries)
        {
            _visitasQueries = visitasQueries;
        }

        /// <summary>Listar las visitas de un territorio entre dos fechas</summary>
        /// <remarks>
        /// Devuelve las visitas sin cruzar con otros datos. En las visitas, el campo de usuario guarda el
        /// **territorio** del vendedor; el código del usuario queda en `rvis_enter`.
        /// </remarks>
        [HttpGet]
        [Route("GetList/{codUsu}/{fecvis}/{fecvisFin}")]
        public async Task<List<mob_rvisitaE>> GetList(string codUsu,  string fecvis, string fecvisFin )
        {
            return await _visitasQueries.GetList(codUsu, fecvis, fecvisFin); 
            
        }

        /// <summary>Registrar una visita</summary>
        /// <remarks>
        /// Guarda un movimiento de la visita (la visita, un pedido, un recaudo, una devolución...). Una misma
        /// visita genera un registro por cada movimiento. Si ya existe un registro con la misma clave
        /// (compañía, territorio, consecutivo y fecha), no lo modifica y responde `0`. Devuelve `1` cuando lo
        /// guardó.
        /// </remarks>
        [HttpPost]
        [Route("Insert")]
        public int Insert(mob_rvisitaE item)
        {
            return _visitasQueries.Insert(item);
        }

        /// <summary>Consultar el detalle de las visitas</summary>
        /// <remarks>
        /// Es una consulta: no modifica nada. Devuelve **un registro por movimiento**, con cliente, vendedor,
        /// medio, motivo, acción y duración.
        ///
        /// Las fechas van en `fecIni` y `fecFin`; el resto son filtros opcionales. Las listas que no se usan
        /// deben ir vacías (`[]`), no omitirse. Para limitar a un cliente use `custFiltro` y `succliFiltro`:
        /// `codCust` no filtra, solo elige la cartera según el perfil.
        /// </remarks>
        [HttpPost]
        [Route("GetListCompuesto")]
        public async Task<List<mob_rvisitsellerDto>> GetListCompuesto([FromBody] FiltersDetalleDto filters)
        {
            List<mob_rvisitsellerDto> lstResultFilter = await _visitasQueries.GetListCompuesto(filters.codUsu, filters.codCust, filters.fecIni, filters.fecFin, filters.custFiltro, filters.succliFiltro);
            
            if (filters.Territorios.Length > 0)
            {
               lstResultFilter = lstResultFilter.Where(x => filters.Territorios.Contains(x.rusu_teri)).ToList();
            }
            if (filters.Regiones.Length > 0)
            {
                lstResultFilter = lstResultFilter.Where(x => filters.Regiones.Contains(x.rctt_reg)).ToList();
            }
            if (filters.MedioVisita.Length > 0)
            {
                lstResultFilter = lstResultFilter.Where(x => filters.MedioVisita.Contains(x.rvis_codmedvis)).ToList();
            }
            if (filters.MotivoVisita.Length > 0)
            {
                lstResultFilter = lstResultFilter.Where(x => filters.MotivoVisita.Contains(x.motcod)).ToList();
            }
            if (filters.Acciones.Length > 0)
            {
                lstResultFilter = lstResultFilter.Where(x => filters.Acciones.Contains(x.acctip)).ToList();
            }
            if (filters.noCompra.Length > 0)
            {
                lstResultFilter = lstResultFilter.Where(x => filters.noCompra.Contains(x.movcod)).ToList();
            }
            if (filters.Tipomovimiento.Length > 0)
            {
               lstResultFilter = lstResultFilter.Where(x => filters.Tipomovimiento.Contains(x.rvis_coddoc)).ToList();
            }
            if ((filters.horaDesde != null || filters.horaHasta != null) && (filters.horaDesde != "" || filters.horaHasta != ""))
            {
                lstResultFilter = lstResultFilter.Where(x => TimeSpan.Parse(x.rvis_horinivis) >= TimeSpan.Parse(filters.horaDesde) && TimeSpan.Parse(x.rvis_horinivis) <= TimeSpan.Parse(filters.horaHasta)).ToList();
            }

            if (filters.duracionVisitaDesde != 0 || filters.duracionVisitaHasta != 0)
            {
                lstResultFilter = lstResultFilter.Where(x => Convert.ToInt32(TimeSpan.Parse(x.tiempoVis).Hours) >= filters.duracionVisitaDesde && Convert.ToInt32(TimeSpan.Parse(x.tiempoVis).Hours) <= filters.duracionVisitaHasta).ToList();

            }
            if (filters.Ciudades.Length > 0)
            {
                lstResultFilter = lstResultFilter.Where(x => filters.Ciudades.Contains(x.dis_dist)).ToList();
            }
            
            return lstResultFilter;
        }

        /// <summary>Consultar las visitas agrupadas por cliente y día</summary>
        /// <remarks>
        /// Es una consulta: no modifica nada. Junta los movimientos del mismo cliente en el mismo día en **un
        /// solo registro**, con hora de inicio, hora de fin y duración.
        ///
        /// Usa el mismo cuerpo que `GetListCompuesto`, pero solo aplica territorios, ciudades, horas y
        /// duración.
        /// </remarks>
        [HttpPost]
        [Route("GetListCompuestoGroup")]
        public async Task<List<mob_rvisitsellerGroupDto>> GetListCompuestoGroup([FromBody] FiltersDetalleDto filters)
        {
            List<mob_rvisitsellerGroupDto> lstResultFilter = await _visitasQueries.GetListGroup(filters.codUsu, filters.codCust, filters.fecIni, filters.fecFin, filters.custFiltro, filters.succliFiltro);
            
            if (filters.Territorios.Length > 0)
            {
                lstResultFilter = lstResultFilter.Where(x => filters.Territorios.Contains(x.rusu_teri)).ToList();
            }
           
            if ((filters.horaDesde != null || filters.horaHasta != null) && (filters.horaDesde != "" || filters.horaHasta != ""))
            {
                lstResultFilter = lstResultFilter.Where(x => TimeSpan.Parse(x.rvis_horinivis) >= TimeSpan.Parse(filters.horaDesde) && TimeSpan.Parse(x.rvis_horinivis) <= TimeSpan.Parse(filters.horaHasta)).ToList();
            }

            if (filters.duracionVisitaDesde != 0 || filters.duracionVisitaHasta != 0)
            {
                lstResultFilter = lstResultFilter.Where(x => Convert.ToInt32(TimeSpan.Parse(x.tiempoVis).Hours) >= filters.duracionVisitaDesde && Convert.ToInt32(TimeSpan.Parse(x.tiempoVis).Hours) <= filters.duracionVisitaHasta).ToList();

            }
            if (filters.Ciudades.Length > 0)
            {
                lstResultFilter = lstResultFilter.Where(x => filters.Ciudades.Contains(x.dis_dist)).ToList();
            }

            return lstResultFilter;
        }

        /// <summary>Consultar las visitas agrupadas para compararlas con el rutero</summary>
        /// <remarks>
        /// Es una consulta: no modifica nada. Devuelve las visitas agrupadas por cliente y día de los usuarios
        /// indicados. El portal la cruza con el rutero para mostrar visitas cumplidas, pendientes y extra ruta.
        /// </remarks>
        [HttpPost]
        [Route("GetListCompuestoRutasGroup")]
        public async Task<List<mob_rvisitsellerGroupDto>> GetListCompuestoRutasGroup([FromBody] FiltersDetalleDto filters)
        {
            List<mob_rvisitsellerGroupDto> lstResultFilter = await _visitasQueries.GetListGroupRutas(filters.codUsu, filters.fecIni, filters.fecFin);
            
            if (filters.Territorios.Length > 0)
            {
                lstResultFilter = lstResultFilter.Where(x => filters.Territorios.Contains(x.rusu_teri)).ToList();
            }

            if ((filters.horaDesde != null || filters.horaHasta != null) && (filters.horaDesde != "" || filters.horaHasta != ""))
            {
                lstResultFilter = lstResultFilter.Where(x => TimeSpan.Parse(x.rvis_horinivis) >= TimeSpan.Parse(filters.horaDesde) && TimeSpan.Parse(x.rvis_horinivis) <= TimeSpan.Parse(filters.horaHasta)).ToList();
            }

            if (filters.duracionVisitaDesde != 0 || filters.duracionVisitaHasta != 0)
            {
                lstResultFilter = lstResultFilter.Where(x => Convert.ToInt32(TimeSpan.Parse(x.tiempoVis).Hours) >= filters.duracionVisitaDesde && Convert.ToInt32(TimeSpan.Parse(x.tiempoVis).Hours) <= filters.duracionVisitaHasta).ToList();

            }
            if (filters.Ciudades.Length > 0)
            {
                lstResultFilter = lstResultFilter.Where(x => filters.Ciudades.Contains(x.dis_dist)).ToList();
            }

            return lstResultFilter;
        }


        /// <summary>Consultar el resumen de visitas por vendedor</summary>
        /// <remarks>
        /// Es una consulta: no modifica nada. Devuelve por vendedor la cantidad de visitas, la primera y la
        /// última hora y el tiempo total. Permite filtrar además por perfil y por cantidad de visitas.
        /// </remarks>
        [HttpPost]
        [Route("GetListSummary")]
        public async Task<List<mob_rvisitSummaryDto>> GetListSummary([FromBody] FiltersDto filters)
        {
            List<mob_rvisitSummaryDto> lstResultFilter = await _visitasQueries.GetListSummary(filters.fecIni, filters.fecFin);
            

            if (filters.Territorios.Length > 0)
            {
                lstResultFilter = lstResultFilter.Where(x => filters.Territorios.Contains(x.rusu_teri)).ToList();
            }
            if (filters.Regiones.Length > 0)
            {
                lstResultFilter = lstResultFilter.Where(x => filters.Regiones.Contains(x.rusu_reg)).ToList();
            }
            if (filters.Perfiles.Length > 0)
            {
                lstResultFilter = lstResultFilter.Where(x => filters.Perfiles.Contains(x.rusu_codper)).ToList();
            }
            if (filters.Vendedores.Length > 0)
            {
                lstResultFilter = lstResultFilter.Where(x => filters.Vendedores.Contains(x.rvis_enter)).ToList();
            }
            if (filters.duracionVisitaDesde != 0 || filters.duracionVisitaHasta != 0)
            {
                lstResultFilter = lstResultFilter.Where(x => Convert.ToInt32(TimeSpan.Parse(x.tiempoVis).Hours) >= filters.duracionVisitaDesde && Convert.ToInt32(TimeSpan.Parse(x.tiempoVis).Hours) <= filters.duracionVisitaHasta).ToList();

            }

            if (filters.cantVisitaDesde != 0 || filters.cantVisitaHasta != 0)
            {
                lstResultFilter = lstResultFilter.Where(x => Convert.ToInt32(x.cantvisitas) >= filters.cantVisitaDesde && Convert.ToInt32(x.cantvisitas) <= filters.cantVisitaHasta).ToList();
            }

            if ((filters.horaDesde != null || filters.horaHasta != null) && (filters.horaDesde != "" || filters.horaHasta != ""))
            {
                lstResultFilter = lstResultFilter.Where(x => TimeSpan.Parse(x.minrvis_horinivis) >= TimeSpan.Parse(filters.horaDesde) && TimeSpan.Parse(x.maxrvis_horinivis) <= TimeSpan.Parse(filters.horaHasta)).ToList();
            }




            return lstResultFilter;
        }

       

    }
}
