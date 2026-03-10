using Microsoft.EntityFrameworkCore;
using MikePhones.Application.Interfaces.Repositories;
using MikePhones.Domain.Entities;
using MikePhones.Infrastructure.Data;

namespace MikePhones.Infrastructure.Repositories;

public class CustomerRepository(AppDbContext context) : ICustomerRepository
{
    public async Task<Customer?> GetByEmailAsync(string email, CancellationToken cancellationToken = default) =>
        await context.Customers.FirstOrDefaultAsync(x => x.Email == email, cancellationToken);

    public async Task AddAsync(Customer customer, CancellationToken cancellationToken = default)
    {
        await context.Customers.AddAsync(customer, cancellationToken);
        await context.SaveChangesAsync(cancellationToken);
    }

    public async Task UpdateAsync(Customer customer, CancellationToken cancellationToken = default)
    {
        context.Customers.Update(customer);
        await context.SaveChangesAsync(cancellationToken);
    }
}
