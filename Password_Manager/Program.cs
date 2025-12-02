using System.Text;

namespace Password_Manager
{
    internal class Program
    {
        static void Main(string[] args)
        {

            Console.Title = "Password Manager";

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("====================================");
            Console.WriteLine("       Welcome to Password Manager");
            Console.WriteLine("====================================");
            Console.ResetColor();

            PassManager user = new PassManager();

            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.Write("Enter master username: ");
            user.masterUsername = Console.ReadLine();
            user.ReadPasswords();

            if (user.Count() == 0)
            {
                Console.ForegroundColor = ConsoleColor.Blue;
                Console.WriteLine("This is your first time here, so for more security");
                Console.WriteLine("we need you to create a master password");
                Console.WriteLine("to achieve more security and cannot access other");
                Console.WriteLine("Passwords without entering the master key and password.");
                

                Console.ForegroundColor = ConsoleColor.Magenta;
                Console.Write("Please Enter The Password: ");
                string password = Console.ReadLine();
                user.SetMaster(password);
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.Write($"Hello {user.masterUsername}, Please Enter Your master key password: ");
                bool check = user.CheckMaster(Console.ReadLine());
                if (!check)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Wrong Password you have 3 times again");
                    int x = 0;
                    bool test = false;
                    while (x < 3)
                    {
                        Console.Write("Please Enter Your master key password: ");
                        test = user.CheckMaster(Console.ReadLine());
                        if (test) break;
                        ++x;
                    }
                    if (test)
                    {
                    Console.ForegroundColor = ConsoleColor.Green;
                        Console.WriteLine("Authorized Access");
                    }
                    else
                    {
                        Console.WriteLine("UnAuthorized Access");
                        return;
                    }
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine("Authorized Access");
                }
            }
            
            Console.ForegroundColor = ConsoleColor.White;
            while (true)
            {
                Console.WriteLine("Choose an option: ");
                Console.WriteLine("1. List all passwords: ");
                Console.WriteLine("2. Add/Change password: ");
                Console.WriteLine("3. Add/Change password with a generated random password: ");
                Console.WriteLine("4. Get password: ");
                Console.WriteLine("5. Delete password: ");
                Console.WriteLine("6. Terminate The Program: ");
                Console.Write("Enter Your Choice: ");
                string input = Console.ReadLine();
                bool check = false;
                if (input == "1")
                    user.ListAllPasswords();

                else if (input == "2")
                    user.AddOrChangePassword();

                else if (input == "3")
                {
                    check = true;
                    user.AddOrChangePassword(check);
                }

                else if (input == "4")
                    user.GetPassword();

                else if (input == "5")
                    user.DeletePassword();

                else if (input == "6")
                    return;

                else
                    Console.WriteLine("Invalid Option");

                Console.WriteLine("\n------------------------");
            }
        }
    }
}
