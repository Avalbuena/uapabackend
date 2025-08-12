using Microsoft.EntityFrameworkCore;
using Uapa.Test.Application.Application.Contracts;
using Uapa.Test.Application.Application.Interfaces;
using Uapa.Test.Infrastructure.Persistence.Context;

namespace Uapa.Test.Infrastructure.Repositories
{
    public class LugarReadRepository : ILugarReadRepository
    {
        private readonly AppDbContext _context;

        public LugarReadRepository(AppDbContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        public async Task<IReadOnlyList<DepartamentoDto>> GetDepartamentosAsync(int domainId, CancellationToken ct = default)
        {
            return await _context.Places
                .AsNoTracking()
                .Where(p => p.IsActive && p.ParentPlaceId == null && p.PlaceTypeDomainId == domainId)
                .OrderBy(p => p.Code)
                .Select(p => new DepartamentoDto
                            {
                                Id = p.Id,
                                Codigo = p.Code,
                                Nombre = p.Description
                            })
                .ToListAsync(ct);
        }

        public async Task<PagedResponse<MunicipioDto>> GetMunicipiosByDepartamentoAsync(int departamentoId, int page, int pageSize, string? q, CancellationToken ct = default)
        {
            if (page < 1) page = 1;
            if (pageSize < 1) pageSize = 10;

            
            var domMunId = await _context.Domains
                .AsNoTracking()
                .Where(d => d.Abbreviation == "MUN" && d.IsActive)
                .Select(d => d.Id)
                .SingleAsync(ct);

            var query = _context.Places.AsNoTracking()
                .Where(p => p.IsActive
                            && p.PlaceTypeDomainId == domMunId     
                            && p.ParentPlaceId == departamentoId);

            if (!string.IsNullOrWhiteSpace(q))
            {
                var like = $"%{q.Trim()}%";
                query = query.Where(p => EF.Functions.Like(p.Description, like));
            }

            var total = await query.CountAsync(ct);

            var items = await query
                .OrderBy(p => p.Code) 
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(p => new MunicipioDto
                {
                    Id = p.Id,
                    Codigo = p.Code,
                    Nombre = p.Description,
                    DepartamentoId = departamentoId
                })
                .ToListAsync(ct);

            return new PagedResponse<MunicipioDto>
            {
                Total = total,
                Items = items,
                Page = page,
                PageSize = pageSize
            };
        }
    }
}
