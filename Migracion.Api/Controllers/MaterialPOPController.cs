using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Migracion.Api.Models;
using Migracion.Models;
using Migracion.Persistence.DataBase;
using Migracion.Service.Commands;
using Migracion.Service.Queries;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Migracion.Api.Controllers
{
    /// <summary>Material publicitario (POP): catálogo, marcas y entregas a clientes.</summary>
    [Authorize]
    [Route("api/v1/[controller]")]
    [ApiController]
    public class MaterialPOPController : ControllerBase
    {
        private readonly IMaterialPOPCommand _materialPOPCommand;
        private readonly IMaterialPOPQueries _materialPOPQueries;

        private readonly IMarcasPOPCommand _marcasPOPCommand;
        private readonly IMarcasPOPQueries _marcasPOPQueries;

        private readonly IMovimientoPOPCommand _movimientoPOPCommand;
        private readonly IMovimientoPOPQueries _movimientoPOPQueries;

        private readonly IDetallePOPCommand _detallePOPCommand;
        private readonly IDetallePOPQueries _detallePOPQueries;

        public MaterialPOPController(IMaterialPOPCommand materialPOPCommand, IMaterialPOPQueries materialPOPQueries,
            IMarcasPOPCommand marcasPOPCommand, IMarcasPOPQueries marcasPOPQueries, IMovimientoPOPCommand movimientoPOPCommand,
            IMovimientoPOPQueries movimientoPOPQueries, IDetallePOPCommand detallePOPCommand, IDetallePOPQueries detallePOPQueries)
        {
            _materialPOPCommand = materialPOPCommand;
            _materialPOPQueries = materialPOPQueries;
            _marcasPOPCommand = marcasPOPCommand;
            _marcasPOPQueries = marcasPOPQueries;
            _movimientoPOPCommand = movimientoPOPCommand;
            _movimientoPOPQueries = movimientoPOPQueries;
            _detallePOPCommand = detallePOPCommand;
            _detallePOPQueries = detallePOPQueries;
        }

        /// <summary>Listar el material POP</summary>
        /// <remarks>
        /// Devuelve todo el material de la compañía, activo e inactivo.
        /// </remarks>
        [HttpGet]
        [Route("GetList/{cmpy}")]
        public async Task<List<mob_rmaterialpopE>> GetList(string cmpy)
        {
            return await _materialPOPQueries.GetList(cmpy);
            
        }

        /// <summary>Listar el material POP por estado</summary>
        /// <remarks>
        /// Devuelve solo el material con el estado indicado.
        /// </remarks>
        [HttpGet]
        [Route("GetListByStatus/{cmpy}/{status}")]
        public async Task<List<mob_rmaterialpopE>> GetListByStatus(string cmpy, string status)
        {
            List<mob_rmaterialpopE> lst = await _materialPOPQueries.GetList(cmpy);
            var responseJson = lst.Where(x => x.rmarcapop_activo == status).ToList();
            return responseJson;
        }

        /// <summary>Crear un material POP</summary>
        /// <remarks>
        /// Agrega un material al catálogo.
        /// </remarks>
        [HttpPost]
        [Route("Insert")]
        public TResult Insert([FromBody] mob_rmaterialpopE item)
        {
            return _materialPOPCommand.Insert(item);
        }

        /// <summary>Borrar un material POP</summary>
        /// <remarks>
        /// Lo quita del catálogo. No se puede deshacer.
        /// </remarks>
        [HttpDelete]
        [Route("Delete/{id}")]
        public TResult Delete(int id)
        {
            return _materialPOPCommand.Delete(id);
        }

        /// <summary>Actualizar un material POP</summary>
        /// <remarks>
        /// Busca el material por su identificador y guarda los datos enviados.
        /// </remarks>
        [HttpPut]
        [Route("Update")]
        public TResult Update([FromBody] mob_rmaterialpopE item)
        {
            return _materialPOPCommand.Update(item);
        }

        /// <summary>Listar las marcas de material POP</summary>
        /// <remarks>
        /// Devuelve todas las marcas, activas e inactivas.
        /// </remarks>
        [HttpGet]
        [Route("GetListMarcas/{cmpy}")]
        public async Task<List<mob_rmarcaspopE>> GetListMarcas(string cmpy)
        {
            return await _marcasPOPQueries.GetList(cmpy);
            
        }


        /// <summary>Listar las marcas de material POP por estado</summary>
        /// <remarks>
        /// Devuelve solo las marcas con el estado indicado.
        /// </remarks>
        [HttpGet]
        [Route("GetListMarcasByStatus/{cmpy}/{status}")]
        public async Task<List<mob_rmarcaspopE>> GetListMarcasByStatus(string cmpy, string status)
        {
            List<mob_rmarcaspopE> lst = await _marcasPOPQueries.GetList(cmpy);
            var responseJson = lst.Where(x => x.rmarcapop_activo == status).ToList();
            return responseJson;
        }


        /// <summary>Crear una marca de material POP</summary>
        /// <remarks>
        /// Agrega una marca al catálogo.
        /// </remarks>
        [HttpPost]
        [Route("InsertMarca")]
        public TResult InsertMarca( [FromBody] mob_rmarcaspopE item)
        {
            return _marcasPOPCommand.Insert(item);
        }

        /// <summary>Borrar una marca de material POP</summary>
        /// <remarks>
        /// La quita del catálogo. No se puede deshacer.
        /// </remarks>
        [HttpDelete]
        [Route("DeleteMarca/{id}")]
        public TResult DeleteMarca(int id)
        {
            return _marcasPOPCommand.Delete(id);
        }

        /// <summary>Actualizar una marca de material POP</summary>
        /// <remarks>
        /// Busca la marca por su identificador y guarda los datos enviados.
        /// </remarks>
        [HttpPut]
        [Route("UpdateMarca")]
        public TResult UpdateMarca([FromBody] mob_rmarcaspopE item)
        {
            return _marcasPOPCommand.Update(item);
        }

        //Movimientos
        /// <summary>Listar las entregas de material</summary>
        /// <remarks>
        /// Devuelve los encabezados: a quién se le entregó y quién lo hizo. Los materiales están en
        /// `GetListDetalles`.
        /// </remarks>
        [HttpGet]
        [Route("GetListMovimientos/{cmpy}")]
        public async Task<List<mob_rpope>> GetListMovimientos(string cmpy)
        {
            return await _movimientoPOPQueries.GetList(cmpy);
            
        }

        /// <summary>Registrar una entrega de material</summary>
        /// <remarks>
        /// Guarda el encabezado de la entrega. Los materiales se envían aparte con `InsertDetalle`.
        /// </remarks>
        [HttpPost]
        [Route("InsertMovimiento")]
        public TResult InsertMovimiento([FromBody] mob_rpope item)
        {
            return _movimientoPOPCommand.Insert(item);
        }

        /// <summary>Borrar una entrega de material</summary>
        /// <remarks>
        /// Borra el encabezado de la entrega. No se puede deshacer.
        /// </remarks>
        [HttpDelete]
        [Route("DeleteMovimiento/{cmpy}/{id}")]
        public TResult DeleteMovimiento(string cmpy, int id)
        {
            return _movimientoPOPCommand.Delete(cmpy, id);
        }

        /// <summary>Actualizar una entrega de material</summary>
        /// <remarks>
        /// Busca la entrega por compañía e identificador.
        /// </remarks>
        [HttpPut]
        [Route("UpdateMovimiento")]
        public TResult UpdateMovimiento([FromBody] mob_rpope item)
        {
            return _movimientoPOPCommand.Update(item);
        }

        //Detalle
        /// <summary>Listar los materiales entregados</summary>
        /// <remarks>
        /// Devuelve los materiales y cantidades de todas las entregas de la compañía.
        /// </remarks>
        [HttpGet]
        [Route("GetListDetalles/{cmpy}")]
        public async Task<List<mob_rdetallepopE>> GetListDetalles(string cmpy)
        {
            return await _detallePOPQueries.GetList(cmpy);
            
        }

        /// <summary>Agregar un material a una entrega</summary>
        /// <remarks>
        /// Guarda qué material se entregó y cuánto.
        /// </remarks>
        [HttpPost]
        [Route("InsertDetalle")]
        public TResult InsertDetalle([FromBody] mob_rdetallepopE item)
        {
            return _detallePOPCommand.Insert(item);
        }

        /// <summary>Quitar un material de una entrega</summary>
        /// <remarks>
        /// Borra ese material de la entrega indicada. No se puede deshacer.
        /// </remarks>
        [HttpDelete]
        [Route("DeleteDetalle/{cmpy}/{id}/{idmaterial}")]
        public TResult DeleteDetalle(string cmpy, int id,int idmaterial)
        {
            return _detallePOPCommand.Delete(cmpy, id, idmaterial);
        }

        /// <summary>Buscar entregas de material con filtros</summary>
        /// <remarks>
        /// Es una consulta: no modifica nada. Devuelve entregas y materiales con los nombres del cliente, el
        /// vendedor y la marca. Las fechas y la compañía son obligatorias; las listas que no se usan deben ir
        /// vacías (`[]`).
        /// </remarks>
        [HttpPost]
        [Route("GetFiltersList")]
        public async Task<List<MovimientoMaterialDto>> GetFiltersList([FromBody] FilterMaterialPOPDto filter)
        {
            List<MovimientoMaterialDto> lstResultFilter = await _materialPOPQueries.GetMovimientosList(filter.Cmpy, filter.FecIni, filter.FecFin);
            
            if (filter.codUsu.Length > 0)
            {
                lstResultFilter = lstResultFilter.Where(x => filter.codUsu.Contains(x.rpop_codusu)).ToList();
            }

            if (filter.Regiones.Length > 0)
            {
                lstResultFilter = lstResultFilter.Where(x => filter.Regiones.Contains(x.rusu_reg)).ToList();
            }

            if (filter.Territorios.Length > 0)
            {
                lstResultFilter = lstResultFilter.Where(x => filter.Territorios.Contains(x.rusu_teri)).ToList();
            }

            if (filter.Perfiles.Length > 0)
            {
                lstResultFilter = lstResultFilter.Where(x => filter.Perfiles.Contains(x.rpop_codper)).ToList();
            }

            if (filter.Materiales.Length > 0)
            {
                lstResultFilter = lstResultFilter.Where(x => filter.Materiales.Contains(x.rdetallepop_idmaterial)).ToList();
            }

            if (filter.Marcas.Length > 0)
            {
                lstResultFilter = lstResultFilter.Where(x => filter.Marcas.Contains(x.rdetallepop_idmarca)).ToList();
            }

            return lstResultFilter;
        }
    }
}
