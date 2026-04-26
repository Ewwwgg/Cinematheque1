using System.Collections.Generic;
using System.Threading.Tasks;
using Cinematheque.Models;

namespace Cinematheque.Interfaces
{
    public interface IMovieRepository
    {
        Task<IEnumerable<Movie>> GetAllMoviesAsync();
        Task AddMovieAsync(Movie movie);
    }

    public interface IDirectorRepository
    {
        Task<IEnumerable<Director>> GetAllDirectorsAsync();
    }
}