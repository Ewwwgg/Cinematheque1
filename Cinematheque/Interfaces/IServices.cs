using System.Collections.Generic;
using System.Threading.Tasks;
using Cinematheque.Models;

namespace Cinematheque.Interfaces
{
    public interface IMovieService
    {
        Task<IEnumerable<Movie>> GetAllMoviesAsync();
        Task AddMovieAsync(Movie movie);
    }

    public interface IDirectorService
    {
        Task<IEnumerable<Director>> GetAllDirectorsAsync();
    }
}