using Gestion_Empleados.Api.Responses;
using Gestion_Empleados.Aplication.Departamentos.DTOs;
using Gestion_Empleados.Aplication.Departamentos.Queries.ObtenerDepartamentos;
using Microsoft.AspNetCore.Mvc;

namespace Gestion_Empleados.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DepartamentosController : ControllerBase
    {
        public readonly ObtenerDepartamentoHandler _obtenerHandler;

        public DepartamentosController(ObtenerDepartamentoHandler obtenerHandler)
        {
            _obtenerHandler = obtenerHandler;
        }

        [HttpGet]
        public async Task<IActionResult> GetDepartamentos()
        {
            var departamentos = await _obtenerHandler.Handle();
            var response = ApiResponse<DepartamentoDto>.Success(
                "Departamentos obtenidos correctamente",
                 200,
                departamentos
                );
            return Ok(response);
        }


    }
}
