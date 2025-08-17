var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

// Simple endpoint
app.MapGet("/add/{a}/{b}", (int a, int b) => a + b);

// Intentional bad code (AI should flag this)
app.MapGet("/bad", () =>
{
    var numbers = Enumerable.Range(1, 100).ToList();
    // inefficient double ToList
    var result = numbers.Where(x => x > 10).ToList().Where(x => x % 2 == 0).ToList();
    return result;
});

app.Run();
