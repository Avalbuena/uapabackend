using MediatR;
using Uapa.Test.Application.Application.Contracts;
using Uapa.Test.Application.Application.Interfaces;

namespace Uapa.Test.Application.Application.Features.Departments.Queries.GetDepartments
{
    public class GetDepartmentsQueryHandler : IRequestHandler<GetDepartmentsQuery, List<DepartamentoDto>>
    {

        private readonly ILugarReadRepository _lugarRepository;

        public GetDepartmentsQueryHandler(ILugarReadRepository lugarRepository)
        {
            _lugarRepository = lugarRepository ?? throw new ArgumentNullException(nameof(lugarRepository));
        }

        public async Task<List<DepartamentoDto>> Handle(GetDepartmentsQuery request, CancellationToken cancellationToken)
        {
            var items = await _lugarRepository.GetDepartamentosAsync(request.DomainId, cancellationToken);

            return items?.ToList() ?? new List<DepartamentoDto>(0);
        }
    }
}
