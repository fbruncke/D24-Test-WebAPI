using D24_Test_WebAPI.Model;
using Microsoft.Extensions.Options;
using MongoDB.Driver;

namespace D24_Test_WebAPI.Repositories
{
    public interface ICustomerRepository
    {
        public Task Add(Customer std);
        public Task<Customer?> Get(int customerId);
        Task<List<Customer>> GetAll();
    }

    public class CustomerRepository : ICustomerRepository
    {
        private readonly IMongoCollection<Customer> _customers;

        public CustomerRepository(IOptions<D24RestDatabase> d24RestDatabase)
        {

            var mongoClient = new MongoClient(d24RestDatabase.Value.ConnectionString);

            var mongoDatabase = mongoClient.GetDatabase(d24RestDatabase.Value.DatabaseName);

            _customers = mongoDatabase.GetCollection<Customer>(d24RestDatabase.Value.CustomerCollectionName);
        }

        public async Task Add(Customer cust)
        {
            await _customers.InsertOneAsync(cust);
        }

        public async Task<Customer?> Get(int customerId)
        {
            return await _customers.Find<Customer>(ent => ent.CustId == customerId)
                                .SortByDescending(ent => ent.CustId)
                                .Limit(1)
                                .FirstOrDefaultAsync();
        }

        public async Task<List<Customer>> GetAll()
        {
            return await _customers.Find(cust => true).ToListAsync(); 
        }
    }
}
