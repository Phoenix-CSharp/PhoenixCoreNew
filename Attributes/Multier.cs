using PhoenixCoreNew.Structs;

namespace PhoenixCoreNew.Attributes;

/// <summary>
/// Атрибут для обозначения специфического модификатора множителя
/// </summary>
/// <typeparam name="T">Битовая Enum</typeparam>
[AttributeUsage(AttributeTargets.Class, AllowMultiple =false, Inherited = false)]
public class Multier<T> : Attribute where T: Enum
{
    private Dictionary<T, MultFloat> Settings;
    /// <summary>
    /// Конструктор по умолчанию
    /// </summary>
    public Multier()
    {
        Settings = new();
    }
    /// <summary>
    /// Конструктор с зараннее назначенными параметрами
    /// </summary>
    /// <param name="Settings">Словарь модификаторов</param>
    public Multier(Dictionary<T, MultFloat> Settings)
    {
        this.Settings = Settings;
    }
    /// <summary>
    /// Индексатор для обращения к Модификаторам
    /// </summary>
    /// <param name="index">Битовый ключ</param>
    /// <returns>Множитель</returns>
    public MultFloat this[T index]
    {
        get => Settings[index];
    }
}