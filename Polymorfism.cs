namespace OOP_Uppgift
{
  // Basklass
  public class Shape
    {
    // Virtuell metod som kan överskrivas
    public virtual void Draw()
        {
            Console.WriteLine("Drawing a generic shape");
        }

    }


    // Subklass som Överskriver Draw
    public class Circle: Shape
    {
        public override void Draw()
        {
            Console.WriteLine("Drawing a circle");
        }
    }

    // En till subklass

    public class Square: Shape
    {
        public override void Draw()
        {
            Console.WriteLine("Drawing a square");
        }
    }



}
