using Lab;

namespace lab
{
    class Program
    {
        static void Main()
        {
            Person person1 = new Person(10, "Saleem", "Kassab", "person@example.com",
                                        "000-000-0000");
            person1.printInfo();

            Console.WriteLine();

            Employee employee = new Employee(20, "Nassem", "Kassab", "employee@example.com",
                                            "000-000-0000",
                                            2000, "FMU", "Electronic Engineer");
            employee.printInfo();
        }
    }
}