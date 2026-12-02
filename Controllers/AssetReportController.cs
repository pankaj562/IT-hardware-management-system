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
    public class AssetReportController : ControllerBase
    {
        private readonly AssetReportService _newAssetService;


        public AssetReportController(AssetReportService newAssetService)
        {
            _newAssetService = newAssetService;
        }
        [HttpGet("GetAssetHistory")]
        public IActionResult GetAssetHistory(int assetId)
        {
            try
            {
                var result = _newAssetService.GetAssetHistory(assetId);
                if (result == null)
                {
                    return Ok(new EmptyResponse<AssetHistoryReport>
                    {
                        Success = true,
                        Data = result,
                        Message = "No History found in record!"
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
            catch (SystemException ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }
        [HttpGet("GetExpiringSoon")]
        public IActionResult GetExpiringSoon(int daysAhead = 90)
        {
            try
            {
                var result = _newAssetService.GetExpiringSoon(daysAhead);
                if (result == null || !result.Any())
                {
                    return Ok(new EmptyResponse<List<ExpiringAssetDto>>
                    {
                        Success = true,
                        Data = result,
                        Message = "No data for expiring soon found in record!"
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
            catch (SystemException ex)
            {
                return StatusCode(500, new { error = ex.ToString() });
            }
        }
    }
}
