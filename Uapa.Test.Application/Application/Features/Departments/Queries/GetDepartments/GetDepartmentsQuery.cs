using MediatR;
using Uapa.Test.Application.Application.Contracts;

namespace Uapa.Test.Application.Application.Features.Departments.Queries.GetDepartments
{
    public class GetDepartmentsQuery : IRequest<List<DepartamentoDto>>
    {
        public int DomainId { get; init; } = 1;
    }
}
