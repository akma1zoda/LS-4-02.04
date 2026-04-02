using System;
using System.Runtime.CompilerServices;

namespace MainApp;

public class ResizableCircle :Circle2, Resizable 
{
    public ResizableCircle(double radius):base(radius){}
    public override string ToString()
    {
        return $"Ressizablecircle[{base.ToString()}]";
    }
    public void Resize(int percent)
    {
       System.Console.WriteLine(radius *= percent/100.0);
    }
    
}
