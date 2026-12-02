using IT_Hardware_Inventory_Management_System.DataAccess;
using IT_Hardware_Inventory_Management_System.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace IT_Hardware_Inventory_Management_System.Services
{
    public class CityService
    {
        private readonly CityRepository _repo;
        public CityService(CityRepository repo)
        {
            _repo = repo;
        }
        public List<City> GetAll() => _repo.GetAll();
        public City GetById(int id)
        {
            var asset = _repo.GetById(id);

            if (asset == null)
            {
                throw new KeyNotFoundException($"City with ID {id} was not found.");
            }

            return asset;
        }
    }
}