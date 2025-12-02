using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Password_Manager
{
    internal class Security
    {
        private static readonly string AllChars = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789!@#$%^&*";
        private static readonly string MiexdChars = "gXwz1%aP9dT0l$7i3c!m4S^oFhA#2rUYQfNZKsHVj*5Rn@tEbM6BvqJOe8yWpLxIkGC&Du";
        protected static string GenerateRandomPassword()
        {
            var rand = new Random();
            StringBuilder sb = new StringBuilder();
            while (sb.Length < 10)
            {
            var nxt = rand.Next(0, AllChars.Length);
                sb.Append(AllChars[nxt]);
            }
            return sb.ToString();
        }

        protected static string Encrypt(string password)
        {
            StringBuilder sb = new StringBuilder();
            foreach (char c in password)
            {
                var idx = AllChars.IndexOf(c);
                var enc = MiexdChars[idx];
                sb.Append(enc);
            }
            return sb.ToString();
        }

        protected static string Decrypt(string password)
        {
            StringBuilder sb = new StringBuilder();
            foreach (char c in password)
            {
                var idx = MiexdChars.IndexOf(c);
                var dec = AllChars[idx];
                sb.Append(dec);
            }
            return sb.ToString();
        }
    }
}
