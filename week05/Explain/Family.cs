using System;

public class Family
{
    protected string _middle = "";
    protected string _last = "";

    public string GetMiddle()
    {
        return _middle;
    }

    public void SetMiddle(string middle)
    {
        _middle = middle;

    }

    public string GetLast()
    {
        return $"{_last}";
    }

    public void SetLast(string last)
    {
        _last = last;
    }
    public string GetFamilyInfo()
    {
        return $"{_middle}, {_last}";

    }
}