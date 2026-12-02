using IT_Hardware_Inventory_Management_System.DataAccess;
using IT_Hardware_Inventory_Management_System.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace IT_Hardware_Inventory_Management_System.Services
{
    public class AssetAllocationService
    {
        private readonly AssetAllocationRepository _repo;
        private readonly NewAssetService _newAssetService;
        public AssetAllocationService(AssetAllocationRepository repo, NewAssetService newAssetService)
        {
            _repo = repo;
            _newAssetService = newAssetService;
        }
        public int Create(AllocateAsset item) 
        {
            var asset = _newAssetService.GetById(item.Asset_Id);
            if (asset == null)
            {
                throw new Exception("Asset is null plese enter values");
            }
            if (!string.Equals(asset.Status, "ACTIVE_IN_STOCK", StringComparison.OrdinalIgnoreCase))
            {
                throw new Exception("This asset is already allocated");
            }
            return _repo.Insert(item);
        }
        public List<AssetAllocation> GetAll() => _repo.GetAll();
        public AssetAllocation GetById(int id)
        {
            var asset = _repo.GetById(id);

            if (asset == null)
            {
                throw new KeyNotFoundException($"Asset Allocation with ID {id} was not found.");
            }

            return asset;
        }
        public void UpdateRemarks(int id, string remarks) => _repo.UpdateRemarks(id, remarks);
        public List<CurrAssetAllocation> GetCurrentlyAllocated() => _repo.GetCurrentlyAllocated();
    }
}
