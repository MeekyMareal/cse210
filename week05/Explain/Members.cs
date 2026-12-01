using System;
using System.Net.Sockets;

public class Members : Family
{
    private string _First = "";

    public string GetFirst()
    {
        return _First;

    }

    public void SetFirst(string first)
    {
        _First = first;
    }

    public string SetFullName()
    {
        return $"{_First} {_middle} {_last}";
    }
}