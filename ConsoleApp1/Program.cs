namespace first
{
    internal class Program
    {
        static void Main()
        {
            //    Console.Write("1-7 arası bir rəqəm daxil et: ");
            //    int num = Convert.ToInt32(Console.ReadLine());
            //    switch (num)
            //    {
            //        case (int)WeekDays.Monday:
            //            Console.WriteLine("Monday");
            //            break;
            //        case (int)WeekDays.Tuesday:
            //            Console.WriteLine("Tuesday");
            //            break;
            //        case (int)WeekDays.Wednesday:
            //            Console.WriteLine("Wednesday");
            //            break;
            //        case (int)WeekDays.Thursday:
            //            Console.WriteLine("Thursday");
            //            break;
            //        case (int)WeekDays.Friday:
            //            Console.WriteLine("Friday");
            //            break;
            //        case (int)WeekDays.Saturday:
            //            Console.WriteLine("Saturday");
            //            break;
            //        case (int)WeekDays.Sunday:
            //            Console.WriteLine("Sunday");
            //            break;
            //        default:
            //            Console.WriteLine("Yanlış dəyər daxil etmisən.");
            //            break;
            //    }
            //}
            //enum WeekDays
            //{
            //    Monday = 1,
            //    Tuesday,
            //    Wednesday,
            //    Thursday,
            //    Friday,
            //    Saturday,
            //    Sunday
            //}

            Console.Write("Rəngi daxil et (Red, Yellow, Green): ");
            string input = Console.ReadLine();

            if (Enum.TryParse(input, true, out TrafficLight light))
            {
                switch (light)
                {
                    case TrafficLight.Red:
                        Console.WriteLine("stop");
                        break;

                    case TrafficLight.Yellow:
                        Console.WriteLine("wait");
                        break;

                    case TrafficLight.Green:
                        Console.WriteLine("go");
                        break;
                }
            }
            else
            {
                Console.WriteLine("Belə rəng yoxdur.");
            }
        }
        enum TrafficLight
        {
            Red,
            Yellow,
            Green
        }
    }
}