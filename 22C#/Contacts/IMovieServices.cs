using _22C_.Models;

namespace _22C_.Contacts;

interface IMovieServices
{
    public void Create(Movie movie);

    public List<Movie> ReadAll();

    public Movie? GetMovieByTitle(string title);

    public Movie? GetMovieByDirector(string director);

    public bool Update(Guid id, MovieGenre newMovieGenre);

    public bool Delete(Guid id);

    public bool DeleteByTitle(string title);

    public bool UpdateByDirector(string director);

}
