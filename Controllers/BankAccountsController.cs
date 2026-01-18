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

    [HttpPost("create")]
    public async Task<IActionResult> CreateAccount([FromBody] CreateAccountDto accountDto)
    {
        Console.WriteLine($"Received account creation request: Owner={accountDto.Owner}, Balance={accountDto.Balance}");

        if (!ModelState.IsValid)
            return BadRequest(ModelState);


        var account = new BankAccount
        {
            Owner = accountDto.Owner,
            Balance = accountDto.Balance,
        };

        await _service.CreateAccountAsync(account);

        return CreatedAtAction(nameof(GetAccounts), new { id = account.Id }, account);
    }
}