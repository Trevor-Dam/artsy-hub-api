using Isopoh.Cryptography.Argon2;
using System.Text;

namespace ArtsyHubAPI.Utils
{
    public class Secrecy()
    {

        public static string? ConnectionString { get; set; }
        public static IConfiguration Configuration { get; set; }
        public static string HashPassword(string password)
        {
            if (password == null)
            {
                throw new ArgumentNullException("password");
            }
            else
            {
                var hash = Argon2.Hash(password, 3, 65536, 1, Argon2Type.DataIndependentAddressing, 32);
                return hash;
            }
        }

        public static bool VerifyPassword(string password, string hash)
        {
            return Argon2.Verify(hash, Encoding.UTF8.GetBytes(password)); 
        }
    }
}
