using GathernessProject_AppCore.EntityDto;
using MediatR;

namespace Gatherness_Service;

public record GatheringGather(AddGatheringDto gatheringDto , Guid userId):IRequest<bool>;