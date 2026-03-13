using ECommerceAPI.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

[Route("api/[controller]")]
[ApiController]
public class PaymentController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public PaymentController(ApplicationDbContext context)
    {
        _context = context;
    }

    [HttpPost]
    public async Task<IActionResult> MakePayment(Payment payment)
    {
        payment.PaymentDate = DateTime.Now;
        payment.PaymentStatus = "Success";
        payment.TransactionId = Guid.NewGuid().ToString();

        _context.Payment.Add(payment);
        await _context.SaveChangesAsync();

        return Ok(payment);
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Payment>>> GetPayments()
    {
        return await _context.Payment.ToListAsync();
    }
}