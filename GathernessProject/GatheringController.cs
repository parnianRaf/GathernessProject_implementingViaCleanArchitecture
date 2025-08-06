using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace GathernessProject;
[ApiController]
[Route("[controller]")]
public class GatheringController:ControllerBase
{
    private readonly IMediator _mediator;

    public GatheringController(IMediator mediator)
    {
        _mediator = mediator;
    }
    [HttpPost]
    public virtual async Task<IActionResult> Gethering(CancellationToken cancellationToken)
    {
       // var result = await _mediator.Send(new GatheringGather(),  cancellationToken);
       return Ok("");
    }
}