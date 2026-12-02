using IT_Hardware_Inventory_Management_System.DataAccess;
using IT_Hardware_Inventory_Management_System.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace IT_Hardware_Inventory_Management_System.Services
{
    public class StorageService
    {
        private readonly StorageRepository _repo;
        public StorageService(StorageRepository repo)
        {
            _repo = repo;
        }
        public int Create(Storage item) => _repo.Insert(item);
        public List<Storage> GetAll() => _repo.GetAll();
        public Storage GetById(int id)
        {
            var asset = _repo.GetById(id);

            if (asset == null)
            {
                throw new KeyNotFoundException($"Storage with ID {id} was not found.");
            }

            return asset;
        }
        public void Update(Storage item) => _repo.Update(item);
        public void Delete(int id) => _repo.Delete(id);
    }
}
