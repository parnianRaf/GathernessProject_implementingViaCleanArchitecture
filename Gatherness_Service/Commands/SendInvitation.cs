using GathernessProject_AppCore.Enums;
using MediatR;

namespace Gatherness_Service;

public record SendInvitation(Guid GatheringId , Guid MemberId , InvitationType type):IRequest<bool>;