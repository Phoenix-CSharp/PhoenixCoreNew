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
    public override void SetDefaults()
    {
        InitCRPT();
        InitStandart();
    }
    private void InitStandart()
    {
        ApplyInterfaces();
        Advanced();
    }
    /// <summary>
    /// Хук-метод для расширения возможности класса путём добавления новых путей реализации предмета<br/>
    /// Не реализовывать!
    /// </summary>
    protected virtual void InitCRPT() { }
    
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
/// <summary>
/// CRPT расширенный класс
/// </summary>
/// <typeparam name="T">Конечный экземпляр реализации</typeparam>
public abstract class BaseItem<T> : BaseItem where T : BaseItem<T>
{
    
}