using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Migracion.Models;
using Migracion.Service.Commands;
using Migracion.Service.Queries;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Migracion.Persistence.DataBase;
using Migracion.Api.Models;
using Migracion.Models.Dtos;

namespace Migracion.Api.Controllers
{
    /// <summary>Exhibiciones negociadas en el punto de venta, sus fotos, su aprobación y sus catálogos.</summary>
    [Authorize]
    [Route("api/v1/[controller]")]
    [ApiController]
    public class ExhibicionesController : ControllerBase
    {
        private readonly IExhibicionCommand _exhibicionCommand;
        private readonly IExhibicionesQueries _exhibicionQueries;
        public ExhibicionesController(IExhibicionCommand exhibicionCommand, IExhibicionesQueries exhibicionQueries)
        {
            _exhibicionCommand = exhibicionCommand;
            _exhibicionQueries = exhibicionQueries;
        }

        /// <summary>Registrar exhibiciones</summary>
        /// <remarks>
        /// Recibe una lista. Las que ya existen (misma clave) se dejan como están. `IsSuccess` en `true` indica
        /// que la lista se procesó. Las fotos se envían aparte con `InsertPhoto`.
        /// </remarks>
        [HttpPost]
        [Route("Insert/{cmpy}")]
        public TResult Insert(string cmpy, [FromBody] List<mob_rexhibicionE> lstExhibiciones)
        {
            return _exhibicionCommand.Insert(cmpy, lstExhibiciones);
        }

        /// <summary>Registrar las fotos de las exhibiciones</summary>
        /// <remarks>
        /// Recibe una lista con la referencia de cada foto; el archivo se sube con `FileUpload/Upload`. Las que
        /// ya existen se dejan como están.
        /// </remarks>
        [HttpPost]
        [Route("InsertPhoto/{cmpy}")]
        public TResult InsertPhoto(string cmpy, [FromBody] List<mob_rexhibicionfotoE> lstExhibicionesFotos)
        {
            return _exhibicionCommand.InsertPhoto(cmpy, lstExhibicionesFotos);
        }

        /// <summary>Crear estados de exhibición</summary>
        /// <remarks>
        /// Recibe una lista de estados para el catálogo.
        /// </remarks>
        [HttpPost]
        [Route("InsertStatus/{cmpy}")]
        public int InsertStatus(string cmpy, List<mob_rstatusexhibicionE> lstExhibicionStatus)
        {
            return _exhibicionCommand.InsertStatus(cmpy, lstExhibicionStatus);
        }

        /// <summary>Crear categorías de exhibición</summary>
        /// <remarks>
        /// Recibe una lista de categorías para el catálogo.
        /// </remarks>
        [HttpPost]
        [Route("InsertCategory/{cmpy}")]
        public int InsertCategory(string cmpy, List<mob_rcategoriaexhibicionE> lstExhibicionCategory)
        {
            return _exhibicionCommand.InsertCategory(cmpy, lstExhibicionCategory);
        }

        /// <summary>Crear clases de exhibición</summary>
        /// <remarks>
        /// Recibe una lista de clases para el catálogo.
        /// </remarks>
        [HttpPost]
        [Route("InsertClass/{cmpy}")]
        public int InsertClass(string cmpy, List<mob_rclasexhibicionE> lstExhibicionClass)
        {
            return _exhibicionCommand.InsertClass(cmpy, lstExhibicionClass);
        }

        /// <summary>Crear tipos de exhibición</summary>
        /// <remarks>
        /// Recibe una lista de tipos para el catálogo.
        /// </remarks>
        [HttpPost]
        [Route("InsertType/{cmpy}")]
        public int InsertType(string cmpy, List<mob_rtipoexhibicionE> lstExhibicionType)
        {
            return _exhibicionCommand.InsertType(cmpy, lstExhibicionType);
        }

        /// <summary>Asociar tipos a una clase de exhibición</summary>
        /// <remarks>
        /// Recibe una lista de parejas clase y tipo.
        /// </remarks>
        [HttpPost]
        [Route("InsertClassType/{cmpy}")]
        public int InsertClassType(string cmpy, List<mob_rclasetipoeexhibicionE> lstExhibicionClassType)
        {
            return _exhibicionCommand.InsertClassType(cmpy, lstExhibicionClassType);
        }

        //GET
        /// <summary>Listar los estados de exhibición</summary>
        /// <remarks>
        /// Devuelve el catálogo de estados por los que pasa una exhibición.
        /// </remarks>
        [HttpGet]
        [Route("GetStatusList/{cmpy}")]
        public async Task<List<mob_rstatusexhibicionE>> GetStatusList(string cmpy)
        {
            return await _exhibicionQueries.GetStatusList(cmpy);
            
        }

