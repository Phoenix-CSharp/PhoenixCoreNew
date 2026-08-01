using PhoenixCoreNew.Structs;

namespace PheonixCoreNew.Attributes;

public class Multier<T> : Attribute where T: Enum
{
    public Dictionary<T, MultFloat> Settings { get; }
    public Multier()
    {
        Settings = new();
    }
}