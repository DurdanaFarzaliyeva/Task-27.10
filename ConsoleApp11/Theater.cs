using System.Threading.Channels;

namespace ConsoleApp11;

internal class Theater : Base
{
    private int _idCounter = 0;
    private Movie[] _movies = new Movie[0];

    public Theater(string name) :base(name)
    {
        Id= ++_idCounter;
    }
    public void AddMovie(Movie movie)
    {
        foreach (var item in _movies) 
        { 
            if (item != null && item.Id == movie.Id) 
                return; }
        Array.Resize(ref _movies, _movies.Length + 1);
        _movies[^1] = movie;
        Console.WriteLine($"{ movie.Name} added");

    }
    public void ListAllMovies() 
    {
        if (_movies.Length == 0)
        {
            Console.WriteLine("There is no movie.");
            return;
        }
        else
        {
            Console.WriteLine($"{Name} Theteer:");
            foreach (var movie in _movies)
                Console.WriteLine(movie);
        }

    }
    public void RemoveMovie(Movie movie) 
    {
        int index = -1;
        for (int i = 0; i < _movies.Length; i++)
        {
            if (_movies[i].Id == movie.Id)
            {
                index = i;
                break;
            }
        }

        if (index == -1)
        {
            Console.WriteLine("Movie is not find");
            return;
        }

        for (int i = index; i < _movies.Length - 1; i++)
            _movies[i] = _movies[i + 1];

        Array.Resize(ref _movies, _movies.Length - 1);
        Console.WriteLine("Movie removeed");
    }
    }

