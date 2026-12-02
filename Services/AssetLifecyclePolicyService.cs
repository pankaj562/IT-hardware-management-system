using IT_Hardware_Inventory_Management_System.DataAccess;
using IT_Hardware_Inventory_Management_System.Models;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace IT_Hardware_Inventory_Management_System.Services
{
    public class AssetLifecyclePolicyService
    {
        private readonly AssetLifecyclePolicyRepository _repo;
        public AssetLifecyclePolicyService(AssetLifecyclePolicyRepository repo)
        {
            _repo = repo;
        }
        public int Create(AssetLifecyclePolicy item)
        {
            try
            {
                return _repo.Insert(item);
            }
            catch (OracleException ex)
            {
                switch (ex.Number)
                {
                    case 20065:
                        throw new InvalidOperationException("Salvage value must be between 0 and 100.");
                    case 20066:
                        throw new InvalidOperationException("Expected Lifespan Years must be positive.");
                    case 20067:
                        throw new InvalidOperationException("Warranty Period Years must be positive.");



                    default:
                        throw;
                }
            }
        }
        public List<AssetLifecyclePolicy> GetAll() => _repo.GetAll();
        public AssetLifecyclePolicy GetById(int id)
        {
            var asset = _repo.GetById(id);

            if (asset == null)
            {
                throw new KeyNotFoundException($"Asset Lifecycle Policy with ID {id} was not found.");
            }

            return asset;
        }
        public void Update(AssetLifecyclePolicy item)
        {
            try
            {
                _repo.Update(item);
            }
            catch (OracleException ex)
            {
                switch (ex.Number)
                {
                    case 20001:
                        throw new InvalidOperationException($"Asset Lifecycle Policy with ID {item.Id} was not found.");

                    case 20065:
                        throw new InvalidOperationException("Salvage value must be between 0 and 100.");

                    default:
                        throw;
                }
            }
        }
        public void Delete(int id) => _repo.Delete(id);
    }
}
