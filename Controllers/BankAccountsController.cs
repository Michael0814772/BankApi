using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

[ApiController]
[Route("/api/accounts")]
public class BankAccountsController : ControllerBase
{
    private readonly IBankService _service;

    public BankAccountsController(IBankService bankService)
    {
        _service = bankService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAccounts()
    {
        var accounts = await _service.GetAllAsync();
        return Ok(accounts);
    }

    [HttpPost]
    public async Task<IActionResult> CreateAccount(BankAccount account)
    {
        await _service.CreateAccountAsync(new BankAccountDto
        {
            Owner = account.Owner,
            Balance = account.Balance
        });

        return CreatedAtAction(nameof(GetAccounts), new { id = account.Id }, account);
    }
}