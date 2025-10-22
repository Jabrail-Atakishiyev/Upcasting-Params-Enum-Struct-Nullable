//using System;
//class Program
//{
//    static void Main()
//    {
//        //        WeekDays adlı enum yarat — Monday-dən Sunday-a qədər dəyərlər olsun.
//        //Konsolda istifadəçidən bir gün daxil et və uyğun enum dəyərini göstər.
//        int v = Convert.ToInt16(Console.ReadLine());
//        switch (v-1) {
//            case 0:
//                Console.WriteLine(Weekdays.monday);
//                break;
//            case 1:
//                Console.WriteLine(Weekdays.tuesday);
//                break;
//            case 2:
//                Console.WriteLine(Weekdays.wednesday);
//                break;
//            case 3:
//                Console.WriteLine(Weekdays.thursday);
//                break;
//            case 4:
//                Console.WriteLine(Weekdays.friday);
//                break;
//            case 5:
//                Console.WriteLine(Weekdays.saturday);
//                break;
//            case 6:
//                Console.WriteLine(Weekdays.sunday);
//                break;
//        } }

//    enum Weekdays
//    {
//        monday,
//        tuesday,
//        wednesday,
//        thursday,
//        friday,
//        saturday,
//        sunday
//    }

//    }





//TrafficLight(Red, Yellow, Green) adlı enum yarat.
//Switch -case ilə hər rəngə uyğun mesaj çap et.

//using System;
//class Program
//{
//    static void Main()
//    {
//        int t = Convert.ToInt16(Console.ReadLine());
//        switch (t)
//        {
//            case 0:
//                Console.WriteLine(TrafficLights.Red); break;
//            case 1:
//                Console.WriteLine(TrafficLights.Yellow);
//                break;
//            case 2:
//                Console.WriteLine(TrafficLights.Green);
//                break;
//        }
//    }
//    enum TrafficLights
//    {
//        Red,
//        Yellow,
//        Green
//    }
//}





////Person adlı struct yarat — Name, Age propertiləri olsun.
////Main metodunda obyekt yaradıb məlumatları çap et.


//using System;
//class Program
//{
//    static void Main()
//    {
//        Person p = new Person();
//        p.age = 19;
//        p.Name = "Cebrayil";
//        Console.WriteLine(p.Name);
//        Console.WriteLine(p.age);
//    }
//    struct Person
//    {
//        public string Name { get; set; }
//        public int age { get; set; }
//    }
//}






////DateTime? startDate = null;
////Əgər startDate dəyəri varsa, fərqini bugünkü tarixlə hesabla.


//using System;
//class Program
//{
//    static void Main()
//    {
//        DateTime? startDate = null;
//        if (startDate == null)
//        {
//            startDate = DateTime.Now;
//            Console.WriteLine(startDate);
//        }
//        else
//        {
//            Console.WriteLine(startDate);
//        }
//    }
//}