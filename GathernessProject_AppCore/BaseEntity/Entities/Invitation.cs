using System.ComponentModel.DataAnnotations.Schema;
using GathernessProject_AppCore.Enums;

namespace GathernessProject_AppCore;

public class Invitation : BaseClass
{
    private Invitation():base()
    {
    }

    internal Invitation(Gathering gathering, Member member):this()
    {
        Gathering = gathering;
        Member = member;
        InvitationType = InvitationType.Accept;
    }
    public InvitationType InvitationType { get; internal set; }
    public virtual Gathering Gathering { get; private set; }

    public virtual Member Member { get; private set; }
}