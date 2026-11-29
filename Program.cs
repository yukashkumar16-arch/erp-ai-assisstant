
MovieLibrary library = new MovieLibrary();
library.Add(new Movie("Leo", 150m));
library.Add(new Movie("Beast", 180m));
library.Add(new Movie("Master", 250m));

Theatre theatre = new Theatre("PVR", 10);
BookingDesk desk = new BookingDesk(library, theatre);

Console.WriteLine(desk.Book("Leo", 2, 25));
Console.WriteLine(desk.Book("Kaithi", 1, 25));
Console.WriteLine(desk.Book("Beast", 3, 11));
Console.WriteLine(desk.Book("Master", 0, 30));
Console.WriteLine(desk.Book("Master", 1, 121));
Console.WriteLine(desk.Book("Master", 1, 60));
Console.WriteLine(desk.Book("Leo", 5, 30));
Console.WriteLine(desk.Book("Leo", 4, 30));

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

    public int Count
    {
        get { return _movies.Count; }
    }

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

    public Movie? Find(string title)
    {
        foreach (Movie m in _movies)
        {
            if (m.Title == title)
            {
                return m;
            }
        }
        return null;
    }

    public bool Remove(string title)
    {
        Movie? movie = Find(title);
        if (movie == null)
        {
            return false;
        }
        _movies.Remove(movie);
        return true;
    }
}

class Theatre
{
    public string Name { get; }
    private int _seats;

    public int SeatsLeft
    {
        get { return _seats; }
    }

    public Theatre(string name, int seats)
    {
        Name = name;
        _seats = seats;
    }

    public bool BookSeats(int count)
    {
        if (count <= 0 || count > _seats)
        {
            return false;
        }
        _seats = _seats - count;
        return true;
    }
}


class BookingDesk
{
    private MovieLibrary _movielibrary;

    private Theatre _theatre;

    

    public BookingDesk(MovieLibrary movlib,Theatre Theatre)
    {
        _movielibrary = movlib;
        _theatre = Theatre;
    }
    private decimal Bookingrate(int age)
    {
        if(age < 12)
        {
            return 0.5m;
        }
        else if(age >= 60)
        {
            return 0.2m;
        }
        else
        {
            return 0m;
        }

    }

    private decimal CalculateBill(decimal price,int tickets,decimal rate)
    {
        decimal subtotal = price * tickets;
        decimal Newtotal = subtotal - subtotal * rate;
        decimal gst = Newtotal * 18 / 100;
        decimal total = Newtotal + gst;

        return Math.Round(total,2);
    }

    public string Book(string title,int tickets,int age)
    {
        
        Movie? m = _movielibrary.Find(title);

        if(m == null)
        {
            return "Movie not found";
        }
        
        if(tickets < 1 || tickets > 10)
        {
            return "Invalid ticket";
        }

        if(age < 0 || age > 120)
        {
            return "Invalid age";
        }

        decimal rate = Bookingrate(age);
        decimal total = CalculateBill(m.Price,tickets,rate);

        if(!_theatre.BookSeats(tickets))
        {
             return "Tickets not available";
        }
        else
        {
            
                return $"Booked : {m.Title} x {tickets} = Rs {total:F2}, Seats Left {_theatre.SeatsLeft}";
       
        }

        return "Check Pass";
    }

}