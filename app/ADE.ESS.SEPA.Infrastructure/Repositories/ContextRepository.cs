using ADE.ESS.SEPA.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace ADE.ESS.SEPA.Infrastructure.DBRepositories;

public abstract class ContextRepository(IDbContextFactory<EssSepaDbContext> contextFactory)
{
    protected async Task<T> RunAsync<T>(Func<EssSepaDbContext, Task<T>> work)
    {
        await using var context = await contextFactory.CreateDbContextAsync();
        return await work(context);
    }

    protected async Task RunAsync(Func<EssSepaDbContext, Task> work)
    {
        await using var context = await contextFactory.CreateDbContextAsync();
        await work(context);
    }
}
