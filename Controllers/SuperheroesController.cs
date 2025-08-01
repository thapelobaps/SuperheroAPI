using Microsoft.AspNetCore.Mvc;
using SuperheroAPI.Data;
using SuperheroAPI.Models;
using System.Collections.Generic;

namespace SuperheroAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SuperheroesController : ControllerBase
    {
        private readonly SuperheroDbContext _context;

        public SuperheroesController()
        {
            _context = new SuperheroDbContext(); // In-memory context
        }

        [HttpGet]
        public ActionResult<IEnumerable<Superhero>> GetSuperheroes()
        {
            return Ok(_context.GetAll());
        }

        [HttpGet("{id}")]
        public ActionResult<Superhero> GetSuperhero(int id)
        {
            var superhero = _context.GetById(id);

            if (superhero == null)
            {
                return NotFound();
            }

            return Ok(superhero);
        }

        [HttpPost]
        public ActionResult<Superhero> CreateSuperhero(Superhero superhero)
        {
            _context.Add(superhero);
            return CreatedAtAction(nameof(GetSuperhero), new { id = superhero.Id }, superhero);
        }

        [HttpPut("{id}")]
        public IActionResult UpdateSuperhero(int id, Superhero superhero)
        {
            if (id != superhero.Id)
            {
                return BadRequest();
            }

            var existingSuperhero = _context.GetById(id);
            if (existingSuperhero == null)
            {
                return NotFound();
            }

            _context.Update(superhero);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteSuperhero(int id)
        {
            var superhero = _context.GetById(id);
            if (superhero == null)
            {
                return NotFound();
            }

            _context.Delete(id);
            return NoContent();
        }
    }
}