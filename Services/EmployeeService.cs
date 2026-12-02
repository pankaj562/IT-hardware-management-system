using IT_Hardware_Inventory_Management_System.DataAccess;
using IT_Hardware_Inventory_Management_System.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace IT_Hardware_Inventory_Management_System.Services
{
    public class EmployeeService
    {
        private readonly EmployeeRepository _repo;
        public EmployeeService(EmployeeRepository repo)
        {
            _repo = repo;
        }
        
        public PagedResult<Employee> GetAll(int pagenum, int pagesize) => _repo.GetAll(pagenum, pagesize);
        public Employee GetById(int id)
        {
            var asset = _repo.GetById(id);

            if (asset == null)
            {
                throw new KeyNotFoundException($"Employee with ID {id} was not found.");
            }

            return asset;
        }
    }
}