using Application;
using Domain.Accounts.ValueObjects;
using Infrustructure.Persistance;
using Presentation.Htp;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

var systemPassword = new PinCode("1234");

builder.Services
    .AddInfrastructurePersistence(systemPassword)
    .AddPresentation()
    .AddApplication(systemPassword);

builder.Services.AddSwaggerGen().AddEndpointsApiExplorer();

WebApplication app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

app.MapControllers();

app.Run();