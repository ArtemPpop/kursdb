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
        Task<List<Client>> GetAllClientsAsync();
        Task SaveMovieAsync(Movie movie);
        Task<List<PopularMovieDto>> GetPopularMoviesAsync();
        Task<decimal> GetRevenueByPeriodAsync(DateOnly startDate, DateOnly endDate);
        Task<List<GenreCostDto>> GetTotalCostByGenreAsync();
        Task<List<MovieByActorDto>> GetMoviesByActorInitialsAsync(char startChar, char endChar);
        Task<List<MovieYearDto>> GetMoviesByYearAsync(int year);
        Task<List<MovieDirectorDto>> GetMoviesByDirectorAsync(int directorId);
        Task<List<MovieGenreDto>> GetMoviesByGenreAsync(int genreId);
        Task<List<ClientRentalDto>> GetClientRentalsAsync(int clientId);
        Task IssueMovieAsync(int clientId, int movieId);
        Task<List<ActiveRentalDto>> GetActiveRentalsAsync();
        Task ReturnMovieAsync(int rentalId);
        Task<List<AvailableMovieDto>> GetAvailableMoviesAsync();
        string GetConnectionString();
    }
    
}
