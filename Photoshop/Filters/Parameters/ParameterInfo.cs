namespace MyPhotoshop;

/// <summary>
///     Этот класс содержит описание одного параметра фильтра: как он называется, в каких пределах изменяется, и т.д.
///     Эта информация необходима для настройки графического интерфейса.
/// </summary>
public class ParameterInfo : Attribute
{
    public double DefaultValue;
    public double Increment;
    public double MaxValue = 1;
    public double MinValue = 0;
    public string Name;
}