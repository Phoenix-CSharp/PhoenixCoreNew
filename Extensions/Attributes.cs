using PhoenixCoreNew.Attributes;

namespace PhoenixCoreNew.Extensions;

public static partial class Extension
{
    public static Changer<T> GetChangerAtr<T>(this object obj) where T : Enum => obj.GetAttribute<Changer<T>>();
    public static Typable<T> GetTypableAtr<T>(this object obj) where T : Enum => obj.GetAttribute<Typable<T>>();
}