using System.Collections.Generic;
using System.Linq;
using SuperheroAPI.Models;

namespace SuperheroAPI.Data
{
    public class SuperheroDbContext
    {
        private static List<Superhero> _superheroes = new List<Superhero>();
        private static int _nextId = 1;

        public List<Superhero> GetAll()
        {
            return _superheroes.ToList();
        }

        public Superhero GetById(int id)
        {
            return _superheroes.FirstOrDefault(s => s.Id == id);
        }

        public void Add(Superhero superhero)
        {
            superhero.Id = _nextId++;
            _superheroes.Add(superhero);
        }

        public void Update(Superhero superhero)
        {
            var existingSuperhero = _superheroes.FirstOrDefault(s => s.Id == superhero.Id);
            if (existingSuperhero != null)
            {
                existingSuperhero.Name = superhero.Name;
                existingSuperhero.Power = superhero.Power;
                existingSuperhero.Universe = superhero.Universe;
            }
        }

        public void Delete(int id)
        {
            _superheroes.RemoveAll(s => s.Id == id);
        }
    }
}