using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Uapa.Test.Application.Application.Contracts;
using Uapa.Test.Application.Application.Features.Municipalities.Queries.GetMunicipalitiesByDepartment;

namespace Uapa.Test.Api.Controllers
{
    [Route("api/municipios")]
    [ApiController]
    public class MunicipiosController : ControllerBase
    {
        #region Properties

        private readonly IMediator _mediator;
        
        #endregion

        #region Constructors
        public MunicipiosController(IMediator mediator) => _mediator = mediator;

        #endregion

        [HttpGet]
        [ProducesResponseType(typeof(MunicipioDto), StatusCodes.Status200OK)]
        [Authorize]
        public async Task<IActionResult> Get([FromQuery] int departamentoId, [FromQuery] int page = 1, [FromQuery] int pageSize = 10, [FromQuery] string? q = null, CancellationToken ct = default)
        {
            if (departamentoId <= 0)

                return BadRequest(new { message = "El parámetro 'departamento' es requerido y debe ser > 0." });

            var result = await _mediator.Send(new GetMunicipalitiesByDepartmentQuery
            {
                DepartamentoId = departamentoId,
                Page = page,
                PageSize = pageSize,
                Q = q
            }, ct);

            return Ok(result);
        }
    }
}
