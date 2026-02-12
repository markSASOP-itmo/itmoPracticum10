// See https://aka.ms/new-console-template for more information
using task1;

int enterGradus = Convert.ToInt32(Console.ReadLine());
int enterMin = Convert.ToInt32(Console.ReadLine());
int enterSec = Convert.ToInt32(Console.ReadLine());

Angle angle = new Angle(enterGradus, enterMin, enterSec);
//angle.Gradus = enterGradus;
//angle.Min = enterMin;
//angle.Sec = enterSec;
double totalRadians = angle.ToRadians();
Console.WriteLine(totalRadians);
