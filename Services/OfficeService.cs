using IT_Hardware_Inventory_Management_System.DataAccess;
using IT_Hardware_Inventory_Management_System.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace IT_Hardware_Inventory_Management_System.Services
{
    public class OfficeService
    {
        private readonly OfficeRepository _repo ;
        public OfficeService(OfficeRepository repo)
        {
            _repo = repo;
        }
        
        public PagedResult<Office> GetAll(int pagenum, int pagesize) => _repo.GetAll(pagenum,pagesize);
        public Office GetById(int id)
        {
            var asset = _repo.GetById(id);

            if (asset == null)
            {
                throw new KeyNotFoundException($"Office with ID {id} was not found.");
            }

            return asset;
        }
    }
}
