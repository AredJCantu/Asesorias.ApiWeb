using AsesoriasCore.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AsesoriasAPI.Controllers;

[Authorize]
[ApiController]
[Route("api/materias")]
public class MateriaController : ControllerBase
{
    [HttpGet]
    //regresa la lista de las  materias
    public ActionResult<IReadOnlyList<string>> GetAll()
    {
        return Ok(CatalogoMaterias.Todas);
    }
}