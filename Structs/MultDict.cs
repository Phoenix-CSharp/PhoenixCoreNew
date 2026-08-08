using PhoenixCoreNew.Interfaces.Structs;

namespace PhoenixCoreNew.Structs;

/// <summary>
/// Специализированная структура-словарь для быстрого доступа по битовым флагам перечисления <typeparamref name="EType"/>,
/// связывающая каждый ключ с соответствующим значением модификатора <see cref="MultFloat"/>.
/// </summary>
/// <typeparam name="EType">Тип перечисления (<see cref="Enum"/>), используемый в качестве ключей словаря.</typeparam>
public readonly struct MultDict<EType> : IIndexable<MultDict<EType>, EType, MultFloat> where EType : Enum
{
    private readonly Dictionary<EType, MultFloat> _Dict;

    /// <summary>
    /// Получает или задает значение модификатора <see cref="MultFloat"/>, сопоставленное с указанным флагом перечисления.
    /// </summary>
    /// <param name="index">Флаг или значение перечисления <typeparamref name="EType"/>, выступающее в роли ключа индексации.</param>
    /// <returns>Экземпляр <see cref="MultFloat"/>, сопоставленный с переданным флагом.</returns>
    public MultFloat this[EType index]
    {
        get => _Dict[index];
        set => _Dict[index] = value;
    }
}