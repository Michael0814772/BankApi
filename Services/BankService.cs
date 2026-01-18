using Microsoft.EntityFrameworkCore;

public class BankService : IBankService
{
    private readonly AppDbContext _dbContext;

    public BankService(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<List<BankAccountDto>> GetAllAsync()
    {
        return await _dbContext.BankAccounts
            .AsNoTracking()
            .Select(a => new BankAccountDto
            {
                Id = a.Id,
                Owner = a.Owner,
                Balance = a.Balance
            })
            .ToListAsync();
    }

    public async Task<BankAccountDto> CreateAccountAsync(BankAccount accountDto)
    {
        await _dbContext.BankAccounts.AddAsync(accountDto);
        await _dbContext.SaveChangesAsync();

        return new BankAccountDto
        {
            Id = accountDto.Id,
            Owner = accountDto.Owner,
            Balance = accountDto.Balance
        };
    }
}