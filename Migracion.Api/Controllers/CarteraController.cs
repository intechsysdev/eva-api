using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Migracion.Models;
using Migracion.Models.Dtos;
using Migracion.Persistence.DataBase;
using Migracion.Service.Queries;
using Migracion.Service.Services;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.RegularExpressions;
using static QuestPDF.Helpers.Colors;

namespace Migracion.Api.Controllers
{
    /// <summary>Facturas por cobrar y pagos de los clientes, con envío del recibo por WhatsApp y correo.</summary>
    [Authorize]
    [Route("api/v1/[controller]")]
    [ApiController]
    public class CarteraController : ControllerBase
    {
        private readonly ICarteraQueries _carteraQueries;
        private readonly IWhatsappHelper _whatsappHelper;
        private readonly IEmailHelper _emailHelper;

        public CarteraController(ICarteraQueries carteraQueries, IWhatsappHelper whatsappHelper, IEmailHelper emailHelper)
        {
            _carteraQueries = carteraQueries;
            _whatsappHelper = whatsappHelper;
            _emailHelper = emailHelper;
        }


        // Clasificación del documento, con el mismo criterio que usa GenerarReciboCajaPdf.
        // De ella salen el prefijo del nombre del archivo y la etiqueta que viaja como
        // parámetro del template de WhatsApp y en el asunto del correo. csh_event_type y
        // csh_cash_received son opcionales (la integración de Perú no los envía) y en ese
        // caso el tipo se deduce de csh_tipo_abono y csh_referencia.
        private static TipoDocumentoRecaudo GetTipoDocumento(mob_rcashrecp_payment payment) =>
            DocumentoRecaudo.Determinar(
                payment.csh_num2,
                payment.csh_event_type,
                payment.csh_cash_received,
                payment.csh_tipo_abono,
                payment.csh_referencia);

        /// <summary>Listar las facturas por cobrar de un vendedor</summary>
        /// <remarks>
        /// Devuelve la cartera pendiente de los clientes del vendedor. Es la que descarga la app al
        /// sincronizar.
        /// </remarks>
        [HttpGet]
        [Route("GetList/{cmpy}/{codusu}")]
        public async Task<List<mob_carteraE>> GetList(string cmpy, string codusu)
        {
            return await _carteraQueries.GetList(cmpy, codusu);

        }


        /// <summary>Registrar un pago</summary>
        /// <remarks>
        /// Guarda el pago con una fila por cada factura de `facturas`. Si la transacción y la factura ya
        /// existen, las actualiza: se puede reenviar sin duplicar.
        ///
        /// Si el pago es en `EFECTIVO` y no está `RECHAZADA`, además genera el recibo en PDF y **lo envía al
        /// cliente** por WhatsApp y correo.
        ///
        /// Responde siempre con 200: el resultado real está en `StatusCode` y `Message` dentro del cuerpo.
        /// </remarks>
        [AllowAnonymous]
        [HttpPost]
        [Route("GenerateCashRecp")]
        public async Task<ApiResponse<string>> GenerateCashRecp(mob_rcashrecp_payment payment)
        {
            try
            {
                int result = _carteraQueries.InsertCash(payment);

                // Comparación tolerante: el tipo de abono y el estado los arma cada
                // integración y llegan con espacios de relleno o distinta capitalización,
                // así que una comparación exacta dejaba pagos sin notificar.
                bool esEfectivo = string.Equals(payment.csh_tipo_abono?.Trim(), "EFECTIVO", StringComparison.OrdinalIgnoreCase);
                bool estaRechazada = string.Equals(payment.csh_transaccion_estado?.Trim(), "RECHAZADA", StringComparison.OrdinalIgnoreCase);

                if (esEfectivo && !estaRechazada)
                {
                    if (result >= 1)
                    {
                        var (pdf_result, numRecibo, nomCliente, cliente_email, vendedorNombre, vendedorEmail, total, fecha, cod_usu) = _carteraQueries.GenerarReciboCajaPdf(payment);

                        // Convert PDF bytes to base64 string
                        string pdfBase64 = Convert.ToBase64String(pdf_result);

                        // Generate filename for the PDF based on document type
                        var tipoDocumento = GetTipoDocumento(payment);
                        string filenamePrefix = DocumentoRecaudo.Prefijo(tipoDocumento);
                        string etiquetaDocumento = DocumentoRecaudo.Etiqueta(tipoDocumento);
                        string filename = $"{filenamePrefix}_{payment.csh_cmpy}_{payment.csh_transaccion_numero}_{DateTime.Now:yyyyMMddHHmmss}.pdf";


                        if (numRecibo != string.Empty)
                        {
                            // Send via WhatsApp
                            await _whatsappHelper.WamediaIdAsync(
                                payment.csh_cmpy,
                                payment.csh_phone,
                                pdfBase64,
                                filename,
                                numRecibo.Trim(),
                                nomCliente.Trim(),
                                vendedorNombre.Trim(),
                                total,
                                fecha,
                                payment.config,
                                etiquetaDocumento
                            );

                            await _emailHelper.EmailLogAsync(
                                cod_usu,
                                cliente_email,
                                vendedorEmail,
                                numRecibo.Trim(),
                                pdfBase64,
                                filename,
                                payment.config,
                                etiquetaDocumento
                            );
                        }


                    }


                }


                return ApiResponse<string>.Success(result.ToString());
            }
            catch (Exception ex)
            {
                return ApiResponse<string>.Error(ex.Message);
            }
        }

