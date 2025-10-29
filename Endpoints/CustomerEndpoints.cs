using D24_Test_WebAPI.Endpoints.DTO;
using D24_Test_WebAPI.Model;
using D24_Test_WebAPI.Repositories;

namespace D24_Test_WebAPI.Endpoints
{
    public static class CustomerEndpoints
    {

        public static IEndpointRouteBuilder MapCustomerEndpoint(this IEndpointRouteBuilder appCustomer)
        {

            //appCustomer.MapGroup("/customer");

            appCustomer.MapGet("/customer/{id}", async (int id, ICustomerRepository customerRepository) =>
            {
                //tbd Validate argument "id"

                var cust = await customerRepository.Get(id);

                //do not use hardcoded data, use the DB
                //var cust = new Customer
                //{
                //    CustId = id,
                //    Name = "Lars von der Humburg",
                //    Email = "lars@lars.dk",
                //    Rating = 5
                //};
                return Results.Ok(new CustomerDTO(cust));
            })
            .WithName("GetCustomer");

            appCustomer.MapPost("/Customer", async (CustomerDTO cust, ICustomerRepository customerRepository) =>
            {
                //tbd Validate argument Customer

                await customerRepository.Add(new Customer(cust));

                return Results.Created();

            })
            .WithName("PostCustomer");

            return appCustomer;
        }

    }
}
