using Microsoft.AspNetCore.Mvc;
using VeloParts.DTOs;
using VeloParts.Services;

namespace VeloParts.Controllers;

[ApiController]
[Route("api")]
public class PaymentsController : ControllerBase
{
    private readonly PaymentsService _service;

    public PaymentsController(PaymentsService service)
    {
        _service = service;
    }

    // Add a payment for an order and mark the order as paid.
    [HttpPost("orders/{orderId:int}/payments")]
    public async Task<ActionResult<PaymentDto>> AddPayment(
        [FromRoute] int orderId,
        [FromBody] PaymentCreateRequestDto request,
        CancellationToken cancellationToken)
    {
        var payment = await _service.AddPaymentAsync(orderId, request, cancellationToken);
        return Ok(payment);
    }

    // Generate an invoice for an order.
    [HttpPost("orders/{orderId:int}/invoices/generate")]
    public async Task<ActionResult<InvoiceDto>> GenerateInvoice(
        [FromRoute] int orderId,
        [FromBody] GenerateInvoiceRequestDto request,
        CancellationToken cancellationToken)
    {
        var invoice = await _service.GenerateInvoiceAsync(orderId, request, cancellationToken);
        return Ok(invoice);
    }
}

