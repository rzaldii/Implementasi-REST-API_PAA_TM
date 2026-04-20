using Microsoft.AspNetCore.Mvc;
using PAA_TM1.Contexts;
using PAA_TM1.Models;


namespace PAA_TM1.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UserController : ControllerBase
    {
        private readonly string _constr;

        public UserController(IConfiguration configuration)
        {
            _constr = configuration.GetConnectionString("WebApiDatabase");
        }


        [HttpGet]
        public IActionResult GetAll()
        {
            try
            {
                UserContext context = new UserContext(_constr);
                var data = context.GetAllUsers();

                return Ok(new
                {
                    status = "success",
                    data = data
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    status = "error",
                    message = ex.Message
                });
            }
        }


        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            try
            {
                UserContext context = new UserContext(_constr);

                var existing = context.GetAllUsers().FirstOrDefault(u => u.id == id);

                if (existing == null)
                {
                    return NotFound(new
                    {
                        status = "error",
                        message = "User tidak ditemukan"
                    });
                }

                context.SoftDeleteUser(id);

                return Ok(new
                {
                    status = "success",
                    message = "User berhasil dihapus (soft delete)"
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    status = "error",
                    message = ex.Message
                });
            }
        }
    }
}
