var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.UseStaticFiles();

app.MapGet("/config", () =>
{
    var rows = 14;
    var cols = 10;

    return Results.Json(
        new
        {
            rows,
            cols
        }
    );
});




app.Run();
