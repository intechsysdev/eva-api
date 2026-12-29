namespace Migracion.Api.Documentacion
{
    /// <summary>
    /// Qué significa cada parámetro de ruta o consulta. Se repiten en más de cien
    /// endpoints, así que se explican una sola vez aquí. Para describir uno distinto
    /// en un controlador, use la clave "Controlador.parametro"; un comentario
    /// &lt;param&gt; en la acción tiene prioridad sobre este glosario.
    /// </summary>
    public static class GlosarioParametros
    {
        public record Entrada(string Descripcion, string? Ejemplo = null);

        private static readonly Dictionary<string, Entrada> Entradas = new(StringComparer.OrdinalIgnoreCase)
        {
            // Quién y dónde
            ["cmpy"] = new("Código de la compañía: `RE` Recamier, `DD` Dermodis, `LA` Lansey, `KR` Keramer.", "RE"),
            ["codusu"] = new("Código del usuario (vendedor, asesor o transferencista).", "1001"),
            ["Visitas.codusu"] = new("Territorio del vendedor. En las visitas, este campo guarda el territorio y no el código del usuario.", "1001"),
            ["codper"] = new("Perfil del usuario: `1` transferencista, `2` vendedor, `3` asesor.", "2"),
            ["PerfilContactoCliente.codper"] = new("Código del perfil del contacto. Sale de `Perfiles/GetListContacts`."),
            ["perfil"] = new("Perfil que decide en qué cartera se busca: `1` transferencista, `2` vendedor, `3` asesor.", "2"),
            ["passwd"] = new("Clave del usuario, codificada para URL."),
            ["ced"] = new("Número de cédula del usuario.", "1234567890"),
            ["empleado"] = new("Código del empleado."),
            ["code"] = new("Código del empleado o asesor que tiene asignados los clientes."),
            ["usuario"] = new("Quién hace el cambio. Queda en la auditoría."),
            ["reg"] = new("Código de la región.", "10"),
            ["teri"] = new("Código del territorio.", "1001"),
            ["idioma"] = new("Código del idioma de los textos del menú."),

            // Cliente
            ["cust"] = new("Código del cliente.", "900123456"),
            ["cus"] = new("Código del cliente.", "900123456"),
            ["customerCode"] = new("Código del cliente.", "900123456"),
            ["succli"] = new("Código de la sucursal del cliente.", "1"),
            ["ship"] = new("Código de la sucursal del cliente.", "1"),
            ["resal"] = new("Número de documento del cliente.", "900123456"),
            ["tipoDoc"] = new("Tipo de documento de identidad. Sale de `TiposDocumentos/GetList`."),
            ["tipdoc"] = new("Tipo de documento de identidad del contacto. Sale de `TiposDocumentos/GetList`."),
            ["codcon"] = new("Código del contacto."),
            ["codtip"] = new("Tipo de imagen. Sale de `TiposImagenes/GetList`."),
            ["celular"] = new("Número de celular, tal como se registró en la autorización.", "3001234567"),
            ["gc"] = new("Código del grupo de canal. Sale de `GruposCanal/GetList`."),

            // Depósitos
            ["custd"] = new("Código del depósito como cliente."),
            ["custdep"] = new("Código del depósito como cliente."),
            ["dep"] = new("Código del depósito como cliente."),

            // Documentos
            ["num"] = new("Número del documento.", "1"),
            ["Pedidos.num"] = new("Número del pedido.", "1"),
            ["Devoluciones.num"] = new("Número de la devolución.", "1"),
            ["Transferencias.num"] = new("Número de la transferencia.", "1"),
            ["RecibosCajas.num"] = new("Número del recibo de caja.", "1"),
            ["ChequePostfechado.num"] = new("Número del recibo de caja en el que se recibió el cheque.", "1"),
            ["NotasCreditos.num"] = new("Número del recibo en el que se aplicó la nota crédito.", "1"),
            ["CuposCompromiso.num"] = new("Consecutivo de la solicitud. Al consultar, `0` trae todas.", "0"),
            ["consec"] = new("Consecutivo del documento.", "1"),
            ["Inventarios.consec"] = new("Consecutivo de la toma de inventario.", "1"),
            ["Chequeos.consec"] = new("Consecutivo del chequeo de precios.", "1"),
            ["Consignaciones.consec"] = new("Consecutivo de la consignación.", "1"),
            ["Mensajes.consec"] = new("Consecutivo del mensaje.", "1"),
            ["numero"] = new("Cuántos documentos traer, empezando por el más reciente.", "5"),
            ["codDoc"] = new("Tipo de documento: `V` visita, `P` pedido, `SC` solicitud de cupo o compromiso.", "P"),
            ["inv"] = new("Número de la factura.", "1"),
            ["transaccionNumero"] = new("Número de la transacción que asignó la pasarela o el banco."),
            ["dias"] = new("Cuántos días hacia atrás consultar.", "30"),
            ["Transferencias.tipo"] = new("Tipo de transferencia."),
            ["level"] = new("Nivel de la línea. Distingue las líneas repetidas de un mismo producto.", "1"),

            // Productos
            ["part"] = new("Código del producto."),
            ["id"] = new("Código del producto."),
            ["Exhibiciones.id"] = new("Identificador del registro en el catálogo."),
            ["MaterialPOP.id"] = new("Identificador del registro que se va a borrar."),
            ["codProducto"] = new("Código del producto."),
            ["linea"] = new("Código de la línea. Sale de `Lineas/GetList`."),
            ["subl"] = new("Código de la sublínea. Sale de `SubLineas/GetList`."),
            ["lista"] = new("Código de la lista de precios. Sale de `ListasPrecios/GetListByCodUsu`."),
            ["marca"] = new("Marca del producto."),
            ["ean"] = new("Código de barras (EAN) del producto."),
            ["codfab"] = new("Código del fabricante. Sale de `Fabricantes/GetList`."),
            ["codprofab"] = new("Código del producto según el fabricante."),
            ["ProductosPrecios.codigo"] = new("Código del producto según el fabricante."),

            // Bonificados
            ["codigo"] = new("Código del grupo, la campaña o la regla."),
            ["campana"] = new("Código de la campaña. Sale de `Bonificados/Campanas`."),

            // Exhibiciones y material POP
            ["cod_exh"] = new("Código de la exhibición."),
            ["classId"] = new("Clase de exhibición. Si se omite, trae todas."),
            ["idClase"] = new("Identificador de la clase de exhibición."),
            ["idclass"] = new("Identificador de la clase de exhibición."),
            ["idType"] = new("Identificador del tipo de exhibición."),
            ["idmaterial"] = new("Identificador del material."),
            ["status"] = new("Valor del campo que indica si está activo."),

            // Rutas e indicadores
            ["ruta"] = new("Número de la ruta.", "1"),
            ["codRuta"] = new("Número de la ruta.", "1"),
            ["concepto"] = new("Código del concepto. Sale de `Indicadores/GetList`."),
            ["anio"] = new("Año de cuatro cifras.", "2026"),
            ["per"] = new("Mes, de 1 a 12.", "12"),

            // Fechas
            ["fecIni"] = new("Fecha inicial, en formato `MM-dd-yyyy`.", "12-01-2026"),
            ["fecFin"] = new("Fecha final, en formato `MM-dd-yyyy`.", "12-31-2026"),
            ["fechaIni"] = new("Fecha inicial, en formato `MM-dd-yyyy`.", "12-01-2026"),
            ["fechaFin"] = new("Fecha final, en formato `MM-dd-yyyy`.", "12-31-2026"),
            ["fecvis"] = new("Fecha inicial de la visita, en formato `MM-dd-yyyy`.", "12-01-2026"),
            ["fecvisFin"] = new("Fecha final de la visita, en formato `MM-dd-yyyy`.", "12-31-2026"),
            ["fecRuta"] = new("Día programado, en formato `MM-dd-yyyy`.", "12-29-2026"),
            ["entdt"] = new("Fecha en que se registró el documento, en formato `MM-dd-yyyy`.", "12-29-2026"),
            ["endtdt"] = new("Fecha en que se registró el documento, en formato `MM-dd-yyyy`.", "12-29-2026"),
            ["date"] = new("Fecha en que se registró el documento, en formato `MM-dd-yyyy`.", "12-29-2026"),
            ["feceva"] = new("Fecha en que se registró en EVA, en formato `MM-dd-yyyy`.", "12-29-2026"),
            ["fecha"] = new("Fecha del mensaje, en formato `MM-dd-yyyy`.", "12-29-2026"),

            // Archivos
            ["folder"] = new("Subcarpeta de destino. Si se omite, el archivo queda en la carpeta principal."),
        };

        public static Entrada? Buscar(string? controlador, string parametro) =>
            Entradas.TryGetValue($"{controlador}.{parametro}", out var propia) ? propia
            : Entradas.TryGetValue(parametro, out var general) ? general
            : null;
    }
}