        /// <summary>Listar las categorías de exhibición</summary>
        /// <remarks>
        /// Devuelve el catálogo de categorías.
        /// </remarks>
        [HttpGet]
        [Route("GetCategoriesList/{cmpy}")]
        public async Task<List<mob_rcategoriaexhibicionE>> GetCategoriesList(string cmpy)
        {
            return await _exhibicionQueries.GetCategoriesList(cmpy);
            
        }

        /// <summary>Listar las clases de exhibición</summary>
        /// <remarks>
        /// Devuelve el catálogo de clases.
        /// </remarks>
        [HttpGet]
        [Route("GetClasessList/{cmpy}")]
        public async Task<List<mob_rclasexhibicionE>> GetClasessList(string cmpy)
        {
            return await _exhibicionQueries.GetClasessList(cmpy);
            
        }

        /// <summary>Listar los tipos de exhibición</summary>
        /// <remarks>
        /// Devuelve el catálogo de tipos.
        /// </remarks>
        [HttpGet]
        [Route("GetTypeList/{cmpy}")]
        public async Task<List<mob_rtipoexhibicionE>> GetTypeList(string cmpy)
        {
            return await _exhibicionQueries.GetTypeList(cmpy);
            
        }

        /// <summary>Listar las parejas clase y tipo</summary>
        /// <remarks>
        /// Devuelve solo los códigos. Para ver los nombres use `GetTypeClassCompList`.
        /// </remarks>
        [HttpGet]
        [Route("GetTypeClassList/{cmpy}")]
        public async Task<List<mob_rclasetipoeexhibicionE>> GetTypeClassList(string cmpy)
        {
            return await _exhibicionQueries.GetTypeClassList(cmpy);
            
        }

        /// <summary>Listar las parejas clase y tipo con sus nombres</summary>
        /// <remarks>
        /// Sin `classId` devuelve todas; con `classId`, solo los tipos de esa clase.
        /// </remarks>
        [HttpGet]
        [Route("GetTypeClassCompList")]
        public async Task<List<mob_rclasetipoeexhibicionDto>> GetTypeClassCompList(int? classId)
        {
            List<mob_rclasetipoeexhibicionDto> responseJson = null;
            if (classId != null)
            {
                var list = await _exhibicionQueries.GetTypeClassCompList();
                responseJson = list.Where(x => x.rclastipoexh_idclase == Convert.ToInt32(classId)).ToList();
            }
            else
            {
                responseJson = await _exhibicionQueries.GetTypeClassCompList();
            }

            return responseJson;
        }

        //Delete
        /// <summary>Borrar un estado de exhibición</summary>
        /// <remarks>
        /// Lo quita del catálogo. No se puede deshacer.
        /// </remarks>
        [HttpDelete]
        [Route("DeleteStatus/{id}")]
        public bool DeleteStatus(string id)
        {
            return _exhibicionCommand.DeleteStatus(id);
        }

        /// <summary>Borrar una categoría de exhibición</summary>
        /// <remarks>
        /// La quita del catálogo. No se puede deshacer.
        /// </remarks>
        [HttpDelete]
        [Route("DeleteCategory/{id}")]
        public bool DeleteCategory(string id)
        {
            return _exhibicionCommand.DeleteCategory(id);
        }

        /// <summary>Borrar una clase de exhibición</summary>
        /// <remarks>
        /// La quita del catálogo. No se puede deshacer.
        /// </remarks>
        [HttpDelete]
        [Route("DeleteClass/{id}")]
        public bool DeleteClass(string id)
        {
            return _exhibicionCommand.DeleteClass(id);
        }

        /// <summary>Borrar un tipo de exhibición</summary>
        /// <remarks>
        /// Lo quita del catálogo. No se puede deshacer.
        /// </remarks>
        [HttpDelete]
        [Route("DeleteType/{id}")]
        public bool DeleteType(string id)
        {
            return _exhibicionCommand.DeleteType(id);
        }

        /// <summary>Quitar un tipo de una clase</summary>
        /// <remarks>
        /// Borra la pareja; la clase y el tipo siguen existiendo.
        /// </remarks>
        [HttpDelete]
        [Route("DeleteClassType/{idclass}/{idType}")]
        public bool DeleteClassType(int idclass, int idType)
        {
            return _exhibicionCommand.DeleteClassType(idclass, idType);
        }

        /// <summary>Actualizar un estado de exhibición</summary>
        /// <remarks>
        /// Busca el estado por su identificador y guarda los datos enviados.
        /// </remarks>
        [HttpPut]
        [Route("UpdatetStatus")]
        public bool UpdatetStatus(mob_rstatusexhibicionE item)
        {
            return _exhibicionCommand.UpdatetStatus(item);
        }

