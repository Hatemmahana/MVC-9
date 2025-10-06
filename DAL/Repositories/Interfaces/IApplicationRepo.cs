using DAL.Models.DepartmentModule;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Repositories.Interfaces
{
    public interface IApplicationRepo
    {
        IEnumerable<ApplicationUser> GetAll();
        ApplicationUser GetById(int id);
        void Add(ApplicationUser applicationUser);
        void Update(ApplicationUser applicationUser);
        void Delete(int id);
    }
}
