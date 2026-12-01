using System.Security.Cryptography.X509Certificates;

MovieLibrary lib = new MovieLibrary();
lib.Add(new Movie("Leo", 150m));
lib.Add(new Movie("Beast", 180m));
lib.Add(new Movie("Master", 250m));
lib.Add(new Movie("Kaithi", 120m));

// Predict each result first, then print it:
// CheaperThan(160m), TotalPrice(), MostExpensive()

foreach (Movie m in lib.CheaperThan(160m))
{
    Console.WriteLine(m.Title);
}

Movie? top = lib.MostExpensive();
if (top != null)
{
    Console.WriteLine($"Most expensive: {top.Title} Rs {top.Price}");
}
else
{
    Console.WriteLine("No movies");
}

MovieLibrary empty = new MovieLibrary();
// Predict: MostExpensive() on the empty
Movie? none = empty.MostExpensive();
Console.WriteLine(none == null ? "No movies" : none.Title);

class Movie
{
    public string Title { get; set; }
    private decimal _price;

    public decimal Price
    {
        get { return _price; }
        set
        {
            if (value < 0)
            {
                throw new ArgumentException("Price can't be negative");
            }
            _price = value;
        }
    }

    public Movie(string title, decimal price)
    {
        Title = title;
        Price = price;
    }
}

class MovieLibrary
{
    private List<Movie> _movies = new List<Movie>();

    public bool Add(Movie movie)
    {
        foreach (Movie m in _movies)
        {
            if (m.Title == movie.Title)
            {
                return false;
            }
        }
        _movies.Add(movie);
        return true;
    }

    public List<Movie> CheaperThan(decimal max)
    {
        List<Movie> Mov = _movies.Where(m => m.Price < max).ToList();
        return Mov;
    }

    public decimal TotalPrice()
    {
        decimal total = _movies.Sum(m => m.Price);
        return total;
    }
    
    public Movie? MostExpensive()
    {
        Movie Mov = _movies.OrderByDescending(m=>m.Price).FirstOrDefault();
        return Mov;
    }

}