using Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Infrastructure.Persistence;

public class ApplicationDbContextInitialiser(
    ILogger<ApplicationDbContextInitialiser> logger,
    ApplicationDbContext dbContext)
{
    public async Task InitialiseAsync()
    {
        try
        {
            await dbContext.Database.MigrateAsync();
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "An error occurred while initialising the database.");
            throw;
        }
    }

    public async Task SeedAsync()
    {
        try
        {
            if (!await dbContext.Dogs.AnyAsync())
            {
                dbContext.Dogs.AddRange(
                    Dog.New(Guid.NewGuid(), "Neo", "red & amber", 22, 32),
                    Dog.New(Guid.NewGuid(), "Jessy", "black & white", 7, 14));

                await dbContext.SaveChangesAsync();
            }
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "An error occurred while seeding the database.");
            throw;
        }
    }
}