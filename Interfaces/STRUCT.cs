namespace PhoenixCoreNew.Interfaces.Structs;

/// <summary>
/// Определяет контракт для структуры с индексатором по произвольному ключу.
/// </summary>
/// <typeparam name="Self">Тип реализующей структуры (Curiously Recurring Template Pattern).</typeparam>
/// <typeparam name="TKey">Тип ключа индексатора.</typeparam>
/// <typeparam name="TValue">Тип возвращаемого значения.</typeparam>
public interface IIndexable<Self, TKey, TValue> where Self : IIndexable<Self, TKey, TValue>
{
    /// <summary>
    /// Получает или задает значение по указанному ключу.
    /// </summary>
    /// <param name="key">Ключ для доступа к элементу.</param>
    /// <returns>Значение, соответствующее переданному ключу.</returns>
    TValue this[TKey key] { get; set; }
}

/// <summary>
/// Определяет контракт для структуры с порядковым индексатором и поддержкой срезов.
/// </summary>
/// <typeparam name="Self">Тип реализующей структуры (Curiously Recurring Template Pattern).</typeparam>
/// <typeparam name="TValue">Тип элементов последовательности.</typeparam>
public interface IIndexable<Self, TValue> where Self : IIndexable<Self, TValue>
{
    /// <summary>
    /// Получает или задает элемент по целочисленному индексу.
    /// </summary>
    /// <param name="index">Индекс элемента (начиная с 0).</param>
    /// <returns>Элемент по указанному индексу.</returns>
    TValue this[int index] { get; set; }

    /// <summary>
    /// Получает или задает элемент по индексу от конца структуры (System.Index).
    /// </summary>
    /// <param name="index">Индекс с конца (например, <c>^1</c> для последнего элемента).</param>
    /// <returns>Элемент по указанному индексу.</returns>
    TValue this[Index index] { get; set; }

    /// <summary>
    /// Получает срез элементов в заданном диапазоне (System.Range).
    /// </summary>
    /// <param name="range">Диапазон индексов для выборки.</param>
    /// <returns>Представление среза в виде <see cref="ReadOnlySpan{TValue}"/>.</returns>
    ReadOnlySpan<TValue> this[Range range] { get; }
}

#region Left Arithmetic Operations

/// <summary>
/// Контракт левостороннего умножения с произвольными типами операндов и результата: <c>TSelf * TOther = TResult</c>.
/// </summary>
/// <typeparam name="TSelf">Тип левого операнда.</typeparam>
/// <typeparam name="TOther">Тип правого операнда.</typeparam>
/// <typeparam name="TResult">Тип результата операции.</typeparam>
public interface ILeftMultible<TSelf, TOther, TResult> where TSelf : ILeftMultible<TSelf, TOther, TResult>
{
    /// <summary>Выполняет операцию умножения текущего типа на внешний тип.</summary>
    abstract static TResult operator *(TSelf left, TOther right);
}

/// <summary>
/// Контракт левостороннего умножения, где оба операнда одного типа: <c>TSelf * TSelf = TResult</c>.
/// </summary>
/// <typeparam name="TSelf">Тип операндов.</typeparam>
/// <typeparam name="TResult">Тип результата операции.</typeparam>
public interface ILeftMultible<TSelf, TResult> where TSelf : ILeftMultible<TSelf, TResult>
{
    /// <summary>Выполняет операцию умножения двух операндов одинакового типа с возвратом внешнего результата.</summary>
    abstract static TResult operator *(TSelf left, TSelf right);
}

/// <summary>
/// Замкнутый контракт левостороннего умножения: <c>TSelf * TSelf = TSelf</c>.
/// </summary>
/// <typeparam name="TSelf">Тип операндов и результата.</typeparam>
public interface ILeftMultible<TSelf> where TSelf : ILeftMultible<TSelf>
{
    /// <summary>Выполняет операцию умножения с возвратом значения того же типа.</summary>
    abstract static TSelf operator *(TSelf left, TSelf right);
}

/// <summary>
/// Контракт левостороннего сложения с произвольными типами операндов и результата: <c>TSelf + TOther = TResult</c>.
/// </summary>
/// <typeparam name="TSelf">Тип левого операнда.</typeparam>
/// <typeparam name="TOther">Тип правого операнда.</typeparam>
/// <typeparam name="TResult">Тип результата операции.</typeparam>
public interface ILeftAddable<TSelf, TOther, TResult> where TSelf : ILeftAddable<TSelf, TOther, TResult>
{
    /// <summary>Выполняет операцию сложения текущего типа с внешним типом.</summary>
    abstract static TResult operator +(TSelf left, TOther right);
}

/// <summary>
/// Контракт левостороннего сложения, где оба операнда одного типа: <c>TSelf + TSelf = TResult</c>.
/// </summary>
/// <typeparam name="TSelf">Тип операндов.</typeparam>
/// <typeparam name="TResult">Тип результата операции.</typeparam>
public interface ILeftAddable<TSelf, TResult> where TSelf : ILeftAddable<TSelf, TResult>
{
    /// <summary>Выполняет операцию сложения двух операндов одинакового типа с возвратом внешнего результата.</summary>
    abstract static TResult operator +(TSelf left, TSelf right);
}

/// <summary>
/// Замкнутый контракт левостороннего сложения: <c>TSelf + TSelf = TSelf</c>.
/// </summary>
/// <typeparam name="TSelf">Тип операндов и результата.</typeparam>
public interface ILeftAddable<TSelf> where TSelf : ILeftAddable<TSelf>
{
    /// <summary>Выполняет операцию сложения с возвратом значения того же типа.</summary>
    abstract static TSelf operator +(TSelf left, TSelf right);
}

/// <summary>
/// Контракт левостороннего деления с произвольными типами операндов и результата: <c>TSelf / TOther = TResult</c>.
/// </summary>
/// <typeparam name="TSelf">Тип левого операнда.</typeparam>
/// <typeparam name="TOther">Тип правого операнда.</typeparam>
/// <typeparam name="TResult">Тип результата операции.</typeparam>
public interface ILeftDividable<TSelf, TOther, TResult> where TSelf : ILeftDividable<TSelf, TOther, TResult>
{
    /// <summary>Выполняет операцию деления текущего типа на внешний тип.</summary>
    abstract static TResult operator /(TSelf left, TOther right);
}

/// <summary>
/// Контракт левостороннего деления, где оба операнда одного типа: <c>TSelf / TSelf = TResult</c>.
/// </summary>
/// <typeparam name="TSelf">Тип операндов.</typeparam>
/// <typeparam name="TResult">Тип результата операции.</typeparam>
public interface ILeftDividable<TSelf, TResult> where TSelf : ILeftDividable<TSelf, TResult>
{
    /// <summary>Выполняет операцию деления двух операндов одинакового типа с возвратом внешнего результата.</summary>
    abstract static TResult operator /(TSelf left, TSelf right);
}

/// <summary>
/// Замкнутый контракт левостороннего деления: <c>TSelf / TSelf = TSelf</c>.
/// </summary>
/// <typeparam name="TSelf">Тип операндов и результата.</typeparam>
public interface ILeftDividable<TSelf> where TSelf : ILeftDividable<TSelf>
{
    /// <summary>Выполняет операцию деления с возвратом значения того же типа.</summary>
    abstract static TSelf operator /(TSelf left, TSelf right);
}

/// <summary>
/// Контракт левостороннего вычитания с произвольными типами операндов и результата: <c>TSelf - TOther = TResult</c>.
/// </summary>
/// <typeparam name="TSelf">Тип левого операнда.</typeparam>
/// <typeparam name="TOther">Тип правого операнда.</typeparam>
/// <typeparam name="TResult">Тип результата операции.</typeparam>
public interface ILeftSubstractable<TSelf, TOther, TResult> where TSelf : ILeftSubstractable<TSelf, TOther, TResult>
{
    /// <summary>Выполняет операцию вычитания внешнего типа из текущего типа.</summary>
    abstract static TResult operator -(TSelf left, TOther right);
}

