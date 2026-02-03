using kursdb.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace kursdb.Services
{
        public interface IDataService
        {
            Task<List<Movie>> GetAllMoviesAsync();
            Task<List<Director>> GetAllDirectorsAsync();
            Task<List<Genre>> GetAllGenresAsync();
            Task<List<Actor>> GetAllActorsAsync();
            Task SaveMovieAsync(Movie movie);
            Task<List<PopularMovieDto>> GetPopularMoviesAsync();
            Task<decimal> GetRevenueByPeriodAsync(DateOnly startDate, DateOnly endDate);
            Task<List<GenreCostDto>> GetTotalCostByGenreAsync();
            Task<List<MovieByActorDto>> GetMoviesByActorInitialsAsync(char startChar, char endChar);
    }
    
}
