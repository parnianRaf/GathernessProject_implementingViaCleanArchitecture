using GathernessProject_AppCore.Enums;

namespace GathernessProject_AppCore;

public class Member:BaseClass
{
    private Member():base()
    {
        _gatherings  = new List<Gathering>();
        _invitations  = new List<Invitation>();
    }

    private Member(string firstName, string lastName, string email):this()
    {
        FirstName = firstName;
        LastName = lastName;
        Email = email;
    }

    internal readonly List<Invitation> _invitations;
    internal readonly List<Gathering> _gatherings;
    public string FirstName { get; private set; }
    public string LastName { get; private set; }
    public string Email { get; private set; }
    
    public virtual IReadOnlyCollection<Gathering> Gatherings => _gatherings;
    public virtual IReadOnlyCollection<Invitation> Invitations => _invitations;
    
    #region Methods

    public  void AddGatherings(Gathering gathering)
    {
         _gatherings.Add(gathering);
    }

    public void ResponceToInvitation(Invitation invitation , InvitationType invitationType)
    {
       invitation.InvitationType = invitationType;
    }
    #endregion
}