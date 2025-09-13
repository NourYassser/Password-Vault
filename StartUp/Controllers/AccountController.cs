using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StartUp.Services;

namespace StartUp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class AccountController : ControllerBase
    {
        private readonly IAccountService _accountService;
        public AccountController(IAccountService accountService)
        {
            _accountService = accountService;
        }
        [HttpGet]
        public IActionResult GetAccounts()
        {
            var accounts = _accountService.GetAccounts();
            return Ok(accounts);
        }

        [HttpGet("{id}")]
        public IActionResult GetAccountById(int id)
        {
            var account = _accountService.GetAccountById(id);
            if (account == null) return NotFound("Account not found.");
            return Ok(account);
        }

        [HttpPost]
        public IActionResult AddAccount([FromBody] Dtos.AccountAddDto account)
        {
            var result = _accountService.AddAccount(account);
            return Ok(result);
        }
        [HttpPut("{id}")]
        public IActionResult UpdateAccount(int id, [FromBody] Dtos.AccountAddDto account)
        {
            var result = _accountService.UpdateAccount(account, id);
            if (result == "Account not found.") return NotFound(result);
            return Ok(result);
        }
        [HttpDelete("{id}")]
        public IActionResult DeleteAccount(int id)
        {
            var result = _accountService.DeleteAccount(id);
            if (result == "Account not found.") return NotFound(result);
            return Ok(result);
        }

    }
}
