namespace WPF_CV;

public struct PopupValue_two
{
    private object value1;
    private object value2;

    public PopupValue_two(object value1, object value2)
    {
        this.value1 = value1;
        this.value2 = value2;
    }
    
    public (string? a, string? b) ConvertToString()
    {
        return (value1 as string, value2 as string);
    }

    public (int? a, int? b) ConvertToInt()
    {
        return (value1 as int?, value2 as int?);
    }

    public (float? a, float? b) ConvertToFloat()
    {
        return (value1 as float?, value2 as float?);
    }

    public (double? a, double? b) ConvertToDouble()
    {
        return (value1 as double?, value2 as double?);
    }

    public (bool? a, bool? b) ConvertToBool()
    {
        return (value1 as bool?, value2 as bool?);
    }
    
}

