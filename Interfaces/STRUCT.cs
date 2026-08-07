namespace PhoenixCoreNew.Interfaces.Structs;

/// <summary>
///  Интерфейс для обозначения структуры с индексатором 
/// </summary>
/// <typeparam name="Self">Сама структура для точечного обобщения</typeparam>
/// <typeparam name="TKey">Тип данных ключа у словаря</typeparam>
/// <typeparam name="TValue">Тип данных значнений</typeparam>
public interface IIndexable<Self, TKey, TValue> where Self : IIndexable<Self, TKey, TValue>
{
    /// <summary>
    /// Индексатор структуры
    /// </summary>
    /// <param name="key">Ключ индексатора</param>
    TValue this[TKey key]{ get; set; }

}

/// <summary>
///  Интерфейс для обозначения структуры с индексатором 
/// </summary>
/// <typeparam name="Self">Сама структура для точечного обобщения</typeparam>
/// <typeparam name="TValue">Тип данных значнений</typeparam>
public interface IIndexable<Self, TValue> where Self : IIndexable<Self, TValue>
{
    /// <summary>
    /// Индексатор структуры
    /// </summary>
    /// <param name="index">Индекс обращения</param>
    TValue this[int index] { get; set; }

    /// <summary>
    /// Индексатор структуры
    /// </summary>
    /// <param name="index">Индекс с конца</param>
    TValue this[Index index] { get; set; }

    /// <summary>
    /// Индексатор структуры
    /// </summary>
    /// <param name="range">Диапозон/Срез</param>
    ReadOnlySpan<TValue> this[Range range] { get; }
}

/// <summary>
/// Интерфейс для обозначния структуры как умножаемую
/// </summary>
/// <typeparam name="T">Сама структура для точечного обобщения</typeparam>
public interface IMultible<T> where T : IMultible<T>
{
    /// <summary>
    /// Оператор умножения структуры
    /// </summary>
    /// <param name="left">Левый операнд</param>
    /// <param name="right">Правый операнд</param>
    static abstract T operator *(T left, T right);
}

/// <summary>
/// Интерфейс для обозначения структуры как складываемую
/// </summary>
/// <typeparam name="T">Сама структура для точечного обобщения</typeparam>
public interface IAddable<T> where T : IAddable<T>
{
    /// <summary>
    /// Оператор сложения структуры
    /// </summary>
    /// <param name="left">левый операнд</param>
    /// <param name="right">правый операнд</param>
    static abstract T operator +(T left, T right);
}

/// <summary>
/// Интерфейс для обозначения структуры как вычетаемую
/// </summary>
/// <typeparam name="T">Сама структура для точечного обобщения</typeparam>
public interface ISubstractable<T> where T: ISubstractable<T>
{
    /// <summary>
    /// Оператор вычитания структуры
    /// </summary>
    /// <param name="left">Левый операнд</param>
    /// <param name="right">Правый операнд</param>
    static abstract T operator -(T left, T right);
}

/// <summary>
/// Интерфейс для обозначения структуры как делимую
/// </summary>
/// <typeparam name="T">Сама структура для точечного обобщения</typeparam>
public interface IDividable<T> where T : IDividable<T>
{
    /// <summary>
    /// Оператор деления структуры
    /// </summary>
    /// <param name="left">Левый операнд</param>
    /// <param name="right">Правый операнд</param>
    static abstract T operator /(T  left, T right);
}

/// <summary>
/// Обобщённый интерфейс для поддержания математический операций со структурой
/// </summary>
/// <typeparam name="T">Сама структура для точечного обобщения</typeparam>
public interface INumeric<T> : IMultible<T>, IAddable<T>, ISubstractable<T>, IDividable<T> where T : INumeric<T> { }

/// <summary>
/// Интерфейс для поддержания логический операций со структурой
/// </summary>
/// <typeparam name="T">Сама структура для точечного обобщения</typeparam>
public interface ILogical<T> where T : ILogical<T>
{
    /// <summary>
    /// Оператор равенства структур
    /// </summary>
    /// <param name="left">Левый операнд</param>
    /// <param name="right">Правый операнд</param>
    static abstract bool operator ==(T left, T right);

    /// <summary>
    /// Оператор неравества структур
    /// </summary>
    /// <param name="left">Левый операнд</param>
    /// <param name="right">Правый операнд</param>
    static abstract bool operator !=(T left, T right);

    /// <summary>
    /// Оператор сравнения меньше структуры
    /// </summary>
    /// <param name="left">Левый операнд</param>
    /// <param name="right">Правый операнд</param>
    static abstract bool operator <(T left, T right);

    /// <summary>
    /// Оператор сравнения больше структуры
    /// </summary>
    /// <param name="left">Левый операнд</param>
    /// <param name="right">Правый операнд</param>
    static abstract bool operator >(T left, T right);

    /// <summary>
    /// Оператор сравнения меньше/равно структуры
    /// </summary>
    /// <param name="left">Левый операнд</param>
    /// <param name="right">Правый операнд</param>
    static abstract bool operator <=(T left, T right);

    /// <summary>
    /// Оператор сравнения больше/равно структуры
    /// </summary>
    /// <param name="left">Левый операнд</param>
    /// <param name="right">Правый операнд</param>
    static abstract bool operator >=(T left, T right);
}

/// <summary>
/// Интерфейс поддержки явного и неявного приведения структуры
/// </summary>
/// <typeparam name="Self">Сама структура для точечного обобщения</typeparam>
/// <typeparam name="T2">Тип в который обявляется поддержка приведения</typeparam>
public interface ITransform<Self, T2> where Self : ITransform<Self, T2>
{
    /// <summary>
    /// Оператор неявного приведения данных к структуре
    /// </summary>
    /// <param name="obj">Объект для приведения к структуре</param>
    static abstract implicit operator Self(T2 obj);

    /// <summary>
    /// Оператор явного приведения структуры к T2
    /// </summary>
    /// <param name="obj">Сама структура</param>
    static abstract explicit operator T2(Self obj);
}