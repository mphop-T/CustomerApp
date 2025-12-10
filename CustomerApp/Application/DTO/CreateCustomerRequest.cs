namespace CustomerApp.Application.DTO
{
    public class CreateCustomerRequest
    {
        public required string Name { get; set; }
        public required string Address { get; set; }
        public required int Age { get; set; }
    }
}
