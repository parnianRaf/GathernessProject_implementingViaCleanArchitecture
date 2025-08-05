using System.ComponentModel.DataAnnotations.Schema;
using GathernessProject_AppCore.Enums;

namespace GathernessProject_AppCore;

public class Attendee : BaseClass
{
    private Attendee():base()
    {
        
    }

    private Attendee(Member member, Gathering gathering)
    {
        Member = member;
        Gathering = gathering;
    }
    public virtual Member Member { get; private set; }
    public virtual Gathering Gathering { get; private set; }

    public static Attendee Create(Member member, Gathering gathering)
    {
        return new Attendee()
        {
            Member = member,
            Gathering = gathering,
        };
    }
    
}