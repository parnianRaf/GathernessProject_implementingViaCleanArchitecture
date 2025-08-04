using GathernessProject_AppCore.Enums;
using MediatR;

namespace Gatherness_Service;

public record RespondToInvitation(Guid MemberId , Guid InvitationId , InvitationType  InvitationType):IRequest<bool>;