using IT_Hardware_Inventory_Management_System.DataAccess;
using IT_Hardware_Inventory_Management_System.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace IT_Hardware_Inventory_Management_System.Services
{
    public class LocationService
    {
        private readonly LocationRepository _repo;
        public LocationService(LocationRepository repo)
        {
            _repo = repo;
        }
      
        public List<Location> GetAll() => _repo.GetAll();
        public Location GetById(int id)
        {
            var asset = _repo.GetById(id);

            if (asset == null)
            {
                throw new KeyNotFoundException($"Location with ID {id} was not found.");
            }

            return asset;
        }
    }
}