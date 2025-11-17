using Application;
using Application.Common.Interfaces;
using Domain;
using LanguageExt;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Repositories;

public class DogRepository : IDogRepository, IDogQueries
{
    private readonly ApplicationDbContext _context;
    
    public DogRepository(ApplicationDbContext context,  ApplicationSettings settings)
    {
        var connectionString = settings.ConnectionStrings.DefaultConnection;
        
        _context = context;
    }
    
    public async Task<IReadOnlyList<Dog>> GetAllAsync(CancellationToken cancellationToken)
    {
        return await _context.Dogs
            .AsNoTracking()
            .ToListAsync(cancellationToken);
    }
    
    public async Task<Dog> AddAsync(Dog entity, CancellationToken cancellationToken)
    {
        await _context.Dogs.AddAsync(entity, cancellationToken); 
        await _context.SaveChangesAsync(cancellationToken);
        
        return entity;
    }
    
    public async Task<Option<Dog>> GetByNameAsync(string name, CancellationToken cancellationToken)
    {
        var entity = await _context.Dogs
            .AsNoTracking()
            .FirstOrDefaultAsync(e => e.Name.Equals(name), cancellationToken);

        return entity ?? Option<Dog>.None;
    }
    
    public async Task<IReadOnlyList<Dog>> GetPagedAsync(int pageNumber, int pageSize, CancellationToken cancellationToken)
    {
        var query = _context.Dogs.AsNoTracking();
        
        query = ApplyPagination(query, pageNumber, pageSize);
        
        return await query.ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<Dog>> GetSortedAsync(string attribute, string order,  CancellationToken cancellationToken)
    {
        var query = _context.Dogs.AsNoTracking();

        query = ApplySorting(query, attribute, order);

        return await query.ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<Dog>> GetSortedPagedAsync(string attribute, string order, int pageNumber, int pageSize,  CancellationToken cancellationToken)
    {
        var query = _context.Dogs.AsNoTracking();

        query = ApplySorting(query, attribute, order);
        query = ApplyPagination(query, pageNumber, pageSize);

        return await query.ToListAsync(cancellationToken);
    }

    private IQueryable<Dog> ApplySorting(IQueryable<Dog> query, string attribute, string order)
    {
        return attribute.ToLower() switch
        {
            "name" => order == "desc"
                ? query.OrderByDescending(x => x.Name)
                : query.OrderBy(x => x.Name),

            "color" => order == "desc"
                ? query.OrderByDescending(x => x.Color)
                : query.OrderBy(x => x.Color),

            "tail_length" => order == "desc"
                ? query.OrderByDescending(x => x.TailLength)
                : query.OrderBy(x => x.TailLength),

            "weight" => order == "desc"
                ? query.OrderByDescending(x => x.Weight)
                : query.OrderBy(x => x.Weight),

            _ => query
        };
    }

    private IQueryable<Dog> ApplyPagination(IQueryable<Dog> query, int pageNumber, int pageSize)
    {
        return query.Skip((pageNumber - 1) * pageSize)
            .Take(pageSize);
    }
}