        /// <summary>Actualizar una categoría de exhibición</summary>
        /// <remarks>
        /// Busca la categoría por su identificador y guarda los datos enviados.
        /// </remarks>
        [HttpPut]
        [Route("UpdatetCategory")]
        public bool UpdatetCategory(mob_rcategoriaexhibicionE item)
        {
            return _exhibicionCommand.UpdatetCategory(item);
        }

        /// <summary>Actualizar una clase de exhibición</summary>
        /// <remarks>
        /// Busca la clase por su identificador y guarda los datos enviados.
        /// </remarks>
        [HttpPut]
        [Route("UpdatetClass")]
        public bool UpdatetClass(mob_rclasexhibicionE item)
        {
            return _exhibicionCommand.UpdatetClass(item);
        }

        /// <summary>Actualizar un tipo de exhibición</summary>
        /// <remarks>
        /// Busca el tipo por su identificador y guarda los datos enviados.
        /// </remarks>
        [HttpPut]
        [Route("UpdatetType")]
        public bool UpdatetType(mob_rtipoexhibicionE item)
        {
            return _exhibicionCommand.UpdatetType(item);
        }

        /// <summary>Actualizar una pareja clase y tipo</summary>
        /// <remarks>
        /// Busca la pareja por clase y tipo.
        /// </remarks>
        [HttpPut]
        [Route("UpdatetClassType")]
        public bool UpdatetClassType(mob_rclasetipoeexhibicionE item)
        {
            return _exhibicionCommand.UpdatetClassType(item);
        }

        /// <summary>Listar los tipos de una clase</summary>
        /// <remarks>
        /// Devuelve solo los códigos de los tipos que admite la clase.
        /// </remarks>
        [HttpGet]
        [Route("GetTypeClassListByidClass/{cmpy}/{idClase}")]
        public async Task<List<mob_rclasetipoeexhibicionE>> GetTypeClassListByidClass(string cmpy, int idClase)
        {
            List<mob_rclasetipoeexhibicionE> responseJson = null;
            var list = await _exhibicionQueries.GetTypeClassList(cmpy);
            responseJson = list.Where(x => x.rclastipoexh_idclase == idClase).ToList();
            return responseJson;
        }

        /// <summary>Listar las exhibiciones entre dos fechas</summary>
        /// <remarks>
        /// Devuelve cada exhibición con cliente, vendedor, clase, tipo, estado y ubicación, ya con sus nombres.
        /// No incluye las fotos.
        /// </remarks>
        [HttpGet]
        [Route("GetList/{cmpy}/{fecIni}/{fecFin}")]
        public async Task<List<ExhibicionDtoE>> GetList(string cmpy,string fecIni, string fecFin)
        {
            return await _exhibicionQueries.GetList(cmpy, fecIni, fecFin);
            
        }

        /// <summary>Buscar las fotos de una exhibición de un cliente</summary>
        /// <remarks>
        /// Es una consulta: no modifica nada. Todos los filtros son obligatorios: fechas, cliente, sucursal,
        /// clase, tipo, línea y sublínea.
        /// </remarks>
        [HttpPost]
        [Route("GetPhotosByCustList")]
        public async Task<List<mob_rexhibicionfotoE>> GetPhotosByCustList([FromBody] FilterExhibicionesFotosDto item)
        {
            return await _exhibicionQueries.GetPhotosByCustList(item);
            
        }

        /// <summary>Listar las fotos de una exhibición</summary>
        /// <remarks>
        /// Devuelve la referencia de cada foto de la exhibición indicada.
        /// </remarks>
        [HttpGet]
        [Route("GetPhotosList/{cod_exh}")]
        public async Task<List<mob_rexhibicionfotoE>> GetPhotosList(string cod_exh)
        {
            return await _exhibicionQueries.GetPhotosList(cod_exh);
            
        }

        /// <summary>Aprobar o rechazar una exhibición</summary>
        /// <remarks>
        /// Cambia el estado y guarda la observación, quién lo hizo y la fecha.
        /// </remarks>
        [HttpPut]
        [Route("UpdatetStatusExhibicion")]
        public bool UpdatetStatusExhibicion([FromBody] UpdateExhibicionStatus item)
        {
            return _exhibicionCommand.UpdateStatuExhibicion(item);
        }

