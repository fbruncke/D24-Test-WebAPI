using D24_Test_WebAPI.Endpoints.DTO;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace D24_Test_WebAPI.Model
{
    public class Customer
    {
        public Customer() { }

        public Customer(CustomerDTO customerDTO)
        {
            this.CustId = customerDTO.CustId;
            this.Email = customerDTO.Email;
            this.Name = customerDTO.Name;
            this.Rating = 0;
        }

        [BsonId]                                    //this is the documents primary key
        [BsonRepresentation(BsonType.ObjectId)]     //let mongo handle the conversion from string to a "guid" objectID
        public string? Id { get; set; }

        public int CustId { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public int Rating { get; set; }
    }
}

