using PhoenixCoreNew.Attributes;
using PhoenixCoreNew.Enums.Items;

namespace PhoenixCoreNew.Extensions;

/// <summary>
/// Стандартный класс расширений
/// </summary>
public static partial class Extension
{
    /// <summary>
    /// Метод - расширения для быстрого вызова атрибута Changer
    /// </summary>
    /// <typeparam name="T">Битовое Enum</typeparam>
    /// <param name="obj">Любой объект</param>
    /// <returns>Атрибут Changer по данномоу Enum</returns>
    public static Changer<T> GetChangerAtr<T>(this object obj) where T : Enum => obj.GetAttribute<Changer<T>>();

    /// <summary>
    /// Метод - расширения для быстрого вызова атрибута Typable
    /// </summary>
    /// <typeparam name="T">Битовое Enum</typeparam>
    /// <param name="obj">Любой объект</param>
    /// <returns>Атрибут Typable по данномоу Enum</returns>
    public static Typable<T> GetTypableAtr<T>(this object obj) where T : Enum => obj.GetAttribute<Typable<T>>();

    /// <summary>
    /// Метод - расширения для быстрого вызова атрибута Multier
    /// </summary>
    /// <typeparam name="T">Битовое Enum</typeparam>
    /// <param name="obj">Любой объект</param>
    /// <returns>Атрибут Multier по данномоу Enum</returns>
    public static Multier<T> GetMultierAtr<T>(this object obj) where T : Enum => obj.GetAttribute<Multier<T>>();
}