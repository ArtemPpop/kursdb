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
        private string GetConnectionString()
        {
            var config = new ConfigurationBuilder()
                .SetBasePath(AppDomain.CurrentDomain.BaseDirectory)
                .AddJsonFile("appsettings.json")
                .Build();

            return config.GetConnectionString("DBConnection")
                   ?? throw new InvalidOperationException("Строка подключения 'DBConnection' не найдена в appsettings.json.");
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
            using var context = new KursdbContext(); // имя твоего DbContext
            return await context.Movies
                .Include(m => m.Director)      // если есть связь
                .ToListAsync();
        }

        public async Task SaveMovieAsync(Movie movie)
        {
            using var context = new KursdbContext();

            if (movie.Id == 0)
            {
                // Добавление
                context.Movies.Add(movie);
            }
            else
            {
                // Обновление
                context.Movies.Update(movie);
                // Обновляем связи многие-ко-многим вручную
                context.ChangeTracker.Clear(); // или лучше использовать явное управление связями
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

    }
}
