using backend_Gofun.Db_Contexts;
using backend_Gofun.Dtos.Reviewdto;
using backend_Gofun.Model;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace backend_Gofun.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ReviewController : ControllerBase
    {
        private readonly GOFUNContext _dbcontext;
        public ReviewController(GOFUNContext dbcontext)
        {
            _dbcontext = dbcontext;
        }
        [HttpGet("GetByCriteria")]
        public IActionResult GetByCriteria([FromQuery] ReviewResponsedto reviewdto)
        {
            try
            {
                var data = from item in _dbcontext.Reviews
                           where (reviewdto.Id == null || item.Id == reviewdto.Id)
                           orderby item.Id
                           select new Reviewdto
                           {
                               Id = item.Id,
                               Rating = item.Rating,
                               Comment = item.Comment,
                               CreatedAt = item.CreatedAt,
                               IsFeatured = item.IsFeatured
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

                var data = _dbcontext.Reviews
                    .Where(item => item.Id == id)
                    .Select(item => new Reviewdto
                    {
                        Id = item.Id,
                        Rating = item.Rating,
                        Comment = item.Comment,
                        CreatedAt = item.CreatedAt,
                        IsFeatured = item.IsFeatured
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
        public IActionResult Add([FromBody] ReviewCreatedto createdto)
        {
            try
            {
                var data = new Review
                {
                    Id = 0,
                    Rating = createdto.Rating,
                    Comment = createdto.Comment,
                    CreatedAt = createdto.CreatedAt,
                    IsFeatured = createdto.IsFeatured
                };
                _dbcontext.Reviews.Add(data);
                _dbcontext.SaveChanges();
                return Ok(data.Id);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpPut("{id}")]
        public IActionResult Update(long id, [FromBody] ReviewCreatedto updatedto)
        {
            try
            {
                var existingData = _dbcontext.Reviews.FirstOrDefault(item => item.Id == id);
                if (existingData == null)
                {
                    return NotFound();
                }
                existingData.Rating = updatedto.Rating;
                existingData.Comment = updatedto.Comment;
                existingData.CreatedAt = updatedto.CreatedAt;
                existingData.IsFeatured = updatedto.IsFeatured;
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
                var data = _dbcontext.Reviews.FirstOrDefault(item => item.Id == id);
                if (data == null)
                {
                    return NotFound();
                }
                _dbcontext.Reviews.Remove(data);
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
