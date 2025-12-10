namespace CustomerApp.Application.DTO
{
    public class UpdateRequest
    {
        public required Guid Id { get; set; }
        public required string Name { get; set; }
        public required string Address { get; set; }
        public required int Age { get; set; }
    }
}
