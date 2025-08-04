using Contracts;
using GathernessProject_AppCore;
using MediatR;

namespace Gatherness_Service.CommandHandler;

public class RespondToInvitationHandler:IRequestHandler<RespondToInvitation,bool>
{
    private readonly IBaseRepository<Invitation> _invitationRepository;
    private readonly IBaseRepository<Member> _memberRepository;
    private readonly IUnitOfWorks _unitOfWorks;

    public RespondToInvitationHandler(IBaseRepository<Invitation> invitationRepository,
        IBaseRepository<Member> memberRepository,
        IUnitOfWorks unitOfWorks)
    {
        _invitationRepository = invitationRepository;
        _memberRepository = memberRepository;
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
         member.ResponceToInvitation(invitation , request.InvitationType);
         return await _unitOfWorks.SaveChangesAsync();
    }
}