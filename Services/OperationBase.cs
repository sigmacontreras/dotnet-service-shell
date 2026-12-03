using ServiceShell.Services.Interfaces;

namespace ServiceShell.Services
{
    public abstract class OperationBase : IOperation
    {
        protected IInputParser InputParser { get; }

        public abstract string Name { get; }

        public abstract string Execute(string input);

        protected OperationBase(IInputParser inputParser)
        {
            InputParser = inputParser ?? throw new ArgumentNullException(nameof(inputParser));
        }
    }
}
