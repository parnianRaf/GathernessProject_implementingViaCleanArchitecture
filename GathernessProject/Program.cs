using System.Text.Json.Serialization;
using Contracts;
using GathernessProject.CustomeMiddlewares;

var builder = WebApplication.CreateSlimBuilder(args);
// builder.Services.adde
// builder.Services.AddScoped<IUnitOfWorks , >()
// builder.Services.AddScoped(typeof(IBaseRepository<>) , typeof(BaseRe))
// builder.Services.AddDbContext<>(opt => opt.
// builder.Services.AddMediatR();

var app = builder.Build();

app.ExceptionHandlingCustomeMiddleware();
app.Run();
