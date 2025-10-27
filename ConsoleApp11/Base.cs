namespace ConsoleApp11;

internal abstract class Base
{
    public int Id {  get; protected set; }
    public string Name {  get; protected set; }
    protected Base(string name)
    {
        Name = name;
    }


}
