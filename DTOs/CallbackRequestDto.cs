namespace MortgageLoanAPI.DTOs;

/// <summary>
/// DTO for callback request from client
/// </summary>
public class CallbackRequestDto
{
    public int LoanResultId { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? Message { get; set; }
}
