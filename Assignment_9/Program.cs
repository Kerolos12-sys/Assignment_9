namespace Assignment_9
{
    internal class Program
    {

        static _3DPoint ReadPoint(string name)
        {
            double x, y, z;

            Console.WriteLine($"\nEnter coordinates for {name}:");

            Console.Write("X = ");
            while (!double.TryParse(Console.ReadLine(), out x))
                Console.Write("Invalid input! Enter a number for X: ");

            Console.Write("Y = ");
            while (!double.TryParse(Console.ReadLine(), out y))
                Console.Write("Invalid input! Enter a number for Y: ");

            Console.Write("Z = ");
            while (!double.TryParse(Console.ReadLine(), out z))
                Console.Write("Invalid input! Enter a number for Z: ");

            return new _3DPoint(x, y, z);
        }
        static void Main(string[] args)
        {

            #region Q1 
            //in the function readpoint there is the using of TryParse
            //_3DPoint P1 = ReadPoint("P1");
            //_3DPoint P2 = ReadPoint("P2");
            //if (P1 == P2) {Console.WriteLine("YES"); }//Of course it doesn't work. We have to use casting operator ==
            //_3DPoint[] points = new _3DPoint[4];
            //points[0] = new _3DPoint(1, 2, 3);
            //points[1] = new _3DPoint(4, 5, 6);
            //points[2] = new _3DPoint(7, 8, 9);
            //points[3] = new _3DPoint(2, 5, 3);
            //Array.Sort(points);
            //foreach (var pt in points)
            //{
            //    Console.WriteLine(pt);
            //}
            #endregion
            #region Q4
            //Console.WriteLine("Enter your user type (Regular, Premium, Guest): ");
            //string userType = Console.ReadLine();

            //Console.Write("Enter your name: ");
            //string name = Console.ReadLine();

            //User user;
            //switch (userType.ToLower())
            //{
            //    case "regular":
            //        user = new RegularUser(name);
            //        break;
            //    case "premium":
            //        user = new PremiumUser(name);
            //        break;
            //    case "guest":
            //        user = new GuestUser(name);
            //        break;
            //    default:
            //        Console.WriteLine("Invalid user type, defaulting to Guest.");
            //        user = new GuestUser(name);
            //        break;
            //}

            //Console.Write("Enter product price: ");
            //decimal price = Convert.ToDecimal(Console.ReadLine());

            //Console.Write("Enter quantity: ");
            //int quantity = Convert.ToInt32(Console.ReadLine());

            //Discount discount = user.GetDiscount();

            //decimal discountAmount = 0;
            //if (discount != null)
            //{
            //    discountAmount = discount.CalculateDiscount(price, quantity);
            //    Console.WriteLine($"{user.Name} applied {discount.Name}, Discount = {discountAmount:C}");
            //}
            //else
            //{
            //    Console.WriteLine($"{user.Name} (Guest) - No discount applied.");
            //}

            //decimal finalPrice = (price * quantity) - discountAmount;
            //Console.WriteLine($"Final Price: {finalPrice:C}");
            #endregion

        }
    }
}