/// <summary>
/// Контракт левостороннего вычитания, где оба операнда одного типа: <c>TSelf - TSelf = TResult</c>.
/// </summary>
/// <typeparam name="TSelf">Тип операндов.</typeparam>
/// <typeparam name="TResult">Тип результата операции.</typeparam>
public interface ILeftSubstractable<TSelf, TResult> where TSelf : ILeftSubstractable<TSelf, TResult>
{
    /// <summary>Выполняет операцию вычитания двух операндов одинакового типа с возвратом внешнего результата.</summary>
    abstract static TResult operator -(TSelf left, TSelf right);
}

/// <summary>
/// Замкнутый контракт левостороннего вычитания: <c>TSelf - TSelf = TSelf</c>.
/// </summary>
/// <typeparam name="TSelf">Тип операндов и результата.</typeparam>
public interface ILeftSubstractable<TSelf> where TSelf : ILeftSubstractable<TSelf>
{
    /// <summary>Выполняет операцию вычитания с возвратом значения того же типа.</summary>
    abstract static TSelf operator -(TSelf left, TSelf right);
}

#endregion

#region Right Arithmetic Operations

/// <summary>
/// Контракт правостороннего умножения: <c>TOther * TSelf = TResult</c>.
/// </summary>
/// <typeparam name="TSelf">Тип правого операнда.</typeparam>
/// <typeparam name="TOther">Тип левого операнда.</typeparam>
/// <typeparam name="TResult">Тип результата операции.</typeparam>
public interface IRightMultible<TSelf, TOther, TResult> where TSelf : IRightMultible<TSelf, TOther, TResult>
{
    /// <summary>Выполняет операцию умножения внешнего типа на текущий тип.</summary>
    abstract static TResult operator *(TOther left, TSelf right);
}

/// <summary>
/// Контракт правостороннего умножения одинаковых типов: <c>TSelf * TSelf = TResult</c>.
/// </summary>
/// <typeparam name="TSelf">Тип операндов.</typeparam>
/// <typeparam name="TResult">Тип результата операции.</typeparam>
public interface IRightMultible<TSelf, TResult> where TSelf : IRightMultible<TSelf, TResult>
{
    /// <summary>Выполняет операцию правостороннего умножения операндов типа <typeparamref name="TSelf"/>.</summary>
    abstract static TResult operator *(TSelf left, TSelf right);
}

/// <summary>
/// Замкнутый контракт правостороннего умножения: <c>TSelf * TSelf = TSelf</c>.
/// </summary>
/// <typeparam name="TSelf">Тип операндов и результата.</typeparam>
public interface IRightMultible<TSelf> where TSelf : IRightMultible<TSelf>
{
    /// <summary>Выполняет замкнутую операцию правостороннего умножения.</summary>
    abstract static TSelf operator *(TSelf left, TSelf right);
}

/// <summary>
/// Контракт правостороннего сложения: <c>TOther + TSelf = TResult</c>.
/// </summary>
/// <typeparam name="TSelf">Тип правого операнда.</typeparam>
/// <typeparam name="TOther">Тип левого операнда.</typeparam>
/// <typeparam name="TResult">Тип результата операции.</typeparam>
public interface IRightAddable<TSelf, TOther, TResult> where TSelf : IRightAddable<TSelf, TOther, TResult>
{
    /// <summary>Выполняет операцию сложения внешнего типа с текущим типом.</summary>
    abstract static TResult operator +(TOther left, TSelf right);
}

/// <summary>
/// Контракт правостороннего сложения одинаковых типов: <c>TSelf + TSelf = TResult</c>.
/// </summary>
/// <typeparam name="TSelf">Тип операндов.</typeparam>
/// <typeparam name="TResult">Тип результата операции.</typeparam>
public interface IRightAddable<TSelf, TResult> where TSelf : IRightAddable<TSelf, TResult>
{
    /// <summary>Выполняет операцию правостороннего сложения операндов типа <typeparamref name="TSelf"/>.</summary>
    abstract static TResult operator +(TSelf left, TSelf right);
}

/// <summary>
/// Замкнутый контракт правостороннего сложения: <c>TSelf + TSelf = TSelf</c>.
/// </summary>
/// <typeparam name="TSelf">Тип операндов и результата.</typeparam>
public interface IRightAddable<TSelf> where TSelf : IRightAddable<TSelf>
{
    /// <summary>Выполняет замкнутую операцию правостороннего сложения.</summary>
    abstract static TSelf operator +(TSelf left, TSelf right);
}

/// <summary>
/// Контракт правостороннего деления: <c>TOther / TSelf = TResult</c>.
/// </summary>
/// <typeparam name="TSelf">Тип правого операнда (делителя).</typeparam>
/// <typeparam name="TOther">Тип левого операнда (делимого).</typeparam>
/// <typeparam name="TResult">Тип результата операции.</typeparam>
public interface IRightDividable<TSelf, TOther, TResult> where TSelf : IRightDividable<TSelf, TOther, TResult>
{
    /// <summary>Выполняет операцию деления внешнего типа на текущий тип.</summary>
    abstract static TResult operator /(TOther left, TSelf right);
}

/// <summary>
/// Контракт правостороннего деления одинаковых типов: <c>TSelf / TSelf = TResult</c>.
/// </summary>
/// <typeparam name="TSelf">Тип операндов.</typeparam>
/// <typeparam name="TResult">Тип результата операции.</typeparam>
public interface IRightDividable<TSelf, TResult> where TSelf : IRightDividable<TSelf, TResult>
{
    /// <summary>Выполняет операцию правостороннего деления операндов типа <typeparamref name="TSelf"/>.</summary>
    abstract static TResult operator /(TSelf left, TSelf right);
}

/// <summary>
/// Замкнутый контракт правостороннего деления: <c>TSelf / TSelf = TSelf</c>.
/// </summary>
/// <typeparam name="TSelf">Тип операндов и результата.</typeparam>
public interface IRightDividable<TSelf> where TSelf : IRightDividable<TSelf>
{
    /// <summary>Выполняет замкнутую операцию правостороннего деления.</summary>
    abstract static TSelf operator /(TSelf left, TSelf right);
}

/// <summary>
/// Контракт правостороннего вычитания: <c>TOther - TSelf = TResult</c>.
/// </summary>
/// <typeparam name="TSelf">Тип правого операнда (вычитаемого).</typeparam>
/// <typeparam name="TOther">Тип левого операнда (уменьшаемого).</typeparam>
/// <typeparam name="TResult">Тип результата операции.</typeparam>
public interface IRightSubstractable<TSelf, TOther, TResult> where TSelf : IRightSubstractable<TSelf, TOther, TResult>
{
    /// <summary>Выполняет операцию вычитания текущего типа из внешнего типа.</summary>
    abstract static TResult operator -(TOther left, TSelf rightOther);
}

/// <summary>
/// Контракт правостороннего вычитания одинаковых типов: <c>TSelf - TSelf = TResult</c>.
/// </summary>
/// <typeparam name="TSelf">Тип операндов.</typeparam>
/// <typeparam name="TResult">Тип результата операции.</typeparam>
public interface IRightSubstractable<TSelf, TResult> where TSelf : IRightSubstractable<TSelf, TResult>
{
    /// <summary>Выполняет операцию правостороннего вычитания операндов типа <typeparamref name="TSelf"/>.</summary>
    abstract static TResult operator -(TSelf left, TSelf rightOther);
}

