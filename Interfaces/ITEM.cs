namespace PhoenixCoreNew.Interfaces.Items;

internal interface IClone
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