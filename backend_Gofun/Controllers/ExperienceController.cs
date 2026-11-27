using backend_Gofun.Db_Contexts;
using backend_Gofun.Dtos.Experiencedto;
using backend_Gofun.Model;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace backend_Gofun.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ExperienceController : ControllerBase
    {
        private readonly GOFUNContext _dbcontext;
        public ExperienceController(GOFUNContext dbcontext)
        {
            _dbcontext = dbcontext;
        }
        [HttpGet("GetByCriteria")]
        public IActionResult GetByCriteria([FromQuery] ExperienceResponsedto experiencedto)
        {
            try
            {
                var data = from item in _dbcontext.Experiences
                           where experiencedto.Id == null || item.Id == experiencedto.Id
                           orderby item.Id
                           select new Experiencedto
                           {
                               Id = item.Id,
                               Title = item.Title,
                               Description = item.Description,
                               Category = item.Category,
                               City = item.City,
                               Price = item.Price,
                               MoodTag = item.MoodTag,
                               RatingAverage = item.RatingAverage,
                               ReviewsCount = item.ReviewsCount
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

                var data = _dbcontext.Experiences
                    .Where(item => item.Id == id)
                    .Select(item => new Experiencedto
                    {
                        Id = item.Id,
                        Title = item.Title,
                        Description = item.Description,
                        Category = item.Category,
                        City = item.City,
                        Price = item.Price,
                        MoodTag = item.MoodTag,
                        RatingAverage = item.RatingAverage,
                        ReviewsCount = item.ReviewsCount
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
        public IActionResult Add([FromBody] ExperienceCreatedto createdto)
        {
            try
            {
                var data = new Experience
                {
                    Id = 0,
                    Title = createdto.Title,
                    Description = createdto.Description,
                    Category = createdto.Category,
                    City = createdto.City,
                    Price = createdto.Price,
                    MoodTag = createdto.MoodTag,
                    RatingAverage = createdto.RatingAverage,
                    ReviewsCount = createdto.ReviewsCount
                };
                _dbcontext.Experiences.Add(data);
                _dbcontext.SaveChanges();
                return Ok(data.Id);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }
        [HttpPut("{id}")]

        public IActionResult Update(long id, [FromBody] ExperienceCreatedto updatedto)
        {
            try
            {
                var data = _dbcontext.Experiences.FirstOrDefault(item => item.Id == id);
                if (data == null)
                {
                    return NotFound();
                }
                data.Title = updatedto.Title;
                data.Description = updatedto.Description;
                data.Category = updatedto.Category;
                data.City = updatedto.City;
                data.Price = updatedto.Price;
                data.MoodTag = updatedto.MoodTag;
                data.RatingAverage = updatedto.RatingAverage;
                data.ReviewsCount = updatedto.ReviewsCount;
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
                var data = _dbcontext.Experiences.FirstOrDefault(item => item.Id == id);
                if (data == null)
                {
                    return NotFound();
                }
                _dbcontext.Experiences.Remove(data);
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
