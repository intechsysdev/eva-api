using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Controllers;
using Microsoft.OpenApi.Any;
using Microsoft.OpenApi.Interfaces;
using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace Migracion.Api.Documentacion
{
    /// <summary>
    /// Completa cada endpoint con lo que se deduce del código: significado de los
    /// parámetros, si pide credenciales y qué puede responder. Así no hay que
    /// repetirlo a mano en cada acción.
    /// </summary>
    public class FiltroOperaciones : IOperationFilter
    {
        public void Apply(OpenApiOperation operacion, OperationFilterContext contexto)
        {
            var accion = contexto.ApiDescription.ActionDescriptor as ControllerActionDescriptor;
            var metodo = contexto.ApiDescription.HttpMethod;

            DescribirParametros(operacion, accion?.ControllerName, conEjemplo: HttpMethods.IsGet(metodo ?? ""));

            // Mismo criterio que ASP.NET: [AllowAnonymous] gana sobre [Authorize].
            var metadatos = contexto.ApiDescription.ActionDescriptor.EndpointMetadata;
            bool pideCredenciales = metadatos.OfType<IAuthorizeData>().Any()
                                    && !metadatos.OfType<IAllowAnonymous>().Any();
            if (pideCredenciales)
            {
                operacion.Security.Add(new OpenApiSecurityRequirement
                {
                    [new OpenApiSecurityScheme
                    {
                        Reference = new OpenApiReference
                        {
                            Type = ReferenceType.SecurityScheme,
                            Id = DocumentacionExtensions.EsquemaBasic
                        }
                    }] = Array.Empty<string>()
                });
            }

            DescribirRespuestas(operacion, contexto.MethodInfo.ReturnType, pideCredenciales);

            var etiquetas = new OpenApiArray();
            if (HttpMethods.IsPost(metodo ?? "") && accion != null &&
                (accion.ActionName.StartsWith("Get") || accion.ActionName == "Validar"))
            {
                etiquetas.Add(Etiqueta("Solo consulta", "#1a7f4b"));
            }
            if (!pideCredenciales) etiquetas.Add(Etiqueta("Sin credenciales", "#b45309"));
            if (etiquetas.Count > 0) operacion.Extensions["x-badges"] = etiquetas;
        }

        private static void DescribirParametros(OpenApiOperation operacion, string? controlador, bool conEjemplo)
        {
            foreach (var parametro in operacion.Parameters)
            {
                var entrada = GlosarioParametros.Buscar(controlador, parametro.Name);
                if (entrada == null) continue;

                if (string.IsNullOrWhiteSpace(parametro.Description)) parametro.Description = entrada.Descripcion;

                // Solo en las consultas: el ejemplo llena el formulario de prueba, y en
                // un borrado dejaría una llamada real a un clic de distancia.
                if (conEjemplo && parametro.Example == null && entrada.Ejemplo != null)
                {
                    parametro.Example = parametro.Schema?.Type == "integer" && int.TryParse(entrada.Ejemplo, out var n)
                        ? new OpenApiInteger(n)
                        : new OpenApiString(entrada.Ejemplo);
                }
            }
        }

        private static void DescribirRespuestas(OpenApiOperation operacion, Type retorno, bool pideCredenciales)
        {
            if (operacion.Responses.TryGetValue("200", out var exito)) exito.Description = DescribirExito(retorno);

            if (pideCredenciales) Agregar("401", "Faltan las credenciales del API o no son válidas.");
            Agregar("429", "Más de 600 llamadas en un minuto desde la misma IP. Espere los segundos que indica `Retry-After`.");
            Agregar("500", "Error interno. El cuerpo trae `error` y `traceId` para reportarlo.");
            Agregar("503", "La base de datos no responde o está ocupada. Reintente después de los segundos que indica `Retry-After`.");

            void Agregar(string codigo, string descripcion)
            {
                if (!operacion.Responses.ContainsKey(codigo))
                    operacion.Responses[codigo] = new OpenApiResponse { Description = descripcion };
            }
        }

        private static string DescribirExito(Type tipo)
        {
            while (tipo.IsGenericType &&
                   (tipo.GetGenericTypeDefinition() == typeof(Task<>) ||
                    tipo.GetGenericTypeDefinition() == typeof(ActionResult<>)))
            {
                tipo = tipo.GetGenericArguments()[0];
            }

            if (tipo == typeof(int)) return "Cantidad de filas afectadas.";
            if (tipo == typeof(bool)) return "`true` si se completó.";
            if (tipo.Name == "TResult") return "Revise `IsSuccess`: indica si se completó.";
            if (tipo.IsGenericType && tipo.Name.StartsWith("ApiResponse")) return "Revise `StatusCode`: el resultado real va en el cuerpo.";
            if (tipo.IsGenericType && tipo.GetGenericTypeDefinition() == typeof(List<>)) return "Lista de resultados. Vacía (`[]`) si no hay datos.";
            return "La llamada se procesó.";
        }

        private static OpenApiObject Etiqueta(string nombre, string color) => new()
        {
            ["name"] = new OpenApiString(nombre),
            ["color"] = new OpenApiString(color)
        };
    }

    /// <summary>
    /// Agrupa los módulos por tema y les pone un nombre legible. El nombre interno
    /// (el del controlador) no cambia, así que los enlaces siguen sirviendo.
    /// </summary>
    public class FiltroGrupos : IDocumentFilter
    {
        public void Apply(OpenApiDocument documento, DocumentFilterContext contexto)
        {
            var usados = documento.Paths.Values
                .SelectMany(ruta => ruta.Operations.Values)
                .SelectMany(operacion => operacion.Tags)
                .Select(etiqueta => etiqueta.Name)
                .Distinct()
                .ToHashSet();
            var descritos = (documento.Tags ?? new List<OpenApiTag>())
                .GroupBy(etiqueta => etiqueta.Name)
                .ToDictionary(grupo => grupo.Key, grupo => grupo.First());

            var etiquetas = new List<OpenApiTag>();
            var grupos = new OpenApiArray();

            void AgregarGrupo(string nombre, IEnumerable<CatalogoModulos.Modulo> modulos)
            {
                var nombres = new OpenApiArray();
                foreach (var modulo in modulos.Where(m => usados.Remove(m.Controlador)))
                {
                    var etiqueta = descritos.GetValueOrDefault(modulo.Controlador)
                                   ?? new OpenApiTag { Name = modulo.Controlador };
                    etiqueta.Extensions["x-displayName"] = new OpenApiString(modulo.Nombre);
                    etiquetas.Add(etiqueta);
                    nombres.Add(new OpenApiString(modulo.Controlador));
                }
                if (nombres.Count == 0) return;
                grupos.Add(new OpenApiObject { ["name"] = new OpenApiString(nombre), ["tags"] = nombres });
            }

            foreach (var (grupo, modulos) in CatalogoModulos.Grupos) AgregarGrupo(grupo, modulos);
            AgregarGrupo(CatalogoModulos.GrupoPorDefecto,
                usados.OrderBy(n => n).Select(n => new CatalogoModulos.Modulo(n, n)).ToList());

            documento.Tags = etiquetas;
            documento.Extensions["x-tagGroups"] = (IOpenApiExtension)grupos;
        }
    }
}
