public interface IBankService
{
    Task<List<BankAccountDto>> GetAllAsync();
    Task<BankAccountDto> CreateAccountAsync(BankAccount accountDto);
}