using System.Text.Json.Serialization;
using Contracts;
using Gatherness_Reppoository;
using Gatherness_Service;
using GathernessProject.CustomeMiddlewares;

var builder = WebApplication.CreateSlimBuilder(args);

builder.Services.ConfigurePersistanceServices(builder.Configuration);
builder.Services.ConfigureAppLayer();

var app = builder.Build();
app.UseSwagger();
app.UseSwaggerUI();
app.ExceptionHandlingCustomeMiddleware();
app.Run();
