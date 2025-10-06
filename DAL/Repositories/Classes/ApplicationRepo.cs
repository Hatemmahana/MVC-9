using DAL.Models.DepartmentModule;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Repositories.Classes
{
    internal class ApplicationRepo : IApplicationRepo
    {
        private readonly AppDbContext _context;

   
        public ApplicationRepo(AppDbContext context)
        {
            _context = context;
        }
        public void Add(ApplicationUser applicationUser)
        {
      applicationUser.Id=Guid.NewGuid().ToString();
            _context.Users.Add(applicationUser);
            _context.SaveChanges();
        }

        public void Delete(int id)
        {
            var App = _context.Users.Find(id);
            if (App != null)
            {
                _context.Users.Remove(App);
                _context.SaveChanges();
            }
        }

        public IEnumerable<ApplicationUser> GetAll()
        {
           
            return _context.Users.ToList();
        }

        public ApplicationUser GetById(int id)
        {
            return _context.Users.Find(id);
        }

        public void Update(ApplicationUser applicationUser)
        {
            _context.Users.Update(applicationUser);
            _context.SaveChanges();
        }
    }
}
