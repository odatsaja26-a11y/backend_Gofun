using backend_Gofun.Db_Contexts;
using backend_Gofun.Dtos.Destinationdto;
using backend_Gofun.Model;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace backend_Gofun.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DestinationController : ControllerBase
    {
        private readonly GOFUNContext _dbcontext;
        public DestinationController(GOFUNContext dbcontext)
        {
            _dbcontext = dbcontext;
        }
        [HttpGet("GetByCriteria")]
        public IActionResult GetByCriteria([FromQuery] DestinationResponsedto destinationdto)
        {
            try
            {
                var data = from item in _dbcontext.Destinations
                           where (destinationdto.Id == null || item.Id == destinationdto.Id)
                           orderby item.Id
                           select new DestinationResponsedto
                           {
                               Id = item.Id,
                               DayNumber = item.DayNumber,
                               OrderIndex = item.OrderIndex,
                               CustomActivityTitle = item.CustomActivityTitle,
                               Notes = item.Notes
                           };
                return Ok(data.ToList());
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

                var data = _dbcontext.Destinations
                    .Where(item => item.Id == id)
                    .Select(item => new Destinationdto
                    {
                        Id = item.Id,
                        DayNumber = item.DayNumber,
                        OrderIndex = item.OrderIndex,
                        CustomActivityTitle = item.CustomActivityTitle,
                        Notes = item.Notes
                    })
                    .FirstOrDefault();
                return Ok(data);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }


        [HttpPost]
        public IActionResult Add([FromBody] DestinationCreatedto createdto)
        {
            try
            {
                var data = new Destination
                {
                    Id = 0,
                    DayNumber = createdto.DayNumber,
                    OrderIndex = createdto.OrderIndex,
                    CustomActivityTitle = createdto.CustomActivityTitle,
                    Notes = createdto.Notes
                };
                _dbcontext.Destinations.Add(data);
                _dbcontext.SaveChanges();
                return Ok(data.Id);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }
        [HttpPut("{id}")]
        public IActionResult Update(long id, [FromBody] DestinationCreatedto updatedto)
        {
            try
            {
                var data = _dbcontext.Destinations.FirstOrDefault(item => item.Id == id);
                if (data == null)
                {
                    return NotFound();
                }
                data.DayNumber = updatedto.DayNumber;
                data.OrderIndex = updatedto.OrderIndex;
                data.CustomActivityTitle = updatedto.CustomActivityTitle;
                data.Notes = updatedto.Notes;
                _dbcontext.SaveChanges();
                return Ok();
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
                var data = _dbcontext.Destinations.FirstOrDefault(item => item.Id == id);
                if (data == null)
                {
                    return NotFound();
                }
                _dbcontext.Destinations.Remove(data);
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
