using D24_Test_WebAPI.Model;

namespace D24_Test_WebAPI.Endpoints.DTO
{
    public class CustomerDTO
    {
        public int CustId { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }

        public CustomerDTO() { }
        public CustomerDTO(Customer cust)        
        {
            CustId = cust.CustId;
            Name = cust.Name;
            Email = cust.Email;

        }
    }
}
