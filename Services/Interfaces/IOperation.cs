namespace ServiceShell.Services.Interfaces
{
    public interface IOperation
    {
        string Name { get; }

        string Execute(string input);
    }
}