/// <summary>
/// Замкнутый контракт правостороннего вычитания: <c>TSelf - TSelf = TSelf</c>.
/// </summary>
/// <typeparam name="TSelf">Тип операндов и результата.</typeparam>
public interface IRightSubstractable<TSelf> where TSelf : IRightSubstractable<TSelf>
{
    /// <summary>Выполняет замкнутую операцию правостороннего вычитания.</summary>
    abstract static TSelf operator -(TSelf left, TSelf rightOther);
}

#endregion

#region Composite Left/Right Numeric Aggregates

/// <summary>
/// Агрегирующий контракт для всех левосторонних арифметических операций с внешним типом <typeparamref name="TOther"/>.
/// </summary>
public interface ILeftNumeric<TSelf, TOther, TResult> : 
    ILeftMultible<TSelf, TOther, TResult>, 
    ILeftAddable<TSelf, TOther, TResult>, 
    ILeftDividable<TSelf, TOther, TResult>, 
    ILeftSubstractable<TSelf, TOther, TResult> 
    where TSelf : ILeftNumeric<TSelf, TOther, TResult> { }

/// <summary>
/// Агрегирующий контракт для всех левосторонних арифметических операций над одинаковыми типами с внешним результатом <typeparamref name="TResult"/>.
/// </summary>
public interface ILeftNumeric<TSelf, TResult> : 
    ILeftMultible<TSelf, TResult>, 
    ILeftAddable<TSelf, TResult>, 
    ILeftDividable<TSelf, TResult>, 
    ILeftSubstractable<TSelf, TResult> 
    where TSelf : ILeftNumeric<TSelf, TResult> { }

/// <summary>
/// Агрегирующий контракт для всех замкнутых левосторонних арифметических операций типа <typeparamref name="TSelf"/>.
/// </summary>
public interface ILeftNumeric<TSelf> : 
    ILeftMultible<TSelf>, 
    ILeftAddable<TSelf>, 
    ILeftDividable<TSelf>, 
    ILeftSubstractable<TSelf> 
    where TSelf : ILeftNumeric<TSelf> { }

/// <summary>
/// Агрегирующий контракт для всех правосторонних арифметических операций с внешним типом <typeparamref name="TOther"/>.
/// </summary>
public interface IRightNumeric<TSelf, TOther, TResult> : 
    IRightMultible<TSelf, TOther, TResult>, 
    IRightAddable<TSelf, TOther, TResult>, 
    IRightDividable<TSelf, TOther, TResult>, 
    IRightSubstractable<TSelf, TOther, TResult> 
    where TSelf : IRightNumeric<TSelf, TOther, TResult> { }

/// <summary>
/// Агрегирующий контракт для всех правосторонних арифметических операций над одинаковыми типами с внешним результатом <typeparamref name="TResult"/>.
/// </summary>
public interface IRightNumeric<TSelf, TResult> : 
    IRightMultible<TSelf, TResult>, 
    IRightAddable<TSelf, TResult>, 
    IRightDividable<TSelf, TResult>, 
    IRightSubstractable<TSelf, TResult> 
    where TSelf : IRightNumeric<TSelf, TResult> { }

/// <summary>
/// Агрегирующий контракт для всех замкнутых правосторонних арифметических операций типа <typeparamref name="TSelf"/>.
/// </summary>
public interface IRightNumeric<TSelf> : 
    IRightMultible<TSelf>, 
    IRightAddable<TSelf>, 
    IRightDividable<TSelf>, 
    IRightSubstractable<TSelf> 
    where TSelf : IRightNumeric<TSelf> { }

#endregion

#region Bilateral Operation Aggregates

/// <summary>
/// Двустороннее умножение с внешним типом <typeparamref name="TOther"/>: поддержка <c>TSelf * TOther</c> и <c>TOther * TSelf</c>.
/// </summary>
public interface IMultible<TSelf, TOther, TResult> : 
    ILeftMultible<TSelf, TOther, TResult>, 
    IRightMultible<TSelf, TOther, TResult> 
    where TSelf : IMultible<TSelf, TOther, TResult> { }

/// <summary>
/// Двустороннее умножение одинаковых типов с результатом <typeparamref name="TResult"/>.
/// </summary>
public interface IMultible<TSelf, TResult> : 
    ILeftMultible<TSelf, TResult>, 
    IRightMultible<TSelf, TResult> 
    where TSelf : IMultible<TSelf, TResult> { }

/// <summary>
/// Замкнутое двустороннее умножение типа <typeparamref name="TSelf"/>.
/// </summary>
public interface IMultible<TSelf> : 
    ILeftMultible<TSelf>, 
    IRightMultible<TSelf> 
    where TSelf : IMultible<TSelf> { }

/// <summary>
/// Двустороннее сложение с внешним типом <typeparamref name="TOther"/>: поддержка <c>TSelf + TOther</c> и <c>TOther + TSelf</c>.
/// </summary>
public interface IAddable<TSelf, TOther, TResult> : 
    ILeftAddable<TSelf, TOther, TResult>, 
    IRightAddable<TSelf, TOther, TResult> 
    where TSelf : IAddable<TSelf, TOther, TResult> { }

/// <summary>
/// Двустороннее сложение одинаковых типов с результатом <typeparamref name="TResult"/>.
/// </summary>
public interface IAddable<TSelf, TResult> : 
    ILeftAddable<TSelf, TResult>, 
    IRightAddable<TSelf, TResult> 
    where TSelf : IAddable<TSelf, TResult> { }

/// <summary>
/// Замкнутое двустороннее сложение типа <typeparamref name="TSelf"/>.
/// </summary>
public interface IAddable<TSelf> : 
    ILeftAddable<TSelf>, 
    IRightAddable<TSelf> 
    where TSelf : IAddable<TSelf> { }

/// <summary>
/// Двустороннее деление с внешним типом <typeparamref name="TOther"/>: поддержка <c>TSelf / TOther</c> и <c>TOther / TSelf</c>.
/// </summary>
public interface IDiviable<TSelf, TOther, TResult> : 
    ILeftDividable<TSelf, TOther, TResult>, 
    IRightDividable<TSelf, TOther, TResult> 
    where TSelf : IDiviable<TSelf, TOther, TResult> { }

/// <summary>
/// Двустороннее деление одинаковых типов с результатом <typeparamref name="TResult"/>.
/// </summary>
public interface IDiviable<TSelf, TResult> : 
    ILeftDividable<TSelf, TResult>, 
    IRightDividable<TSelf, TResult> 
    where TSelf : IDiviable<TSelf, TResult> { }

/// <summary>
/// Замкнутое двустороннее деление типа <typeparamref name="TSelf"/>.
/// </summary>
public interface IDiviable<TSelf> : 
    ILeftDividable<TSelf>, 
    IRightDividable<TSelf> 
    where TSelf : IDiviable<TSelf> { }

/// <summary>
/// Двустороннее вычитание с внешним типом <typeparamref name="TOther"/>: поддержка <c>TSelf - TOther</c> и <c>TOther - TSelf</c>.
/// </summary>
public interface ISubstractable<TSelf, TOther, TResult> : 
    ILeftSubstractable<TSelf, TOther, TResult>, 
    IRightSubstractable<TSelf, TOther, TResult> 
    where TSelf : ISubstractable<TSelf, TOther, TResult> { }

/// <summary>
/// Двустороннее вычитание одинаковых типов с результатом <typeparamref name="TResult"/>.
/// </summary>
public interface ISubstractable<TSelf, TResult> : 
    ILeftSubstractable<TSelf, TResult>, 
    IRightSubstractable<TSelf, TResult> 
    where TSelf : ISubstractable<TSelf, TResult> { }

/// <summary>
/// Замкнутое двустороннее вычитание типа <typeparamref name="TSelf"/>.
/// </summary>
public interface ISubstractable<TSelf> : 
    ILeftSubstractable<TSelf>, 
    IRightSubstractable<TSelf> 
    where TSelf : ISubstractable<TSelf> { }

