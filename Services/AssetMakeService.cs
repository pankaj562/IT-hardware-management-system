using IT_Hardware_Inventory_Management_System.DataAccess;
using IT_Hardware_Inventory_Management_System.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace IT_Hardware_Inventory_Management_System.Services
{
    public class AssetMakeService
    {
        private readonly AssetMakeRepository _repo;

        public AssetMakeService(AssetMakeRepository repo)
        {
            this._repo = repo;
        }
        public int Create(AssetMake item) => _repo.Insert(item);
        public List<AssetMake> GetAll() => _repo.GetAll();
        public AssetMake GetById(int id)
        {
            var asset = _repo.GetById(id);

            if (asset == null)
            {
                throw new KeyNotFoundException($"Asset Make with ID {id} was not found.");
            }

            return asset;
        }
        public void Update(AssetMake item) => _repo.Update(item);
        public void Delete(int id) => _repo.Delete(id);
    }
}