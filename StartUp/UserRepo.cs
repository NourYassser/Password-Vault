using StartUp.Models;
using StartUp.Models.Data;

namespace StartUp
{
    public interface IAccountRepo
    {
        IEnumerable<UserAccounts> GetAccounts(string userId);
        UserAccounts? GetAccountById(int id, string userId);
        string AddAccount(UserAccounts account);
        string UpdateAccount(UserAccounts account);
        string DeleteAccount(int id, string userId);

    }
    public class AccountRepo : IAccountRepo
    {
        private readonly ApplicationDbContext _context;
        public AccountRepo(ApplicationDbContext context)
        {
            _context = context;
        }
        public IEnumerable<UserAccounts> GetAccounts(string userId)
        {
            return _context.UserAccounts.Where(a => a.UserId == userId).ToList();
        }
        public UserAccounts? GetAccountById(int id, string userId)
        {
            return _context.UserAccounts.FirstOrDefault(a => a.Id == id && a.UserId == userId);
        }
        public string AddAccount(UserAccounts account)
        {
            _context.UserAccounts.Add(account);
            _context.SaveChanges();
            return "Account added successfully.";
        }
        public string UpdateAccount(UserAccounts account)
        {
            var existingAccount = _context.UserAccounts.FirstOrDefault(a => a.Id == account.Id && a.UserId == account.UserId);
            if (existingAccount == null)
            {
                return "Account not found.";
            }
            existingAccount.Type = account.Type;
            existingAccount.AccountName = account.AccountName;
            existingAccount.AccountEmail = account.AccountEmail;
            existingAccount.Website = account.Website;
            existingAccount.Password = account.Password;
            _context.SaveChanges();
            return "Account updated successfully.";
        }
        public string DeleteAccount(int id, string userId)
        {
            var account = _context.UserAccounts.FirstOrDefault(a => a.Id == id && a.UserId == userId);
            if (account == null)
            {
                return "Account not found.";
            }
            _context.UserAccounts.Remove(account);
            _context.SaveChanges();
            return "Account deleted successfully.";
        }
    }
}
