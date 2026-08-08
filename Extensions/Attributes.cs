using PhoenixCoreNew.Attributes;
using PhoenixCoreNew.Enums.Items;

namespace PhoenixCoreNew.Extensions;

/// <summary>
/// Набор общих методов-расширений для доступа к метаданным, отражению (reflection) и функциональным атрибутам объектов.
/// </summary>
public static partial class Extension
{
    /// <summary>
    /// Извлекает атрибут <see cref="Changer{T}"/>, ассоциированный с объектом, для работы с флагами изменений.
    /// </summary>
    /// <typeparam name="T">Тип перечисления флагов модификаций, целевой для атрибута.</typeparam>
    /// <param name="obj">Целевой объект, из метаданных которого извлекается атрибут.</param>
    /// <returns>Экземпляр атрибута <see cref="Changer{T}"/> или <c>null</c>, если атрибут не определен.</returns>
    public static Changer<T> GetChangerAtr<T>(this object obj) where T : Enum => obj.GetAttribute<Changer<T>>();

    /// <summary>
    /// Извлекает атрибут <see cref="Typable{T}"/>, определяющий категории и классификацию типов объекта.
    /// </summary>
    /// <typeparam name="T">Тип перечисления, задающий классификационные флаги.</typeparam>
    /// <param name="obj">Целевой объект, из метаданных которого извлекается атрибут.</param>
    /// <returns>Экземпляр атрибута <see cref="Typable{T}"/> или <c>null</c>, если атрибут не определен.</returns>
    public static Typable<T> GetTypableAtr<T>(this object obj) where T : Enum => obj.GetAttribute<Typable<T>>();

    /// <summary>
    /// Извлекает атрибут <see cref="Multier{T}"/>, хранящий метаданные ключей модификаторов и множителей.
    /// </summary>
    /// <typeparam name="T">Тип перечисления ключей модификаторов урона или характеристик.</typeparam>
    /// <param name="obj">Целевой объект, из метаданных которого извлекается атрибут.</param>
    /// <returns>Экземпляр атрибута <see cref="Multier{T}"/> или <c>null</c>, если атрибут не определен.</returns>
    public static Multier<T> GetMultierAtr<T>(this object obj) where T : Enum => obj.GetAttribute<Multier<T>>();
}