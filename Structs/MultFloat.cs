using PhoenixCoreNew.Interfaces.Structs;

namespace PhoenixCoreNew.Structs;

/// <summary>
/// Специализированный тип-обертка над <see cref="float"/> для оптимизированной работы с мультипликативными модификаторами и коэффициентами.
/// </summary>
public readonly struct MultFloat : IEquatable<MultFloat>, IComparable<MultFloat>, INumeric<MultFloat>, INumeric<MultFloat, float, MultFloat>, INumeric<MultFloat, int, MultFloat>,  ILogical<MultFloat>
{
    /// <summary>
    /// Нейтральный мультипликативный элемент, равный единице (<c>1.0f</c>).
    /// </summary>
    public static MultFloat One { get; } = new(1f);

    /// <summary>
    /// Нулевой элемент, равный нулю (<c>0.0f</c>).
    /// </summary>
    public static MultFloat Zero { get; } = new(0f);

    /// <summary>
    /// Базовое вещественное значение модификатора.
    /// <para>Значение по умолчанию: <c>1.0f</c>.</para>
    /// </summary>
    public float Value { get; } = 1f;

    /// <summary>
    /// Инициализирует новый экземпляр <see cref="MultFloat"/> со значением по умолчанию (<c>1.0f</c>).
    /// </summary>
    public MultFloat()
    {
        Value = 1f;
    }

    /// <summary>
    /// Инициализирует новый экземпляр <see cref="MultFloat"/> с указанным вещественным значением.
    /// </summary>
    /// <param name="f">Первичное числовое значение.</param>
    public MultFloat(float f)
    {
        Value = f;
    }

    /// <summary>
    /// Выполняет неявное приведение типа <see cref="float"/> к экземпляру <see cref="MultFloat"/>.
    /// </summary>
    /// <param name="f">Числовое значение для обертывания.</param>
    public static implicit operator MultFloat(float f) => new(f);

    /// <summary>
    /// Выполняет явное извлечение базового значения <see cref="float"/> из экземпляра <see cref="MultFloat"/>.
    /// </summary>
    /// <param name="f">Экземпляр модификатора.</param>
    public static explicit operator float(MultFloat f) => f.Value;

    #region Multiplication Operators

    /// <summary>
    /// Перемножает два модификатора <see cref="MultFloat"/>.
    /// </summary>
    /// <param name="f1">Левый операнд.</param>
    /// <param name="f2">Правый операнд.</param>
    /// <returns>Новый экземпляр <see cref="MultFloat"/> с результатом произведения.</returns>
    public static MultFloat operator *(MultFloat f1, MultFloat f2) => new(f1.Value * f2.Value);

    /// <summary>
    /// Умножает модификатор <see cref="MultFloat"/> на скаляр <see cref="float"/>.
    /// </summary>
    /// <param name="f1">Левый операнд-модификатор.</param>
    /// <param name="f2">Правый операнд-скаляр.</param>
    /// <returns>Новый экземпляр <see cref="MultFloat"/> с результатом произведения.</returns>
    public static MultFloat operator *(MultFloat f1, float f2) => new(f1.Value * f2);

    /// <summary>
    /// Умножает скаляр <see cref="float"/> на модификатор <see cref="MultFloat"/>.
    /// </summary>
    /// <param name="f1">Левый операнд-скаляр.</param>
    /// <param name="f2">Правый операнд-модификатор.</param>
    /// <returns>Новый экземпляр <see cref="MultFloat"/> с результатом произведения.</returns>
    public static MultFloat operator *(float f1, MultFloat f2) => f2 * f1;

    /// <summary>
    /// Умножает модификатор <see cref="MultFloat"/> на целочисленный скаляр.
    /// </summary>
    /// <param name="f">Левый операнд-модификатор.</param>
    /// <param name="i">Правый операнд-целое число.</param>
    /// <returns>Новый экземпляр <see cref="MultFloat"/> с результатом произведения.</returns>
    public static MultFloat operator *(MultFloat f, int i) => new(f.Value * i);

    /// <summary>
    /// Умножает целочисленный скаляр на модификатор <see cref="MultFloat"/>.
    /// </summary>
    /// <param name="i">Левый операнд-целое число.</param>
    /// <param name="f">Правый операнд-модификатор.</param>
    /// <returns>Новый экземпляр <see cref="MultFloat"/> с результатом произведения.</returns>
    public static MultFloat operator *(int i, MultFloat f) => f * i;

    #endregion

    #region Division Operators

    /// <summary>
    /// Выполняет деление одного модификатора <see cref="MultFloat"/> на другой.
    /// </summary>
    /// <param name="f1">Делимое.</param>
    /// <param name="f2">Делитель.</param>
    /// <returns>Новый экземпляр <see cref="MultFloat"/> с результатом частного.</returns>
    public static MultFloat operator /(MultFloat f1, MultFloat f2) => new(f1.Value / f2.Value);

    /// <summary>
    /// Делит модификатор <see cref="MultFloat"/> на скаляр <see cref="float"/>.
    /// </summary>
    /// <param name="f1">Делимый модификатор.</param>
    /// <param name="f2">Делитель-скаляр.</param>
    /// <returns>Новый экземпляр <see cref="MultFloat"/> с результатом частного.</returns>
    public static MultFloat operator /(MultFloat f1, float f2) => new(f1.Value / f2);

    /// <summary>
    /// Делит скаляр <see cref="float"/> на модификатор <see cref="MultFloat"/>.
    /// </summary>
    /// <param name="f1">Делимый скаляр.</param>
    /// <param name="f2">Делитель-модификатор.</param>
    /// <returns>Новый экземпляр <see cref="MultFloat"/> с результатом частного.</returns>
    public static MultFloat operator /(float f1, MultFloat f2) => new(f1 / f2.Value);

    /// <summary>
    /// Делит модификатор <see cref="MultFloat"/> на целочисленный скаляр.
    /// </summary>
    /// <param name="f">Делимый модификатор.</param>
    /// <param name="i">Делитель-целое число.</param>
    /// <returns>Новый экземпляр <see cref="MultFloat"/> с результатом частного.</returns>
    public static MultFloat operator /(MultFloat f, int i) => new(f.Value / i);

    /// <summary>
    /// Делит целочисленный скаляр на модификатор <see cref="MultFloat"/>.
    /// </summary>
    /// <param name="i">Делимое целое число.</param>
    /// <param name="f">Делитель-модификатор.</param>
    /// <returns>Новый экземпляр <see cref="MultFloat"/> с результатом частного.</returns>
    public static MultFloat operator /(int i, MultFloat f) => new(i / f.Value);

    #endregion

    #region Addition Operators

    /// <summary>
    /// Складывает два модификатора <see cref="MultFloat"/>.
    /// </summary>
    /// <param name="f1">Левый операнд.</param>
    /// <param name="f2">Правый операнд.</param>
    /// <returns>Новый экземпляр <see cref="MultFloat"/> со суммой значений.</returns>
    public static MultFloat operator +(MultFloat f1, MultFloat f2) => new(f1.Value + f2.Value);

    /// <summary>
    /// Складывает модификатор <see cref="MultFloat"/> со скаляром <see cref="float"/>.
    /// </summary>
    /// <param name="f1">Левый операнд-модификатор.</param>
    /// <param name="f2">Правый операнд-скаляр.</param>
    /// <returns>Новый экземпляр <see cref="MultFloat"/> со суммой значений.</returns>
    public static MultFloat operator +(MultFloat f1, float f2) => new(f1.Value + f2);

    /// <summary>
    /// Складывает скаляр <see cref="float"/> с модификатором <see cref="MultFloat"/>.
    /// </summary>
    /// <param name="f1">Левый операнд-скаляр.</param>
    /// <param name="f2">Правый операнд-модификатор.</param>
    /// <returns>Новый экземпляр <see cref="MultFloat"/> со суммой значений.</returns>
    public static MultFloat operator +(float f1, MultFloat f2) => f2 + f1;

    /// <summary>
    /// Складывает модификатор <see cref="MultFloat"/> с целочисленным скаляром.
    /// </summary>
    /// <param name="f">Левый операнд-модификатор.</param>
    /// <param name="i">Правый операнд-целое число.</param>
    /// <returns>Новый экземпляр <see cref="MultFloat"/> со суммой значений.</returns>
    public static MultFloat operator +(MultFloat f, int i) => new(f.Value + i);

    /// <summary>
    /// Складывает целочисленный скаляр с модификатором <see cref="MultFloat"/>.
    /// </summary>
    /// <param name="i">Левый операнд-целое число.</param>
    /// <param name="f">Правый операнд-модификатор.</param>
    /// <returns>Новый экземпляр <see cref="MultFloat"/> со суммой значений.</returns>
    public static MultFloat operator +(int i, MultFloat f) => f + i;

    #endregion

    #region Subtraction Operators

    /// <summary>
    /// Вычисляет разность двух модификаторов <see cref="MultFloat"/>.
    /// </summary>
    /// <param name="f1">Уменьшаемое.</param>
    /// <param name="f2">Вычитаемое.</param>
    /// <returns>Новый экземпляр <see cref="MultFloat"/> с результатом разности.</returns>
    public static MultFloat operator -(MultFloat f1, MultFloat f2) => new(f1.Value - f2.Value);

    /// <summary>
    /// Вычитает скаляр <see cref="float"/> из модификатора <see cref="MultFloat"/>.
    /// </summary>
    /// <param name="f1">Уменьшаемый модификатор.</param>
    /// <param name="f2">Вычитаемый скаляр.</param>
    /// <returns>Новый экземпляр <see cref="MultFloat"/> с результатом разности.</returns>
    public static MultFloat operator -(MultFloat f1, float f2) => new(f1.Value - f2);

    /// <summary>
    /// Вычитает модификатор <see cref="MultFloat"/> из скаляра <see cref="float"/>.
    /// </summary>
    /// <param name="f1">Уменьшаемый скаляр.</param>
    /// <param name="f2">Вычитаемый модификатор.</param>
    /// <returns>Новый экземпляр <see cref="MultFloat"/> с результатом разности.</returns>
    public static MultFloat operator -(float f1, MultFloat f2) => new(f1 - f2.Value);

    /// <summary>
    /// Вычитает целочисленный скаляр из модификатора <see cref="MultFloat"/>.
    /// </summary>
    /// <param name="f">Уменьшаемый модификатор.</param>
    /// <param name="i">Вычитаемое целое число.</param>
    /// <returns>Новый экземпляр <see cref="MultFloat"/> с результатом разности.</returns>
    public static MultFloat operator -(MultFloat f, int i) => new(f.Value - i);

    /// <summary>
    /// Вычитает модификатор <see cref="MultFloat"/> из целочисленного скаляра.
    /// </summary>
    /// <param name="i">Уменьшаемое целое число.</param>
    /// <param name="f">Вычитаемый модификатор.</param>
    /// <returns>Новый экземпляр <see cref="MultFloat"/> с результатом разности.</returns>
    public static MultFloat operator -(int i, MultFloat f) => new(i - f.Value);

    #endregion

    #region Equality & Comparison Operators

    /// <summary>
    /// Проверяет равенство двух модификаторов <see cref="MultFloat"/>.
    /// </summary>
    public static bool operator ==(MultFloat f1, MultFloat f2) => f1.Value == f2.Value;

    /// <summary>
    /// Проверяет равенство модификатора <see cref="MultFloat"/> и скаляра <see cref="float"/>.
    /// </summary>
    public static bool operator ==(MultFloat f1, float f2) => f1.Value == f2;

    /// <summary>
    /// Проверяет равенство скаляра <see cref="float"/> и модификатора <see cref="MultFloat"/>.
    /// </summary>
    public static bool operator ==(float f1, MultFloat f2) => f2 == f1;

    /// <summary>
    /// Проверяет неравенство двух модификаторов <see cref="MultFloat"/>.
    /// </summary>
    public static bool operator !=(MultFloat f1, MultFloat f2) => f1.Value != f2.Value;

    /// <summary>
    /// Проверяет неравенство модификатора <see cref="MultFloat"/> и скаляра <see cref="float"/>.
    /// </summary>
    public static bool operator !=(MultFloat f1, float f2) => f1.Value != f2;

    /// <summary>
    /// Проверяет неравенство скаляра <see cref="float"/> и модификатора <see cref="MultFloat"/>.
    /// </summary>
    public static bool operator !=(float f1, MultFloat f2) => f2 != f1;

    /// <summary>
    /// Выполняет проверку <c>f1 &lt; f2</c> для двух экземпляров <see cref="MultFloat"/>.
    /// </summary>
    public static bool operator <(MultFloat f1, MultFloat f2) => f1.Value < f2.Value;

    /// <summary>
    /// Выполняет проверку <c>f1 &lt; f2</c> для модификатора и скаляра.
    /// </summary>
    public static bool operator <(MultFloat f1, float f2) => f1.Value < f2;

    /// <summary>
    /// Выполняет проверку <c>f1 &lt; f2</c> для скаляра и модификатора.
    /// </summary>
    public static bool operator <(float f1, MultFloat f2) => f1 < f2.Value;

    /// <summary>
    /// Выполняет проверку <c>f1 &gt; f2</c> для двух экземпляров <see cref="MultFloat"/>.
    /// </summary>
    public static bool operator >(MultFloat f1, MultFloat f2) => f1.Value > f2.Value;

    /// <summary>
    /// Выполняет проверку <c>f1 &gt; f2</c> для модификатора и скаляра.
    /// </summary>
    public static bool operator >(MultFloat f1, float f2) => f1.Value > f2;

    /// <summary>
    /// Выполняет проверку <c>f1 &gt; f2</c> для скаляра и модификатора.
    /// </summary>
    public static bool operator >(float f1, MultFloat f2) => f1 > f2.Value;

    /// <summary>
    /// Выполняет проверку <c>f1 &lt;= f2</c> для двух экземпляров <see cref="MultFloat"/>.
    /// </summary>
    public static bool operator <=(MultFloat f1, MultFloat f2) => f1.Value <= f2.Value;

    /// <summary>
    /// Выполняет проверку <c>f1 &lt;= f2</c> для модификатора и скаляра.
    /// </summary>
    public static bool operator <=(MultFloat f1, float f2) => f1.Value <= f2;

    /// <summary>
    /// Выполняет проверку <c>f1 &lt;= f2</c> для скаляра и модификатора.
    /// </summary>
    public static bool operator <=(float f1, MultFloat f2) => f1 <= f2.Value;

    /// <summary>
    /// Выполняет проверку <c>f1 &gt;= f2</c> для двух экземпляров <see cref="MultFloat"/>.
    /// </summary>
    public static bool operator >=(MultFloat f1, MultFloat f2) => f1.Value >= f2.Value;

    /// <summary>
    /// Выполняет проверку <c>f1 &gt;= f2</c> для модификатора и скаляра.
    /// </summary>
    public static bool operator >=(MultFloat f1, float f2) => f1.Value >= f2;

    /// <summary>
    /// Выполняет проверку <c>f1 &gt;= f2</c> для скаляра и модификатора.
    /// </summary>
    public static bool operator >=(float f1, MultFloat f2) => f1 >= f2.Value;

    #endregion

    #region Object & Interface Overrides

    /// <summary>
    /// Определяет, равен ли указанный объект текущему экземпляру <see cref="MultFloat"/>.
    /// </summary>
    /// <param name="obj">Объект для сравнения с текущим экземпляром.</param>
    /// <returns><c>true</c>, если объект является <see cref="MultFloat"/> и его значение равно текущему; иначе <c>false</c>.</returns>
    public override bool Equals(object obj) => obj is MultFloat other && Equals(other);

    /// <summary>
    /// Определяет эквивалентность текущего экземпляра и другого экземпляра <see cref="MultFloat"/>.
    /// </summary>
    /// <param name="other">Другой экземпляр <see cref="MultFloat"/> для сравнения.</param>
    /// <returns><c>true</c>, если значения совпадают; иначе <c>false</c>.</returns>
    public bool Equals(MultFloat other) => Value.Equals(other.Value);

    /// <summary>
    /// Возвращает хэш-код текущего базового значения.
    /// </summary>
    /// <returns>Целочисленный хэш-код базового типа <see cref="float"/>.</returns>
    public override int GetHashCode() => Value.GetHashCode();

    /// <summary>
    /// Сравнивает текущий экземпляр с другим экземпляром <see cref="MultFloat"/> и возвращает значение, указывающее их относительный порядок.
    /// </summary>
    /// <param name="other">Экземпляр <see cref="MultFloat"/> для сравнения.</param>
    /// <returns>Число меньше нуля, если текущий экземпляр меньше <paramref name="other"/>; ноль, если они равны; и число больше нуля, если текущий больше.</returns>
    public int CompareTo(MultFloat other) => Value.CompareTo(other.Value);

    #endregion
    #region Logical & Bitwise Operators

    /// <summary>
    /// Выполняет побитовую операцию И (AND) над двоичным представлением IEEE 754 операндов.
    /// </summary>
    public static MultFloat operator &(MultFloat left, MultFloat right)
    {
        uint uLeft = BitConverter.SingleToUInt32Bits(left.Value);
        uint uRight = BitConverter.SingleToUInt32Bits(right.Value);
        return BitConverter.UInt32BitsToSingle(uLeft & uRight);
    }

    /// <summary>
    /// Выполняет побитовую операцию ИЛИ (OR) над двоичным представлением IEEE 754 операндов.
    /// </summary>
    public static MultFloat operator |(MultFloat left, MultFloat right)
    {
        uint uLeft = BitConverter.SingleToUInt32Bits(left.Value);
        uint uRight = BitConverter.SingleToUInt32Bits(right.Value);
        return BitConverter.UInt32BitsToSingle(uLeft | uRight);
    }

    /// <summary>
    /// Выполняет побитовую операцию исключающего ИЛИ (XOR) над двоичным представлением IEEE 754 операндов.
    /// </summary>
    public static MultFloat operator ^(MultFloat left, MultFloat right)
    {
        uint uLeft = BitConverter.SingleToUInt32Bits(left.Value);
        uint uRight = BitConverter.SingleToUInt32Bits(right.Value);
        return BitConverter.UInt32BitsToSingle(uLeft ^ uRight);
    }

    /// <summary>
    /// Выполняет побитовую инверсию бит кадра плавающей запятой.
    /// </summary>
    public static MultFloat operator ~(MultFloat value)
    {
        uint uVal = BitConverter.SingleToUInt32Bits(value.Value);
        return BitConverter.UInt32BitsToSingle(~uVal);
    }

    /// <summary>
    /// Выполняет логическое отрицание: возвращает <see cref="One"/>, если значение равно нулю, иначе <see cref="Zero"/>.
    /// </summary>
    public static MultFloat operator !(MultFloat value) => value.Value == 0f ? value.Value == One ? One : value.Value : Zero;

    /// <summary>
    /// Проверяет, истинен ли модификатор (ненулевое значение). Используется в условных конструкциях (<c>if</c>, <c>&amp;&amp;</c>, <c>||</c>).
    /// </summary>
    public static bool operator true(MultFloat value) => value.Value != 0f;

    /// <summary>
    /// Проверяет, ложен ли модификатор (нулевое значение). Используется в условных конструкциях (<c>if</c>, <c>&amp;&amp;</c>, <c>||</c>).
    /// </summary>
    public static bool operator false(MultFloat value) => value.Value == 0f;

    #endregion
}