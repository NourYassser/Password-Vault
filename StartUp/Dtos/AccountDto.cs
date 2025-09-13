using StartUp.Models;

namespace StartUp.Dtos
{
    public class AccountDto
    {
        public int Id { get; set; }
        public string UserId { get; set; }
        public string Type { get; set; }
        public string? AccountName { get; set; }
        public string? AccountEmail { get; set; }
        public string? Website { get; set; }
        public string Password { get; set; }
    }
    public class AccountAddDto
    {
        public AccountType Type { get; set; }
        public string? AccountName { get; set; }
        public string? AccountEmail { get; set; }
        public string? Website { get; set; }
        public string Password { get; set; }
    }
}

