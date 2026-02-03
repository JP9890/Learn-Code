using System.Collections.Generic;
using System.Linq;
using Online_Banking_System.Models;
using Online_Banking_System.Services;
using Online_Banking_System.Repositories.Interfaces;

namespace Online_Banking_System.Repositories
{
    public class LoanRepository : ILoanRepository
    {
        private readonly FileService<Loan> _fileService;
        private List<Loan> _loans;
        private readonly string _filePath = AppConstants.Files.LoansFile;

        public LoanRepository()
        {
            _fileService = new FileService<Loan>(_filePath);
            _loans = _fileService.LoadData();
        }

        public void Add(Loan loan)
        {
            _loans.Add(loan);
            _fileService.SaveData(_loans);
        }

        public Loan GetById(string id)
        {
            return _loans.FirstOrDefault(l => l.LoanId == id);
        }

        public List<Loan> GetAll()
        {
            return _loans;
        }

        public void Save()
        {
            _fileService.SaveData(_loans);
        }
    }
}
