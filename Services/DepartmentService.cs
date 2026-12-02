using IT_Hardware_Inventory_Management_System.DataAccess;
using IT_Hardware_Inventory_Management_System.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace IT_Hardware_Inventory_Management_System.Services
{
    public class DepartmentService
    {
        private readonly DepartmentRepository _repo;
        public DepartmentService(DepartmentRepository repo)
        {
            _repo = repo;
        }
        public List<Department> GetAll() => _repo.GetAll();
        public Department GetById(int id)
        {
            var asset = _repo.GetById(id);

            if (asset == null)
            {
                throw new KeyNotFoundException($"Department with ID {id} was not found.");
            }

            return asset;
        }
    }
}