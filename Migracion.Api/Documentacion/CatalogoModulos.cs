namespace Migracion.Api.Documentacion
{
    /// <summary>
    /// Orden, tema y nombre visible de cada controlador en la documentación. Un
    /// controlador que no esté aquí no se pierde: sale al final, en "Otros".
    /// </summary>
    public static class CatalogoModulos
    {
        public const string GrupoPorDefecto = "Otros";

        public record Modulo(string Controlador, string Nombre);

        public static readonly IReadOnlyList<(string Grupo, Modulo[] Modulos)> Grupos = new[]
        {
            ("Pedidos y ventas", new Modulo[]
            {
                new("Pedidos", "Pedidos"),
                new("Bonificados", "Bonificados"),
                new("Transferencias", "Transferencias"),
                new("Devoluciones", "Devoluciones"),
                new("TipoDevoluciones", "Tipos de devolución"),
                new("CuposCompromiso", "Cupos y compromisos de pago"),
            }),
            ("Clientes", new Modulo[]
            {
                new("Clientes", "Clientes"),
                new("ClientesAsesores", "Clientes de asesores"),
                new("ClientesTransferencistas", "Clientes de transferencistas"),
                new("Asociados", "Clientes por depósito"),
                new("Contactos", "Contactos"),
                new("PerfilContactoCliente", "Perfiles de los contactos"),
                new("ImagenesContacto", "Imágenes de los contactos"),
                new("option_consent", "Autorización de WhatsApp"),
            }),
            ("Rutas y visitas", new Modulo[]
            {
                new("Visitas", "Visitas"),
                new("Rutas", "Rutero"),
                new("FrecuenciaVisitas", "Frecuencias de visita"),
                new("MediosVisitas", "Medios de visita"),
                new("MotivosVisita", "Motivos de visita"),
                new("Motivos", "Motivos de no compra"),
                new("Acciones", "Acciones a seguir"),
                new("TiposMovimientos", "Tipos de movimiento"),
            }),
            ("Cartera y recaudo", new Modulo[]
            {
                new("Cartera", "Cartera y pagos"),
                new("RecibosCajas", "Recibos de caja"),
                new("Abonos", "Abonos"),
                new("Consignaciones", "Consignaciones"),
                new("ChequePostfechado", "Cheques posfechados"),
                new("NotasCreditos", "Notas crédito"),
                new("ReglasProntopago", "Reglas de pronto pago"),
                new("Bancos", "Bancos"),
            }),
            ("Productos y precios", new Modulo[]
            {
                new("Productos", "Productos"),
                new("ListasPrecios", "Listas de precios"),
                new("ProductosIva", "Impuesto de los productos"),
                new("Lineas", "Líneas"),
                new("LineasProductos", "Líneas por vendedor"),
                new("SubLineas", "Sublíneas"),
                new("Marcas", "Marcas"),
                new("Referencias", "Clases de inventario"),
                new("Depositos", "Depósitos"),
            }),
            ("Punto de venta", new Modulo[]
            {
                new("Inventarios", "Inventarios"),
                new("Chequeos", "Chequeo de precios"),
                new("ProductosPrecios", "Productos de otros fabricantes"),
                new("Fabricantes", "Fabricantes"),
                new("NovedadesPrecios", "Novedades de precio"),
                new("Exhibiciones", "Exhibiciones"),
                new("MaterialPOP", "Material POP"),
            }),
            ("Indicadores y metas", new Modulo[]
            {
                new("IndicadoresGestion", "Tablero de indicadores"),
                new("Dash", "Cumplimiento de cuota"),
                new("Indicadores", "Conceptos de indicadores"),
                new("IndicaVendedor", "Indicadores del vendedor"),
                new("IndicaCliente", "Indicadores por cliente"),
                new("CuotaVentas", "Cuotas de venta"),
                new("Presupuestos", "Presupuestos"),
            }),
            ("Usuarios y configuración", new Modulo[]
            {
                new("Usuarios", "Usuarios"),
                new("Perfiles", "Perfiles"),
                new("Consecutivos", "Consecutivos"),
                new("MenuPpal", "Menú principal"),
                new("SubMenu", "Submenús"),
                new("Actualizacion", "Última actualización de datos"),
                new("Empleados", "Empleados"),
            }),
            ("Mensajes y archivos", new Modulo[]
            {
                new("FileUpload", "Carga de archivos"),
                new("WhatsApp", "WhatsApp"),
                new("Mensajes", "Mensajes"),
                new("TiposMensajes", "Tipos de mensaje"),
            }),
            ("Catálogos generales", new Modulo[]
            {
                new("Regiones", "Regiones"),
                new("Territorios", "Territorios"),
                new("Ciudades", "Ciudades"),
                new("Canales", "Canales"),
                new("GruposCanal", "Grupos de canal"),
                new("Mercados", "Mercados"),
                new("TiposDocumentos", "Tipos de documento"),
                new("TiposImagenes", "Tipos de imagen"),
            }),
        };
    }
}
