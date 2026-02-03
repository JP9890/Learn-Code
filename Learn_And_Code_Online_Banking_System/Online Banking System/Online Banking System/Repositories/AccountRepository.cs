using System.Collections.Generic;
using System.Linq;
using Online_Banking_System.Models;
using Online_Banking_System.Services;
using Online_Banking_System.Repositories.Interfaces;

namespace Online_Banking_System.Repositories
{
    public class AccountRepository : IAccountRepository
    {
        private readonly FileService<Account> _fileService;
        private List<Account> _accounts;
        private readonly string _filePath = AppConstants.Files.AccountsFile;

        public AccountRepository()
        {
            _fileService = new FileService<Account>(_filePath);
            _accounts = _fileService.LoadData();
        }

        public Account GetByNumber(string number)
        {
            return _accounts.FirstOrDefault(a => a.AccountNumber == number);
        }

        public void Add(Account account)
        {
            _accounts.Add(account);
            _fileService.SaveData(_accounts);
        }

        public void Save()
        {
            _fileService.SaveData(_accounts);
        }
    }
}
