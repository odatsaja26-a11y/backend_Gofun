using backend_Gofun.Db_Contexts;
using backend_Gofun.Dtos.TripPladto;
using backend_Gofun.Model;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace backend_Gofun.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TripPlanController : ControllerBase
    {
        private readonly GOFUNContext _dbcontext;
        public TripPlanController(GOFUNContext dbcontext)
        {
            _dbcontext = dbcontext;
        }
        [HttpGet("GetByCriteria")]
        public IActionResult GetByCriteria([FromQuery] TripPlanResponsedto tripPlandto)
        {

            try
            {
                var data = from item in _dbcontext.TripPlans
                           where (tripPlandto.Id == null || item.Id == tripPlandto.Id)
                           orderby item.Id
                           select new TripPlanResponsedto
                           {
                               Id = item.Id,
                               Title = item.Title,
                               Mood = item.Mood,
                               DaysCount = item.DaysCount,
                               CreatedAt = item.CreatedAt,
                               Budget = item.Budget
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
                var data = _dbcontext.TripPlans
                    .Where(item => item.Id == id)
                    .Select(item => new TripPlanResponsedto
                    {
                        Id = item.Id,
                        Title = item.Title,
                        Mood = item.Mood,
                        DaysCount = item.DaysCount,
                        CreatedAt = item.CreatedAt,
                        Budget = item.Budget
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
        public IActionResult Add([FromBody] TripPlanCreatedto createdto)
        {
            try
            {
                var data = new TripPlan
                {
                    Id = 0,
                    Title = createdto.Title,
                    Mood = createdto.Mood,
                    DaysCount = createdto.DaysCount,
                    CreatedAt = createdto.CreatedAt,
                    Budget = createdto.Budget
                };
                _dbcontext.TripPlans.Add(data);
                _dbcontext.SaveChanges();
                return Ok(data.Id);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }


        }

        [HttpPut("{id}")]
        public IActionResult Update(long id, [FromBody] TripPlanCreatedto updatedto)
        {
            try
            {
                var data = _dbcontext.TripPlans.FirstOrDefault(item => item.Id == id);
                if (data == null)
                {
                    return NotFound();
                }
                data.Title = updatedto.Title;
                data.Mood = updatedto.Mood;
                data.DaysCount = updatedto.DaysCount;
                data.Budget = updatedto.Budget;
                data.CreatedAt = DateTime.Now;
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
                var data = _dbcontext.TripPlans.FirstOrDefault(item => item.Id == id);
                if (data == null)
                {
                    return NotFound();
                }
                _dbcontext.TripPlans.Remove(data);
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