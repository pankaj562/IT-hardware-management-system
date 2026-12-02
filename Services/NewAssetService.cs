using IT_Hardware_Inventory_Management_System.DataAccess;
using IT_Hardware_Inventory_Management_System.Models;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace IT_Hardware_Inventory_Management_System.Services
{
    public class NewAssetService
    {
        private readonly NewAssetRepository _repo;
        public NewAssetService(NewAssetRepository repo)
        {
            _repo = repo;
        }
        public int Create(CreateAsset asset)
        {
            try
            {
                return _repo.Insert(asset);
            }
            catch (OracleException ex)
            {
                switch (ex.Number)
                {
                    case 20062:
                        throw new InvalidOperationException("An asset with this serial number already exists.");

                    case 20002:
                        throw new InvalidOperationException("Cannot edit an asset that has already been allocated or retired.");
                    case 20064:
                        throw new InvalidOperationException(
                            "\nCan't Insert - No lifecycle policy exists for the selected asset type.\n");
                    default:
                        throw;
                }
            }
        }
        public PagedResult<NewAsset> GetAll(int pagenum, int pagesize) => _repo.GetAll(pagenum,pagesize);
        public NewAsset GetById(int id)
        {
            var asset = _repo.GetById(id);

            if (asset == null)
            {
                throw new KeyNotFoundException($"Asset with ID {id} was not found.");
            }

            return asset;
        }
        public void Update(int id,CreateAsset item)
        {
            try
            {
                _repo.Update(id, item);
            }
            catch (OracleException ex)
            {
                switch (ex.Number)
                {
                    case 20063:
                        throw new InvalidOperationException("Cannot update an asset that has already been allocated or retired.");
                    case 20064:
                        throw new InvalidOperationException(
                            "\nCan't update - No lifecycle policy exists for the selected asset type.\n");

                    default:
                        throw;
                }
            }
        }
        public List<NewAsset> GetAvailableStock() => _repo.GetAvailableStock();
    }
}
