Este API conecta la app móvil **EVA**, el portal **Seguimiento Online** y otras integraciones con los datos comerciales de cada compañía: clientes, visitas, pedidos, cartera, inventarios e indicadores.

## Cómo leer esta página

- El menú de la izquierda agrupa los módulos por tema. Cada endpoint explica qué hace, qué recibe y qué devuelve.
- Con **Ctrl + K** se busca por nombre, por ejemplo `pedido` o `cartera`.
- El botón **Probar** de cada endpoint envía una llamada **real a este servidor**. Las que guardan, cambian o borran datos lo hacen de verdad.

Cada endpoint puede llevar una etiqueta:

| Etiqueta | Qué significa |
| --- | --- |
| `Solo consulta` | Usa `POST` para recibir filtros, pero no modifica nada. |
| `Sin credenciales` | No pide usuario ni clave. |

## Primera llamada

1. **Pida las credenciales** de integración a Intechsys. Son un usuario y una clave del API, distintos de los del vendedor en la app.
2. **Escríbalas** en el cuadro de autenticación de esta página.
3. **Pruebe** `GET /api/v1/Regiones/GetList`, que no recibe parámetros. Si responde una lista, ya está conectado.

```bash
curl -u "USUARIO:CLAVE" "https://SERVIDOR/api/v1/Regiones/GetList"
```

```javascript
const respuesta = await fetch("https://SERVIDOR/api/v1/Regiones/GetList", {
  headers: { Authorization: "Basic " + btoa("USUARIO:CLAVE") },
});
const regiones = await respuesta.json();
```

Cada compañía tiene su propio servidor. Use el de la compañía que va a consultar y envíe siempre su código en `cmpy`.

## Conceptos que se repiten

| Nombre | Qué es |
| --- | --- |
| `cmpy` | Compañía: `RE` Recamier, `DD` Dermodis, `LA` Lansey, `KR` Keramer. |
| `codusu` | Código del usuario, casi siempre el vendedor. |
| `codper` | Perfil del usuario: `1` transferencista, `2` vendedor, `3` asesor. |
| `reg` y `teri` | Región y territorio. Juntos identifican la zona de un vendedor. |
| `cust` o `cus` | Código del cliente. |
| `succli` o `ship` | Sucursal del cliente. Un cliente puede tener varias. |
| `num` o `consec` | Número del documento, que sale del consecutivo de cada vendedor. |
| `marca` | Estado de envío al ERP. En un pedido, `S` significa que ya se procesó. |

## Formatos

- **Fechas en las respuestas y en el cuerpo:** `MM/dd/yyyy`, por ejemplo `12/29/2026`. Los campos de tipo `date-time` son la excepción: van como `2026-12-29T10:30:00`.
- **Fechas en la dirección:** `MM-dd-yyyy`, por ejemplo `12-29-2026`, porque una barra partiría la ruta.
- **Nombres de los campos:** se respetan mayúsculas y minúsculas. En varios documentos los campos llave llevan el prefijo `KEY_`, por ejemplo `KEY_orh_num`.
- **Listas en los filtros:** envíe `[]` en las que no use. Si las omite, el API responde 400.
- **Caracteres especiales en la dirección:** codifique cada valor (`encodeURIComponent` o equivalente).

## Cómo interpretar la respuesta

| Código | Qué pasó | Qué hacer |
| --- | --- | --- |
| `200` | La llamada se procesó. | En las que guardan, revise además el valor devuelto. |
| `204` | No hay dato que devolver. | El registro no existe. |
| `400` | Falta un dato o no es válido. | Corrija la solicitud. Repetirla igual no sirve. |
| `401` | Faltan las credenciales o están mal. | Revise usuario y clave del API. |
| `429` | Más de 600 llamadas en un minuto desde la misma IP. | Espere los segundos que indica `Retry-After`. |
| `500` | Error interno. | Reporte el `traceId` que viene en la respuesta. |
| `503` | La base de datos no responde o está ocupada. | Reintente después de los segundos que indica `Retry-After`. |

Las operaciones que guardan responden de tres maneras:

- **Un número:** las filas afectadas. Al crear, `0` suele indicar que el registro ya existía; al actualizar o borrar, que no se encontró.
- **`IsSuccess` y `Message`:** el resultado está en `IsSuccess`.
- **`StatusCode`, `Message` y `ResultData`:** lo usan los pagos. La respuesta HTTP siempre es 200; el resultado está en `StatusCode`.

## Recorridos frecuentes

### Enviar un pedido

1. `Consecutivos/GetList`: obtener el último número del vendedor.
2. `Pedidos/InsertFull`: enviar el encabezado y las líneas con el número siguiente.
3. `Consecutivos/Update`: guardar el número usado.
4. Si la llamada falla o se corta, repetir el paso 2 **con el mismo número**: no se duplica.

### Subir una foto

1. `FileUpload/Upload`: enviar el archivo. Quedó guardado solo si responde `"1"`.
2. Registrar la referencia donde corresponda, por ejemplo `Exhibiciones/InsertPhoto` o `Productos/UpdateImagen`.

### Consultar la cartera y los pagos de un cliente

1. `Cartera/GetList`: facturas por cobrar del vendedor.
2. `Cartera/GetPaymentsByCust`: pagos recientes del cliente, incluidos los que están en proceso.
3. `Cartera/GetCustomerInvoicesWompy`: facturas que puede pagar en línea.

### Comparar el rutero con lo visitado

1. `Rutas/GetListByFecha`: clientes programados para el día.
2. `Visitas/GetListCompuestoRutasGroup`: visitas realizadas ese día, una por cliente.

## Estado del servicio

`GET /health` responde si el API y su base de datos están disponibles. No pide credenciales.
