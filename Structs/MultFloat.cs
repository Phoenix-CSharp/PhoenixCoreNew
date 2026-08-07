using PhoenixCoreNew.Interfaces.Structs;

namespace PhoenixCoreNew.Structs;

/// <summary>
/// Специализированные тип для облегчений нагрузки памяти Float
/// </summary>
public readonly struct MultFloat : IEquatable<MultFloat>, IComparable<MultFloat>, INumeric<MultFloat>, ILogical<MultFloat>, ITransform<MultFloat, float>
{
    /// <summary>
    /// Статичное значение равное Единице
    /// </summary>
    public static MultFloat One { get; } = new(1f);
    
    /// <summary>
    /// Статичное значение равное Нулю
    /// </summary>
    public static MultFloat Zero { get; } = new(0f);

    /// <summary>
    /// Значение<br/>
    /// Default: 1f
    /// </summary>
    public float Value { get; } = 1f;
    /// <summary>
    /// Базовый конструктор
    /// </summary>
    public MultFloat()
    {
        Value = 1f;
    }
    /// <summary>
    /// Конструктор с установкой первичного значения
    /// </summary>
    /// <param name="f">Первичное значение</param>
    public MultFloat(float f)
    {
        Value = f;
    }

    /// <summary>
    /// Оператор неявного приведения Float к MultFloat
    /// </summary>
    /// <param name="f">Значение</param>
    public static implicit operator MultFloat(float f) => new(f);

    /// <summary>
    /// Оператор явного приведения MultFloat к Float
    /// </summary>
    /// <param name="f">Значение</param>
    public static explicit operator float(MultFloat f) => f.Value;

    /// <summary>
    /// Оператор умножения
    /// </summary>
    /// <param name="f1">Левый операнд</param>
    /// <param name="f2">Правый операнд</param>
    /// <returns>Произведение операндов</returns>
    public static MultFloat operator *(MultFloat f1, MultFloat f2) => new(f1.Value * f2.Value);

    /// <summary>
    /// Оператор умножения
    /// </summary>
    /// <param name="f1">Левый операнд</param>
    /// <param name="f2">Правый операнд</param>
    /// <returns>Произведение операндов</returns>
    public static MultFloat operator *(MultFloat f1, float f2) => new(f1.Value * f2);

    /// <summary>
    /// Оператор умножения
    /// </summary>
    /// <param name="f1">Левый операнд</param>
    /// <param name="f2">Правый операнд</param>
    /// <returns>Произведение операндов</returns>
    public static MultFloat operator *(float f1, MultFloat f2) => f2 * f1;

    /// <summary>
    /// Оператор умножения
    /// </summary>
    /// <param name="f">Левый операнд</param>
    /// <param name="i">Правый операнд</param>
    /// <returns>Произведение операндов</returns>
    public static MultFloat operator *(MultFloat f, int i) => new(f.Value * i);
    /// <summary>
    /// Оператор умножения
    /// </summary>
    /// <param name="i">Левый операнд</param>
    /// <param name="f">Правый операнд</param>
    /// <returns>Произведение операндов</returns>
    public static MultFloat operator *(int i, MultFloat f) => f * i;
    
    /// <summary>
    /// Оператор деления
    /// </summary>
    /// <param name="f1">Левый операнд</param>
    /// <param name="f2">Правый операнж</param>
    /// <returns>Частное операндов</returns>
    public static MultFloat operator /(MultFloat f1, MultFloat f2) => new(f1.Value / f2.Value);

    /// <summary>
    /// Оператор деления
    /// </summary>
    /// <param name="f1">Левый операнд</param>
    /// <param name="f2">Правый операнж</param>
    /// <returns>Частное операндов</returns>
    public static MultFloat operator /(MultFloat f1, float f2) => new(f1.Value / f2);

    /// <summary>
    /// Оператор деления
    /// </summary>
    /// <param name="f1">Левый операнд</param>
    /// <param name="f2">Правый операнж</param>
    /// <returns>Частное операндов</returns>
    public static MultFloat operator /(float f1, MultFloat f2) => new(f1 / f2.Value);

    /// <summary>
    /// Оператор деления
    /// </summary>
    /// <param name="f">Левый операнд</param>
    /// <param name="i">Правый операнж</param>
    /// <returns>Частное операндов</returns>
    public static MultFloat operator /(MultFloat f, int i) => new(f.Value / i);

    /// <summary>
    /// Оператор деления
    /// </summary>
    /// <param name="i">Левый операнд</param>
    /// <param name="f">Правый операнж</param>
    /// <returns>Частное операндов</returns>
    public static MultFloat operator /(int i, MultFloat f) => new(i / f.Value);

    /// <summary>
    /// Оператор сложения
    /// </summary>
    /// <param name="f1">Левый операнд</param>
    /// <param name="f2">Правый операнд</param>
    /// <returns>Сумма операндов</returns>
    public static MultFloat operator +(MultFloat f1, MultFloat f2) => new(f1.Value + f2.Value);

    /// <summary>
    /// Оператор сложения
    /// </summary>
    /// <param name="f1">Левый операнд</param>
    /// <param name="f2">Правый операнд</param>
    /// <returns>Сумма операндов</returns>
    public static MultFloat operator +(MultFloat f1, float f2) => new(f1.Value + f2);

    /// <summary>
    /// Оператор сложения
    /// </summary>
    /// <param name="f1">Левый операнд</param>
    /// <param name="f2">Правый операнд</param>
    /// <returns>Сумма операндов</returns>
    public static MultFloat operator +(float f1, MultFloat f2) => f2 + f1;

    /// <summary>
    /// Оператор сложения
    /// </summary>
    /// <param name="f">Левый операнд</param>
    /// <param name="i">Правый операнд</param>
    /// <returns>Сумма операндов</returns>
    public static MultFloat operator +(MultFloat f, int i) => new(f.Value + i);

    /// <summary>
    /// Оператор сложения
    /// </summary>
    /// <param name="i">Левый операнд</param>
    /// <param name="f">Правый операнд</param>
    /// <returns>Сумма операндов</returns>
    public static MultFloat operator +(int i, MultFloat f) => f + i;

    /// <summary>
    /// Оператор вычитания
    /// </summary>
    /// <param name="f1">Левый операнд</param>
    /// <param name="f2">Правый операнд</param>
    /// <returns>Разность операндов</returns>
    public static MultFloat operator -(MultFloat f1, MultFloat f2) => new(f1.Value - f2.Value);

    /// <summary>
    /// Оператор вычитания
    /// </summary>
    /// <param name="f1">Левый операнд</param>
    /// <param name="f2">Правый операнд</param>
    /// <returns>Разность операндов</returns>
    public static MultFloat operator -(MultFloat f1, float f2) => new(f1.Value - f2);

    /// <summary>
    /// Оператор вычитания
    /// </summary>
    /// <param name="f1">Левый операнд</param>
    /// <param name="f2">Правый операнд</param>
    /// <returns>Разность операндов</returns>
    public static MultFloat operator -(float f1, MultFloat f2) => new(f1 - f2.Value);

    /// <summary>
    /// Оператор вычитания
    /// </summary>
    /// <param name="f">Левый операнд</param>
    /// <param name="i">Правый операнд</param>
    /// <returns>Разность операндов</returns>
    public static MultFloat operator -(MultFloat f, int i) => new(f.Value - i);

    /// <summary>
    /// Оператор вычитания
    /// </summary>
    /// <param name="f">Левый операнд</param>
    /// <param name="i">Правый операнд</param>
    /// <returns>Разность операндов</returns>
    public static MultFloat operator -(int i, MultFloat f) => new(i - f.Value); 
    
    /// <summary>
    /// Оператор равенства
    /// </summary>
    /// <param name="f1">Левый операнд</param>
    /// <param name="f2">Правый операнд</param>
    /// <returns>Boolean</returns>
    public static bool operator ==(MultFloat f1, MultFloat f2) => f1.Value == f2.Value;

    /// <summary>
    /// Оператор равенства
    /// </summary>
    /// <param name="f1">Левый операнд</param>
    /// <param name="f2">Правый операнд</param>
    /// <returns>Boolean</returns>
    public static bool operator ==(MultFloat f1, float f2) => f1.Value == f2;

    /// <summary>
    /// Оператор равенства
    /// </summary>
    /// <param name="f1">Левый операнд</param>
    /// <param name="f2">Правый операнд</param>
    /// <returns>Boolean</returns>
    public static bool operator ==(float f1, MultFloat f2) => f2 == f1;

    /// <summary>
    /// Оператор неравенства
    /// </summary>
    /// <param name="f1">Левый операнд</param>
    /// <param name="f2">Правый операнд</param>
    /// <returns>Boolean</returns>
    public static bool operator !=(MultFloat f1, MultFloat f2) => f1.Value != f2.Value;

    /// <summary>
    /// Оператор неравенства
    /// </summary>
    /// <param name="f1">Левый операнд</param>
    /// <param name="f2">Правый операнд</param>
    /// <returns>Boolean</returns>
    public static bool operator !=(MultFloat f1, float f2) => f1.Value != f2;

    /// <summary>
    /// Оператор неравенства
    /// </summary>
    /// <param name="f1">Левый операнд</param>
    /// <param name="f2">Правый операнд</param>
    /// <returns>Boolean</returns>
    public static bool operator != (float f1, MultFloat f2) => f2 != f1;

    /// <summary>
    /// Оператор меньше
    /// </summary>
    /// <param name="f1">Левый операнд</param>
    /// <param name="f2">Правый операнд</param>
    /// <returns>Boolean</returns>
    public static bool operator <(MultFloat f1, MultFloat f2) => f1.Value < f2.Value;

    /// <summary>
    /// Оператор меньше
    /// </summary>
    /// <param name="f1">Левый операнд</param>
    /// <param name="f2">Правый операнд</param>
    /// <returns>Boolean</returns>
    public static bool operator <(MultFloat f1, float f2) => f1.Value < f2;

    /// <summary>
    /// Оператор меньше
    /// </summary>
    /// <param name="f1">Левый операнд</param>
    /// <param name="f2">Правый операнд</param>
    /// <returns>Boolean</returns>
    public static bool operator <(float f1, MultFloat f2) => f1 < f2.Value;

    /// <summary>
    /// Оператор больше
    /// </summary>
    /// <param name="f1">Левый операнд</param>
    /// <param name="f2">Правый операнд</param>
    /// <returns>Boolean</returns>
    public static bool operator >(MultFloat f1, MultFloat f2) => f1.Value > f2.Value;

    /// <summary>
    /// Оператор больше
    /// </summary>
    /// <param name="f1">Левый операнд</param>
    /// <param name="f2">Правый операнд</param>
    /// <returns>Boolean</returns>
    public static bool operator >(MultFloat f1, float f2) => f1.Value > f2;

    /// <summary>
    /// Оператор больше
    /// </summary>
    /// <param name="f1">Левый операнд</param>
    /// <param name="f2">Правый операнд</param>
    /// <returns>Boolean</returns>
    public static bool operator > (float f1, MultFloat f2) => f1 > f2.Value;

    /// <summary>
    /// Оператор меньше/равно
    /// </summary>
    /// <param name="f1">Левый операнд</param>
    /// <param name="f2">Правый операнд</param>
    /// <returns>Boolean</returns>
    public static bool operator <=(MultFloat f1, MultFloat f2) => f1.Value <= f2.Value;

    /// <summary>
    /// Оператор меньше/равно
    /// </summary>
    /// <param name="f1">Левый операнд</param>
    /// <param name="f2">Правый операнд</param>
    /// <returns>Boolean</returns>
    public static bool operator <=(MultFloat f1, float f2) => f1.Value <= f2;

    /// <summary>
    /// Оператор меньше/равно
    /// </summary>
    /// <param name="f1">Левый операнд</param>
    /// <param name="f2">Правый операнд</param>
    /// <returns>Boolean</returns>
    public static bool operator <=(float f1, MultFloat f2) => f1 <= f2.Value;

    /// <summary>
    /// Оператор больше/равно
    /// </summary>
    /// <param name="f1">Левый операнд</param>
    /// <param name="f2">Правый операнд</param>
    /// <returns>Boolean</returns>
    public static bool operator >=(MultFloat f1, MultFloat f2) => f1.Value >= f2.Value;

    /// <summary>
    /// Оператор больше/равно
    /// </summary>
    /// <param name="f1">Левый операнд</param>
    /// <param name="f2">Правый операнд</param>
    /// <returns>Boolean</returns>
    public static bool operator >=(MultFloat f1, float f2) => f1.Value >= f2;

    /// <summary>
    /// Оператор больше/равно
    /// </summary>
    /// <param name="f1">Левый операнд</param>
    /// <param name="f2">Правый операнд</param>
    /// <returns>Boolean</returns>
    public static bool operator >=(float f1, MultFloat f2) => f1 >= f2.Value;

    /// <summary>
    /// Метод точечного равенства
    /// </summary>
    /// <param name="obj">Объект для сравнения</param>
    /// <returns>Boolean</returns>
    public override bool Equals(object obj) => obj is MultFloat other && Equals(other);

    /// <summary>
    /// Метод точечного равенства
    /// </summary>
    /// <param name="other">Другой MultFloat</param>
    /// <returns>Boolean</returns>
    public bool Equals(MultFloat other) =>  Value.Equals(other.Value);

    /// <summary>
    /// Метод хэширования
    /// </summary>
    /// <returns>Хэш</returns>
    public override int GetHashCode() => Value.GetHashCode();

    /// <summary>
    /// Метод сопоставления
    /// </summary>
    /// <param name="other">Другой MultFloat</param>
    /// <returns>позиция относительно</returns>
    public int CompareTo(MultFloat other) => Value.CompareTo(other.Value);
}