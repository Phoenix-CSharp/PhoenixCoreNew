using PhoenixCoreNew.Interfaces.Structs;

namespace PhoenixCoreNew.Structs;

/// <summary>
/// Словарь работающий по битовому Enum<br/>
/// Где каждому биту(ключу) соответствует значение указанного типа 
/// </summary>
/// <typeparam name="E">Битовый Enum</typeparam>
public readonly struct MultDict<E> : IIndexable<MultDict<E>, E, MultFloat> where E : Enum
{
    private readonly Dictionary<E, MultFloat> _Dict;

    /// <summary>
    /// Индексатор
    /// </summary>
    /// <param name="index">Бит/флаг Enum</param>
    /// <returns>Соответствующее значение</returns>
    public MultFloat this[E index]
    {
        get => _Dict[index];
        set => _Dict[index] = value;
    }
}