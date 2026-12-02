using IT_Hardware_Inventory_Management_System.DataAccess;
using IT_Hardware_Inventory_Management_System.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace IT_Hardware_Inventory_Management_System.Services
{
    public class MemoryService
    {
        private readonly MemoryRepository _repo;
        public MemoryService(MemoryRepository repo)
        {
            _repo = repo;
        }
        public int Create(Memory item) => _repo.Insert(item);
        public List<Memory> GetAll() => _repo.GetAll();
        public Memory GetById(int id)
        {
            var asset = _repo.GetById(id);

            if (asset == null)
            {
                throw new KeyNotFoundException($"Memory with ID {id} was not found.");
            }

            return asset;
        }
        public void Update(Memory item) => _repo.Update(item);
        public void Delete(int id) => _repo.Delete(id);
    }
}