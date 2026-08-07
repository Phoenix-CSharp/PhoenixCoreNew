using PhoenixCoreNew.Extensions;
using PhoenixCoreNew.Interfaces.Items;
using PhoenixCoreNew.Abstracts.Cloning;
using PhoenixCoreNew.Enums.Items;

namespace PhoenixCoreNew.Bases;

/// <summary>
/// Базовый абтрактный класс для реализации предмета путём композиции
/// </summary>
public abstract class BaseItem : ModItem
{
    /// <summary>
    /// Запечатанный метод
    /// </summary>
    public sealed override void SetDefaults()
    {
        ApplyCloning();
        ApplyAttributes();
        ApplyInterfaces();
        Advanced();
    }

    //<-- Первый этап -->//
    private void ApplyCloning()
    {
        if (this is IClone clone)
        {
            Item.SetDefaults(clone.ObjectID);
        }
    }
    //<-- Второй этап -->//
    private void ApplyAttributes()
    {
        if (this is not CloneItem clone) return;

        var atr = clone.GetChangerAtr<Changes>();
        if (atr == null) return;
        if (atr.HasOption<int>(Changes.None)) return;

        if (atr.HasOption<int>(Changes.All))
        {
            if (clone.width.HasValue) Item.width = clone.width.Value;
            if (clone.height.HasValue) Item.height = clone.height.Value;
            if (clone.scale.HasValue) Item.scale = clone.scale.Value;
            if (clone.holdStyle.HasValue) Item.holdStyle = clone.holdStyle.Value;
        }

        if (atr.HasOption<int>(Changes.Drawable))
        {
            if (clone.width.HasValue) Item.width = clone.width.Value;
            if (clone.height.HasValue) Item.height = clone.height.Value;
            if (clone.scale.HasValue) Item.scale = clone.scale.Value;
            if (clone.holdStyle.HasValue) Item.holdStyle = clone.holdStyle.Value;
        }
    }
    //<-- третий этап -->//
    private void ApplyInterfaces()
    {
        if (this is IDrawable drawable)
        {
            Item.width = drawable.Width;
            Item.height = drawable.Height;
            Item.scale = drawable.Scale;
            Item.holdStyle = drawable.HoldStyle;
        }
    }
    //<-- Четвёртый этап -->//
    /// <summary>
    /// Метод для расширенной настройки<br/>
    /// Только для продвинутых пользователей!
    /// </summary>
    public virtual void Advanced() { }
}