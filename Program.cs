using System;
using Home;

Student student = new Student();
student.Greet();
student.SetAge(21);
student.Study();
student.ShowAge();

Teacher teacher = new Teacher();
teacher.Greet();
teacher.SetAge(40);
teacher.Explain();


//Task2



Location loc1 = new Location(0, 0);
Rectangle rectangle = new Rectangle(loc1, 5, 4);
Circle circle = new Circle(loc1, 3);

Console.WriteLine(rectangle);
Console.WriteLine("Area: " + rectangle.Area());
Console.WriteLine("Perimeter: " + rectangle.Perimeter());

Console.WriteLine(circle);
Console.WriteLine("Area: " + circle.Area());
Console.WriteLine("Perimeter: " + circle.Perimeter());




//Task3

IDevice lamp = new Lamp();
IDevice thermostat = new Thermostat();
IDevice doorLock = new Home.Lock();

lamp.TurnOn();
thermostat.TurnOn();
doorLock.TurnOn();

lamp.TurnOff();
thermostat.TurnOff();
doorLock.TurnOff();