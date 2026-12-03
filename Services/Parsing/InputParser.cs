using ServiceShell.Services.Interfaces;

namespace ServiceShell.Services.Parsing
{
    public class InputParser : IInputParser
    {
        public string Parse(string input)
        {
            return input ?? string.Empty;
        }
    }
}
