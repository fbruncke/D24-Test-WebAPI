

using D24_Test_WebAPI.Endpoints;
using D24_Test_WebAPI.Model;
using D24_Test_WebAPI.Repositories;
using System;

namespace D24_Test_WebAPI
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddAuthorization();

            // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
            builder.Services.AddOpenApi();

            builder.Services.Configure<D24RestDatabase>(
            builder.Configuration.GetSection("D24RestDatabaseSettings"));

            builder.Services.AddSingleton<ICustomerRepository, CustomerRepository>();

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();

                app.UseSwaggerUI(options =>
                {
                    options.SwaggerEndpoint("/openapi/v1.json", app.Environment.ApplicationName);
                });

            }

            app.UseAuthorization();

            List<string> summaries = new(new[]
            {
                "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
            });

            app.MapGet("/weatherforecasts", (HttpContext httpContext) =>
            {
                var forecast = Enumerable.Range(1, 5).Select(index =>
                    new WeatherForecast
                    {
                        Date = DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
                        TemperatureC = Random.Shared.Next(-20, 55),
                        Summary = summaries[Random.Shared.Next(summaries.Count)]
                    })
                    .ToArray();
                return forecast;
            })
            .WithName("GetWeatherForecasts");

            app.MapPost("/weatherforecast", (string summary) =>
            {
                //payload validation
                summaries.Insert(0, summary);

                return Results.Created();

            })
            .WithName("PostWeatherForecast");


            app.MapGet("/weatherforecast/{index}", (int index) => {
                //validate index
                return Results.Ok(new WeatherForecast
                {
                    Date = DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
                    TemperatureC = Random.Shared.Next(-20, 55),
                    Summary = summaries[index]
                });
            })
            .WithName("GetWeatherForecast");


            app.MapCustomerEndpoint();  //Use a more clean physical architecture by utilizing an extensionmetode



            app.Run();
        }
    }
}
