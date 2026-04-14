using PangileCommerce.DataAccessLayer;
using PangileCommerce.BusinessLogicLayer;
using eCommerce.ProductsMicroService.API.Middleware;
using ProductsMicroService.API.APIEndpoints;

var builder = WebApplication.CreateBuilder(args);

//Add BAL and DAL services.
builder.Services.AddDataAccessLayer(builder.Configuration);
builder.Services.AddBusinessLogicLayer();

builder.Services.AddControllers();

//add model binder to read values from JSOM to enum
builder.Services.ConfigureHttpJsonOptions(options=> { options.SerializerOptions.Converters.Add(new System.Text.Json.Serialization.JsonStringEnumConverter()); });

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

app.UseExceptionHandlingMiddleware();

app.UseRouting();

app.UseSwagger();
app.UseSwaggerUI();

//Auth
app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();
app.MapProductAPIEndpoints();

app.Run();
