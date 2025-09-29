namespace OOP_Uppgift
{
    internal class Program
    {
        static void Main(string[] args)
        {
           // Skapar ett nytt Car objekt

           Car myCar= new Car();

            // Anropar metoden från Vehicle

            myCar.Start();

            // Anropar metoden som finns i car

            myCar.drive();

            // Anropar en annan ärvd metod från vehicle

            myCar.stop();

            // POLYMORFISM- Shape,Circle,Square
            List<Shape> shapes = new List<Shape>
            {
                new Circle(),
                new Square()

            };
            
            foreach (Shape shape in shapes)
            {
                shape.Draw();
            }

            

            // Inkapsling

            Secret secret = new Secret();  //Skapar användare
            secret.SetPassword("hejhej123");  // Sätter lösernord

            bool isCorrect = secret.CheckPassword("hejhej123");   // Rätt lösernord
            Console.WriteLine("Correct password?" + isCorrect);

            bool isWrong = secret.CheckPassword("wrong password"); // Fel lösenord
            Console.WriteLine("Correct password?" + isWrong);


            // Absktraktion

            PaymentMethod payment1 = new CreditCard();
            payment1.Pay(500);

            PaymentMethod payment2 = new PayPal();
            payment2.Pay(250);

        }


    }

    // Main class
    public class Vehicle
    {
     // Metod som alla klasser kan använda
     public void Start()
        {
            Console.WriteLine("Vehicle Started");
        }

     // En annan metod för att stoppa fordonet
     public void stop()
        {
            Console.WriteLine("Vehicle stopped");
        }

    }

    //Car ärver från Vehicle
    public class Car : Vehicle
    {
     // Egen metod som bara Car har
     public void drive()
        {
            Console.WriteLine("Car is driving");
        }

    }


    // Inkappsling-klass

    public class User
    {

        // Privat fält
        private string password;

        public void SetPassword(string newpassword)
        {

        // Här lägger jag kontroll

        password = newpassword;

        }

        //Offentlig för att kontrollera lösernordet

        public bool CheckPassword(string input)
        {
            return input == password;

        }


    }








}


