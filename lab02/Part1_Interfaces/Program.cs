using System; using System.Collections.Generic; using System.IO;
interface IMovable { void Move(int x,int y); }
sealed class Point : IMovable { public int X{get;private set;} public int Y{get;private set;} public void Move(int x,int y){X=x;Y=y;} public override string ToString()=>$"Point({X},{Y})"; }
interface IDrawable { void Draw(); }
interface IShape { double GetArea(); double GetPerimeter(); }
interface I3DShape:IShape { double GetVolume(); }
sealed class Circle(double r):IDrawable,IShape { public double R{get;}=r>0?r:throw new ArgumentOutOfRangeException(nameof(r)); public void Draw()=>Console.WriteLine($"Круг, радиус {R}"); public double GetArea()=>Math.PI*R*R; public double GetPerimeter()=>2*Math.PI*R; }
sealed class Rectangle(double w,double h):IDrawable,IShape { public double W{get;}=w>0?w:throw new ArgumentOutOfRangeException(nameof(w)); public double H{get;}=h>0?h:throw new ArgumentOutOfRangeException(nameof(h)); public void Draw()=>Console.WriteLine($"Прямоугольник {W}x{H}"); public double GetArea()=>W*H; public double GetPerimeter()=>2*(W+H); }
sealed class Cube(double s):I3DShape { public double S{get;}=s>0?s:throw new ArgumentOutOfRangeException(nameof(s)); public double GetArea()=>6*S*S; public double GetPerimeter()=>4*S; public double GetVolume()=>S*S*S; }
static class Shapes { public static void DrawAll(List<IDrawable> xs){foreach(var x in xs)x.Draw();} public static void PrintShapeInfo(IShape x)=>Console.WriteLine($"Площадь {x.GetArea():F2}; периметр {x.GetPerimeter():F2}"); }
interface IDevice { void Print(string s); void Scan(); void Fax(string n); }
sealed class LegacyPrinter:IDevice { public void Print(string s)=>Console.WriteLine(s); public void Scan(){} public void Fax(string n){} }
sealed class LegacyScanner:IDevice { public void Print(string s){} public void Scan()=>Console.WriteLine("Сканирование"); public void Fax(string n){} }
interface IPrinter{void Print(string s);} interface IScanner{void Scan();} interface IFax{void Fax(string n);}
sealed class Printer:IPrinter{public void Print(string s)=>Console.WriteLine($"Печать: {s}");}
sealed class Scanner:IScanner{public void Scan()=>Console.WriteLine("Сканирование");}
sealed class MultifunctionDevice:IPrinter,IScanner,IFax { public void Print(string s)=>Console.WriteLine($"МФУ: {s}"); public void Scan()=>Console.WriteLine("МФУ сканирует"); public void Fax(string n)=>Console.WriteLine($"Факс: {n}");}
interface IPayable{void Pay(decimal amount);} sealed class CreditCard(string number):IPayable{public void Pay(decimal a)=>Console.WriteLine($"Карта {number}: {a}");} sealed class Cash:IPayable{public void Pay(decimal a)=>Console.WriteLine($"Наличные: {a}");}
static class Payments{public static void ProcessPayment(IPayable m,decimal a){if(a<=0)throw new ArgumentOutOfRangeException(nameof(a));m.Pay(a);}}
interface ILogger{void Log(string message);} sealed class ConsoleLogger:ILogger{public void Log(string m)=>Console.WriteLine($"[INFO] {m}");} sealed class FileLogger(string path):ILogger{public void Log(string m)=>File.AppendAllText(path,$"{DateTime.UtcNow:O} {m}{Environment.NewLine}");}
static class Work{public static void DoWork(ILogger l)=>l.Log("Операция выполнена");}
class Program { static void Main(){Console.OutputEncoding=System.Text.Encoding.UTF8;var p=new Point();p.Move(10,20);Console.WriteLine(p);Shapes.DrawAll([new Circle(3),new Rectangle(4,5)]);Shapes.PrintShapeInfo(new Circle(2));Shapes.PrintShapeInfo(new Rectangle(3,6));var c=new Cube(2);Console.WriteLine($"Куб: S={c.GetArea()}, V={c.GetVolume()}");new Printer().Print("Заказ");new Scanner().Scan();var m=new MultifunctionDevice();m.Print("Чек");m.Scan();m.Fax("+79000000000");Payments.ProcessPayment(new CreditCard("****1234"),1250m);Payments.ProcessPayment(new Cash(),500m);Work.DoWork(new ConsoleLogger());Work.DoWork(new FileLogger("application.log"));}}
