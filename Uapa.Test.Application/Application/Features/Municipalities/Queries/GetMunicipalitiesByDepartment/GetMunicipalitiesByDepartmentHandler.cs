using MediatR;
using Uapa.Test.Application.Application.Contracts;
using Uapa.Test.Application.Application.Interfaces;

namespace Uapa.Test.Application.Application.Features.Municipalities.Queries.GetMunicipalitiesByDepartment
{
    public class GetMunicipalitiesByDepartmentHandler : IRequestHandler<GetMunicipalitiesByDepartmentQuery, PagedResponse<MunicipioDto>>
    {
        private readonly ILugarReadRepository _lugarRepository;

        public GetMunicipalitiesByDepartmentHandler(ILugarReadRepository lugarRepository)
        {
            _lugarRepository = lugarRepository ?? throw new ArgumentNullException(nameof(lugarRepository));
        }

        public async Task<PagedResponse<MunicipioDto>> Handle(GetMunicipalitiesByDepartmentQuery request, CancellationToken cancellationToken)
        {
            var page = request.Page < 1 ? 1 : request.Page;
            
            var size = request.PageSize < 1 ? 10 : request.PageSize;

            var items = await _lugarRepository.GetMunicipiosByDepartamentoAsync(request.DepartamentoId, page, size, request.Q, cancellationToken);

            return items;
        }
    }
}
