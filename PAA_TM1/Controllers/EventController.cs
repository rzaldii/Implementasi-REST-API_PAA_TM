using Microsoft.AspNetCore.Mvc;
using PAA_TM1.Models;
using PAA_TM1.Contexts;

namespace PAA_TM1.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EventController : ControllerBase
    {
        private readonly string _constr;

        public EventController(IConfiguration configuration)
        {
            _constr = configuration.GetConnectionString("WebApiDatabase");
        }


        [HttpGet]
        public IActionResult GetAll()
        {
            try
            {
                EventContext context = new EventContext(_constr);
                var data = context.GetAllEvents();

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


        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            try
            {
                EventContext context = new EventContext(_constr);
                var data = context.GetEventById(id);

                if (data == null)
                {
                    return NotFound(new
                    {
                        status = "error",
                        message = "Event tidak ditemukan"
                    });
                }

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


        [HttpPost]
        public IActionResult Create([FromBody] Event ev)
        {
            try
            {
                if (ev == null)
                {
                    return BadRequest(new
                    {
                        status = "error",
                        message = "Data event tidak valid"
                    });
                }

                EventContext context = new EventContext(_constr);
                context.CreateEvent(ev);

                return Ok(new
                {
                    status = "success",
                    message = "Event berhasil dibuat"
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


        [HttpPut("{id}")]
        public IActionResult Update(int id, [FromBody] Event ev)
        {
            try
            {
                if (ev == null)
                {
                    return BadRequest(new
                    {
                        status = "error",
                        message = "Data event tidak valid"
                    });
                }

                EventContext context = new EventContext(_constr);

                var existing = context.GetEventById(id);
                if (existing == null)
                {
                    return NotFound(new
                    {
                        status = "error",
                        message = "Event tidak ditemukan"
                    });
                }

                context.UpdateEvent(id, ev);

                return Ok(new
                {
                    status = "success",
                    message = "Event berhasil diupdate"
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
                EventContext context = new EventContext(_constr);

                var existing = context.GetEventById(id);
                if (existing == null)
                {
                    return NotFound(new
                    {
                        status = "error",
                        message = "Event tidak ditemukan"
                    });
                }

                context.DeleteEvent(id);

                return Ok(new
                {
                    status = "success",
                    message = "Event berhasil dihapus"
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


        [HttpGet("search")]
        public IActionResult Search([FromQuery] string keyword)
        {
            try
            {
                if (string.IsNullOrEmpty(keyword))
                {
                    return BadRequest(new
                    {
                        status = "error",
                        message = "Keyword tidak boleh kosong"
                    });
                }

                EventContext context = new EventContext(_constr);
                var data = context.SearchEvents(keyword);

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
    }
}