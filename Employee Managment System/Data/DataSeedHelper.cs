using Employee_Managment_System.Entity;
using Microsoft.EntityFrameworkCore;

namespace Employee_Managment_System.Data
{
    public class DataSeedHelper
    {
        private readonly AppDbContext _dbcontext;
        public DataSeedHelper(AppDbContext dbContext)
        { 
            _dbcontext = dbContext;
        }

        public void InsertData()
        {
            if (!_dbcontext.Employees.Any())
            {
                _dbcontext.Employees.Add(new Employee { Name = "Rahul Prasad" });
                _dbcontext.Employees.Add(new Employee { Name = "Virat Kholi" });
                _dbcontext.Employees.Add(new Employee { Name = "Rohit Sharma" });
            } 
            _dbcontext.SaveChanges();
        }
    }
}
