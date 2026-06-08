

namespace _22C_.Models;
public enum MovieGenre
{
    None,
    Drama,
    SciFi,
    Horror,
    //...
}
internal class Movie
{
    private int releaseYear;

    public Guid Id { get; set; }

    private string title;
    public string Title { get => title; set { if (string.IsNullOrWhiteSpace(value
        )) 
            { 
                throw new ArgumentNullException(nameof(value));
            }
            this.Title = value; } }

    private string director;
    public string Director
    {
        get => director; set
        {
            if (string.IsNullOrWhiteSpace(value
                ))
            {
                throw new ArgumentNullException(nameof(value));
            } this.director = value;
        }
    }


    public int RealeseYear
    {
        get => releaseYear;
        set
        {
            if (value < 1900 || value > DateTime.Now.Year
                )
            {
                throw new ArgumentOutOfRangeException("Release yer wrong");
            }
        }
    }
//1890-2026

public MovieGenre Genre { get; set; }

    public Movie() { }
    public Movie(string title, string director, int realeseYear, MovieGenre movieGenre)
    {
        this.Id = Guid.NewGuid();
        this.Title = title;
        this.Director = director;
        this.RealeseYear = realeseYear;
        this.Genre = movieGenre;

    }

}

