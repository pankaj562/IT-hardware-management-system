using IT_Hardware_Inventory_Management_System.DataAccess;
using IT_Hardware_Inventory_Management_System.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace IT_Hardware_Inventory_Management_System.Services
{
    public class MotherboardService
    {
        private readonly MotherboardRepository _repo;
        public MotherboardService(MotherboardRepository repo)
        {
            _repo = repo;
        }
        public int Create(Motherboard item) => _repo.Insert(item);
        public List<Motherboard> GetAll() => _repo.GetAll();
        public Motherboard GetById(int id)
        {
            var asset = _repo.GetById(id);

            if (asset == null)
            {
                throw new KeyNotFoundException($"Motherboard with ID {id} was not found.");
            }

            return asset;
        }
        public void Update(Motherboard item) => _repo.Update(item);
        public void Delete(int id) => _repo.Delete(id);
    }
}