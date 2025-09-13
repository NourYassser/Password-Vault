namespace StartUp.Models
{
    public class UserAccounts
    {
        public int Id { get; set; }
        public string UserId { get; set; }
        public AccountType Type { get; set; } = AccountType.Other;
        public string? AccountName { get; set; }
        public string? AccountEmail { get; set; }
        public string? Website { get; set; }
        public string Password { get; set; }
    }
    public enum AccountType
    {
        Personal,
        Work,
        Other
    }
}
