using System.Reflection;
using Microsoft.OpenApi.Models;
using Migracion.Models;
using Scalar.AspNetCore;

namespace Migracion.Api.Documentacion
{
    /// <summary>
    /// Documentación del API: la página está en /docs (Scalar) y el contrato
    /// OpenAPI, en /swagger/v1/swagger.json. Los textos salen de los comentarios
    /// /// de cada acción; ver Documentacion/README.md.
    /// </summary>
    public static class DocumentacionExtensions
    {
        public const string EsquemaBasic = "basic";
        private const string RutaPagina = "/docs";

        /// <summary>
        /// Documentacion:Habilitada = false deja de publicar la página y el contrato.
        /// Si no está, se publican.
        /// </summary>
        private static bool Habilitada(IConfiguration configuracion) =>
            configuracion.GetValue("Documentacion:Habilitada", true);

        public static void AddEvaDocumentacion(this WebApplicationBuilder builder)
        {
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen(c =>
            {
                c.SwaggerDoc("v1", new OpenApiInfo
                {
                    Title = "API de EVA",
                    Version = "v1",
                    Description = LeerGuia()
                });

                // Relativo: WithDynamicBaseServerUrl lo completa con la dirección de la página
                c.AddServer(new OpenApiServer { Url = "/" });

                c.AddSecurityDefinition(EsquemaBasic, new OpenApiSecurityScheme
                {
                    Name = "Authorization",
                    Type = SecuritySchemeType.Http,
                    Scheme = "basic",
                    In = ParameterLocation.Header,
                    Description = "Usuario y clave de integración del API. No son los del vendedor en la app."
                });

                // Los .xml se generan al compilar y viajan junto a los dll. Si al
                // publicar no se copian, la página abre igual, pero sin descripciones.
                foreach (var ensamblado in new[] { typeof(DocumentacionExtensions).Assembly, typeof(mob_rordheadE).Assembly })
                {
                    var xml = RutaXml(ensamblado);
                    if (File.Exists(xml)) c.IncludeXmlComments(xml, includeControllerXmlComments: true);
                }

                // Van después de los comentarios: completan lo que estos no traen.
                c.OperationFilter<FiltroOperaciones>();
                c.DocumentFilter<FiltroGrupos>();
            });
        }

        /// <summary>Publica el contrato. Va al inicio del pipeline, como iba Swagger.</summary>
        public static void UseEvaDocumentacion(this WebApplication app)
        {
            if (!Habilitada(app.Configuration)) return;

            var xml = RutaXml(typeof(DocumentacionExtensions).Assembly);
            if (!File.Exists(xml))
            {
                app.Logger.LogWarning(
                    "Documentación: falta {Archivo}; /docs sale sin descripciones. Hay que copiarlo junto al dll.",
                    Path.GetFileName(xml));
            }

            app.UseSwagger();
        }

        public static void MapEvaDocumentacion(this WebApplication app)
        {
            if (!Habilitada(app.Configuration)) return;

            app.MapScalarApiReference(RutaPagina, opciones =>
            {
                opciones
                    .WithTitle("API de EVA")
                    .WithOpenApiRoutePattern("/swagger/{documentName}/swagger.json")
                    .WithLocalization(new ScalarLocalizationOptions { Locale = "es" })
                    .WithBadgesInSidebar(false)
                    // Los ejemplos muestran la dirección del servidor donde se abrió la página
                    .WithDynamicBaseServerUrl(true)
                    .WithDefaultHttpClient(ScalarTarget.Shell, ScalarClient.Curl)
                    .AddPreferredSecuritySchemes(new[] { EsquemaBasic })
                    .WithCustomCss(Estilos)
                    // Nada sale hacia servicios de terceros: ni estadísticas de uso, ni
                    // chat de IA, ni proxy. Los archivos de la página van en el dll.
                    .DisableTelemetry()
                    .DisableAgent()
                    .DisableMcp()
                    .HideOpenInAiLinks()
                    .HideClientButton()
                    .HideDeveloperTools()
                    .WithJsonDocumentDownload();
            });

            // Los enlaces guardados de Swagger siguen funcionando. El contrato
            // (/swagger/v1/swagger.json) no pasa por aquí: lo atiende UseSwagger.
            foreach (var anterior in new[] { "/swagger", "/swagger/index.html" })
            {
                app.MapGet(anterior, (HttpContext contexto) => Results.Redirect($"{contexto.Request.PathBase}{RutaPagina}"))
                   .ExcludeFromDescription();
            }
        }

        private static string RutaXml(Assembly ensamblado) =>
            Path.Combine(AppContext.BaseDirectory, $"{ensamblado.GetName().Name}.xml");

        private static string LeerGuia()
        {
            using var flujo = typeof(DocumentacionExtensions).Assembly
                .GetManifestResourceStream("Migracion.Api.Documentacion.Guia.md");
            if (flujo == null) return string.Empty;
            using var lector = new StreamReader(flujo);
            return lector.ReadToEnd();
        }

        // Los mismos acentos del portal Seguimiento Online, en claro y en oscuro.
        private const string Estilos = """
            .light-mode { --scalar-color-accent: #0260b8; --scalar-background-accent: #edf6fd; }
            .dark-mode { --scalar-color-accent: #5aacf7; --scalar-background-accent: #0e2e48; }
            """;
    }
}
