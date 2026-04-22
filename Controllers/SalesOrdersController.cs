using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SalesOrderAPI.Domain.Entities;
using SalesOrderAPI.Infrastructure.Data;
using SalesOrderAPI.Models;

namespace SalesOrderAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SalesOrdersController : ControllerBase
    {
        private readonly AppDbContext _context;
        public SalesOrdersController(AppDbContext context) => _context = context;

        // GET all orders (for Home screen grid)
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var orders = await _context.SalesOrders
                .Include(o => o.Client)
                .Include(o => o.Lines).ThenInclude(l => l.Item)
                .ToListAsync();

            var result = orders.Select(o => new SalesOrderDto
            {
                SalesOrderId = o.SalesOrderId,
                ClientId = o.ClientId,
                ClientName = o.Client?.ClientName,
                InvoiceNo = o.InvoiceNo,
                InvoiceDate = o.InvoiceDate,
                ReferenceNo = o.ReferenceNo,
                TotalExcl = o.TotalExcl,
                TotalTax = o.TotalTax,
                TotalIncl = o.TotalIncl,
                Lines = o.Lines.Select(l => new SalesOrderLineDto
                {
                    LineId = l.LineId,
                    ItemId = l.ItemId,
                    ItemCode = l.Item?.ItemCode,
                    Description = l.Item?.Description,
                    Note = l.Note,
                    Quantity = l.Quantity,
                    Price = l.Price,
                    TaxRate = l.TaxRate,
                    ExclAmount = l.ExclAmount,
                    TaxAmount = l.TaxAmount,
                    InclAmount = l.InclAmount
                }).ToList()
            });

            return Ok(result);
        }

        // GET single order by ID
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var o = await _context.SalesOrders
                .Include(o => o.Client)
                .Include(o => o.Lines).ThenInclude(l => l.Item)
                .FirstOrDefaultAsync(o => o.SalesOrderId == id);

            if (o == null) return NotFound();

            var result = new SalesOrderDto
            {
                SalesOrderId = o.SalesOrderId,
                ClientId = o.ClientId,
                ClientName = o.Client?.ClientName,
                InvoiceNo = o.InvoiceNo,
                InvoiceDate = o.InvoiceDate,
                ReferenceNo = o.ReferenceNo,
                TotalExcl = o.TotalExcl,
                TotalTax = o.TotalTax,
                TotalIncl = o.TotalIncl,
                Lines = o.Lines.Select(l => new SalesOrderLineDto
                {
                    LineId = l.LineId,
                    ItemId = l.ItemId,
                    ItemCode = l.Item?.ItemCode,
                    Description = l.Item?.Description,
                    Note = l.Note,
                    Quantity = l.Quantity,
                    Price = l.Price,
                    TaxRate = l.TaxRate,
                    ExclAmount = l.ExclAmount,
                    TaxAmount = l.TaxAmount,
                    InclAmount = l.InclAmount
                }).ToList()
            };

            return Ok(result);
        }

        // POST - Create new order
        [HttpPost]
        public async Task<IActionResult> Create(SalesOrderDto dto)
        {
            var order = new SalesOrder
            {
                ClientId = dto.ClientId,
                InvoiceNo = dto.InvoiceNo,
                InvoiceDate = dto.InvoiceDate,
                ReferenceNo = dto.ReferenceNo,
                TotalExcl = dto.TotalExcl,
                TotalTax = dto.TotalTax,
                TotalIncl = dto.TotalIncl,
                Lines = dto.Lines.Select(l => new SalesOrderLine
                {
                    ItemId = l.ItemId,
                    Note = l.Note,
                    Quantity = l.Quantity,
                    Price = l.Price,
                    TaxRate = l.TaxRate,
                    ExclAmount = l.ExclAmount,
                    TaxAmount = l.TaxAmount,
                    InclAmount = l.InclAmount
                }).ToList()
            };

            _context.SalesOrders.Add(order);
            await _context.SaveChangesAsync();
            return Ok(order.SalesOrderId);
        }

        // PUT - Update existing order
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, SalesOrderDto dto)
        {
            var order = await _context.SalesOrders
                .Include(o => o.Lines)
                .FirstOrDefaultAsync(o => o.SalesOrderId == id);

            if (order == null) return NotFound();

            order.ClientId = dto.ClientId;
            order.InvoiceNo = dto.InvoiceNo;
            order.InvoiceDate = dto.InvoiceDate;
            order.ReferenceNo = dto.ReferenceNo;
            order.TotalExcl = dto.TotalExcl;
            order.TotalTax = dto.TotalTax;
            order.TotalIncl = dto.TotalIncl;

            // Remove old lines and replace
            _context.SalesOrderLines.RemoveRange(order.Lines);
            order.Lines = dto.Lines.Select(l => new SalesOrderLine
            {
                ItemId = l.ItemId,
                Note = l.Note,
                Quantity = l.Quantity,
                Price = l.Price,
                TaxRate = l.TaxRate,
                ExclAmount = l.ExclAmount,
                TaxAmount = l.TaxAmount,
                InclAmount = l.InclAmount
            }).ToList();

            await _context.SaveChangesAsync();
            return Ok();
        }
    }
}