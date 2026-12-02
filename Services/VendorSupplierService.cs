using IT_Hardware_Inventory_Management_System.DataAccess;
using IT_Hardware_Inventory_Management_System.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace IT_Hardware_Inventory_Management_System.Services
{
    public class VendorSupplierService
    {
        private readonly VendorSupplierRepository _repo;
        public VendorSupplierService(VendorSupplierRepository repo)
        {
            _repo = repo;
        }
        public int Create(VendorSupplier item) => _repo.Insert(item);
        public List<VendorSupplier> GetAll() => _repo.GetAll();
        public VendorSupplier GetById(int id)
        {
            var asset = _repo.GetById(id);

            if (asset == null)
            {
                throw new KeyNotFoundException($"Vendor with ID {id} was not found.");
            }

            return asset;
        }
        public void Update(VendorSupplier item) => _repo.Update(item);
        public void Delete(int id) => _repo.Delete(id);
    }
}
