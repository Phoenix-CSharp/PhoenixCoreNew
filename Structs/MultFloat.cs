using PhoenixCoreNew.Interfaces.Structs;

namespace PhoenixCoreNew.Structs;

public readonly struct MultFloat : IEquatable<MultFloat>, IComparable<MultFloat>, INumeric<MultFloat>, ILogical<MultFloat>, ITransform<MultFloat, float>
{
    public static MultFloat One { get; } = new(1f);
    public static MultFloat Zero { get; } = new(0f);
    public float Value { get; } = 1f;
    public MultFloat()
    {
        Value = 1f;
    }
    public MultFloat(float f)
    {
        Value = f;
    }

    public static implicit operator float(MultFloat f) => f.Value;
    public static explicit operator MultFloat(float f) => new(f);

    public static MultFloat operator *(MultFloat f1, MultFloat f2) => new(f1.Value * f2.Value);
    public static MultFloat operator *(MultFloat f1, float f2) => new(f1.Value * f2);
    public static MultFloat operator *(float f1, MultFloat f2) => f2 * f1;
    public static MultFloat operator *(MultFloat f, int i) => new(f.Value * i);
    public static MultFloat operator *(int i, MultFloat f) => f * i;

    public static MultFloat operator /(MultFloat f1, MultFloat f2) => new(f1.Value / f2.Value);
    public static MultFloat operator /(MultFloat f1, float f2) => new(f1.Value / f2);
    public static MultFloat operator /(float f1, MultFloat f2) => new(f1 / f2.Value);
    public static MultFloat operator /(MultFloat f, int i) => new(f.Value / i);
    public static MultFloat operator /(int i, MultFloat f) => new(i / f.Value);

    public static MultFloat operator +(MultFloat f1, MultFloat f2) => new(f1.Value + f2.Value);
    public static MultFloat operator +(MultFloat f1, float f2) => new(f1.Value + f2);
    public static MultFloat operator +(float f1, MultFloat f2) => f2 + f1;
    public static MultFloat operator +(MultFloat f, int i) => new(f.Value + i);
    public static MultFloat operator +(int i, MultFloat f) => f + i;

    public static MultFloat operator -(MultFloat f1, MultFloat f2) => new(f1.Value - f2.Value);
    public static MultFloat operator -(MultFloat f1, float f2) => new(f1.Value - f2);
    public static MultFloat operator -(float f1, MultFloat f2) => new(f1 - f2.Value);
    public static MultFloat operator -(MultFloat f, int i) => new(f.Value - i);
    public static MultFloat operator -(int i, MultFloat f) => new(i - f.Value); 
    
    public static bool operator ==(MultFloat f1, MultFloat f2) => f1.Value == f2.Value;
    public static bool operator ==(MultFloat f1, float f2) => f1.Value == f2;
    public static bool operator ==(float f1, MultFloat f2) => f2 == f1;

    public static bool operator !=(MultFloat f1, MultFloat f2) => f1.Value != f2.Value;
    public static bool operator !=(MultFloat f1, float f2) => f1.Value != f2;
    public static bool operator != (float f1, MultFloat f2) => f2 != f1;

    public static bool operator <(MultFloat f1, MultFloat f2) => f1.Value < f2.Value;
    public static bool operator <(MultFloat f1, float f2) => f1.Value < f2;
    public static bool operator <(float f1, MultFloat f2) => f1 < f2.Value;

    public static bool operator >(MultFloat f1, MultFloat f2) => f1.Value > f2.Value;
    public static bool operator >(MultFloat f1, float f2) => f1.Value > f2;
    public static bool operator > (float f1, MultFloat f2) => f1 > f2.Value;

    public static bool operator <=(MultFloat f1, MultFloat f2) => f1.Value <= f2.Value;
    public static bool operator <=(MultFloat f1, float f2) => f1.Value <= f2;
    public static bool operator <=(float f1, MultFloat f2) => f1 <= f2.Value;

    public static bool operator >=(MultFloat f1, MultFloat f2) => f1.Value >= f2.Value;
    public static bool operator >=(MultFloat f1, float f2) => f1.Value >= f2;
    public static bool operator >=(float f1, MultFloat f2) => f1 >= f2.Value;

    public override bool Equals(object obj) => obj is MultFloat other && Equals(other);
    public bool Equals(MultFloat other) =>  Value.Equals(other.Value);
    public override int GetHashCode() => Value.GetHashCode();
    public int CompareTo(MultFloat other) => Value.CompareTo(other.Value);
}