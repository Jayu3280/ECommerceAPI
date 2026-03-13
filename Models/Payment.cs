using System.ComponentModel.DataAnnotations.Schema;

public class Payment
{
    public int PaymentId { get; set; }

    public int OrderId { get; set; }

    public string PaymentMethod { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal Amount { get; set; }

    public string PaymentStatus { get; set; }

    public DateTime PaymentDate { get; set; }

    public string TransactionId { get; set; }
}