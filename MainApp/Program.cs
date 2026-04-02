//Class task 
using MainApp;
// Circle c = new Circle(5.0, "blue", false);
// Console.WriteLine(c.ToString());
// Console.WriteLine("Area: " + c.GetArea().ToString());
// Console.WriteLine("Perimeter: " + c.GetPerimeter().ToString());

// Console.WriteLine();

// Rectangle r = new Rectangle(4.0, 6.0, "green", true);
// Console.WriteLine(r.ToString());
// Console.WriteLine("Area: " + r.GetArea());
// Console.WriteLine("Perimeter: " + r.GetPerimeter());

// Console.WriteLine();

// Square s = new Square(3.0, "red", true);
// Console.WriteLine(s.ToString());
// Console.WriteLine("Area: " + s.GetArea());
// Console.WriteLine("Perimeter: " + s.GetPerimeter());

//Home TASK Home TASK Home TASK
//Home TASK Home TASK Home TASK

ResizableCircle r = new ResizableCircle(10);        
System.Console.WriteLine();                         
Console.WriteLine(r);                               
Console.WriteLine($"Area: {r.GetArea()}");          
Console.WriteLine($"Perimeter: {r.GetPerimeter()}");
r.Resize(150);                                      
Console.WriteLine(r);                               
Console.WriteLine($"Area: {r.GetArea()}");          
Console.WriteLine($"Perimeter: {r.GetPerimeter()}"); 