#endregion

#region Full Numeric Aggregates

/// <summary>
/// Полная двусторонняя математическая точка входа для типа <typeparamref name="TSelf"/> при взаимодействии с внешним типом <typeparamref name="TOther"/>.
/// </summary>
/// <typeparam name="TSelf">Целевой тип структуры.</typeparam>
/// <typeparam name="TOther">Внешний операнд (например, скаляр <c>float</c>).</typeparam>
/// <typeparam name="TResult">Тип результата вычислений.</typeparam>
public interface INumeric<TSelf, TOther, TResult> : 
    IMultible<TSelf, TOther, TResult>, 
    IAddable<TSelf, TOther, TResult>, 
    IDiviable<TSelf, TOther, TResult>, 
    ISubstractable<TSelf, TOther, TResult> 
    where TSelf : INumeric<TSelf, TOther, TResult> { }

/// <summary>
/// Полная двусторонняя математическая точка входа для однотипных операндов с внешним результатом <typeparamref name="TResult"/>.
/// </summary>
/// <typeparam name="TSelf">Целевой тип структуры.</typeparam>
/// <typeparam name="TResult">Тип результата вычислений.</typeparam>
public interface INumeric<TSelf, TResult> : 
    IMultible<TSelf, TResult>, 
    IAddable<TSelf, TResult>, 
    IDiviable<TSelf, TResult>, 
    ISubstractable<TSelf, TResult> 
    where TSelf : INumeric<TSelf, TResult> { }

/// <summary>
/// Полная замкнутая двусторонняя математическая точка входа (<c>+, -, *, /</c>), где все операнды и результат одного типа.
/// </summary>
/// <typeparam name="TSelf">Целевой тип структуры.</typeparam>
public interface INumeric<TSelf> : 
    IMultible<TSelf>, 
    IAddable<TSelf>, 
    IDiviable<TSelf>, 
    ISubstractable<TSelf> 
    where TSelf : INumeric<TSelf> { }

#endregion
#region Unary Logical & Bitwise Operations

/// <summary>
/// Контракт унарного логического отрицания: <c>!TSelf = TResult</c>.
/// </summary>
/// <typeparam name="TSelf">Тип операнда.</typeparam>
/// <typeparam name="TResult">Тип результата операции.</typeparam>
public interface ILogicalNotable<TSelf, TResult> where TSelf : ILogicalNotable<TSelf, TResult>
{
    /// <summary>Выполняет операцию логического отрицания (!).</summary>
    static abstract TResult operator !(TSelf value);
}

/// <summary>
/// Замкнутый контракт унарного логического отрицания: <c>!TSelf = TSelf</c>.
/// </summary>
/// <typeparam name="TSelf">Тип операнда и результата.</typeparam>
public interface ILogicalNotable<TSelf> where TSelf : ILogicalNotable<TSelf>
{
    /// <summary>Выполняет замкнутую операцию логического отрицания (!).</summary>
    static abstract TSelf operator !(TSelf value);
}

/// <summary>
/// Контракт поразрядного (побитового) дополнения: <c>~TSelf = TResult</c>.
/// </summary>
/// <typeparam name="TSelf">Тип операнда.</typeparam>
/// <typeparam name="TResult">Тип результата операции.</typeparam>
public interface IBitwiseNotable<TSelf, TResult> where TSelf : IBitwiseNotable<TSelf, TResult>
{
    /// <summary>Выполняет операцию побитового отрицания (~).</summary>
    static abstract TResult operator ~(TSelf value);
}

/// <summary>
/// Замкнутый контракт поразрядного (побитового) дополнения: <c>~TSelf = TSelf</c>.
/// </summary>
/// <typeparam name="TSelf">Тип операнда и результата.</typeparam>
public interface IBitwiseNotable<TSelf> where TSelf : IBitwiseNotable<TSelf>
{
    /// <summary>Выполняет замкнутую операцию побитового отрицания (~).</summary>
    static abstract TSelf operator ~(TSelf value);
}

/// <summary>
/// Контракт для определения истинности типа, позволяющий использовать его в логических условиях (<c>if</c>, <c>? :</c>, <c>&amp;&amp;</c>, <c>||</c>).
/// </summary>
/// <typeparam name="TSelf">Тип реализующей структуры.</typeparam>
public interface ITruthable<TSelf> where TSelf : ITruthable<TSelf>
{
    /// <summary>Определяет, истинно ли значение объекта.</summary>
    static abstract bool operator true(TSelf value);

    /// <summary>Определяет, ложно ли значение объекта.</summary>
    static abstract bool operator false(TSelf value);
}

#endregion

#region Left Binary Logical Operations

/// <summary>
/// Контракт левосторонней логической/побитовой операции И (&amp;) с внешним типом: <c>TSelf &amp; TOther = TResult</c>.
/// </summary>
/// <typeparam name="TSelf">Тип левого операнда.</typeparam>
/// <typeparam name="TOther">Тип правого операнда.</typeparam>
/// <typeparam name="TResult">Тип результата операции.</typeparam>
public interface ILeftAndable<TSelf, TOther, TResult> where TSelf : ILeftAndable<TSelf, TOther, TResult>
{
    /// <summary>Выполняет операцию И (&amp;) текущего типа с внешним типом.</summary>
    static abstract TResult operator &(TSelf left, TOther right);
}

/// <summary>
/// Контракт левосторонней операции И (&amp;) для однотипных операндов: <c>TSelf &amp; TSelf = TResult</c>.
/// </summary>
/// <typeparam name="TSelf">Тип операндов.</typeparam>
/// <typeparam name="TResult">Тип результата операции.</typeparam>
public interface ILeftAndable<TSelf, TResult> where TSelf : ILeftAndable<TSelf, TResult>
{
    /// <summary>Выполняет операцию И (&amp;) с внешним типом результата.</summary>
    static abstract TResult operator &(TSelf left, TSelf right);
}

/// <summary>
/// Замкнутый контракт левосторонней операции И (&amp;): <c>TSelf &amp; TSelf = TSelf</c>.
/// </summary>
/// <typeparam name="TSelf">Тип операндов и результата.</typeparam>
public interface ILeftAndable<TSelf> where TSelf : ILeftAndable<TSelf>
{
    /// <summary>Выполняет замкнутую операцию И (&amp;).</summary>
    static abstract TSelf operator &(TSelf left, TSelf right);
}

/// <summary>
/// Контракт левосторонней логической/побитовой операции ИЛИ (|) с внешним типом: <c>TSelf | TOther = TResult</c>.
/// </summary>
/// <typeparam name="TSelf">Тип левого операнда.</typeparam>
/// <typeparam name="TOther">Тип правого операнда.</typeparam>
/// <typeparam name="TResult">Тип результата операции.</typeparam>
public interface ILeftOrable<TSelf, TOther, TResult> where TSelf : ILeftOrable<TSelf, TOther, TResult>
{
    /// <summary>Выполняет операцию ИЛИ (|) текущего типа с внешним типом.</summary>
    static abstract TResult operator |(TSelf left, TOther right);
}

/// <summary>
/// Контракт левосторонней операции ИЛИ (|) для однотипных операндов: <c>TSelf | TSelf = TResult</c>.
/// </summary>
/// <typeparam name="TSelf">Тип операндов.</typeparam>
/// <typeparam name="TResult">Тип результата операции.</typeparam>
public interface ILeftOrable<TSelf, TResult> where TSelf : ILeftOrable<TSelf, TResult>
{
    /// <summary>Выполняет операцию ИЛИ (|) с внешним типом результата.</summary>
    static abstract TResult operator |(TSelf left, TSelf right);
}

