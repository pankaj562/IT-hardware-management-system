using IT_Hardware_Inventory_Management_System.DataAccess;
using IT_Hardware_Inventory_Management_System.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace IT_Hardware_Inventory_Management_System.Services
{
    public class AssetTypeService
    {
        private readonly DataAccess.AssetTypeRepository _repo;
        public AssetTypeService(AssetTypeRepository repo)
        {
            _repo = repo;
        }
        public int Create(AssetType item) => _repo.Insert(item);
        public List<AssetType> GetAll() => _repo.GetAll();
        public AssetType GetById(int id)
        {
            var asset = _repo.GetById(id);

            if (asset == null)
            {
                throw new KeyNotFoundException($"Asset Type with ID {id} was not found.");
            }

            return asset;
        }
        public void Update(AssetType item) => _repo.Update(item);
        public void Delete(int id) => _repo.Delete(id);
    }
}