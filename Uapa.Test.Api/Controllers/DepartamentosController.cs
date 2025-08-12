using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Uapa.Test.Application.Application.Contracts;
using Uapa.Test.Application.Application.Features.Departments.Queries.GetDepartments;

namespace Uapa.Test.Api.Controllers
{
    [Route("api/departamentos")]
    [ApiController]
    public class DepartamentosController : ControllerBase
    {
        #region Properties
        private readonly IMediator _mediator;
        #endregion

        #region Constructors
        public DepartamentosController(IMediator mediator) => _mediator = mediator; 
        #endregion



        /// <summary>
        /// Metodo para obtener los departamentos de colombia 
        /// </summary>
        /// <param name="domainId"></param>
        /// <param name="ct"></param>
        /// <returns></returns>
        [HttpGet]
        [ProducesResponseType(typeof(List<DepartamentoDto>), StatusCodes.Status200OK)]
        [Authorize]
        public async Task<IActionResult> Get([FromQuery] int domainId = 1, CancellationToken ct = default)
        {
            var result = await _mediator.Send(new GetDepartmentsQuery { DomainId = domainId }, ct);

            return Ok(result);
        }
    }
}
