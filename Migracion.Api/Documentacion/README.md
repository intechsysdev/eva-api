# Documentación del API

- Página: `/docs` (Scalar). `/swagger` redirige aquí.
- Contrato OpenAPI: `/swagger/v1/swagger.json`, en la misma dirección de siempre.

## Documentar un endpoint nuevo

Los textos se escriben como comentario encima de la acción:

```csharp
/// <summary>Listar los bancos</summary>
/// <remarks>
/// Bancos disponibles para registrar consignaciones y cheques.
/// </remarks>
[HttpGet]
[Route("GetList")]
```

- `summary` es el título del menú: corto, con verbo y sin punto final.
- `remarks` acepta Markdown: qué hace, qué devuelve y qué cuidado hay que tener.
- No incluya datos reales de clientes, claves ni direcciones de servidores: la página se abre sin credenciales.
- Las notas para el equipo van con `//`, que no se publica.

## Qué hace cada archivo

| Archivo | Para qué |
| --- | --- |
| `Guia.md` | Introducción: autenticación, formatos, errores y recorridos. |
| `CatalogoModulos.cs` | Tema, orden y nombre visible de cada controlador. Uno nuevo que no esté aquí sale en "Otros". |
| `GlosarioParametros.cs` | Descripción y ejemplo de los parámetros de ruta y consulta, por nombre. |
| `FiltrosDocumentacion.cs` | Agrega credenciales, respuestas y etiquetas a partir del código. |
| `DocumentacionExtensions.cs` | Registro y apariencia. |

Los ejemplos del glosario solo se muestran en los `GET`, para no dejar llenos los formularios de los que guardan o borran.

## Al publicar

Copie `Migracion.Api.xml` y `Migracion.Models.xml` junto a los dll. Si faltan, la página abre sin descripciones y queda un aviso en el log.

Para no publicar la documentación en un servidor, use la variable de entorno `Documentacion__Habilitada=false`. Se dejan de atender la página y el contrato; el resto del API no cambia.
