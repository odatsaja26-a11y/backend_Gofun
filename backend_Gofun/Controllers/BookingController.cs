using backend_Gofun.Db_Contexts;
using backend_Gofun.Dtos.Bookingdto;
using backend_Gofun.Model;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace backend_Gofun.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BookingController : ControllerBase
    {
        private readonly GOFUNContext _dbcontext;
        public BookingController(GOFUNContext dbcontext)
        {
            _dbcontext = dbcontext;
        }
        [HttpGet("GetByCriteria")]
        public IActionResult GetByCriteria([FromQuery] BookingResponsedto bookingdto)
        {
            try
            {
                var data = from item in _dbcontext.Bookings
                           where (bookingdto.Id == null || item.Id == bookingdto.Id)
                           orderby item.Id
                           select new Bookingdto
                           {
                               Id = item.Id,
                               Date = item.Date,
                               GuestsCount = item.GuestsCount,
                               TotalPrice = item.TotalPrice,
                               Status = item.Status,
                               CreatedAt = item.CreatedAt,
                               SpecialNotes = item.SpecialNotes
                           };
                return Ok(data);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpGet("GetById/{id}")]
        public IActionResult GetById(long id)
        {
            try
            {

                var data = _dbcontext.Bookings
                    .Where(item => item.Id == id)
                    .Select(item => new Bookingdto
                    {
                        Id = item.Id,
                        Date = item.Date,
                        GuestsCount = item.GuestsCount,
                        TotalPrice = item.TotalPrice,
                        Status = item.Status,
                        CreatedAt = item.CreatedAt,
                        SpecialNotes = item.SpecialNotes
                    }).FirstOrDefault();
                return Ok(data);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }


        [HttpPost]
        public IActionResult Add([FromBody] BookingCreatedto createdto)
        {
            try
            {

                var data = new Booking
                {
                    Id = 0,
                    Date = createdto.Date,
                    GuestsCount = createdto.GuestsCount,
                    TotalPrice = createdto.TotalPrice,
                    Status = createdto.Status,
                    CreatedAt = DateTime.UtcNow,
                    SpecialNotes = createdto.SpecialNotes
                };
                _dbcontext.Bookings.Add(data);
                _dbcontext.SaveChanges();
                return Ok(data.Id);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }
        [HttpPut("{id}")]
        public IActionResult Update(long id, [FromBody] BookingCreatedto updatedto)
        {
            try
            {
                var data = _dbcontext.Bookings.FirstOrDefault(item => item.Id == id);
                if (data == null)
                {
                    return NotFound();
                }

                data.Date = updatedto.Date;
                data.GuestsCount = updatedto.GuestsCount;
                data.TotalPrice = updatedto.TotalPrice;
                data.Status = updatedto.Status;
                data.SpecialNotes = updatedto.SpecialNotes;

                _dbcontext.SaveChanges();
                return Ok(data);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }

        }
        [HttpDelete("{id}")]
        public IActionResult Delete(long id)
        {
            try
            {
                var data = _dbcontext.Bookings.FirstOrDefault(item => item.Id == id);
                if (data == null)
                {
                    return NotFound();
                }
                _dbcontext.Bookings.Remove(data);
                _dbcontext.SaveChanges();
                return Ok();
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }


        }
    }
}
