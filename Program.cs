using ServiceShell.Services;
using ServiceShell.Services.Interfaces;
using ServiceShell.Services.Parsing;

var builder = WebApplication.CreateBuilder(args);

builder.WebHost.ConfigureKestrel(options =>
{
    options.ListenAnyIP(4201);
});

builder.Services.AddSingleton<IInputParser, InputParser>();

var operationTypes = typeof(OperationBase).Assembly.GetTypes()
    .Where(t => typeof(IOperation).IsAssignableFrom(t) && !t.IsAbstract && t != typeof(OperationBase));

foreach (var type in operationTypes)
{
    builder.Services.AddSingleton(typeof(IOperation), type);
}

builder.Services.AddSingleton<SampleService>(sp =>
{
    var operations = sp.GetServices<IOperation>();
    return new SampleService(operations);
});

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.MapControllers();

app.Run();