        /// <summary>Buscar exhibiciones con filtros</summary>
        /// <remarks>
        /// Es una consulta: no modifica nada. Las fechas y la compañía son obligatorias; el resto son filtros
        /// opcionales. Las listas que no se usan deben ir vacías (`[]`), no omitirse.
        /// </remarks>
        [HttpPost]
        [Route("GetFiltersList")]
        public async Task<List<ExhibicionDtoE>> GetFiltersList([FromBody] FilterExhibicionesDto filter)
        {
            List<ExhibicionDtoE> lstResultFilter = await _exhibicionQueries.GetList(filter.Cmpy, filter.FecIni, filter.FecFin);
            
            if (filter.Estados.Length > 0)
            {
                lstResultFilter = lstResultFilter.Where(x => filter.Estados.Contains(x.ID_ESTADO)).ToList();
            }

            if (filter.codUsu.Length > 0)
            {
                lstResultFilter = lstResultFilter.Where(x => filter.codUsu.Contains(x.USUARIO)).ToList();
            }

            if (filter.Regiones.Length > 0)
            {
                lstResultFilter = lstResultFilter.Where(x => filter.Regiones.Contains(x.ID_REGION)).ToList();
            }

            if (filter.Territorios.Length > 0)
            {
                lstResultFilter = lstResultFilter.Where(x => filter.Territorios.Contains(x.ID_TERRITORIO)).ToList();
            }

            if (filter.Perfiles.Length > 0)
            {
                lstResultFilter = lstResultFilter.Where(x => filter.Perfiles.Contains(x.ID_PERFIL)).ToList();
            }

            if (filter.Clases.Length > 0)
            {
                lstResultFilter = lstResultFilter.Where(x => filter.Clases.Contains(x.ID_CLASE)).ToList();
            }

            if (filter.Tipos.Length > 0)
            {
                lstResultFilter = lstResultFilter.Where(x => filter.Tipos.Contains(x.ID_TIPO)).ToList();
            }

            if (filter.Canales.Length > 0)
            {
                lstResultFilter = lstResultFilter.Where(x => filter.Canales.Contains(x.ID_CANAL)).ToList();
            }

            if (filter.GrupoCanales.Length > 0)
            {
                lstResultFilter = lstResultFilter.Where(x => filter.GrupoCanales.Contains(x.ID_GRUPOCANAL)).ToList();
            }

            if (filter.Ciudades.Length > 0)
            {
                lstResultFilter = lstResultFilter.Where(x => filter.Ciudades.Contains(x.ID_CIUDAD)).ToList();
            }

            if (filter.Lineas.Length > 0)
            {
                lstResultFilter = lstResultFilter.Where(x => filter.Lineas.Contains(x.ID_LINEA)).ToList();
            }

            if (filter.Sublineas.Length > 0)
            {
                lstResultFilter = lstResultFilter.Where(x => filter.Sublineas.Contains(x.ID_SUBLINEA)).ToList();
            }

            if (filter.Categorias.Length > 0)
            {
                lstResultFilter = lstResultFilter.Where(x => filter.Categorias.Contains(x.ID_CATEGORIA)).ToList();
            }

            if (filter.UnaSolaVez.Length > 0)
            {
                lstResultFilter = lstResultFilter.Where(x => filter.UnaSolaVez.Contains(x.UNASOLAVEZ)).ToList();
            }

            if (filter.TipoFotos.Length > 0)
            {
                lstResultFilter = lstResultFilter.Where(x => filter.TipoFotos.Contains(x.TIPO_FOTO)).ToList();
            }

            if (filter.PremioDeseado.Length > 0)
            {
                lstResultFilter = lstResultFilter.Where(x => filter.PremioDeseado.Contains(x.PREMIO_DESEADO)).ToList();
            }

            return lstResultFilter;
        }

        /// <summary>Consultar la fecha de la última exhibición</summary>
        /// <remarks>
        /// Devuelve la fecha de la exhibición más reciente de la compañía.
        /// </remarks>
        [HttpGet]
        [Route("GetLastItem/{cmpy}")]
        public async Task<DateTime> GetLastItem(string cmpy)
        {
            mob_rexhibicionE item = await _exhibicionQueries.GetLastItem(cmpy);
            if(item != null)
            {
                return item.rexh_date;
            }
            else
            {
                return DateTime.MinValue;
            }
        }

        /// <summary>Listar las exhibiciones con sus fotos</summary>
        /// <remarks>
        /// Es una consulta: no modifica nada. Usa el mismo cuerpo que `GetFiltersList`, pero solo aplica la
        /// compañía, las fechas y los usuarios.
        /// </remarks>
        [HttpPost]
        [Route("GetListWithPhotos")]
        public async Task<List<ExhibicionesFotosAllDto>> GetListWithPhotos([FromBody] FilterExhibicionesDto filter)
        {
            var responseJson = await _exhibicionQueries.GetListAll(filter.Cmpy, filter.FecIni, filter.FecFin);
            
            if (filter.codUsu.Length > 0)
            {
                responseJson = responseJson.Where(x => filter.codUsu.Contains(x.USUARIO)).ToList();
            }
            return responseJson;
        }
    }
}
