using Financial.Api.Enums;

namespace Financial.Api.DTO.Account;

public class CreateAccountRequest
{
    public string Name { get; set; } = string.Empty;
    public AccountType Type { get; set; }
    public decimal InitialBalance { get; set; }
    public string Institution { get; set; } = string.Empty;
}