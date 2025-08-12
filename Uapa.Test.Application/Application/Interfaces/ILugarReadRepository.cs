using Uapa.Test.Application.Application.Contracts;

namespace Uapa.Test.Application.Application.Interfaces
{
    public interface ILugarReadRepository
    {
        /// <summary>
        /// Metodo para consultar departamentos
        /// </summary>
        /// <param name="domainId"></param>
        /// <param name="ct"></param>
        /// <returns></returns>
        Task<IReadOnlyList<DepartamentoDto>> GetDepartamentosAsync(int domainId, CancellationToken ct = default);



        /// <summary>
        /// Metodo para consultar municipios por departamento
        /// </summary>
        /// <param name="departamentoId"></param>
        /// <param name="page"></param>
        /// <param name="pageSize"></param>
        /// <param name="q"></param>
        /// <param name="ct"></param>
        /// <returns></returns>
        Task<PagedResponse<MunicipioDto>> GetMunicipiosByDepartamentoAsync(int departamentoId, int page, int pageSize, string? q, CancellationToken ct = default);
    }
}
