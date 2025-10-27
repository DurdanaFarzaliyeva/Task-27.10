namespace ConsoleApp11;

internal class Genre : Base
{
    private int _idCounter = 0;

    public Genre(string name) : base(name)
    {
        Id = ++_idCounter;
    }
    public override string ToString()
    {
        return base.ToString();
    }
   
}
    
