using IT_Hardware_Inventory_Management_System.Models;
using IT_Hardware_Inventory_Management_System.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Oracle.ManagedDataAccess.Client;
using Oracle.ManagedDataAccess.Types;
using System.Data;

namespace IT_Hardware_Inventory_Management_System.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Tags("Authentication")]
    public class LoginController : ControllerBase
    {
        private readonly AuthService _authService;
        private readonly IConfiguration _configuration;


        public LoginController(AuthService authService, IConfiguration configuration)
        {
            _authService = authService;
            _configuration = configuration;
        }

        [AllowAnonymous]
        [HttpPost]
        public async Task<IActionResult> Login_Auth(loginModel cc)
        {
            if (cc == null ||
                string.IsNullOrWhiteSpace(cc.Username) ||
                string.IsNullOrWhiteSpace(cc.Password))
            {
                return BadRequest(new
                {
                    Message = "Username & Password are Required Fields"
                });
            }

            try
            {
                bool result = false;

                string connStr = _configuration.GetConnectionString("OracleConnection");

                using (OracleConnection conn = new OracleConnection(connStr))
                {
                    await conn.OpenAsync();

                    using (OracleCommand cmd = new OracleCommand())
                    {
                        cmd.Connection = conn;

                        cmd.CommandText = @"BEGIN
                                        :result := AUTHENTICATE_USER(:USERNAME, :PASSWORD);
                                    END;";

                        cmd.CommandType = CommandType.Text;

                        // Return Value
                        cmd.Parameters.Add("result", OracleDbType.Boolean)
                                      .Direction = ParameterDirection.ReturnValue;

                        // Input Parameters
                        cmd.Parameters.Add("USERNAME", OracleDbType.Varchar2).Value = cc.Username;
                        cmd.Parameters.Add("PASSWORD", OracleDbType.Varchar2).Value = cc.Password;

                        await cmd.ExecuteNonQueryAsync();

                        result = ((OracleBoolean)cmd.Parameters["result"].Value).IsTrue;
                    }
                }

                if (!result)
                {
                    return Unauthorized(new
                    {
                        Message = "Invalid Credentials"
                    });
                }

                var token =  _authService.GenerateToken(cc.Username);

                return Ok(new
                {
                    Message = "Login Successful",
                    Token = token
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    Message = ex.Message
                });
            }
        }


    }
}


