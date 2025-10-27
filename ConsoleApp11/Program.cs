using ConsoleApp11;
Theater[] theaters = new Theater[0];
Genre[] genres = new Genre[0];
Movie[] movies = new Movie[0];

restart:
Console.WriteLine("1. Create a new theater");
Console.WriteLine("2. Create a new genre");
Console.WriteLine("3. Create a new movie");
Console.WriteLine("4. Enter the tehater");
Console.WriteLine("5. Program is ending");
Console.Write("Input: ");

int input = int.Parse(Console.ReadLine());

Console.Clear();
switch (input)
{
    case 1:
        theaters = CreateTheater(theaters);
        goto restart;

    case 2:
        genres = CreateGenre(genres);
        goto restart;

    case 3:
        movies = CreateMovie(genres, movies);
        goto restart;

    case 4:
        EnterTheater(theaters, movies);
        goto restart;

    case 5:
        Console.WriteLine("Program is ending");
        return;

    default:
        Console.WriteLine("Enter correctly");
        goto restart;
}
static Theater[] CreateTheater(Theater[] theaters)
{
    Console.Write("Enter the name of the theater: ");
    string name = Console.ReadLine();
    Theater theater = new Theater(name);
    Array.Resize(ref theaters, theaters.Length + 1);
    theaters[^1] = theater;
    Console.WriteLine("Theater created");
    return theaters;
}
static Genre[] CreateGenre(Genre[] genres)
{
    Console.Write("Enter the name of the genre: ");
    string name = Console.ReadLine();
    Genre genre = new Genre(name);
    Array.Resize(ref genres, genres.Length + 1);
    genres[^1] = genre;
    Console.WriteLine("Genre created");
    return genres;
}

static Movie[] CreateMovie(Genre[] genres, Movie[] movies)
{
    Console.Write("Enter the name of the movie: ");
    string name = Console.ReadLine();
    Console.Write("Enter the name of the director: ");
    string director = Console.ReadLine();
    Console.WriteLine("Genres:");
    for (int i = 0; i < genres.Length; i++) Console.WriteLine($"{i + 1}. {genres[i].Name}");
    Console.Write("Choose the genre: ");
    int indexM = int.Parse(Console.ReadLine());
    Genre choosenMovie = genres[indexM-1];

    Console.Write("Age Limit(13,16,18): ");
    int ageLimit = int.Parse(Console.ReadLine());

    Movie movie = new Movie(name, director, choosenMovie, ageLimit);
    Array.Resize(ref movies, movies.Length + 1);
    movies[^1] = movie;
    Console.WriteLine("Movie created");
    return movies;
}

static void EnterTheater(Theater[] theaters, Movie[] movies)
{
    Console.WriteLine("Theaters:");
    for (int i = 0; i < theaters.Length; i++)
        Console.WriteLine($"{i + 1}. {theaters[i].Name}");

    Console.Write("Choose pls: ");
    int indexT = int.Parse(Console.ReadLine()) - 1;
    Theater choosenTheater = theaters[indexT];


theaterMenu:
    Console.WriteLine($"{choosenTheater.Name} Menu:");
    Console.WriteLine("1. Add movie");
    Console.WriteLine("2. Show movies");
    Console.WriteLine("3. Remove movie");
    Console.WriteLine("4. Exit");
    Console.Write("Input: ");
    int input = int.Parse(Console.ReadLine());


    switch (input)
    {
        case 1:
            if (movies.Length == 0)
            {
                Console.WriteLine("Create a movie FIRSTLY!");
                goto theaterMenu;
            }

            AddMovieToTheater(movies, choosenTheater);
            goto theaterMenu;

        case 2:
            choosenTheater.ListAllMovies();
            goto theaterMenu;

        case 3:
            Console.Write("Enter the ID of the movie you want to deletee: ");
            int id = int.Parse(Console.ReadLine());
            Movie choosenMovie=null;
            foreach (var item in movies)
            {
                if (item.Id == id) choosenMovie = item;
            }

            if (choosenMovie == null)
            {
                Console.WriteLine("Wrong");
                return;
            }

            choosenTheater.RemoveMovie(choosenMovie);
            goto theaterMenu;

        case 4:
            return;

        default:
            Console.WriteLine("Wrong!");
            goto theaterMenu;
    }

    static void AddMovieToTheater(Movie[] movies, Theater choosenTheater)
    {
        Console.WriteLine("Movies:");
        for (int i = 0; i < movies.Length; i++) Console.WriteLine($"{i + 1}. {movies[i].Name}");
        Console.Write("Choose the movie you want to add: ");
        int mIndex = int.Parse(Console.ReadLine()) - 1;
        choosenTheater.AddMovie(movies[mIndex]);
    }
   
}

