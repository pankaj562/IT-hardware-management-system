using IT_Hardware_Inventory_Management_System.Models;
using IT_Hardware_Inventory_Management_System.Services;
using IT_Hardware_Inventory_Management_System.Enums;
using IT_Hardware_Inventory_Management_System.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Cors.Infrastructure;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using Oracle.ManagedDataAccess.Client;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using OperatingSystem = IT_Hardware_Inventory_Management_System.Models.OperatingSystem;

namespace IT_Hardware_Inventory_Management_System.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class SetupController : ControllerBase
    {
        private readonly AssetTypeService _assetTypeService;
        private readonly AssetMakeService _assetMakeService;
        private readonly MotherboardService _motherboardService;
        private readonly MemoryService _memoryService;
        private readonly StorageService _storageService;
        private readonly OperatingSystemService _osService;
        private readonly VendorSupplierService _vendorService;
        private readonly ProvinceService _provinceService;
        private readonly CityService _cityService;
        private readonly LocationService _locationService;
        private readonly DepartmentService _departmentService;
        private readonly OfficeService _officeService;
        private readonly EmployeeService _employeeService;
        private readonly AssetLifecyclePolicyService _lifecyclePolicyService;
        public SetupController(
            AssetTypeService assetTypeService,
            AssetMakeService assetMakeService,
            MotherboardService motherboardService,
            MemoryService memoryService,
            StorageService storageService,
            OperatingSystemService osService,
            VendorSupplierService vendorService,
            ProvinceService provinceService,
            CityService cityService,
            LocationService locationService,
            DepartmentService departmentService,
            OfficeService officeService,
            EmployeeService employeeService,
            AssetLifecyclePolicyService lifecyclePolicyService)
        {
            _assetTypeService = assetTypeService;
            _assetMakeService = assetMakeService;
            _motherboardService = motherboardService;
            _memoryService = memoryService;
            _storageService = storageService;
            _osService = osService;
            _vendorService = vendorService;
            _provinceService = provinceService;
            _cityService = cityService;
            _locationService = locationService;
            _departmentService = departmentService;
            _officeService = officeService;
            _employeeService = employeeService;
            _lifecyclePolicyService = lifecyclePolicyService;
        }

        // GET: SetupController

        [HttpGet("GetEmployees")]
        public IActionResult GetAllEmployees(int pagenum=1)
        {
            try
            {
                const int pageSize = 10;
                PagedResult<Employee> result = _employeeService.GetAll(pagenum, pageSize);
                
                if (result == null)
                {
                    return Ok(new EmptyResponse<object>
                    {
                        Success = true,
                        Data = result,
                        Message = "No Setups for Employee found in record!"
                    });
                }
                return Ok(result);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new
                {
                    message = ex.Message
                });
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }

        [HttpGet("GetOffices")]
        public IActionResult GetAllOffices(int pagenum = 1)
        {
            try
            {
                const int pageSize = 10;
                PagedResult<Office> result = _officeService.GetAll(pagenum, pageSize);

                if (result == null)
                {
                    return Ok(new EmptyResponse<object>
                    {
                        Success = true,
                        Data = result,
                        Message = "No Setups for Office found in record!"
                    });
                }
                return Ok(result);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new
                {
                    message = ex.Message
                });
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }


        [HttpGet("GetAll")]
        public IActionResult GetAll(SetupEntityType3 entityType)
        {
            try
            {
                object result;

                switch (entityType)
                {
                    case SetupEntityType3.AssetType: result = _assetTypeService.GetAll(); break;
                    case SetupEntityType3.AssetMake: result = _assetMakeService.GetAll(); break;
                    case SetupEntityType3.Motherboard: result = _motherboardService.GetAll(); break;
                    case SetupEntityType3.Memory: result = _memoryService.GetAll(); break;
                    case SetupEntityType3.Storage: result = _storageService.GetAll(); break;
                    case SetupEntityType3.OS: result = _osService.GetAll(); break;
                    case SetupEntityType3.Vendor: result = _vendorService.GetAll(); break;
                    case SetupEntityType3.Province: result = _provinceService.GetAll(); break;
                    case SetupEntityType3.City: result = _cityService.GetAll(); break;
                    case SetupEntityType3.Location: result = _locationService.GetAll(); break;
                    case SetupEntityType3.Department: result = _departmentService.GetAll(); break;
                    case SetupEntityType3.LifecyclePolicy: result = _lifecyclePolicyService.GetAll(); break;
                    default:
                        Response.StatusCode = 400;
                        return BadRequest($"Unknown entity type: {entityType}");
                }
                if (result == null)
                {
                    return Ok(new EmptyResponse<object>
                    {
                        Success = true,
                        Data = result,
                        Message = "No Setups for "+entityType+" found in record!"
                    });
                }
                return Ok(result);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new
                {
                    message = ex.Message
                });
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }

        // GET: SetupController/Details/5
        [HttpGet("GetById")]
        public IActionResult GetById([FromQuery] SetupEntityType entityType, int id)
        {
            try
            {
                object result;
                switch (entityType)
                {
                    case SetupEntityType.AssetType: result = _assetTypeService.GetById(id); break;
                    case SetupEntityType.AssetMake: result = _assetMakeService.GetById(id); break;
                    case SetupEntityType.Motherboard: result = _motherboardService.GetById(id); break;
                    case SetupEntityType.Memory: result = _memoryService.GetById(id); break;
                    case SetupEntityType.Storage: result = _storageService.GetById(id); break;
                    case SetupEntityType.OS: result = _osService.GetById(id); break;
                    case SetupEntityType.Vendor: result = _vendorService.GetById(id); break;
                    case SetupEntityType.Province: result = _provinceService.GetById(id); break;
                    case SetupEntityType.City: result = _cityService.GetById(id); break;
                    case SetupEntityType.Location: result = _locationService.GetById(id); break;
                    case SetupEntityType.Department: result = _departmentService.GetById(id); break;
                    case SetupEntityType.Office: result = _officeService.GetById(id); break;
                    case SetupEntityType.Employee: result = _employeeService.GetById(id); break;
                    case SetupEntityType.LifecyclePolicy: result = _lifecyclePolicyService.GetById(id); break;
                    default:
                        Response.StatusCode = 400;
                        return BadRequest($"Unknown entity type: {entityType}");
                }

                if (result == null)
                {
                    return Ok(new EmptyResponse<object>
                    {
                        Success = true,
                        Data = result,
                        Message = "No Setups for " + entityType + " with id "+id+" found in record!"
                    });
                }

                return Ok(result);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new
                {
                    message = ex.Message
                });
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }

        [HttpPost("CreateAssetType")]
        public IActionResult CreateAssetType([FromBody] CreateAssetType item)
        {
            try
            {
                var model = new AssetType { Name = item.Name, Prefix = item.Prefix };
                var id = _assetTypeService.Create(model);
                return Ok(new { id, message = "Asset Type created successfully" });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new
                {
                    message = ex.Message
                });
            }
        }

        [HttpPost("CreateAssetMake")]
        public IActionResult CreateAssetMake([FromBody] CreateAssetMake item)
        {
            try
            {
                var model = new AssetMake { Name = item.Name };
                var id = _assetMakeService.Create(model);
                return Ok(new { id, message = "Asset Make created successfully" });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new
                {
                    message = ex.Message
                });
            }
        }

        [HttpPost("CreateMotherboard")]
        public IActionResult CreateMotherboard([FromBody] CreateMotherboard item)
        {
            try
            {
                var model = new Motherboard { Name = item.Name };
                var id = _motherboardService.Create(model);
                return Ok(new { id, message = "Motherboard created successfully" });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new
                {
                    message = ex.Message
                });
            }
        }

        [HttpPost("CreateMemory")]
        public IActionResult CreateMemory([FromBody] CreateMemory item)
        {
            try
            {
                var model = new Memory { Name = item.Name };
                var id = _memoryService.Create(model);
                return Ok(new { id, message = "Memory created successfully" });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new
                {
                    message = ex.Message
                });
            }
        }

        [HttpPost("CreateStorage")]
        public IActionResult CreateStorage([FromBody] CreateStorage item)
        {
            try
            {
                var model = new Storage { Name = item.Name };
                var id = _storageService.Create(model);
                return Ok(new { id, message = "Storage created successfully" });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new
                {
                    message = ex.Message
                });
            }
        }

        [HttpPost("CreateOS")]
        public IActionResult CreateOS([FromBody] CreateOperatingSystem item)
        {
            try
            {
                var model = new OperatingSystem { Name = item.Name };
                var id = _osService.Create(model);
                return Ok(new { id, message = "Operating System created successfully" });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new
                {
                    message = ex.Message
                });
            }
        }

        [HttpPost("CreateVendor")]
        public IActionResult CreateVendor([FromBody] CreateVendor item)
        {
            try
            {
                var model = new VendorSupplier
                {
                    Name = item.Name,
                    ContactNo = item.ContactNo,
                    Email = item.Email,
                    ContactPerson = item.ContactPerson,
                    Address = item.Address,
                    NTNNumber = item.NTNNumber,
                    Status = item.Status
                };
                var id = _vendorService.Create(model);
                return Ok(new { id, message = "Vendor created successfully" });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new
                {
                    message = ex.Message
                });
            }
        }

        [HttpPost("CreateLifecyclePolicy")]
        public IActionResult CreateLifecyclePolicy([FromBody] CreateLifecyclePolicy item)
        {
            try
            {
                var model = new AssetLifecyclePolicy
                {
                    AssetTypeId = item.AssetTypeId,
                    ExpectedLifespanYears = item.ExpectedLifespanYears,
                    WarrantyPeriodYears = item.WarrantyPeriodYears,
                    DepreciationMethod = item.DepreciationMethod,
                    SalvageValue = item.SalvageValue,
                    End_Of_Life_Action = item.End_Of_Life_Action
                };
                var id = _lifecyclePolicyService.Create(model);
                return Ok(new { id, message = "Lifecycle Policy created successfully" });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new
                {
                    message = ex.Message
                });
            }
        }


        //updates

        [HttpPut("UpdateAssetType")]
        public IActionResult UpdateAssetType([FromBody] AssetType item)
        {
            try
            {
                _assetTypeService.Update(item);
                return Ok(new { message = "Asset Type updated successfully." });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new
                {
                    message = ex.Message
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPut("UpdateAssetMake")]
        public IActionResult UpdateAssetMake([FromBody] AssetMake item)
        {
            try
            {
                _assetMakeService.Update(item);
                return Ok(new { message = "Asset Make updated successfully." });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new
                {
                    message = ex.Message
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPut("UpdateMotherboard")]
        public IActionResult UpdateMotherboard([FromBody] Motherboard item)
        {
            try
            {
                _motherboardService.Update(item);
                return Ok(new { message = "Motherboard updated successfully." });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPut("UpdateMemory")]
        public IActionResult UpdateMemory([FromBody] Memory item)
        {
            try
            {
                _memoryService.Update(item);
                return Ok(new { message = "Memory updated successfully." });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new
                {
                    message = ex.Message
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPut("UpdateStorage")]
        public IActionResult UpdateStorage([FromBody] Storage item)
        {
            try
            {
                _storageService.Update(item);
                return Ok(new { message = "Storage updated successfully." });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new
                {
                    message = ex.Message
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPut("UpdateOS")]
        public IActionResult UpdateOS([FromBody] OperatingSystem item)
        {
            try
            {
                _osService.Update(item);
                return Ok(new { message = "Operating System updated successfully." });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new
                {
                    message = ex.Message
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPut("UpdateVendor")]
        public IActionResult UpdateVendor([FromBody] VendorSupplier item)
        {
            try
            {
                _vendorService.Update(item);
                return Ok(new { message = "Vendor updated successfully." });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new
                {
                    message = ex.Message
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPut("UpdateLifecyclePolicy")]
        public IActionResult UpdateLifecyclePolicy([FromBody] AssetLifecyclePolicy item)
        {
            try
            {
                _lifecyclePolicyService.Update(item);
                return Ok(new { message = "Lifecycle Policy updated successfully." });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new
                {
                    message = ex.Message
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
        [HttpPost("Delete")]

        public IActionResult Delete([FromQuery] SetupEntityType2 entityType, int id)
        {
            try
            {
                object result;
                switch (entityType)
                {
                    case SetupEntityType2.AssetType: _assetTypeService.Delete(id); break;
                    case SetupEntityType2.AssetMake: _assetMakeService.Delete(id); break;
                    case SetupEntityType2.Motherboard: _motherboardService.Delete(id); break;
                    case SetupEntityType2.Memory: _memoryService.Delete(id); break;
                    case SetupEntityType2.Storage: _storageService.Delete(id); break;
                    case SetupEntityType2.OS: _osService.Delete(id); break;
                    case SetupEntityType2.Vendor: _vendorService.Delete(id); break;
                    case SetupEntityType2.LifecyclePolicy: _lifecyclePolicyService.Delete(id); break;
                    default:
                        Response.StatusCode = 400;
                        return BadRequest($"Can't Delete the entity type: {entityType}");
                }




                return Ok(new { message = entityType + " deleted successfully" });
            }
            
            catch (OracleException ex)
            {
                switch (ex.Number)
                {
                    case 20001:
                        return NotFound(new
                        {
                            message = $"{entityType} with ID {id} was not found."
                        });

                    case 2292:
                        return BadRequest(new
                        {
                            message = $"Cannot delete {entityType} because it is being used by other records (Foreign key)."
                        });

                    default:
                        throw;
                }
            }
        }

    }
}
