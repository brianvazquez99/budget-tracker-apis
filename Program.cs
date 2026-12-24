using budget_tracker;
using budget_tracker.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddControllers();
builder.Services.AddScoped<DbService>();
builder.Services.AddScoped<HouseHoldService>();
builder.Services.AddScoped<CategoryService>();
builder.Services.AddScoped<BudgetService>();
builder.Services.AddScoped<ExpenseService>();
builder.Services.AddScoped<DatabaseInitializer>();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var databaseInitializer = scope.ServiceProvider
        .GetRequiredService<DatabaseInitializer>();

    await databaseInitializer.InitializeAsync();
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwaggerUI(options =>
    {
          options.SwaggerEndpoint(
            "/openapi/v1.json",
            "Budget Tracker API v1");
    });
}

app.MapControllers();

app.UseHttpsRedirection();



app.Run();
