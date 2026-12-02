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
    public class NewAssetController : ControllerBase
    {
        private readonly NewAssetService _newAssetService;


        public NewAssetController(NewAssetService newAssetService)
        {
            _newAssetService = newAssetService;
        }

        [HttpGet("GetAll")]
        public IActionResult GetAll(int pagenum=1)
        {
            try
            {
                const int pageSize = 10;
                PagedResult<NewAsset> items = _newAssetService.GetAll(pagenum,pageSize);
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
                if (item == null )
                {
                    return Ok(new EmptyResponse<NewAsset>
                    {
                        Success = true,
                        Data = item,
                        Message = "No Asset for id "+id+" found in record!"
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
        [HttpGet("GetAvailableStock")]
        public IActionResult GetAvailableStock()
        {
            try
            {
                var availableStock = _newAssetService.GetAvailableStock();
                if (availableStock == null || !availableStock.Any())
                {
                    return Ok(new EmptyResponse<List<NewAsset>>
                    {
                        Success = true,
                        Data = availableStock,
                        Message = "No stock found in record!"
                    });
                }
                return Ok(availableStock);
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


        [HttpPost("AddNewAsset")]
        public IActionResult Create([FromBody] CreateAsset newAsset)
        {
            try
            {
                if (newAsset == null)
                {
                    return BadRequest("NewAsset object is null.");
                }
                int newid = _newAssetService.Create(newAsset);
                return Ok(new { id = newid, message = "Asset added to stock" });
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


        [HttpPost("Update")]
        public IActionResult Update(int Asset_ID_To_Update, [FromBody] CreateAsset newAsset)
        {
            try
            {
                if (newAsset == null)
                {
                    return BadRequest("NewAsset object is null.");
                }
                _newAssetService.Update(Asset_ID_To_Update, newAsset);
                return Ok(new { message = "Asset updated successfully" });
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
