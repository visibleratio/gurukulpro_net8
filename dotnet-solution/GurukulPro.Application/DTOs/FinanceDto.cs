namespace GurukulPro.Application.DTOs;

public class FeeTypeDto
{
    public Guid Id { get; set; }
    public Guid? SchoolId { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public string? Description { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class CreateFeeTypeDto
{
    public string Name { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public string? Description { get; set; }
    public bool IsActive { get; set; } = true;
}

public class FeeRecordDto
{
    public Guid Id { get; set; }
    public Guid? SchoolId { get; set; }
    public Guid StudentId { get; set; }
    public string StudentName { get; set; } = string.Empty;
    public Guid FeeTypeId { get; set; }
    public string FeeTypeName { get; set; } = string.Empty;
    public decimal AmountDue { get; set; }
    public decimal AmountPaid { get; set; }
    public decimal Balance => AmountDue - AmountPaid;
    public DateTime? PaymentDate { get; set; }
    public string? PaymentMode { get; set; }
    public string? ReceiptNumber { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class CreateFeeRecordDto
{
    public Guid StudentId { get; set; }
    public Guid FeeTypeId { get; set; }
    public decimal AmountDue { get; set; }
    public decimal AmountPaid { get; set; }
    public DateTime? PaymentDate { get; set; }
    public string? PaymentMode { get; set; }
    public string? ReceiptNumber { get; set; }
}

public class ExpenseDto
{
    public Guid Id { get; set; }
    public Guid? SchoolId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Category { get; set; }
    public decimal Amount { get; set; }
    public DateTime Date { get; set; }
    public string? Description { get; set; }
    public string? Receipt { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class CreateExpenseDto
{
    public string Title { get; set; } = string.Empty;
    public string? Category { get; set; }
    public decimal Amount { get; set; }
    public DateTime Date { get; set; } = DateTime.UtcNow;
    public string? Description { get; set; }
    public string? Receipt { get; set; }
}
