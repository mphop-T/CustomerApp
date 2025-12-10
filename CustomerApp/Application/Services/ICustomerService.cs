using CustomerApp.Common;
using CustomerApp.Application.DTO;

namespace CustomerApp.Application.Services
{
    public interface ICustomerService
    {
        Task<Response<CustomerDTO>> AddCustomer(CreateCustomerRequest request);
        Task<Response<CustomerDTO>> UpdateCustomer(UpdateRequest request);
        Task<Response<CustomerDTO>> DeleteCustomer(Guid customerId);
        Task<Response<IEnumerable<CustomerDTO>>> GetAllCustomers();
        Task<Response<CustomerDTO>> GetCustomerById(Guid customerId);
    }
}
