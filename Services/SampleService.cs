using ServiceShell.Services.Interfaces;

namespace ServiceShell.Services
{
    public class SampleService
    {
        private readonly Dictionary<string, IOperation> _operations;

        public SampleService(IEnumerable<IOperation> operations)
        {
            _operations = operations.ToDictionary(op => op.Name, StringComparer.OrdinalIgnoreCase);
        }

        public string Execute(string operationName, string input)
        {
            if (!_operations.ContainsKey(operationName))
                throw new InvalidOperationException($"Operation '{operationName}' not supported.");

            return _operations[operationName].Execute(input);
        }
    }
}
