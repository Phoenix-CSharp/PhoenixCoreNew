namespace PhoenixCoreNew.Structs;

public readonly struct MultDict<E> where E : Enum
{
    private readonly Dictionary<E, MultFloat> _Dict;

    public MultFloat this[E index]
    {
        get => _Dict[index];
        set => _Dict[index] = value;
    }
}