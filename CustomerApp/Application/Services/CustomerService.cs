using AutoMapper;
using CustomerApp.Domain.Model;
using CustomerApp.Infrastructure;
using CustomerApp.Common;
using CustomerApp.Application.DTO;

namespace CustomerApp.Application.Services
{
    public class CustomerService: ICustomerService
    {
        private ICustomerRepositoryAsync _customerRepository;
        private IMapper _mapper;
        public CustomerService(ICustomerRepositoryAsync customerRepository, IMapper mapper)
        {
            _customerRepository = customerRepository;
            _mapper = mapper;
        }
        public async Task<Response<CustomerDTO>> AddCustomer(CreateCustomerRequest request)
        {
            if (string.IsNullOrEmpty(request.Name) || string.IsNullOrEmpty(request.Address) || request.Age <= 0)
            {
                return Response<CustomerDTO>.Fail("Invalid customer data");
            }
            var customer = _mapper.Map<Customer>(request);
            customer.Id = Guid.NewGuid();
            bool exists = await _customerRepository.ExistsAsync(customer.Id);
            if (exists)
            {
                return Response<CustomerDTO>.Fail("customer already exists");
            }
            Customer reqponse = await _customerRepository.AddAsync(customer);
            await _customerRepository.SaveChangesAsync();
            CustomerDTO customerDto = _mapper.Map<CustomerDTO>(reqponse);
            if (reqponse != null)
            {
                return Response<CustomerDTO>.Success(customerDto, "customer added");
            }
            return Response<CustomerDTO>.Fail("Failed to add customer");

        }

        public async Task<Response<CustomerDTO>> DeleteCustomer(Guid customerId)
        {
            var customer = await _customerRepository.GetByIdAsync(customerId);
            if (customer != null)
            {
                await _customerRepository.RenoveEntity(customer);
                await _customerRepository.SaveChangesAsync();
                var customerDto = _mapper.Map<CustomerDTO>(customer);
                return Response<CustomerDTO>.Success(customerDto, "Customer deleted");

            }
            return Response<CustomerDTO>.Fail("Customer not found");
        }

        public async Task<Response<IEnumerable<CustomerDTO>>> GetAllCustomers()
        {
            IEnumerable<Customer> customers = await _customerRepository.GetListAsync();

            

            IEnumerable<CustomerDTO> customersDto = _mapper.Map<IEnumerable<CustomerDTO>>(customers);
            //return new List<Response<CustomerDTO>> { customersDto };
            return Response<IEnumerable<CustomerDTO>>.Success(customersDto);
        }

        public async Task<Response<CustomerDTO>> GetCustomerById(Guid customerId)
        {
            var customer = await _customerRepository.GetByIdAsync(customerId);
            
            if (customer == null)
            {
                return Response<CustomerDTO>.Fail("Customer not found");
            }
            var customerDto = _mapper.Map<CustomerDTO>(customer);
            return Response<CustomerDTO>.Success(customerDto);
        }

        public async Task<Response<CustomerDTO>> UpdateCustomer(UpdateRequest request)
        {
            var entity = _customerRepository.GetByIdAsync(request.Id);
            if (entity == null)
            {
                return Response<CustomerDTO>.Fail("Customer not found");
            }
            Customer customer = _mapper.Map<Customer>(request);
            await _customerRepository.UpdateAsync(customer);
            await _customerRepository.SaveChangesAsync();
            var customerDto = _mapper.Map<CustomerDTO>(customer);
            return Response<CustomerDTO>.Success(customerDto, "Customer updated");
        }
    }
}
