
using System.Security.Cryptography;
using System.Text;

namespace ClinicaCitas.Helpers;

public static class EncriptarContrasenas
{
    public static string Encrypt(string password)
    {
        using (var sha256 = SHA256.Create())
        {
            byte[] bytes = Encoding.UTF8.GetBytes(password);
            byte[] hash = sha256.ComputeHash(bytes);

            return Convert.ToBase64String(hash);
        }
    }

    public static bool VeryfiPassword(string password, string hasshedPassword)
    {
        string hashOfImput = Encrypt(password);
        return hashOfImput == hasshedPassword;
    }

}