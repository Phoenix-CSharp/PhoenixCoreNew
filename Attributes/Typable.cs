using System.Numerics;
using System.Runtime.CompilerServices;

namespace PhoenixCoreNew.Attributes;

/// <summary>
/// Атрибут - бирка, для хранения типа
/// </summary>
/// <typeparam name="T">Битовый Enum</typeparam>
/// <param name="Choice">Тип</param>
[AttributeUsage(AttributeTargets.Class, Inherited = false, AllowMultiple = false)]
public class Typable<T>(T Choice): Attribute where T : Enum
{
    private static TKey _To<TKey>(T value) where TKey : unmanaged, IBinaryInteger<TKey> =>
        Unsafe.As<T, TKey>(ref value);

    private bool _Has<TKey>(T option) where TKey: unmanaged, IBinaryInteger<TKey> =>
        _To<TKey>(option) is var flag && _To<TKey>(Choice) is var value && (value & flag) == flag;
    
    /// <summary>
    /// Метод для проверки типа
    /// </summary>
    /// <typeparam name="TKey">Тип данных, в которых происходит сравнение</typeparam>
    /// <param name="option">Битовый флаг</param>
    /// <returns>Boolean</returns>
    public bool HasOption<TKey>(T option) where TKey: unmanaged, IBinaryInteger<TKey> => _Has<TKey>(option);
}