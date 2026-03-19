using Microsoft.EntityFrameworkCore;
using VeloParts.Data;
using VeloParts.DTOs;
using VeloParts.Models;

namespace VeloParts.Services;

public class PaymentsService
{
    private readonly AppDbContext _db;

    public PaymentsService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<PaymentDto> AddPaymentAsync(
        int orderId,
        PaymentCreateRequestDto request,
        CancellationToken cancellationToken)
    {
        await using var dbTransaction = await _db.Database.BeginTransactionAsync(cancellationToken);

        var order = await _db.Orders
            .Include(o => o.Status)
            .FirstOrDefaultAsync(o => o.OrderId == orderId, cancellationToken);

        if (order is null)
            throw new InvalidOperationException("Order does not exist.");

        if (request.PaymentMethodId is null && string.IsNullOrWhiteSpace(request.PaymentMethodName))
            throw new InvalidOperationException("PaymentMethodId or PaymentMethodName must be provided.");

        if (request.PaymentMethodId is not null && !string.IsNullOrWhiteSpace(request.PaymentMethodName))
        {
            // Keep it simple: prefer PaymentMethodId when both are provided.
        }

        PaymentMethod paymentMethod;
        if (request.PaymentMethodId is not null)
        {
            paymentMethod = await _db.PaymentMethods
                .FirstOrDefaultAsync(m => m.PaymentMethodId == request.PaymentMethodId.Value, cancellationToken)
                ?? throw new InvalidOperationException("Payment method does not exist.");
        }
        else
        {
            var normalizedName = request.PaymentMethodName!.Trim();
            paymentMethod = await _db.PaymentMethods
                .FirstOrDefaultAsync(m => m.MethodName == normalizedName, cancellationToken)
                ?? new PaymentMethod
                {
                    MethodName = normalizedName,
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow
                };

            if (_db.Entry(paymentMethod).State == EntityState.Detached)
                _db.PaymentMethods.Add(paymentMethod);
        }

        var status = string.IsNullOrWhiteSpace(request.Status) ? "SUCCESS" : request.Status.Trim();
        var paymentDate = request.PaymentDate ?? DateTime.UtcNow;

        var payment = new Payment
        {
            OrderId = orderId,
            Amount = request.Amount,
            PaymentDate = paymentDate,
            PaymentMethodId = paymentMethod.PaymentMethodId,
            Status = status,
            TransactionRef = request.TransactionRef,
            Notes = request.Notes,
            CreatedAt = DateTime.UtcNow
        };

        _db.Payments.Add(payment);

        // Simplified: after any payment is added, mark order as paid.
        order.IsPaid = true;

        // Try to set order status to "Paid" (create if missing).
        var paidStatus = await EnsureOrderStatusExistsAsync("Paid", cancellationToken);
        order.StatusId = paidStatus.StatusId;

        await _db.SaveChangesAsync(cancellationToken);
        await dbTransaction.CommitAsync(cancellationToken);

        return new PaymentDto
        {
            PaymentId = payment.PaymentId,
            OrderId = orderId,
            Amount = payment.Amount,
            PaymentDate = payment.PaymentDate,
            PaymentMethodId = payment.PaymentMethodId,
            PaymentMethodName = paymentMethod.MethodName,
            Status = payment.Status,
            TransactionRef = payment.TransactionRef,
            Notes = payment.Notes,
            CreatedAt = payment.CreatedAt
        };
    }

    public async Task<InvoiceDto> GenerateInvoiceAsync(
        int orderId,
        GenerateInvoiceRequestDto request,
        CancellationToken cancellationToken)
    {
        await using var dbTransaction = await _db.Database.BeginTransactionAsync(cancellationToken);

        var order = await _db.Orders
            .FirstOrDefaultAsync(o => o.OrderId == orderId, cancellationToken);

        if (order is null)
            throw new InvalidOperationException("Order does not exist.");

        var taxRate = request.TaxRate ?? 0m;
        var taxAmount = order.TaxAmount;
        var totalAmount = order.TotalAmount;

        var invoice = new Invoice
        {
            OrderId = orderId,
            InvoiceNumber = GenerateInvoiceNumber(),
            InvoiceDate = DateTime.UtcNow,
            TaxRate = taxRate,
            SubTotal = order.SubTotal,
            TaxAmount = taxAmount,
            TotalAmount = totalAmount,
            IsPaid = order.IsPaid,
            GeneratedBy = string.IsNullOrWhiteSpace(request.GeneratedBy) ? "System" : request.GeneratedBy.Trim(),
            UserId = request.UserId ?? order.CustomerId,
            CreatedAt = DateTime.UtcNow
        };

        _db.Invoices.Add(invoice);
        await _db.SaveChangesAsync(cancellationToken);
        await dbTransaction.CommitAsync(cancellationToken);

        return new InvoiceDto
        {
            InvoiceId = invoice.InvoiceId,
            OrderId = invoice.OrderId,
            InvoiceNumber = invoice.InvoiceNumber,
            InvoiceDate = invoice.InvoiceDate,
            TaxRate = invoice.TaxRate,
            SubTotal = invoice.SubTotal,
            TaxAmount = invoice.TaxAmount,
            TotalAmount = invoice.TotalAmount,
            IsPaid = invoice.IsPaid,
            GeneratedBy = invoice.GeneratedBy,
            UserId = invoice.UserId,
            CreatedAt = invoice.CreatedAt
        };
    }

    private async Task<OrderStatus> EnsureOrderStatusExistsAsync(string statusName, CancellationToken cancellationToken)
    {
        var normalized = statusName.Trim();

        var existing = await _db.OrderStatuses.FirstOrDefaultAsync(
            s => s.StatusName == normalized,
            cancellationToken);

        if (existing is not null)
            return existing;

        var created = new OrderStatus
        {
            StatusName = normalized,
            CreatedAt = DateTime.UtcNow
        };

        _db.OrderStatuses.Add(created);
        await _db.SaveChangesAsync(cancellationToken);
        return created;
    }

    private static string GenerateInvoiceNumber()
    {
        return $"INV-{DateTime.UtcNow:yyyyMMddHHmmss}-{Guid.NewGuid():N[..6]}";
    }
}

