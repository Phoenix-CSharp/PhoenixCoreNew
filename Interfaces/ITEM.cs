namespace PhoenixCoreNew.Interfaces.Items;

internal interface IClone<T> where T : IClone<T>
{
    int ObjectID { get; }
}
internal interface IDrawable<T> where T : IDrawable<T>
{
    int Width { get; }
    int Height { get; }
    float Scale { get; }
    int HoldStyle { get; }
}
internal interface IBuffable<T> where T : IBuffable<T>
{
    int BuffType { get; }
    int BuffTime { get; }
}
internal interface IBuildable<T> where T : IBuildable<T>
{
    int CreateTile { get; }
    int CreateWall { get; }
    int Paint { get; }
}
internal interface IDamagable<T> where T : IDamagable<T>
{
    int Damage { get; }
    DamageClass DamageType { get; }
    float Knockback { get; }
    int Crit { get; }
}