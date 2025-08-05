using Contracts;
using GathernessProject_AppCore;
using GathernessProject_AppCore.Enums;
using MediatR;

namespace Gatherness_Service.CommandHandler;

public class RespondToInvitationHandler:IRequestHandler<RespondToInvitation,bool>
{
    private readonly IBaseRepository<Invitation> _invitationRepository;
    private readonly IBaseRepository<Member> _memberRepository;
    private readonly IBaseRepository<Attendee> _attendeeRepository;
    private readonly IUnitOfWorks _unitOfWorks;

    public RespondToInvitationHandler(IBaseRepository<Invitation> invitationRepository,
        IBaseRepository<Member> memberRepository,
        IBaseRepository<Attendee> attendeeRepository,
        IUnitOfWorks unitOfWorks)
    {
        _invitationRepository = invitationRepository;
        _memberRepository = memberRepository;
        _attendeeRepository = attendeeRepository;
        _unitOfWorks = unitOfWorks;
    }
    public async Task<bool> Handle(RespondToInvitation request, CancellationToken cancellationToken)
    {
         var invitation = _invitationRepository.Get(request.InvitationId);
         var member = _memberRepository.Get(request.MemberId);
         if (member == null)
         {
             throw new Exception("Member not found");
         }

         if (invitation == null)
         {
             throw new Exception("Invitation not found");
         }
         var attendee =invitation.ResponceToInvitation(member , invitation.Gathering, InvitationType.Accept);
         _attendeeRepository.Add(attendee);
         _invitationRepository.Update(invitation);
         return await _unitOfWorks.SaveChangesAsync();
    }
}