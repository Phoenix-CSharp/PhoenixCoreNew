using PhoenixCoreNew.Interfaces.Items;
using PhoenixCoreNew.Bases;

namespace PhoenixCoreNew.Abstracts.Cloning;

public abstract class CloneItem : BaseItem, IClone
{
    public abstract int ObjectID { get; }

    public virtual int? width => null;
    public virtual int? height => null;
    public virtual float? scale => null;
    public virtual int? holdStyle => null;
}