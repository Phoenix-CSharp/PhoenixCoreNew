namespace PhoenixCoreNew.Interfaces.Items;

internal interface IClone<T> where T : IClone<T>
{
    int ObjectID { get; }
}
internal interface IDrawable
{
    int Width { get; }
    int Height { get; }
    float Scale { get; }
    int HoldStyle { get; }
}
internal interface IDrawable<T> : IDrawable where T : IDrawable<T> { }
internal interface IBuffable
{
    int BuffType { get; }
    int BuffTime { get; }
}
internal interface IBuffable<T> : IBuffable where T : IBuffable<T> { }
internal interface IBuildable
{
    int CreateTile { get; }
    int CreateWall { get; }
    int Paint { get; }
}
internal interface IBuildable<T> :IBuildable where T : IBuildable<T> { }
internal interface IDamagable
{
    int Damage { get; }
    DamageClass DamageType { get; }
    float Knockback { get; }
    int Crit { get; }
}
internal interface IDamagable<T> : IDamagable where T : IDamagable<T> { }