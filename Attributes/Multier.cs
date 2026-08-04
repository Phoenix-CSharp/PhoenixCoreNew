using PhoenixCoreNew.Structs;

namespace PheonixCoreNew.Attributes;

public class Multier<T> : Attribute where T: Enum
{
    public Dictionary<T, MultFloat> Settings { get; }
    public Multier()
    {
        Settings = new();
    }
    public Multier(Dictionary<T, MultFloat> Settings)
    {
        this.Settings = Settings;
    }

    public MultFloat this[T index]
    {
        get => Settings[index];
    }
}