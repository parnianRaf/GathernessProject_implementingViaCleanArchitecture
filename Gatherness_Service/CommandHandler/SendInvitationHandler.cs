

using Contracts;
using GathernessProject_AppCore;
using MediatR;

namespace Gatherness_Service.CommandHandler;

public class SendInvitationHandler : IRequestHandler<SendInvitation,bool>
{
    private readonly IBaseRepository<Invitation> _invitationRepository;
    private readonly IBaseRepository<Gathering> _gatheringRepository;
    private readonly IBaseRepository<Member> _memberRepository;
    private readonly IUnitOfWorks _unitOfWorks;

    public SendInvitationHandler(IBaseRepository<Invitation> invitationRepository,IBaseRepository<Gathering> gatheringRepository,
        IBaseRepository<Member> memberRepository , IUnitOfWorks unitOfWorks)
    {
        _invitationRepository = invitationRepository;
        _gatheringRepository = gatheringRepository;
        _memberRepository = memberRepository;
        _unitOfWorks = unitOfWorks;
    }
    public async Task<bool> Handle(SendInvitation request, CancellationToken cancellationToken)
    {
        var member = _memberRepository.Get(request.MemberId);
        var gathering = _gatheringRepository.Get(request.GatheringId);
        if (member == null)
        {
            throw new Exception("Member not found");
        }
      
        if (gathering == null)
        {
            throw new Exception("Gathering not found");
        }
        
        var invitation = gathering.SendInvitation(member);

       
         _invitationRepository.Add(invitation);
         return await _unitOfWorks.SaveChangesAsync();
    }
}
