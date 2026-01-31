using ApiProjeKampi.WebApi.Context;
using ApiProjeKampi.WebApi.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ApiProjeKampi.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ChefsController : ControllerBase
    {
        private readonly ApiContext _context;
        public ChefsController(ApiContext context)
        {
            _context = context;
        }
        [HttpGet]
        public IActionResult ChefList()
        {
            var values = _context.Chefs.ToList();
            return Ok(values);
        }

        [HttpPost]
        public IActionResult CreateChef(Chef chef)
        {
            _context.Chefs.Add(chef);
            _context.SaveChanges();
            return Ok("Şef Ekleme İşlemi Başarılı");
        }
        [HttpDelete]
        public IActionResult DeleteChef(int id)
        {
            var chef = _context.Chefs.Find(id);
            if (chef == null)
            {
                return NotFound("Şef Bulunamadı");
            }
            _context.Chefs.Remove(chef);
            _context.SaveChanges();
            return Ok("Şef Silme İşlemi Başarılı");
        }
        [HttpGet("GetChef")]
        public IActionResult GetChef(int id)
        {
            var chef = _context.Chefs.Find(id);
            if (chef == null)
            {
                return NotFound("Şef Bulunamadı");
            }
            return Ok(chef);
        }
        [HttpPut]
        public IActionResult UpdateChef(Chef chef)
        {
            var existingChef = _context.Chefs.Find(chef.ChefId);
            if (existingChef == null)
            {
                return NotFound("Şef Bulunamadı");
            }
            existingChef.NameSurname = chef.NameSurname;
            existingChef.Title = chef.Title;
            existingChef.Description = chef.Description;
            existingChef.ImageUrl = chef.ImageUrl;
            _context.SaveChanges();
            return Ok("Şef Güncelleme İşlemi Başarılı");
        }
    }
}
