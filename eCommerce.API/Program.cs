using eCommerce.Core;
using eCommerce.Infrastructure;
using eCommerce.API.Middlewares;
using System.Text.Json.Serialization;
using eCommerce.Core.Mappers;
using Microsoft.Extensions.DependencyInjection;
var builder = WebApplication.CreateBuilder(args);

//Add Infra services 
builder.Services.AddInfrastructure();
builder.Services.AddCore();
builder.Services.AddAutoMapper(cfg => cfg.AddProfile<ApplicationUserMappingProfile>());
builder.Services.AddAutoMapper(cfg => cfg.AddProfile<RegisterRequestMappingProfile>());
//Add Controllers to the service collection 
builder.Services.AddControllers().AddJsonOptions(options =>
{
    options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
});

//Builder the web application
var app = builder.Build();

app.UseExceptionHandlingMiddleware();
    
   
//Routing
app.UseRouting();
app.MapControllers();


app.UseAuthentication();
app.UseAuthorization();




app.Run();
