namespace EcomEx.Application.Common.Attributes;

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct)]
public class CacheAttribute(int durationInMinutes = 5) : Attribute
{
    public int DurationInMinutes { get; } = durationInMinutes;
    public string? Key { get; set; }
}
