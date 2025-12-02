using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace Password_Manager
{
    internal class PassManager : Security
    {
        private readonly Dictionary<string, string> PasswordKeeper = new();
        private string MasterUsername;
        public string masterUsername { get { return MasterUsername; } set { MasterUsername = value; } }

        public int Count()
        {
            return PasswordKeeper.Count;
        }

        public bool CheckMaster(string password)
        {
            return PasswordKeeper[MasterUsername] == Security.Encrypt(password);
        }

        public void SetMaster(string password)
        {
            if (PasswordKeeper.ContainsKey(MasterUsername))
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("You have entered this username before");
                Console.ForegroundColor = ConsoleColor.White;
            }
            else
            {
                PasswordKeeper.Add(MasterUsername, Security.Encrypt(password));
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("Your password has been saved successfully");
                SavePassword();
                Console.ForegroundColor = ConsoleColor.White;
            }
        }

        public void ListAllPasswords()
        {
            if (PasswordKeeper.Count > 0)
            {
                Console.ForegroundColor = ConsoleColor.Magenta;
                Console.WriteLine("Your Password List: ");
                foreach (var keeper in PasswordKeeper)
                {
                    if (keeper.Key == MasterUsername) continue;
                    Console.WriteLine($"{keeper.Key} = {Security.Decrypt(keeper.Value)}");
                }
                Console.ForegroundColor = ConsoleColor.White;
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("There are no passwords");
                Console.ForegroundColor = ConsoleColor.White;
            }
        }

        public void AddOrChangePassword(bool check = false)
        {
            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.Write("Enter Your Username: ");
            string username = Console.ReadLine();
            if(username == MasterUsername)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Unallowed name.");
                Console.ForegroundColor = ConsoleColor.White;
                return;
            }
            string password;

            if (check)
            {
                password = GenerateRandomPassword();
                Console.Write($"Your Genereated Random Password: {password}");
            }
            else
            {
                Console.Write("Enter Your Password: ");
                password = Console.ReadLine();
            }

            if (PasswordKeeper.ContainsKey(username))
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("\nYour password has been changed successfully");
                Console.ForegroundColor = ConsoleColor.White;
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("\nYour password has been saved successfully");
                Console.ForegroundColor = ConsoleColor.White;
            }

            PasswordKeeper[username] = Security.Encrypt(password);
            SavePassword();
        }

        public void GetPassword()
        {
            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.Write("Enter Your Username: ");
            string username = Console.ReadLine();

            if (PasswordKeeper.ContainsKey(username))
            {
                Console.WriteLine($"Your Password: {Security.Decrypt(PasswordKeeper[username])}");
            }
            else
            {
                Console.WriteLine("This username doesn't exist");
            }

            Console.ForegroundColor = ConsoleColor.White;
        }

        public void DeletePassword()
        {
            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.Write("Enter Your Username: ");
            string username = Console.ReadLine();
            if (username == masterUsername)
            {
                Console.ForegroundColor= ConsoleColor.Yellow;
                Console.WriteLine("You Cannot delete this Account");
                Console.ForegroundColor= ConsoleColor.White;
                return;
            }

            if (PasswordKeeper.ContainsKey(username))
            {
                Console.WriteLine("Your Password has been deleted");
                Console.ForegroundColor = ConsoleColor.Green;
                PasswordKeeper.Remove(username);
                SavePassword();
            }
            else
            {
                Console.WriteLine("The username doesn't exists");
            }

            Console.ForegroundColor = ConsoleColor.White;
        }

        private void SavePassword()
        {
            StringBuilder sb = new StringBuilder();
            foreach (var keep in PasswordKeeper.Keys)
                sb.AppendLine($"{keep}={(PasswordKeeper[keep])}");

            File.WriteAllText(GetStoragePath(), sb.ToString());
        }

        public void ReadPasswords()
        {
            if (File.Exists(GetStoragePath()))
            {
                var file = File.ReadAllText(GetStoragePath());
                foreach (var line in file.Split(Environment.NewLine))
                {
                    if (!string.IsNullOrEmpty(line))
                    {
                        var split = line.IndexOf("=");
                        var username = line.Substring(0, split);
                        var password = line.Substring(split + 1);
                        PasswordKeeper[username] = password;
                    }
                    else continue;
                }
            }
        }

        private string GetStoragePath()
        {
            string folder = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                "PasswordManager"
            );

            Directory.CreateDirectory(folder);
            return Path.Combine(folder, $"{MasterUsername}_passwords.txt");
        }
    }
}
