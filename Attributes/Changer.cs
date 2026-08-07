using System.Numerics;
using System.Runtime.CompilerServices;

namespace PhoenixCoreNew.Attributes;
/// <summary>
/// Атрибут для указания перезаписи при клонировании
/// </summary>
/// <typeparam name="T">Битовый Enum</typeparam>
/// <param name="Options">Битовые флаги из данного Enum</param>
[AttributeUsage(AttributeTargets.Class, Inherited = false, AllowMultiple = false)]
public class Changer<T>(T Options) : Attribute where T : Enum
{
    private static TKey _To<TKey>(T value) where TKey : unmanaged, IBinaryInteger<TKey> =>
        Unsafe.As<T, TKey>(ref value);
    private bool _Has<TKey>(T option) where TKey: unmanaged, IBinaryInteger<TKey> =>
        _To<TKey>(option) is var flag && _To<TKey>(Options) is var value && (value & flag) == flag;
    
    /// <summary>
    /// Метод для проверки наличия флага в опции
    /// </summary>
    /// <typeparam name="TKey">Тип данных, в которых происходит сравнение</typeparam>
    /// <param name="option">Битовый флаг</param>
    /// <returns>Boolean</returns>
    public bool HasOption<TKey>(T option) where TKey: unmanaged, IBinaryInteger<TKey> => _Has<TKey>(option);
}