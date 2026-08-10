using display_an_invoice_backend.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;

namespace invoice_api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class InvoiceController : ControllerBase
{
    private readonly AppDbContext _context;

    public InvoiceController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<IActionResult> GetInvoice()
    {
        var invoice = await _context.Invoices
            .Include(x => x.Items)
            .FirstOrDefaultAsync();

        if (invoice == null)
        {
            return NotFound(new
            {
                message = "Invoice not found"
            });
        }

        return Ok(new
        {
            invoiceId = invoice.InvoiceID,
            customerName = invoice.CustomerName,

            items = invoice.Items.Select(item => new
            {
                id = item.ItemID,
                name = item.Name,
                price = item.Price
            }),

            total = invoice.Items.Sum(x => x.Price)
        });
    }
}