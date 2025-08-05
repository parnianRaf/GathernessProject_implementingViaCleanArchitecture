using System.ComponentModel.DataAnnotations.Schema;
using GathernessProject_AppCore.Enums;

namespace GathernessProject_AppCore;

public class Gathering : BaseClass
{
    private Gathering():base()
    {
        _invitations = new List<Invitation>();
        _attendees = new List<Attendee>();

    }

    private Gathering(DateTime? date , GatheringType gatheringType , string? location
                     , string? gatheringName ,Member member):this()
    {
        SchedulaAt = date;
        GatheringType = gatheringType;
        Location = location;
        GatheringName = gatheringName;
        Creator = member;
    }
    internal readonly List<Invitation> _invitations;
    internal readonly List<Attendee> _attendees;
    public DateTime? SchedulaAt { get; private set; }
    public GatheringType GatheringType { get; private set; }
    public string? Location { get; private set; }
    public string? GatheringName { get; private set; }
    public virtual Member Creator { get; private set; }
    public virtual IReadOnlyCollection<Invitation> Invitations => _invitations;
    public virtual IReadOnlyCollection<Attendee> Attendees => _attendees;



    #region Methods

    public static Gathering CreateGathering(DateTime? date , GatheringType gatheringType , string? location
        , string? gatheringName ,Member member)
    {
        return new Gathering(date, gatheringType, location, gatheringName, member);
    }

    public Invitation SendInvitation(Member member )
    {
        var invitation = new Invitation(this, member);
        _invitations.Add(invitation);
        member._invitations.Add(invitation);
        return invitation;
    }

    public void AddAttendee(Attendee attendee)
    {
        _attendees.Add(attendee);
    }

    #endregion
}