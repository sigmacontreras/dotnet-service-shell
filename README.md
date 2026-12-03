# dotnet-service-shell

Shell of a .NET service. No operations are registered.

```
Program.cs                  composition root, reflection registration
Controllers/SampleController  HTTP edge
Services/SampleService      name to operation
Services/OperationBase      base type, parser injected
Services/Interfaces         IOperation, IInputParser
```

Add a class that extends `OperationBase`. `Program.cs` registers it. The route is `POST /api/sample/execute`.
