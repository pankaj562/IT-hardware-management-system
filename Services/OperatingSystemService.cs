using IT_Hardware_Inventory_Management_System.DataAccess;
using IT_Hardware_Inventory_Management_System.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using OperatingSystem = IT_Hardware_Inventory_Management_System.Models.OperatingSystem;

namespace IT_Hardware_Inventory_Management_System.Services
{
    public class OperatingSystemService
    {
        private readonly OperatingSystemRepository _repo;
        public OperatingSystemService(OperatingSystemRepository repo)
        {
            _repo = repo;
        }
        public int Create(OperatingSystem item) => _repo.Insert(item);
        public List<OperatingSystem> GetAll() => _repo.GetAll();
        public OperatingSystem GetById(int id)
        {
            var asset = _repo.GetById(id);

            if (asset == null)
            {
                throw new KeyNotFoundException($"Operating System with ID {id} was not found.");
            }

            return asset;
        }
        public void Update(OperatingSystem item) => _repo.Update(item);
        public void Delete(int id) => _repo.Delete(id);
    }
}
