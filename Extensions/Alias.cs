namespace PhoenixCoreNew.Extensions;

public static partial class Extension
{
    private static T GetAttribute<T>(this object obj) where T : Attribute => obj.GetType().GetCustomAttribute<T>();
}