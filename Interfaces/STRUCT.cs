namespace PhoenixCoreNew.Interfaces.Structs;

public interface IIndexable<T, TKey, TValue> where T : IIndexable<T, TKey, TValue>
{
    TValue this[TKey key]{ get; set; }
}

public interface IMultible<T> where T : IMultible<T>
{
    static abstract T operator *(T left, T right);
}
public interface IAddable<T> where T : IAddable<T>
{
    static abstract T operator +(T left, T right);
}
public interface ISubstractable<T> where T: ISubstractable<T>
{
    static abstract T operator -(T left, T right);
}
public interface IDividable<T> where T : IDividable<T>
{
    static abstract T operator /(T  left, T right);
}
public interface INumeric<T> : IMultible<T>, IAddable<T>, ISubstractable<T>, IDividable<T> where T : INumeric<T> { }
public interface ILogical<T> where T : ILogical<T>
{
    static abstract bool operator ==(T left, T right);
    static abstract bool operator !=(T left, T right);
    static abstract bool operator <(T left, T right);
    static abstract bool operator >(T left, T right);
    static abstract bool operator <=(T left, T right);
    static abstract bool operator >=(T left, T right);
}
public interface ITransform<T1, T2> where T1 : ITransform<T1, T2>
{
    static abstract implicit operator T2(T1 obj);
    static abstract explicit operator T1(T2 obj);
}