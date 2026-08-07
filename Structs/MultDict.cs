using PhoenixCoreNew.Interfaces.Structs;

namespace PhoenixCoreNew.Structs;

public readonly struct MultDict<E> : IIndexable<MultDict<E>, E, MultFloat> where E : Enum
{
    private readonly Dictionary<E, MultFloat> _Dict;

    public MultFloat this[E index]
    {
        get => _Dict[index];
        set => _Dict[index] = value;
    }
}