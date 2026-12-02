using IT_Hardware_Inventory_Management_System.DataAccess;
using IT_Hardware_Inventory_Management_System.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace IT_Hardware_Inventory_Management_System.Services
{
    public class AssetExpirationService
    {
        private readonly AssetExpirationRepository _repo;
        private readonly NewAssetService _newAssetService;
        public AssetExpirationService(AssetExpirationRepository repo,NewAssetService newAssetService)
        {
            _repo = repo;
            _newAssetService = newAssetService;
        }
        
        public int Create(ExpireAsset item)
        {
            var asset = _newAssetService.GetById(item.Asset_Id);
            if (asset == null)
            {
                throw new Exception("Asset is null plese enter values");
            }
            if (!(string.Equals(asset.Status, "ACTIVE_IN_STOCK", StringComparison.OrdinalIgnoreCase) || string.Equals(asset.Status, "ALLOCATED", StringComparison.OrdinalIgnoreCase)))
            {
                throw new Exception("Cannot expire an asset that has not been allocated or not active");
            }
            return _repo.Insert(item);
        }
        public List<AssetExpiration> GetAll() => _repo.GetAll();
        public AssetExpiration GetById(int id)
        {
            var asset = _repo.GetById(id);

            if (asset == null)
            {
                throw new KeyNotFoundException($"Asset Expiration with ID {id} was not found.");
            }

            return asset;
        }
        public void UpdateRemarks(int id, string remarks) => _repo.UpdateRemarks(id, remarks);
        public List<NewAsset> GetExpiringSoon() => _repo.GetExpiringSoon();
    }
}
