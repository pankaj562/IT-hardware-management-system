using IT_Hardware_Inventory_Management_System.DataAccess;
using IT_Hardware_Inventory_Management_System.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace IT_Hardware_Inventory_Management_System.Services
{
    public class AssetRevocationService
    {
        private readonly AssetRevocationRepository _repo;
        private readonly NewAssetService _newAssetService;
        public AssetRevocationService(AssetRevocationRepository repo, NewAssetService newAssetService)
        {
            _repo = repo;
            _newAssetService = newAssetService;
        }
        public int Create(RevokeAsset item)
        {
            var asset = _newAssetService.GetById(item.Asset_Id);
            if (asset == null)
            {
                throw new Exception("Asset is null plese enter values");
            }

            if (!string.Equals(asset.Status, "ALLOCATED", StringComparison.OrdinalIgnoreCase))
            {
                throw new Exception("Can't revoke! This asset is not allocated");
            }
            return _repo.Insert(item);
        }
        public List<AssetRevocation> GetAll() => _repo.GetAll();
        public AssetRevocation GetById(int id)
        {
            var asset = _repo.GetById(id);

            if (asset == null)
            {
                throw new KeyNotFoundException($"Asset Revocation with ID {id} was not found.");
            }

            return asset;
        }
        public void UpdateRemarks(int id, string remarks) => _repo.UpdateRemarks(id, remarks);
    }
}
