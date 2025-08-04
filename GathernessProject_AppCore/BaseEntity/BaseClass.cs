using System.ComponentModel.DataAnnotations;

namespace GathernessProject_AppCore;

public abstract class BaseClass
{
    public BaseClass()
    {
        Id = Guid.NewGuid();
    }

    public Guid Id { get; init; } }