/// <summary>
/// Замкнутый контракт левосторонней операции ИЛИ (|): <c>TSelf | TSelf = TSelf</c>.
/// </summary>
/// <typeparam name="TSelf">Тип операндов и результата.</typeparam>
public interface ILeftOrable<TSelf> where TSelf : ILeftOrable<TSelf>
{
    /// <summary>Выполняет замкнутую операцию ИЛИ (|).</summary>
    static abstract TSelf operator |(TSelf left, TSelf right);
}

/// <summary>
/// Контракт левосторонней логической/побитовой операции ИСКЛЮЧАЮЩЕЕ ИЛИ (^) с внешним типом: <c>TSelf ^ TOther = TResult</c>.
/// </summary>
/// <typeparam name="TSelf">Тип левого операнда.</typeparam>
/// <typeparam name="TOther">Тип правого операнда.</typeparam>
/// <typeparam name="TResult">Тип результата операции.</typeparam>
public interface ILeftXorable<TSelf, TOther, TResult> where TSelf : ILeftXorable<TSelf, TOther, TResult>
{
    /// <summary>Выполняет операцию ИСКЛЮЧАЮЩЕЕ ИЛИ (^) текущего типа с внешним типом.</summary>
    static abstract TResult operator ^(TSelf left, TOther right);
}

/// <summary>
/// Контракт левосторонней операции ИСКЛЮЧАЮЩЕЕ ИЛИ (^) для однотипных операндов: <c>TSelf ^ TSelf = TResult</c>.
/// </summary>
/// <typeparam name="TSelf">Тип операндов.</typeparam>
/// <typeparam name="TResult">Тип результата операции.</typeparam>
public interface ILeftXorable<TSelf, TResult> where TSelf : ILeftXorable<TSelf, TResult>
{
    /// <summary>Выполняет операцию ИСКЛЮЧАЮЩЕЕ ИЛИ (^) с внешним типом результата.</summary>
    static abstract TResult operator ^(TSelf left, TSelf right);
}

/// <summary>
/// Замкнутый контракт левосторонней операции ИСКЛЮЧАЮЩЕЕ ИЛИ (^): <c>TSelf ^ TSelf = TSelf</c>.
/// </summary>
/// <typeparam name="TSelf">Тип операндов и результата.</typeparam>
public interface ILeftXorable<TSelf> where TSelf : ILeftXorable<TSelf>
{
    /// <summary>Выполняет замкнутую операцию ИСКЛЮЧАЮЩЕЕ ИЛИ (^).</summary>
    static abstract TSelf operator ^(TSelf left, TSelf right);
}

#endregion

#region Right Binary Logical Operations

/// <summary>
/// Контракт правосторонней логической/побитовой операции И (&amp;): <c>TOther &amp; TSelf = TResult</c>.
/// </summary>
/// <typeparam name="TSelf">Тип правого операнда.</typeparam>
/// <typeparam name="TOther">Тип левого операнда.</typeparam>
/// <typeparam name="TResult">Тип результата операции.</typeparam>
public interface IRightAndable<TSelf, TOther, TResult> where TSelf : IRightAndable<TSelf, TOther, TResult>
{
    /// <summary>Выполняет операцию И (&amp;) внешнего типа с текущим типом.</summary>
    static abstract TResult operator &(TOther left, TSelf right);
}

/// <summary>
/// Контракт правосторонней операции И (&amp;) одинаковых типов: <c>TSelf &amp; TSelf = TResult</c>.
/// </summary>
/// <typeparam name="TSelf">Тип операндов.</typeparam>
/// <typeparam name="TResult">Тип результата операции.</typeparam>
public interface IRightAndable<TSelf, TResult> where TSelf : IRightAndable<TSelf, TResult>
{
    /// <summary>Выполняет операцию правостороннего И (&amp;).</summary>
    static abstract TResult operator &(TSelf left, TSelf right);
}

/// <summary>
/// Замкнутый контракт правосторонней операции И (&amp;): <c>TSelf &amp; TSelf = TSelf</c>.
/// </summary>
/// <typeparam name="TSelf">Тип операндов и результата.</typeparam>
public interface IRightAndable<TSelf> where TSelf : IRightAndable<TSelf>
{
    /// <summary>Выполняет замкнутую операцию правостороннего И (&amp;).</summary>
    static abstract TSelf operator &(TSelf left, TSelf right);
}

/// <summary>
/// Контракт правосторонней логической/побитовой операции ИЛИ (|): <c>TOther | TSelf = TResult</c>.
/// </summary>
/// <typeparam name="TSelf">Тип правого операнда.</typeparam>
/// <typeparam name="TOther">Тип левого операнда.</typeparam>
/// <typeparam name="TResult">Тип результата операции.</typeparam>
public interface IRightOrable<TSelf, TOther, TResult> where TSelf : IRightOrable<TSelf, TOther, TResult>
{
    /// <summary>Выполняет операцию ИЛИ (|) внешнего типа с текущим типом.</summary>
    static abstract TResult operator |(TOther left, TSelf right);
}

/// <summary>
/// Контракт правосторонней операции ИЛИ (|) одинаковых типов: <c>TSelf | TSelf = TResult</c>.
/// </summary>
/// <typeparam name="TSelf">Тип операндов.</typeparam>
/// <typeparam name="TResult">Тип результата операции.</typeparam>
public interface IRightOrable<TSelf, TResult> where TSelf : IRightOrable<TSelf, TResult>
{
    /// <summary>Выполняет операцию правостороннего ИЛИ (|).</summary>
    static abstract TResult operator |(TSelf left, TSelf right);
}

/// <summary>
/// Замкнутый контракт правосторонней операции ИЛИ (|): <c>TSelf | TSelf = TSelf</c>.
/// </summary>
/// <typeparam name="TSelf">Тип операндов и результата.</typeparam>
public interface IRightOrable<TSelf> where TSelf : IRightOrable<TSelf>
{
    /// <summary>Выполняет замкнутую операцию правостороннего ИЛИ (|).</summary>
    static abstract TSelf operator |(TSelf left, TSelf right);
}

/// <summary>
/// Контракт правосторонней логической/побитовой операции ИСКЛЮЧАЮЩЕЕ ИЛИ (^): <c>TOther ^ TSelf = TResult</c>.
/// </summary>
/// <typeparam name="TSelf">Тип правого операнда.</typeparam>
/// <typeparam name="TOther">Тип левого операнда.</typeparam>
/// <typeparam name="TResult">Тип результата операции.</typeparam>
public interface IRightXorable<TSelf, TOther, TResult> where TSelf : IRightXorable<TSelf, TOther, TResult>
{
    /// <summary>Выполняет операцию ИСКЛЮЧАЮЩЕЕ ИЛИ (^) внешнего типа с текущим типом.</summary>
    static abstract TResult operator ^(TOther left, TSelf right);
}

/// <summary>
/// Контракт правосторонней операции ИСКЛЮЧАЮЩЕЕ ИЛИ (^) одинаковых типов: <c>TSelf ^ TSelf = TResult</c>.
/// </summary>
/// <typeparam name="TSelf">Тип операндов.</typeparam>
/// <typeparam name="TResult">Тип результата операции.</typeparam>
public interface IRightXorable<TSelf, TResult> where TSelf : IRightXorable<TSelf, TResult>
{
    /// <summary>Выполняет операцию правостороннего ИСКЛЮЧАЮЩЕГО ИЛИ (^).</summary>
    static abstract TResult operator ^(TSelf left, TSelf right);
}

/// <summary>
/// Замкнутый контракт правосторонней операции ИСКЛЮЧАЮЩЕЕ ИЛИ (^): <c>TSelf ^ TSelf = TSelf</c>.
/// </summary>
/// <typeparam name="TSelf">Тип операндов и результата.</typeparam>
public interface IRightXorable<TSelf> where TSelf : IRightXorable<TSelf>
{
    /// <summary>Выполняет замкнутую операцию правостороннего ИСКЛЮЧАЮЩЕГО ИЛИ (^).</summary>
    static abstract TSelf operator ^(TSelf left, TSelf right);
}

