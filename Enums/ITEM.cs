namespace PhoenixCoreNew.Enums.Items;

/// <summary>
/// Перечисление типов предмета
/// </summary>
[Flags]
public enum Types
{
    /// <summary>
    /// Предмет без индетификации
    /// </summary>
    None = 0,
    /// <summary>
    /// Материал
    /// </summary>
    Material = 1 << 0,
}

/// <summary>
/// Перечисление объявляющие изменения клона
/// </summary>
[Flags]
public enum Changes
{
    /// <summary>
    /// Без изменений
    /// </summary>
    None = 0,
    /// <summary>
    /// Изменение отрисовки
    /// </summary>
    Drawable = 1 << 0,
    /// <summary>
    /// Все изменения
    /// </summary>
    All = Drawable
}

/// <summary>
/// Перечисление ключей модификатора
/// </summary>
[Flags]
public enum Mult
{
    /// <summary>
    /// Модификатор - заглушка
    /// </summary>
    None = 0,
    /// <summary>
    /// Множитель урона
    /// </summary>
    Damage = 1 << 0,
}