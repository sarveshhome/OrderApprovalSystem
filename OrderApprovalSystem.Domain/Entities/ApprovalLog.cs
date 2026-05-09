public class ApprovalLog
{
    public int Id { get; set; }

    public int OrderId { get; set; }

    public int ApprovedBy { get; set; }

    public string Role { get; set; }

    public string Action { get; set; }

    public DateTime ActionDate { get; set; }
}