#endregion

#region Composite Left/Right Logical Aggregates

/// <summary>
/// Агрегирующий контракт для всех левосторонних логических операций с внешним типом <typeparamref name="TOther"/>.
/// </summary>
public interface ILeftLogical<TSelf, TOther, TResult> : 
    ILeftAndable<TSelf, TOther, TResult>, 
    ILeftOrable<TSelf, TOther, TResult>, 
    ILeftXorable<TSelf, TOther, TResult> 
    where TSelf : ILeftLogical<TSelf, TOther, TResult> { }

/// <summary>
/// Агрегирующий контракт для всех левосторонних логических операций над одинаковыми типами с внешним результатом <typeparamref name="TResult"/>.
/// </summary>
public interface ILeftLogical<TSelf, TResult> : 
    ILeftAndable<TSelf, TResult>, 
    ILeftOrable<TSelf, TResult>, 
    ILeftXorable<TSelf, TResult> 
    where TSelf : ILeftLogical<TSelf, TResult> { }

/// <summary>
/// Агрегирующий контракт для всех замкнутых левосторонних логических операций типа <typeparamref name="TSelf"/>.
/// </summary>
public interface ILeftLogical<TSelf> : 
    ILeftAndable<TSelf>, 
    ILeftOrable<TSelf>, 
    ILeftXorable<TSelf>,
    ILogicalNotable<TSelf>,
    IBitwiseNotable<TSelf>
    where TSelf : ILeftLogical<TSelf> { }

/// <summary>
/// Агрегирующий контракт для всех правосторонних логических операций с внешним типом <typeparamref name="TOther"/>.
/// </summary>
public interface IRightLogical<TSelf, TOther, TResult> : 
    IRightAndable<TSelf, TOther, TResult>, 
    IRightOrable<TSelf, TOther, TResult>, 
    IRightXorable<TSelf, TOther, TResult> 
    where TSelf : IRightLogical<TSelf, TOther, TResult> { }

/// <summary>
/// Агрегирующий контракт для всех правосторонних логических операций над одинаковыми типами с внешним результатом <typeparamref name="TResult"/>.
/// </summary>
public interface IRightLogical<TSelf, TResult> : 
    IRightAndable<TSelf, TResult>, 
    IRightOrable<TSelf, TResult>, 
    IRightXorable<TSelf, TResult> 
    where TSelf : IRightLogical<TSelf, TResult> { }

/// <summary>
/// Агрегирующий контракт для всех замкнутых правосторонних логических операций типа <typeparamref name="TSelf"/>.
/// </summary>
public interface IRightLogical<TSelf> : 
    IRightAndable<TSelf>, 
    IRightOrable<TSelf>, 
    IRightXorable<TSelf>,
    ILogicalNotable<TSelf>,
    IBitwiseNotable<TSelf>
    where TSelf : IRightLogical<TSelf> { }

#endregion

#region Bilateral Operation Aggregates

/// <summary>
/// Двусторонняя операция И (&amp;) с внешним типом <typeparamref name="TOther"/>: поддержка <c>TSelf &amp; TOther</c> и <c>TOther &amp; TSelf</c>.
/// </summary>
public interface IAndable<TSelf, TOther, TResult> : 
    ILeftAndable<TSelf, TOther, TResult>, 
    IRightAndable<TSelf, TOther, TResult> 
    where TSelf : IAndable<TSelf, TOther, TResult> { }

/// <summary>
/// Двусторонняя операция И (&amp;) одинаковых типов с результатом <typeparamref name="TResult"/>.
/// </summary>
public interface IAndable<TSelf, TResult> : 
    ILeftAndable<TSelf, TResult>, 
    IRightAndable<TSelf, TResult> 
    where TSelf : IAndable<TSelf, TResult> { }

/// <summary>
/// Замкнутая двусторонняя операция И (&amp;) типа <typeparamref name="TSelf"/>.
/// </summary>
public interface IAndable<TSelf> : 
    ILeftAndable<TSelf>, 
    IRightAndable<TSelf> 
    where TSelf : IAndable<TSelf> { }

/// <summary>
/// Двусторонняя операция ИЛИ (|) с внешним типом <typeparamref name="TOther"/>: поддержка <c>TSelf | TOther</c> и <c>TOther | TSelf</c>.
/// </summary>
public interface IOrable<TSelf, TOther, TResult> : 
    ILeftOrable<TSelf, TOther, TResult>, 
    IRightOrable<TSelf, TOther, TResult> 
    where TSelf : IOrable<TSelf, TOther, TResult> { }

/// <summary>
/// Двусторонняя операция ИЛИ (|) одинаковых типов с результатом <typeparamref name="TResult"/>.
/// </summary>
public interface IOrable<TSelf, TResult> : 
    ILeftOrable<TSelf, TResult>, 
    IRightOrable<TSelf, TResult> 
    where TSelf : IOrable<TSelf, TResult> { }

/// <summary>
/// Замкнутая двусторонняя операция ИЛИ (|) типа <typeparamref name="TSelf"/>.
/// </summary>
public interface IOrable<TSelf> : 
    ILeftOrable<TSelf>, 
    IRightOrable<TSelf> 
    where TSelf : IOrable<TSelf> { }

/// <summary>
/// Двусторонняя операция ИСКЛЮЧАЮЩЕЕ ИЛИ (^) с внешним типом <typeparamref name="TOther"/>: поддержка <c>TSelf ^ TOther</c> и <c>TOther ^ TSelf</c>.
/// </summary>
public interface IXorable<TSelf, TOther, TResult> : 
    ILeftXorable<TSelf, TOther, TResult>, 
    IRightXorable<TSelf, TOther, TResult> 
    where TSelf : IXorable<TSelf, TOther, TResult> { }

/// <summary>
/// Двусторонняя операция ИСКЛЮЧАЮЩЕЕ ИЛИ (^) одинаковых типов с результатом <typeparamref name="TResult"/>.
/// </summary>
public interface IXorable<TSelf, TResult> : 
    ILeftXorable<TSelf, TResult>, 
    IRightXorable<TSelf, TResult> 
    where TSelf : IXorable<TSelf, TResult> { }

/// <summary>
/// Замкнутая двусторонняя операция ИСКЛЮЧАЮЩЕЕ ИЛИ (^) типа <typeparamref name="TSelf"/>.
/// </summary>
public interface IXorable<TSelf> : 
    ILeftXorable<TSelf>, 
    IRightXorable<TSelf> 
    where TSelf : IXorable<TSelf> { }

#endregion

#region Full Logical Aggregates

/// <summary>
/// Полная двусторонняя логическая точка входа для типа <typeparamref name="TSelf"/> при взаимодействии с внешним типом <typeparamref name="TOther"/>.
/// </summary>
/// <typeparam name="TSelf">Целевой тип структуры.</typeparam>
/// <typeparam name="TOther">Внешний операнд.</typeparam>
/// <typeparam name="TResult">Тип результата вычислений.</typeparam>
public interface ILogical<TSelf, TOther, TResult> : 
    IAndable<TSelf, TOther, TResult>, 
    IOrable<TSelf, TOther, TResult>, 
    IXorable<TSelf, TOther, TResult> 
    where TSelf : ILogical<TSelf, TOther, TResult> { }

/// <summary>
/// Полная двусторонняя логическая точка входа для однотипных операндов с внешним результатом <typeparamref name="TResult"/>.
/// </summary>
/// <typeparam name="TSelf">Целевой тип структуры.</typeparam>
/// <typeparam name="TResult">Тип результата вычислений.</typeparam>
public interface ILogical<TSelf, TResult> : 
    IAndable<TSelf, TResult>, 
    IOrable<TSelf, TResult>, 
    IXorable<TSelf, TResult> 
    where TSelf : ILogical<TSelf, TResult> { }