        /// <summary>Actualizar el estado de un pago</summary>
        /// <remarks>
        /// Cambia el estado de todas las facturas de la transacción. Lo llama la pasarela de pagos cuando
        /// confirma o rechaza.
        ///
        /// Si encuentra el pago, vuelve a generar el recibo y **puede enviarlo al cliente** por WhatsApp y
        /// correo. Responde siempre con 200: revise `StatusCode` en el cuerpo.
        /// </remarks>
        [AllowAnonymous]
        [HttpPost]
        [Route("UpdateCashRecp")]
        public async Task<ApiResponse<string>> UpdateCashRecp(mob_rcashrecp_payment_updated payment)
        {
            try
            {
                int result = _carteraQueries.UpdateEstadoYMarca(payment);

                if (result >= 1)
                {
                    // Get the payment data to regenerate the PDF
                    var paymentData = _carteraQueries.GetPaymentByTransaccion(payment.csh_cmpy, payment.csh_transaccion_numero);

                    if (paymentData != null)
                    {
                        // Update the state in the payment data for PDF generation
                        paymentData.csh_transaccion_estado = payment.csh_transaccion_estado;
                        paymentData.config = payment.config;
                        // Generate the final PDF
                        var (pdf_result, numRecibo, nomCliente, cliente_email, vendedorNombre, vendedorEmail, total, fecha, cod_usu) = _carteraQueries.GenerarReciboCajaPdf(paymentData);

                        // Convert PDF bytes to base64 string
                        string pdfBase64 = Convert.ToBase64String(pdf_result);

                        // Generate filename for the PDF based on document type
                        var tipoDocumento = GetTipoDocumento(paymentData);
                        string filenamePrefix = DocumentoRecaudo.Prefijo(tipoDocumento);
                        string etiquetaDocumento = DocumentoRecaudo.Etiqueta(tipoDocumento);
                        string filename = $"{filenamePrefix}_{payment.csh_cmpy}_{numRecibo}_{DateTime.Now:yyyyMMddHHmmss}.pdf";

                        // Send via WhatsApp. No se descarta aquí por config vacía: el helper
                        // deja en el log cuál parámetro faltó, que es lo que antes no se veía.
                        if (!string.IsNullOrEmpty(paymentData.csh_phone))
                        {

                            if (numRecibo != string.Empty)
                            {
                                await _whatsappHelper.WamediaIdAsync(
                                payment.csh_cmpy,
                                paymentData.csh_phone,
                                pdfBase64,
                                filename,
                                numRecibo,
                                nomCliente,
                                vendedorNombre,
                                total,
                                fecha,
                                payment.config,
                                etiquetaDocumento
                            );

                                await _emailHelper.EmailLogAsync(
                                    cod_usu,
                                cliente_email,
                                vendedorEmail,
                                numRecibo.Trim(),
                                pdfBase64,
                                filename,
                                payment.config,
                                etiquetaDocumento
                            );

                            }


                        }
                    }
                }


                return ApiResponse<string>.Success(result.ToString());
            }
            catch (Exception ex)
            {
                return ApiResponse<string>.Error(ex.Message);
            }
        }

