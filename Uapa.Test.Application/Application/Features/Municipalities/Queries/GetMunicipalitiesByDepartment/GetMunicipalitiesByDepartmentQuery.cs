using MediatR;
using Uapa.Test.Application.Application.Contracts;

namespace Uapa.Test.Application.Application.Features.Municipalities.Queries.GetMunicipalitiesByDepartment
{
    public class GetMunicipalitiesByDepartmentQuery : IRequest<PagedResponse<MunicipioDto>>
    {
        public int DepartamentoId { get; init; } = default!; 
        public int Page { get; init; } = 1;
        public int PageSize { get; init; } = 10;
        public string? Q { get; init; }
    }
}
