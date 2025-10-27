
namespace ConsoleApp11;

internal class Movie : Base
{
    private int _idCounter = 0;
    public string Director {  get; set; }
    public Genre Genre {  get; set; }
    public int AgeLimit { get; set; }
    public Movie(string name, string director, Genre genre, int ageLimit) : base(name) 
    {
        Id = ++_idCounter;
        Director = director;
        Genre = genre;
        AgeLimit = ageLimit;
    }

    public override string ToString()
    {
        return base.ToString()+Director+Genre+AgeLimit;
    }

}
