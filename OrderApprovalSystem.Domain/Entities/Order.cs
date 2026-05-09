using System.ComponentModel.DataAnnotations;

public class Order
{
    public int Id { get; set; }

    public string OrderNumber { get; set; }

    public decimal Amount { get; set; }

    public string Status { get; set; }

    public int CreatedBy { get; set; }

    public DateTime CreatedAt { get; set; }

    [Timestamp]
    public byte[] RowVersion { get; set; }
}