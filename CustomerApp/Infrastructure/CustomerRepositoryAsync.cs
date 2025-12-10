using AutoMapper;
using CustomerApp.Domain.Model;
using Microsoft.EntityFrameworkCore;

namespace CustomerApp.Infrastructure;

public class CustomerRepositoryAsync: ICustomerRepositoryAsync
{
    private readonly ApplicationDbContext _dbContext;
    private readonly IMapper _mapper;
   
    public CustomerRepositoryAsync(ApplicationDbContext dbContext, IMapper mapper)
    {
        _dbContext = dbContext;
        _mapper = mapper;
    }

    public async Task<Customer> AddAsync(Customer entity)
    {
        _ = await _dbContext.Set<Customer>().AddAsync(entity);
        return entity;
    }

    public async Task<IEnumerable<Customer>> GetListAsync(CancellationToken cancellationToken = default)
    {
        var customers = await _dbContext.Set<Customer>().ToListAsync(cancellationToken);
        return customers;
    }

    public async Task Remove(Guid id)
    {
        Customer? entity = await _dbContext.Set<Customer>().FindAsync(id);
        if (entity != null)
        {
            _ = _dbContext.Set<Customer>().Remove(entity);
        }
        else
        {
            throw new KeyNotFoundException($"Customer with id {id} not found.");
        }
        return;
    }

    public Task RenoveEntity(Customer entity)
    {
        _ = _dbContext.Set<Customer>().Remove(entity);
        return Task.CompletedTask;
    }

    public async Task UpdateAsync(Customer entity)
    {
        _ = _dbContext.Set<Customer>().Update(entity);
        await Task.CompletedTask;
    }
    public async Task SaveChangesAsync()
    {
        _ = await _dbContext.SaveChangesAsync();
    }

    public async Task<Customer?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        Customer? customer = await _dbContext.Set<Customer>().FindAsync(new object?[] { id }, cancellationToken);
        return customer;
    }

    public async Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default)
    {
        bool exists = await _dbContext.Set<Customer>().AnyAsync(c => c.Id == id, cancellationToken);
        return exists;
    }
}