/// <summary>
/// Полная замкнутая двусторонняя логическая и побитовая точка входа (<c>&amp;, |, ^, !, ~</c>), где все операнды и результат одного типа.
/// </summary>
/// <typeparam name="TSelf">Целевой тип структуры.</typeparam>
public interface ILogical<TSelf> : 
    IAndable<TSelf>, 
    IOrable<TSelf>, 
    IXorable<TSelf>,
    ILogicalNotable<TSelf>,
    IBitwiseNotable<TSelf>,
    ITruthable<TSelf>
    where TSelf : ILogical<TSelf> { }

#endregion
#region Equality Operators (==, !=)

/// <summary>
/// Контракт левосторонней проверки на равенство и неравенство с внешним типом: <c>TSelf == TOther</c> и <c>TSelf != TOther</c>.
/// </summary>
/// <typeparam name="TSelf">Тип левого операнда.</typeparam>
/// <typeparam name="TOther">Тип правого операнда.</typeparam>
/// <typeparam name="TResult">Тип результата проверки (обычно <see cref="bool"/> или маска для SIMD).</typeparam>
public interface ILeftEquatable<TSelf, TOther, TResult> where TSelf : ILeftEquatable<TSelf, TOther, TResult>
{
    /// <summary>Проверяет равенство левого операнда и правого операнда.</summary>
    static abstract TResult operator ==(TSelf left, TOther right);

    /// <summary>Проверяет неравенство левого операнда и правого операнда.</summary>
    static abstract TResult operator !=(TSelf left, TOther right);
}

/// <summary>
/// Контракт проверки на равенство и неравенство одинаковых типов с внешним результатом: <c>TSelf == TSelf</c> и <c>TSelf != TSelf</c>.
/// </summary>
/// <typeparam name="TSelf">Тип операндов.</typeparam>
/// <typeparam name="TResult">Тип результата проверки.</typeparam>
public interface ILeftEquatable<TSelf, TResult> where TSelf : ILeftEquatable<TSelf, TResult>
{
    /// <summary>Проверяет равенство двух операндов одного типа с внешним типом результата.</summary>
    static abstract TResult operator ==(TSelf left, TSelf right);

    /// <summary>Проверяет неравенство двух операндов одного типа с внешним типом результата.</summary>
    static abstract TResult operator !=(TSelf left, TSelf right);
}

/// <summary>
/// Стандартный замкнутый контракт проверки равенства: <c>TSelf == TSelf -> bool</c>.
/// </summary>
/// <typeparam name="TSelf">Тип операндов.</typeparam>
public interface ILeftEquatable<TSelf> where TSelf : ILeftEquatable<TSelf>
{
    /// <summary>Проверяет равенство двух операндов с возвратом логического значения.</summary>
    static abstract bool operator ==(TSelf left, TSelf right);

    /// <summary>Проверяет неравенство двух операндов с возвратом логического значения.</summary>
    static abstract bool operator !=(TSelf left, TSelf right);
}

/// <summary>
/// Контракт правосторонней проверки на равенство и неравенство с внешним типом: <c>TOther == TSelf</c> и <c>TOther != TSelf</c>.
/// </summary>
/// <typeparam name="TSelf">Тип правого операнда.</typeparam>
/// <typeparam name="TOther">Тип левого операнда.</typeparam>
/// <typeparam name="TResult">Тип результата проверки.</typeparam>
public interface IRightEquatable<TSelf, TOther, TResult> where TSelf : IRightEquatable<TSelf, TOther, TResult>
{
    /// <summary>Проверяет равенство внешнего операнда слева и текущего операнда справа.</summary>
    static abstract TResult operator ==(TOther left, TSelf right);

    /// <summary>Проверяет неравенство внешнего операнда слева и текущего операнда справа.</summary>
    static abstract TResult operator !=(TOther left, TSelf right);
}

/// <summary>
/// Двусторонний контракт проверки на равенство с внешним типом <typeparamref name="TOther"/>.
/// </summary>
public interface IEquatableOperators<TSelf, TOther, TResult> : 
    ILeftEquatable<TSelf, TOther, TResult>, 
    IRightEquatable<TSelf, TOther, TResult> 
    where TSelf : IEquatableOperators<TSelf, TOther, TResult> { }

/// <summary>
/// Полный замкнутый контракт операторов равенства для типа <typeparamref name="TSelf"/>.
/// </summary>
public interface IEquatableOperators<TSelf> : ILeftEquatable<TSelf> where TSelf : IEquatableOperators<TSelf> { }

#endregion

#region Left Relational Operations (<, >, <=, >=)

/// <summary>
/// Контракт левосторонней операции «Меньше»: <c>TSelf &lt; TOther = TResult</c>.
/// </summary>
public interface ILeftLessThanable<TSelf, TOther, TResult> where TSelf : ILeftLessThanable<TSelf, TOther, TResult>
{
    /// <summary>Выполняет проверку <c>left &lt; right</c>.</summary>
    static abstract TResult operator <(TSelf left, TOther right);

    /// <summary>Выполняет проверку <c>left &gt; right</c> (требуется парной перегрузкой C#).</summary>
    static abstract TResult operator >(TSelf left, TOther right);
}

/// <summary>
/// Контракт левосторонней операции «Меньше или равно»: <c>TSelf &lt;= TOther = TResult</c>.
/// </summary>
public interface ILeftLessThanOrEqualable<TSelf, TOther, TResult> where TSelf : ILeftLessThanOrEqualable<TSelf, TOther, TResult>
{
    /// <summary>Выполняет проверку <c>left &lt;= right</c>.</summary>
    static abstract TResult operator <=(TSelf left, TOther right);

    /// <summary>Выполняет проверку <c>left &gt;= right</c> (требуется парной перегрузкой C#).</summary>
    static abstract TResult operator >=(TSelf left, TOther right);
}

/// <summary>
/// Агрегирующий контракт для всех левосторонних операторов сравнения с внешним типом <typeparamref name="TOther"/>.
/// </summary>
public interface ILeftComparable<TSelf, TOther, TResult> : 
    ILeftLessThanable<TSelf, TOther, TResult>, 
    ILeftLessThanOrEqualable<TSelf, TOther, TResult> 
    where TSelf : ILeftComparable<TSelf, TOther, TResult> { }

/// <summary>
/// Агрегирующий контракт для левосторонних операторов сравнения одинаковых типов с результатом <typeparamref name="TResult"/>.
/// </summary>
public interface ILeftComparable<TSelf, TResult> : 
    ILeftLessThanable<TSelf, TSelf, TResult>, 
    ILeftLessThanOrEqualable<TSelf, TSelf, TResult> 
    where TSelf : ILeftComparable<TSelf, TResult> { }

/// <summary>
/// Замкнутый контракт левосторонних операторов сравнения с возвратом <see cref="bool"/>.
/// </summary>
public interface ILeftComparable<TSelf> : 
    ILeftLessThanable<TSelf, TSelf, bool>, 
    ILeftLessThanOrEqualable<TSelf, TSelf, bool> 
    where TSelf : ILeftComparable<TSelf> { }

#endregion

#region Right Relational Operations (<, >, <=, >=)

/// <summary>
/// Контракт правосторонней операции «Меньше/Больше»: <c>TOther &lt; TSelf</c> и <c>TOther &gt; TSelf</c>.
/// </summary>
public interface IRightLessThanable<TSelf, TOther, TResult> where TSelf : IRightLessThanable<TSelf, TOther, TResult>
{
    /// <summary>Выполняет проверку <c>left &lt; right</c>.</summary>
    static abstract TResult operator <(TOther left, TSelf right);

    /// <summary>Выполняет проверку <c>left &gt; right</c>.</summary>
    static abstract TResult operator >(TOther left, TSelf right);
}

