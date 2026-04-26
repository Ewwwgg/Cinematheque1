using System.Collections.Generic;
using System.Threading.Tasks;
using Cinematheque.Data;
using Cinematheque.Interfaces;
using Cinematheque.Models;
using Microsoft.EntityFrameworkCore;

namespace Cinematheque.Repositories
{
    public class MovieRepository : IMovieRepository
    {
        private readonly ApplicationDbContext _context;

        public MovieRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Movie>> GetAllMoviesAsync()
        {
            return await _context.Movies.Include(m => m.Director).ToListAsync();
        }

        public async Task AddMovieAsync(Movie movie)
        {
            _context.Movies.Add(movie);
            await _context.SaveChangesAsync();
        }
    }

    public class DirectorRepository : IDirectorRepository
    {
        private readonly ApplicationDbContext _context;

        public DirectorRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Director>> GetAllDirectorsAsync()
        {
            return await _context.Directors.ToListAsync();
        }
    }
}