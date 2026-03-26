using Microsoft.AspNetCore.Mvc;

namespace LazyGamesApi.Controllers;

[ApiController]
[Route("api/v{version:apiVersion}/[controller]")]
public abstract class BaseApiController : ControllerBase
{
}