using PhoenixCoreNew.Interfaces.Items;
using PhoenixCoreNew.Bases;

namespace PhoenixCoreNew.Abstracts.Cloning;

/// <summary>
/// Класс предназначеный для клонирования
/// </summary>
public abstract class CloneItem : BaseItem, IClone<CloneItem>
{
    /// <summary>
    /// ID объекта для клонирования
    /// </summary>
    public abstract int ObjectID { get; }

    /// <summary>
    /// Ширина текстуры
    /// </summary>
    public virtual int? width => null;
    /// <summary>
    /// Высота текстуры
    /// </summary>
    public virtual int? height => null;
    /// <summary>
    /// Масштаб текстуры
    /// </summary>
    public virtual float? scale => null;
    /// <summary>
    /// Тип отрисовки при удерживании
    /// </summary>
    public virtual int? holdStyle => null;
}