namespace PhoenixCoreNew.Enums.Items;

[Flags]
public enum Types
{
    None = 0,
    Common = 1 << 0,
}

[Flags]
public enum Changes
{
    None = 0,
    Drawable = 1 << 0,

    All = Drawable
}

[Flags]
public enum Mult
{
    None = 0,
    Damage = 1 << 0,
}