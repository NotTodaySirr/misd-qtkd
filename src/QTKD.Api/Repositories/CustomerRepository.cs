using Microsoft.EntityFrameworkCore;
using QTKD.Api.Data;
using QTKD.Api.Entities;

namespace QTKD.Api.Repositories;

public sealed class CustomerRepository(QtkdDbContext dbContext) : ICustomerRepository
{
    public async Task<IReadOnlyList<Customer>> GetAllAsync(CancellationToken ct = default)
    {
        return await dbContext.Customers
            .AsNoTracking()
            .OrderBy(c => c.CustomerCode)
            .ToListAsync(ct);
    }

    public Task<Customer?> GetByIdAsync(Guid id, CancellationToken ct = default) =>
        dbContext.Customers.AsNoTracking().SingleOrDefaultAsync(c => c.Id == id, ct);

    public Task<Customer?> GetForUpdateAsync(Guid id, CancellationToken ct = default) =>
        dbContext.Customers.SingleOrDefaultAsync(c => c.Id == id, ct);

    public async Task<Customer?> GetForContractAsync(Guid id, CancellationToken ct = default)
    {
        // Keep the customer's status stable until the caller's contract transaction commits.
        var customers = await dbContext.Customers
            .FromSql($"""SELECT * FROM "Customers" WHERE "Id" = {id} FOR SHARE""")
            .ToListAsync(ct);
        return customers.SingleOrDefault();
    }

    public async Task AddAsync(Customer customer, CancellationToken ct = default)
    {
        dbContext.Customers.Add(customer);
        await SaveChangesAsync(ct);
    }

    public async Task SaveChangesAsync(CancellationToken ct = default) =>
        await dbContext.SaveChangesAsync(ct);
}
