using Demo.DataAccess.Data.Context;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo.DataAccess.Repostries
{
    public class DepartmentRepoitory : IDepartmentRepoitory
    {
        #region Bad Scenario 
        //ApplicationDbContext ApplicationDbContext = new ApplicationDbContext();
        //public DeoartmentRepoitory()
        //{
        //    dbContext = new ApplicationDbContext();
        //} 
        #endregion
        #region Good Scenario With Dependency Injecion
        //ask clr for creating object to dbcontect
        private readonly ApplicationDbContext _dbContext;
        public DepartmentRepoitory(ApplicationDbContext dbContext)
        {
            //DbContext = DbContext; //public propert
            this._dbContext = dbContext;
        }
        #endregion

        //Crud 

        //GetAll
        public IEnumerable<Department> GetAll(bool withTracking = false)
        {
            if (withTracking)
            {
                return _dbContext.Departments.ToList();
            }
            else
            {
                return _dbContext.Departments.AsNoTracking().ToList();
            }
        }

        //GetById
        public Department? GetById(int id)
        {
            return _dbContext.Departments.Find(id);
        }
        //Update
        public int Update(Department department)
        {
            _dbContext.Departments.Update(department);
            return _dbContext.SaveChanges();
        }

        //Remove
        public int Remove(Department department)
        {
            _dbContext.Departments.Remove(department);
            return _dbContext.SaveChanges();
        }

        //Add
        public int Add(Department department)
        {
            _dbContext.Departments.Add(department);
            return _dbContext.SaveChanges();
        }
    }
}
