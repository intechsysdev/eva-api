using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Migracion.Api.Models;
using Migracion.Models;
using Migracion.Models.Command;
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
    /// <summary>Maestro de clientes y sus sucursales: consulta, creación, verificación y datos adicionales.</summary>
    [Authorize]
    [Route("api/v1/[controller]")]
    [ApiController]
    public class ClientesController : ControllerBase
    {
        private readonly IClientesQueries _clientesQueries;

        public ClientesController(IClientesQueries clientesQueries)
        {
            _clientesQueries = clientesQueries;
        }

        /// <summary>Consultar los datos adicionales de los clientes de un usuario</summary>
        /// <remarks>
        /// Devuelve los pares código y valor que complementan la ficha de cada cliente. Toma los clientes de la
        /// cartera de **transferencista** del usuario.
        /// </remarks>
        [HttpGet]
        [Route("GetDetail/{cmpy}/{codUsu}")]
        public async Task<List<mob_rcusdetalleE>> GetDetail(string cmpy, string codUsu)
        {
            return await _clientesQueries.GetDetail(cmpy, codUsu);
          
        }

        /// <summary>Listar los clientes de un vendedor</summary>
        /// <remarks>
        /// Devuelve la cartera completa de clientes del vendedor. Es la consulta que usa la sincronización de
        /// la app.
        /// </remarks>
        [HttpGet]
        [Route("GetListByCodUsu/{cmpy}/{codUsu}")]
        public async Task<List<mob_rcustmainDto>> GetListByCodUsu(string cmpy, string codUsu)
        {
            return await _clientesQueries.GetListByCodUsu(cmpy, codUsu);
            
        }

        /// <summary>Listar los clientes de un vendedor en una ruta</summary>
        /// <remarks>
        /// Igual que la lista del vendedor, pero limitada a una ruta.
        /// </remarks>
        [HttpGet]
        [Route("GetListByRuta/{cmpy}/{codUsu}/{ruta}")]
        public async Task<List<mob_rcustmainDto>> GetListByRuta(string cmpy, string codUsu, string ruta)
        {
            return await _clientesQueries.GetListByRuta(cmpy, codUsu, ruta);
            
        }

        /// <summary>Buscar un cliente por número de documento</summary>
        /// <remarks>
        /// Busca en el maestro por tipo y número de documento. Sirve para saber si un cliente ya existe antes
        /// de crearlo. Devuelve una fila por sucursal.
        /// </remarks>
        [HttpGet]
        [Route("GetListByClient/{cmpy}/{resal}/{tipoDoc}")]
        public async Task<List<mob_rcustmainDto>> GetListByClient(string cmpy, string resal, string tipoDoc)
        {
            return await _clientesQueries.GetListByClient(cmpy, resal, tipoDoc);
            
        }

        /// <summary>Buscar un cliente entre los nuevos o modificados</summary>
        /// <remarks>
        /// Busca en los registros que la app envió y que el ERP aún no ha pasado al maestro.
        /// </remarks>
        [HttpGet]
        [Route("GetListVerifyByClient/{cmpy}/{cust}/{tipoDoc}")]
        public async Task<List<mob_rcustshipDto>> GetListVerifyByClient(string cmpy, string cust, string tipoDoc)
        {
            return await _clientesQueries.GetListVerifyByClient(cmpy, cust, tipoDoc);
            
        }

        /// <summary>Listar los clientes de un usuario según su perfil</summary>
        /// <remarks>
        /// El perfil decide de qué cartera salen los clientes:
        ///
        /// - `1`: transferencista
        /// - `2`: vendedor
        /// - `3`: asesor
        ///
        /// Con cualquier otro valor la consulta falla.
        /// </remarks>
        [HttpGet]
        [Route("GetListByClientCodPer/{cmpy}/{perfil}/{codUsu}")]
        public async Task<List<mob_rcustmainDto>> GetListByClientCodPer( string cmpy, string perfil, string codUsu)
        {
            return await _clientesQueries.GetListByClientCodPer(cmpy, perfil, codUsu);
            
        }

        /// <summary>Listar los clientes asignados a un empleado</summary>
        /// <remarks>
        /// Devuelve los clientes asignados al empleado o asesor indicado, de cualquier compañía.
        /// </remarks>
        [HttpGet]
        [Route("GetListByIdentity/{code}")]
        public async Task<List<mob_rcustmainDto>> GetListByIdentity(string code)
        {
            return await _clientesQueries.GetListByIdentity(code);
            
        }

        /// <summary>Listar los clientes de un empleado en un grupo de canal</summary>
        /// <remarks>
        /// Igual que la consulta por empleado, limitada a un grupo de canal.
        /// </remarks>
        [HttpGet]
        [Route("GetListIdentityByGc/{code}/{gc}")]
        public async Task<List<mob_rcustmainDto>> GetListIdentityByGc(string code,int gc)
        {
            return await _clientesQueries.GetListIdentityByGc(code, gc);
            
        }


        /// <summary>Consultar la ficha de un cliente según el perfil</summary>
        /// <remarks>
        /// Devuelve la ficha de una sucursal. El perfil decide la cartera donde se busca: `1` transferencista,
        /// `2` vendedor, `3` asesor.
        /// </remarks>
        [HttpGet]
        [Route("GetDetailDataClient/{perfil}/{cmpy}/{cus}/{succli}/{tipoDoc}")]
        public async Task<List<mob_rcustmainDto>> GetDetailDataClient(string perfil, string cmpy, string cus, string succli, string tipoDoc)
        {
            return await _clientesQueries.GetDetailDataClient(perfil, cmpy, cus, succli, tipoDoc);
            
        }

        /// <summary>Listar los estados de cliente</summary>
        /// <remarks>
        /// Devuelve los estados posibles de un cliente en la compañía.
        /// </remarks>
        [HttpGet]
        [Route("GetListStatus/{cmpy}")]
        public async Task<List<EstadoClienteE>> GetListStatus(string cmpy)
        {
            return await _clientesQueries.GetListStatus(cmpy);

        }

        /// <summary>Agregar un dato adicional a un cliente</summary>
        /// <remarks>
        /// Guarda un par código y valor en la ficha de la sucursal. Si ya existe un registro con la misma clave
        /// (compañía, cliente, sucursal y código del dato), no lo modifica y responde `0`. Devuelve `1` cuando
        /// lo guardó.
        /// </remarks>
        [HttpPost]
        [Route("InsertDetail")]
        public int Insert(mob_rcusdetalleCommand item)
        {
            return _clientesQueries.InsertDetail(item);
        }

        /// <summary>Crear un cliente nuevo</summary>
        /// <remarks>
        /// Registra un cliente creado desde la app. Queda **pendiente**: el ERP lo pasa al maestro en su
        /// proceso nocturno, por eso no aparece de inmediato en las listas de clientes.
        ///
        /// No revisa si el cliente ya existe; conviene consultarlo antes por número de documento.
        /// </remarks>
        [HttpPost]
        [Route("InsertNuevos")]
        public int InsertNuevos(mob_rcustshipCommand item)
        {
            return _clientesQueries.InsertNuevos(item);
        }

        /// <summary>Registrar un cliente verificado</summary>
        /// <remarks>
        /// Guarda los datos verificados en campo para que el ERP los procese. Si ya existe un registro con la
        /// misma clave (compañía y cliente), no lo modifica y responde `0`. Devuelve `1` cuando lo guardó.
        /// </remarks>
        [HttpPost]
        [Route("InsertVerificado")]
        public int InsertVerificado(mob_rcustshipCommand item)
        {
            return _clientesQueries.InsertVerificado(item);
        }

        /// <summary>Enviar cambios de un cliente</summary>
        /// <remarks>
        /// Registra los datos modificados para que el ERP los aplique y actualiza de una vez las coordenadas de
        /// la sucursal. Las dos cosas se guardan juntas o no se guarda ninguna.
        /// </remarks>
        [HttpPost]
        [Route("InsertActualizados")]
        public int InsertActualizados(mob_rcustshipCommand item)
        {
            return _clientesQueries.InsertActualizados(item);
        }

        /// <summary>Actualizar un dato adicional de un cliente</summary>
        /// <remarks>
        /// Busca el registro por compañía, cliente, sucursal y código del dato. Devuelve las filas
        /// actualizadas: `0` significa que no existía.
        /// </remarks>
        [HttpPut]
        [Route("UpdateDetail")]
        public int UpdateDetail(mob_rcusdetalleCommand client)
        {
            return _clientesQueries.UpdateDetail(client);
        }

        /// <summary>Borrar los datos adicionales de un cliente</summary>
        /// <remarks>
        /// Borra **todos** los datos adicionales de la sucursal. Devuelve las filas borradas: `0` significa que
        /// no había nada que borrar. No se puede deshacer.
        /// </remarks>
        [HttpDelete]
        [Route("DeleteDetail/{cmpy}/{cus}/{succli}")]
        public int DeleteDetalle(string cmpy, string cus, string succli)
        {
            return _clientesQueries.DeleteDetail(cmpy, cus, succli);
        }

        /// <summary>Borrar un cliente pendiente</summary>
        /// <remarks>
        /// Borra el registro que está en espera de pasar al ERP. No toca el maestro de clientes. Devuelve las
        /// filas borradas: `0` significa que no había nada que borrar. No se puede deshacer.
        /// </remarks>
        [HttpDelete]
        [Route("Delete/{cmpy}/{cust}/{succli}/{codusu}")]
        public int Delete(string cmpy, string cust, string succli, string codusu)
        {
            return _clientesQueries.Delete(cmpy, cust, succli,codusu);
        }

        /// <summary>Buscar clientes con filtros</summary>
        /// <remarks>
        /// Es una consulta: no modifica nada. Filtra por usuarios, regiones, ciudades y canales. Las listas que
        /// no se usan deben ir vacías (`[]`), no omitirse.
        /// </remarks>
        [HttpPost]
        [Route("GetList")]
        public async Task<List<mob_rcustmainDto>> GetList(FilterClienteDto filters)
        {
            string codusu = "";
            List<string> codUsu = new List<string>();
            if (filters.usuarios.Length > 0)
            {
                string result = "";
                foreach (var item in filters.usuarios)
                {
                    result = "'" + item + "'";
                    codUsu.Add(result);
                }
                codusu = String.Join(",", codUsu);
            }
            
            List<mob_rcustmainDto> lstResultFilter = await _clientesQueries.GetList(filters.cmpy, codusu);


            if (filters.regiones.Length > 0)
            {
                lstResultFilter = lstResultFilter.Where(x => filters.regiones.Contains(x.rctt_reg)).ToList();
            }
            if (filters.ciudades.Length > 0)
            {
                lstResultFilter = lstResultFilter.Where(x => filters.ciudades.Contains(x.rctt_dist)).ToList();
            }
            
            if (filters.canales.Length > 0)
            {
                lstResultFilter = lstResultFilter.Where(x => filters.canales.Contains(x.rctt_type)).ToList();
            }

            return lstResultFilter;
        }
    }
}
