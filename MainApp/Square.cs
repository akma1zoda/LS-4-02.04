using System;

namespace MainApp;

public class Square : Rectangle
{
    public Square() { }
    public Square(double side)
    {
        width = side;
        length = side;
    }
    public Square(double side, string color, bool filled)
    : base(side, side,color, filled)
    {

    }
    public double GetSide()
    {
        return length;
    }
    public void SetSide(double side)
    {
        this.width = side;
        this.length = side;
    }
    public void SetWidth(double side)
    {
        width = side;
    }
    public void SetLength(double side)
    {
        length = side;
    }
    public override string ToString()
    {
        return $"Square[{base.ToString()}]";
    }
}
