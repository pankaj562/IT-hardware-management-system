using IT_Hardware_Inventory_Management_System.DataAccess;
using IT_Hardware_Inventory_Management_System.Models;
using IT_Hardware_Inventory_Management_System.Services;
using IT_Hardware_Inventory_Management_System.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Cors.Infrastructure;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using OperatingSystem = IT_Hardware_Inventory_Management_System.Models.OperatingSystem;

namespace IT_Hardware_Inventory_Management_System.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class AssetExpirationController : ControllerBase
    {
        private readonly AssetExpirationService _newAssetService;


        public AssetExpirationController(AssetExpirationService newAssetService)
        {
            _newAssetService = newAssetService;
        }

        [HttpGet("GetAll")]
        public IActionResult GetAll()
        {
            try
            {
                var items = _newAssetService.GetAll();
                if (items == null || !items.Any())
                {
                    return Ok(new EmptyResponse<List<AssetExpiration>>
                    {
                        Success = true,
                        Data = items,
                        Message = "No Expirations found in record!"
                    });
                }
                return Ok(items);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new
                {
                    message = ex.Message
                });
            }
            catch (System.Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }



        [HttpGet("GetById")]
        public IActionResult GetById(int id)
        {
            try
            {
                var item = _newAssetService.GetById(id);
                if (item == null)
                {
                    return Ok(new EmptyResponse<AssetExpiration>
                    {
                        Success = true,
                        Data = item,
                        Message = "No Expiration with id "+id+" found in record!"
                    });
                }
                return Ok(item);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new
                {
                    message = ex.Message
                });
            }
            catch (System.Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }
        [HttpGet("GetExpiringSoon")]
        public IActionResult GetExpiringSoon()
        {
            try
            {
                var items = _newAssetService.GetExpiringSoon();
                if (items == null || !items.Any())
                {
                    return Ok(new EmptyResponse<List<NewAsset>>
                    {
                        Success = true,
                        Data = items,
                        Message = "No data for expiring soon found in record!"
                    });
                }
                return Ok(items);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new
                {
                    message = ex.Message
                });
            }
            catch (System.Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }

        [HttpPost("Retire Asset")]
        public IActionResult Create([FromBody] ExpireAsset newAsset)
        {
            try
            {
                if (newAsset == null)
                {
                    return BadRequest("Expiration asset object is null.");
                }
                int newid = _newAssetService.Create(newAsset);
                return Ok(new { id = newid, message = "Asset retired succesfully" });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new
                {
                    message = ex.Message
                });
            }
            catch (System.Exception ex)
            {
                return BadRequest( new { error = ex.Message });
            }
        }


        [HttpPost("UpdateRemarks")]
        public IActionResult UpdateRemarks(int id, string remarks)
        {
            try
            {
                _newAssetService.UpdateRemarks(id, remarks);
                return Ok(new { message = "Remarks updated successfully" });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new
                {
                    message = ex.Message
                });
            }
            catch (System.Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }
    }
}