        /// <summary>Aplicar las transferencias bancarias confirmadas</summary>
        /// <remarks>
        /// Proceso masivo: busca los pagos pendientes que el banco ya confirmó, los marca como aplicados y
        /// **envía el recibo a cada cliente** por WhatsApp y correo.
        ///
        /// El cuerpo es la configuración de envío de la compañía, en pares clave y valor. Está pensado para una
        /// tarea programada, no para probarlo a mano.
        /// </remarks>
        [AllowAnonymous]
        [HttpPost]
        [Route("UpdatePaymentsFromTransfers")]
        public async Task<ApiResponse<string>> UpdatePaymentsFromTransfers([FromBody] Dictionary<string, string> config)
        {
            try
            {
                var updatedPayments = _carteraQueries.UpdatePaymentsFromTransfers();

                if (updatedPayments.Count == 0)
                {
                    return ApiResponse<string>. Success("0", "No payments found to update");
                }

                int successCount = 0;
                var errors = new List<string>();

                foreach (var payment in updatedPayments)
                {
                    try
                    {
                        payment.config = config;

                        // Generate the PDF
                        var (pdf_result, numRecibo, nomCliente, cliente_email, vendedorNombre, vendedorEmail, total, fecha, cod_usu) = _carteraQueries.GenerarReciboCajaPdf(payment);

                        // Convert PDF bytes to base64 string
                        string pdfBase64 = Convert.ToBase64String(pdf_result);

                        // Generate filename for the PDF based on document type
                        var tipoDocumento = GetTipoDocumento(payment);
                        string filenamePrefix = DocumentoRecaudo.Prefijo(tipoDocumento);
                        string etiquetaDocumento = DocumentoRecaudo.Etiqueta(tipoDocumento);
                        string filename = $"{filenamePrefix}_{payment.csh_cmpy}_{payment.csh_num2}_{DateTime.Now:yyyyMMddHHmmss}.pdf";

                        // Send via WhatsApp if phone is available
                        if (!string.IsNullOrEmpty(payment.csh_phone))
                        {

                            if (numRecibo != string.Empty)
                            {
                                await _whatsappHelper.WamediaIdAsync(
                                                               payment.csh_cmpy,
                                                               payment.csh_phone,
                                                               pdfBase64,
                                                               filename,
                                                               numRecibo?.Trim(),
                                                               nomCliente?.Trim(),
                                                               vendedorNombre?.Trim(),
                                                               total,
                                                               fecha,
                                                               config,
                                                               etiquetaDocumento
                                                           );

                                await _emailHelper.EmailLogAsync(
                                    cod_usu,
                                cliente_email,
                                vendedorEmail,
                                numRecibo.Trim(),
                                pdfBase64,
                                filename,
                                payment.config,
                                etiquetaDocumento
                            );

                            }


                        }

                        successCount++;
                    }
                    catch (Exception ex)
                    {
                        errors.Add($"Error processing payment {payment.csh_transaccion_numero}: {ex.Message}");
                    }
                }

                return ApiResponse<string>.Success("1");
            }
            catch (Exception ex)
            {
                return ApiResponse<string>.Error(ex.Message);
            }
        }

        /// <summary>Listar los pagos recientes de un territorio</summary>
        /// <remarks>
        /// Devuelve los pagos de los últimos `dias` días, tanto aplicados como en proceso.
        /// </remarks>
        [AllowAnonymous]
        [HttpGet]
        [Route("GetPaymentsByUser/{cmpy}/{reg}/{teri}/{dias}")]
        public async Task<List<mob_rcashrecp_payment>> GetPaymentsByUser(string cmpy, string reg, string teri, int dias)
        {
            return await _carteraQueries.GetPaymentByUser(cmpy, reg, teri, dias);
        }

        /// <summary>Consultar las facturas que un cliente puede pagar en línea</summary>
        /// <remarks>
        /// Devuelve las facturas habilitadas para pago electrónico. **No es la cartera completa**: una factura
        /// puede deberse y no aparecer aquí.
        ///
        /// Responde 400 si falta la compañía o el cliente.
        /// </remarks>
        [AllowAnonymous]
        [HttpGet]
        [Route("GetCustomerInvoicesWompy/{cmpy}/{customerCode}")]
        public async Task<ActionResult<List<CustomerInvoiceWompyDto>>> GetCustomerInvoicesWompy(string cmpy, string customerCode)
        {
            // La compañía decide qué procedure se ejecuta, así que sin ella no se puede resolver
            // la consulta: se responde 400 con el motivo en vez de un 500 opaco.
            if (string.IsNullOrWhiteSpace(cmpy))
            {
                return BadRequest("El parámetro de compañía (cmpy) es obligatorio.");
            }

            if (string.IsNullOrWhiteSpace(customerCode))
            {
                return BadRequest("El parámetro de cliente (customerCode) es obligatorio.");
            }

            return await _carteraQueries.GetCustomerInvoicesWompy(cmpy, customerCode);
        }

        /// <summary>Listar los pagos recientes de un cliente</summary>
        /// <remarks>
        /// Devuelve los pagos del cliente en los últimos `dias` días, tanto aplicados como en proceso.
        /// </remarks>
        [AllowAnonymous]
        [HttpGet]
        [Route("GetPaymentsByCust/{cmpy}/{reg}/{teri}/{cust}/{dias}")]
        public async Task<List<mob_rcashrecp_payment>> GetPaymentsByCust(string cmpy, string reg, string teri, string cust, int dias)
        {
            return await _carteraQueries.GetPaymentByCust(cmpy, reg, teri, cust, dias);
        }

        /// <summary>Saber si un pago ya está registrado</summary>
        /// <remarks>
        /// Responde `true` en `ResultData` si la transacción ya tiene un pago para esa factura.
        /// </remarks>
        [AllowAnonymous]
        [HttpGet]
        [Route("CheckPaymentExists/{cmpy}/{transaccionNumero}/{inv}")]
        public ApiResponse<bool> CheckPaymentExists(string cmpy, string transaccionNumero, int inv)
        {
            try
            {
                bool exists = _carteraQueries.CheckPaymentExists(cmpy, transaccionNumero, inv);
                return ApiResponse<bool>.Success(exists);
            }
            catch (Exception ex)
            {
                return ApiResponse<bool>.Error(ex.Message);
            }
        }
    }
}
