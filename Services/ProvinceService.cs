using IT_Hardware_Inventory_Management_System.DataAccess;
using IT_Hardware_Inventory_Management_System.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace IT_Hardware_Inventory_Management_System.Services
{
    public class ProvinceService
    {
        private readonly ProvinceRepository _repo;
        public ProvinceService(ProvinceRepository repo)
        {
            _repo = repo;
        }
        public List<Province> GetAll() => _repo.GetAll();
        public Province GetById(int id)
        {
            var asset = _repo.GetById(id);

            if (asset == null)
            {
                throw new KeyNotFoundException($"Province with ID {id} was not found.");
            }

            return asset;
        }
    }
}
