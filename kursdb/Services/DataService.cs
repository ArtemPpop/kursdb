using kursdb.Model;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace kursdb.Services
{

    public class DataService : IDataService
    {
        public string GetConnectionString()
        {
            var config = new ConfigurationBuilder()
                .SetBasePath(AppDomain.CurrentDomain.BaseDirectory)
                .AddJsonFile("appsettings.json")
                .Build();

            return config.GetConnectionString("DBConnection")
                   ?? throw new InvalidOperationException("Строка подключения 'DBConnection' не найдена в appsettings.json.");
        }
        public async Task<List<Client>> GetAllClientsAsync()
        {
            using var context = new KursdbContext();
            return await context.Clients.ToListAsync();
        }

        public async Task<List<Actor>> GetAllActorsAsync()
        {
            using var context = new KursdbContext();
            return await context.Actors.ToListAsync();
        }


        public async Task<List<Director>> GetAllDirectorsAsync()
        {
            using var context = new KursdbContext();
            return await context.Directors.ToListAsync();
        }

        public async Task<List<Genre>> GetAllGenresAsync()
        {
            using var context = new KursdbContext();
            return await context.Genres.ToListAsync();
        }

        public async Task<List<Movie>> GetAllMoviesAsync()
        {
            using var context = new KursdbContext();
            return await context.Movies
                .Include(m => m.Director)      
                .ToListAsync();
        }



        public async Task SaveMovieAsync(Movie movie)
        {
            using var context = new KursdbContext();

            if (movie.Id == 0)
            {
                context.Movies.Add(movie);
            }
            else
            {
                context.Movies.Update(movie);
                context.ChangeTracker.Clear(); 
            }

            await context.SaveChangesAsync();
        }

        public async Task<List<PopularMovieDto>> GetPopularMoviesAsync()
        {
            var connStr = GetConnectionString();
            var movies = new List<PopularMovieDto>();

            using var conn = new SqlConnection(connStr);
            await conn.OpenAsync();

            using var cmd = new SqlCommand("GetPopularMovies", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            using var reader = await cmd.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                movies.Add(new PopularMovieDto
                {
                    Title = reader.GetString("Title"),
                    RentCount = reader.GetInt32("RentCount")
                });
            }

            return movies;
        }
        public async Task<decimal> GetRevenueByPeriodAsync(DateOnly startDate, DateOnly endDate)
        {
            var connStr = GetConnectionString();
            using var conn = new SqlConnection(connStr);
            await conn.OpenAsync();

            using var cmd = new SqlCommand("GetRevenueByPeriod", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add("@StartDate", SqlDbType.Date).Value = startDate;
            cmd.Parameters.Add("@EndDate", SqlDbType.Date).Value = endDate;

            var result = await cmd.ExecuteScalarAsync();
            return result switch
            {
                null or DBNull => 0m,
                decimal d => d,
                _ => Convert.ToDecimal(result)
            };
        }

        public async Task<List<GenreCostDto>> GetTotalCostByGenreAsync()
        {
            var connStr = GetConnectionString();
            var list = new List<GenreCostDto>();

            using var conn = new SqlConnection(connStr);
            await conn.OpenAsync();

            using var cmd = new SqlCommand("GetTotalCostByGenre", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            using var reader = await cmd.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                list.Add(new GenreCostDto
                {
                    Genre = reader.GetString("Genre"),
                    TotalCost = reader.GetDecimal("TotalCost")
                });
            }

            return list;
        }

        public async Task<List<MovieByActorDto>> GetMoviesByActorInitialsAsync(char startChar, char endChar)
        {
            var connStr = GetConnectionString();
            var list = new List<MovieByActorDto>();

            using var conn = new SqlConnection(connStr);
            await conn.OpenAsync();

            using var cmd = new SqlCommand("GetMoviesByActorInitials", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add("@StartChar", SqlDbType.NChar, 1).Value = startChar.ToString();
            cmd.Parameters.Add("@EndChar", SqlDbType.NChar, 1).Value = endChar.ToString();

            using var reader = await cmd.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                list.Add(new MovieByActorDto
                {
                    Title = reader.GetString("Title"),
                    ReleaseYear = reader.GetInt32("ReleaseYear")
                });
            }

            return list;
        }

        public async Task<List<MovieYearDto>> GetMoviesByYearAsync(int year)
        {
            var list = new List<MovieYearDto>();
            using var conn = new SqlConnection(GetConnectionString());
            await conn.OpenAsync();
            using var cmd = new SqlCommand("GetMoviesByYear", conn) { CommandType = CommandType.StoredProcedure };
            cmd.Parameters.Add("@Year", SqlDbType.Int).Value = year;
            using var reader = await cmd.ExecuteReaderAsync();
            while (await reader.ReadAsync())
                list.Add(new MovieYearDto
                {
                    Title = reader["Title"] as string ?? "",
                    ReleaseYear = reader["ReleaseYear"] as int? ?? 0
                });
            return list;
        }

        public async Task<List<MovieDirectorDto>> GetMoviesByDirectorAsync(int directorId)
        {
            var list = new List<MovieDirectorDto>();
            using var conn = new SqlConnection(GetConnectionString());
            await conn.OpenAsync();
            using var cmd = new SqlCommand("GetMoviesByDirector", conn) { CommandType = CommandType.StoredProcedure };
            cmd.Parameters.Add("@DirectorId", SqlDbType.Int).Value = directorId;
            using var reader = await cmd.ExecuteReaderAsync();
            while (await reader.ReadAsync())
                list.Add(new MovieDirectorDto
                {
                    Title = reader["Title"] as string ?? "",
                    ReleaseYear = reader["ReleaseYear"] as int? ?? 0,
                    Director = reader["Director"] as string ?? ""
                });
            return list;
        }

        public async Task<List<MovieGenreDto>> GetMoviesByGenreAsync(int genreId)
        {
            var list = new List<MovieGenreDto>();
            using var conn = new SqlConnection(GetConnectionString());
            await conn.OpenAsync();
            using var cmd = new SqlCommand("GetMoviesByGenre", conn) { CommandType = CommandType.StoredProcedure };
            cmd.Parameters.Add("@GenreId", SqlDbType.Int).Value = genreId;
            using var reader = await cmd.ExecuteReaderAsync();
            while (await reader.ReadAsync())
                list.Add(new MovieGenreDto
                {
                    Title = reader["Title"] as string ?? "",
                    ReleaseYear = reader["ReleaseYear"] as int? ?? 0,
                    Genre = reader["Genre"] as string ?? ""
                });
            return list;
        }

        public async Task<List<ClientRentalDto>> GetClientRentalsAsync(int clientId)
        {
            var list = new List<ClientRentalDto>();
            using var conn = new SqlConnection(GetConnectionString());
            await conn.OpenAsync();
            using var cmd = new SqlCommand("GetClientRentals", conn) { CommandType = CommandType.StoredProcedure };
            cmd.Parameters.Add("@ClientId", SqlDbType.Int).Value = clientId;
            using var reader = await cmd.ExecuteReaderAsync();
            while (await reader.ReadAsync())
                list.Add(new ClientRentalDto
                {
                    Title = reader["Title"] as string ?? "",
                    RentalDate = DateOnly.FromDateTime(reader["RentalDate"] as DateTime? ?? DateTime.Today)
                });
            return list;
        }

        public async Task IssueMovieAsync(int clientId, int movieId)
        {
            var connStr = GetConnectionString();
            using var conn = new SqlConnection(connStr);
            await conn.OpenAsync();

            using var cmd = new SqlCommand("IssueMovie", conn);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;
            cmd.Parameters.Add("@ClientId", System.Data.SqlDbType.Int).Value = clientId;
            cmd.Parameters.Add("@MovieId", System.Data.SqlDbType.Int).Value = movieId;

            await cmd.ExecuteNonQueryAsync();
        }
        public async Task<List<ActiveRentalDto>> GetActiveRentalsAsync()
        {
            var connStr = GetConnectionString();
            var rentals = new List<Rental>();

            using var conn = new SqlConnection(connStr);
            await conn.OpenAsync();

            using var cmd = new SqlCommand(@"
        SELECT r.Id, c.FullName, m.Title, r.RentalDate
        FROM Rentals r
        JOIN Clients c ON r.ClientId = c.Id
        JOIN Movies m ON r.MovieId = m.Id
        WHERE r.IsReturned = 0", conn);

            var list = new List<ActiveRentalDto>();
            using var reader = await cmd.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                list.Add(new ActiveRentalDto
                {
                    RentalId = reader.GetInt32("Id"),
                    ClientName = reader.GetString("FullName"),
                    MovieTitle = reader.GetString("Title"),
                    RentalDate = DateOnly.FromDateTime(reader.GetDateTime("RentalDate"))
                });
            }
            return list;
        }
        public async Task ReturnMovieAsync(int rentalId)
        {
            var connStr = GetConnectionString();
            using var conn = new SqlConnection(connStr);
            await conn.OpenAsync();

            using var cmd = new SqlCommand("ReturnMovie", conn);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;
            cmd.Parameters.Add("@RentalId", System.Data.SqlDbType.Int).Value = rentalId;

            await cmd.ExecuteNonQueryAsync();
        }

        public async Task<List<AvailableMovieDto>> GetAvailableMoviesAsync()
        {
            var connStr = GetConnectionString();
            var movies = new List<AvailableMovieDto>();

            using var conn = new SqlConnection(connStr);
            await conn.OpenAsync();

            using var cmd = new SqlCommand("GetAvailableMovies", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            using var reader = await cmd.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                movies.Add(new AvailableMovieDto
                {
                    Id = reader.GetInt32("Id"),
                    Title = reader.GetString("Title"),
                    ReleaseYear = reader.GetInt32("ReleaseYear"),
                    PricePerDay = reader.GetDecimal("PricePerDay"),
                    DirectorName = reader.IsDBNull("DirectorName") ? null : reader.GetString("DirectorName")
                });
            }

            return movies;
        }




    }
}
