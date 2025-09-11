using TaskManager.Application;
using TaskManager.Infrastructure;
using TaskManager.Web.Middlewares;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddSwaggerGen();

builder.Services
    .AddApplication()
    .AddInfrastructure(builder.Configuration);

builder.Services.AddProblemDetails();

builder.Services
    .AddTransient<ExceptionHandlingMiddleware>()
    .AddTransient<RequestLoggingMiddleware>();

var app = builder.Build();

app.UseMiddleware<RequestLoggingMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
else
{
    app.UseHttpsRedirection();
    app.UseHsts();
}

app.UseMiddleware<ExceptionHandlingMiddleware>();
app.MapControllers();

await app.Services.SetUpInfrastructure(app.Environment.IsDevelopment());

app.Run();
