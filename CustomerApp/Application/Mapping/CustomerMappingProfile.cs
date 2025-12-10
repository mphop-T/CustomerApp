using AutoMapper;
using CustomerApp.Domain.Model;
using CustomerApp.Application.DTO;
namespace CustomerApp.Application.Mapping;

public class CustomerMappingProfile: Profile
{
    public CustomerMappingProfile()
    {
        CreateMap<CreateCustomerRequest, Customer>();
        CreateMap<Customer, CreateCustomerRequest>();
        CreateMap<Customer, CustomerDTO>();
        CreateMap<CustomerDTO, Customer>();
        CreateMap<Customer, UpdateRequest>();
        CreateMap<UpdateRequest, Customer>();
    }
}