/// <summary>
/// Контракт правосторонней операции «Меньше или равно / Больше или равно»: <c>TOther &lt;= TSelf</c> и <c>TOther &gt;= TSelf</c>.
/// </summary>
public interface IRightLessThanOrEqualable<TSelf, TOther, TResult> where TSelf : IRightLessThanOrEqualable<TSelf, TOther, TResult>
{
    /// <summary>Выполняет проверку <c>left &lt;= right</c>.</summary>
    static abstract TResult operator <=(TOther left, TSelf right);

    /// <summary>Выполняет проверку <c>left &gt;= right</c>.</summary>
    static abstract TResult operator >=(TOther left, TSelf right);
}

/// <summary>
/// Агрегирующий контракт для всех правосторонних операторов сравнения с внешним типом <typeparamref name="TOther"/>.
/// </summary>
public interface IRightComparable<TSelf, TOther, TResult> : 
    IRightLessThanable<TSelf, TOther, TResult>, 
    IRightLessThanOrEqualable<TSelf, TOther, TResult> 
    where TSelf : IRightComparable<TSelf, TOther, TResult> { }

#endregion

#region Bilateral & Composite Comparison Aggregates

/// <summary>
/// Двусторонний контракт сравнения (<c>&lt;, &gt;, &lt;=, &gt;=</c>) с внешним типом <typeparamref name="TOther"/>.
/// </summary>
public interface IComparableOperators<TSelf, TOther, TResult> : 
    ILeftComparable<TSelf, TOther, TResult>, 
    IRightComparable<TSelf, TOther, TResult> 
    where TSelf : IComparableOperators<TSelf, TOther, TResult> { }

/// <summary>
/// Полная двусторонняя точка входа для равенства и сравнения с внешним типом <typeparamref name="TOther"/>.
/// </summary>
public interface IComparisonNumeric<TSelf, TOther, TResult> : 
    IEquatableOperators<TSelf, TOther, TResult>, 
    IComparableOperators<TSelf, TOther, TResult> 
    where TSelf : IComparisonNumeric<TSelf, TOther, TResult> { }

/// <summary>
/// Полная замкнутая точка входа для всех операторов равенства и сравнения типа <typeparamref name="TSelf"/> с результатом <see cref="bool"/>.
/// </summary>
public interface IComparisonNumeric<TSelf> : 
    IEquatableOperators<TSelf>, 
    ILeftComparable<TSelf> 
    where TSelf : IComparisonNumeric<TSelf> { }

#endregion
#region Implicit Conversions (Неявные приведения)

/// <summary>
/// Контракт неявного приведения текущего типа к целевому типу: <c>(TTarget)TSelf</c> без явного указания приведения.
/// </summary>
/// <typeparam name="TSelf">Тип исходного объекта (источник).</typeparam>
/// <typeparam name="TTarget">Тип назначения, в который происходит приведение.</typeparam>
public interface IImplicitToCastable<TSelf, TTarget> where TSelf : IImplicitToCastable<TSelf, TTarget>
{
    /// <summary>
    /// Выполняет неявное приведение значения типа <typeparamref name="TSelf"/> к типу <typeparamref name="TTarget"/>.
    /// </summary>
    /// <param name="value">Исходное значение.</param>
    /// <returns>Экземпляр типа назначения <typeparamref name="TTarget"/>.</returns>
    static abstract implicit operator TTarget(TSelf value);
}

/// <summary>
/// Контракт неявного конструирования/приведения текущего типа из внешнего типа-источника: <c>TSelf = TSource</c>.
/// </summary>
/// <typeparam name="TSelf">Тип создаваемого объекта (целевой тип).</typeparam>
/// <typeparam name="TSource">Внешний тип-источник, из которого производится приведение.</typeparam>
public interface IImplicitFromCastable<TSelf, TSource> where TSelf : IImplicitFromCastable<TSelf, TSource>
{
    /// <summary>
    /// Выполняет неявное приведение значения типа <typeparamref name="TSource"/> к целевому типу <typeparamref name="TSelf"/>.
    /// </summary>
    /// <param name="value">Значение из источника.</param>
    /// <returns>Экземпляр текущего типа <typeparamref name="TSelf"/>.</returns>
    static abstract implicit operator TSelf(TSource value);
}

/// <summary>
/// Двусторонний контракт неявных приведений между типом <typeparamref name="TSelf"/> и внешним типом <typeparamref name="TOther"/>.
/// </summary>
/// <typeparam name="TSelf">Текущий тип.</typeparam>
/// <typeparam name="TOther">Внешний сопряженный тип.</typeparam>
public interface IImplicitCastable<TSelf, TOther> : 
    IImplicitToCastable<TSelf, TOther>, 
    IImplicitFromCastable<TSelf, TOther> 
    where TSelf : IImplicitCastable<TSelf, TOther> { }

#endregion

#region Explicit Conversions (Явные приведения)

/// <summary>
/// Контракт явного приведения текущего типа к целевому типу с возможной потерей точности или потенциальным исключением: <c>(TTarget)TSelf</c>.
/// </summary>
/// <typeparam name="TSelf">Тип исходного объекта (источник).</typeparam>
/// <typeparam name="TTarget">Тип назначения, к которому выполняется явное приведение.</typeparam>
public interface IExplicitToCastable<TSelf, TTarget> where TSelf : IExplicitToCastable<TSelf, TTarget>
{
    /// <summary>
    /// Выполняет явное приведение значения типа <typeparamref name="TSelf"/> к типу <typeparamref name="TTarget"/>.
    /// </summary>
    /// <param name="value">Исходное значение.</param>
    /// <returns>Экземпляр типа назначения <typeparamref name="TTarget"/>.</returns>
    static abstract explicit operator TTarget(TSelf value);
}

/// <summary>
/// Контракт явного конструирования/приведения текущего типа из внешнего типа-источника: <c>(TSelf)TSource</c>.
/// </summary>
/// <typeparam name="TSelf">Тип создаваемого объекта (целевой тип).</typeparam>
/// <typeparam name="TSource">Внешний тип-источник, из которого производится явное приведение.</typeparam>
public interface IExplicitFromCastable<TSelf, TSource> where TSelf : IExplicitFromCastable<TSelf, TSource>
{
    /// <summary>
    /// Выполняет явное приведение значения типа <typeparamref name="TSource"/> к целевому типу <typeparamref name="TSelf"/>.
    /// </summary>
    /// <param name="value">Значение из источника.</param>
    /// <returns>Экземпляр текущего типа <typeparamref name="TSelf"/>.</returns>
    static abstract explicit operator TSelf(TSource value);
}

/// <summary>
/// Двусторонний контракт явных приведений между типом <typeparamref name="TSelf"/> и внешним типом <typeparamref name="TOther"/>.
/// </summary>
/// <typeparam name="TSelf">Текущий тип.</typeparam>
/// <typeparam name="TOther">Внешний сопряженный тип.</typeparam>
public interface IExplicitCastable<TSelf, TOther> : 
    IExplicitToCastable<TSelf, TOther>, 
    IExplicitFromCastable<TSelf, TOther> 
    where TSelf : IExplicitCastable<TSelf, TOther> { }

#endregion

#region Composite Conversion Interfaces

/// <summary>
/// Комплексный агрегирующий контракт всех приведений (как явных, так и неявных) между типами <typeparamref name="TSelf"/> и <typeparamref name="TOther"/>.
/// </summary>
/// <typeparam name="TSelf">Текущий тип.</typeparam>
/// <typeparam name="TOther">Внешний сопряженный тип.</typeparam>
public interface ICastableOperators<TSelf, TOther> : 
    IImplicitCastable<TSelf, TOther>, 
    IExplicitCastable<TSelf, TOther> 
    where TSelf : ICastableOperators<TSelf, TOther> { }

#endregion