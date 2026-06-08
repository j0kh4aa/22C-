using _22C_.Models;
using _22C_.Contacts;

namespace _22C_.Services;

internal class MovieServices : IMovieServices
{
    private List<Movie> movies = new List<Movie>();

    public void Create(Movie movie)
    {
        this.movies.Add(movie);

    }

    public List<Movie> ReadAll()
    {
        return this.movies;
    }

    public Movie? GetMovieByTitle(string title)
    {
        return this.movies.FirstOrDefault(movies => movies.Title == title);
    }

    public Movie? GetMovieByDirector(string director)
    {
        return this.movies.FirstOrDefault(movies => movies.Director == director);
    }

    public bool Update(Guid id, MovieGenre newMovieGenre)
    {
        Movie? movie = movies.FirstOrDefault(movie => movie.Id == id);
        if (movie is null)
        {
            return false;

        }
        else
        {
            movie.Genre = newMovieGenre;
            return true;
        }
    }

    public bool Delete(Guid id)
    {
        Movie? movie = movies.FirstOrDefault(movie => movie.Id == id);
        if (movie is null)
        {
            return false;

        }
        else
        {
            movies.Remove(movie);
            return true;
        }
    }

    public bool DeleteByTitle(string title)
    {
        Movie? movie = movies.FirstOrDefault(movie => movie.Title == title);
        if (movie is null)
        {
            return false;
        }
        else
        {
            movies.Remove(movie);
            return true;
        }
    }


    public bool UpdateByDirector(string director)
    {
        Movie? movie = movies.FirstOrDefault(movie => movie.Director == director);
        if (movie is null)
        {
            return false;

        }
        else
        {
            movie.Director = director;
            return true;
        }
    }
}
