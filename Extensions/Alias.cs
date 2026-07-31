using System.Reflection;
using PhoenixCoreNew.Attributes;

namespace PhoenixCoreNew.Extensions;

public static partial class Extension
{
    private static T GetAttribute<T>(this object obj) where T : Attribute => obj.GetType().GetCustomAttribute<T>();
    public static Changer<T> GetChangerAtr<T>(this object obj) where T : Enum => obj.GetAttribute<Changer<T>>();
    public static Typable<T> GetTypableAtr<T>(this object obj) where T : Enum => obj.GetAttribute<Typable<T>>();
}