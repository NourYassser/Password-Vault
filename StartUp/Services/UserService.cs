using StartUp.Dtos;
using StartUp.Models;
using StartUp.Services.HiddenServices;

namespace StartUp.Services
{
    public interface IAccountService
    {
        IEnumerable<AccountDto> GetAccounts();
        AccountDto? GetAccountById(int id);
        string AddAccount(AccountAddDto account);
        string UpdateAccount(AccountAddDto account, int Id);
        string DeleteAccount(int id);
    }
    public class AccountService : IAccountService
    {
        private readonly IAccountRepo _accountRepo;
        private readonly IUserContext _userContext;
        public AccountService(IAccountRepo accountRepo, IUserContext userContext)
        {
            _accountRepo = accountRepo;
            _userContext = userContext;
        }
        public IEnumerable<AccountDto> GetAccounts()
        {
            string userId = _userContext.GetUserId();

            var accounts = _accountRepo.GetAccounts(userId);

            return accounts.Select(a => new AccountDto
            {
                Id = a.Id,
                UserId = a.UserId,
                Type = a.Type.ToString(),
                AccountName = a.AccountName,
                AccountEmail = a.AccountEmail,
                Website = a.Website,
                Password = a.Password
            }).ToList();
        }
        public AccountDto? GetAccountById(int id)
        {
            string userId = _userContext.GetUserId();

            var account = _accountRepo.GetAccountById(id, userId);

            if (account == null) return null;

            return new AccountDto
            {
                Id = account.Id,
                UserId = account.UserId,
                Type = account.Type.ToString(),
                AccountName = account.AccountName,
                AccountEmail = account.AccountEmail,
                Website = account.Website,
                Password = account.Password
            };
        }
        public string AddAccount(AccountAddDto account)
        {
            string userId = _userContext.GetUserId();

            var newAccount = new UserAccounts
            {
                UserId = userId,
                Type = account.Type,
                AccountName = account.AccountName,
                AccountEmail = account.AccountEmail,
                Website = account.Website,
                Password = account.Password
            };
            return _accountRepo.AddAccount(newAccount);
        }
        public string UpdateAccount(AccountAddDto account, int Id)
        {
            string userId = _userContext.GetUserId();

            var existingAccount = _accountRepo.GetAccountById(Id, userId);
            if (existingAccount == null)
            {
                return "Account not found.";
            }
            existingAccount.Type = account.Type;
            existingAccount.AccountName = account.AccountName ?? existingAccount.AccountName;
            existingAccount.AccountEmail = account.AccountEmail ?? existingAccount.AccountEmail;
            existingAccount.Website = account.Website ?? existingAccount.Website;
            existingAccount.Password = account.Password ?? existingAccount.Password;

            return _accountRepo.UpdateAccount(existingAccount);
        }
        public string DeleteAccount(int id)
        {
            string userId = _userContext.GetUserId();
            return _accountRepo.DeleteAccount(id, userId);
        }
    }
}
