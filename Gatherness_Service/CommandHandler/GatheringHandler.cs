using Contracts;
using GathernessProject_AppCore;
using MediatR;

namespace Gatherness_Service.CommandHandler;

public class GatheringHandler:IRequestHandler<GatheringGather,bool>
{
    private readonly IBaseRepository<GathernessProject_AppCore.Gathering> _repository;
    private readonly IBaseRepository<Member>  _memberRepository;
    private readonly IUnitOfWorks _unitOfWorks;

    public GatheringHandler(IBaseRepository<GathernessProject_AppCore.Gathering> repository, 
        IBaseRepository<Member> memberRepository, IUnitOfWorks unitOfWorks)
    {
        _repository = repository;
        _memberRepository = memberRepository;
        _unitOfWorks = unitOfWorks;
    }
    public async Task<bool> Handle(GatheringGather request, CancellationToken cancellationToken)
    {
        var member = _memberRepository.Get(request.userId);
        if (member == null)
        {
            throw new Exception(message: "User not found");
        }
        var model = Gathering.CreateGathering(request.gatheringDto.SchedulaAt,
            request.gatheringDto.GatheringType
            , request.gatheringDto.Location, request.gatheringDto.GatheringName,member);
        
       member.AddGatherings(model);

        _repository.Add(model);
        return await _unitOfWorks.SaveChangesAsync();
    }


}