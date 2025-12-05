using BCrypt.Net; // For password hashing and verification
using System;

class Program
{
    static void Main()
    {
        string password = "123"; // Original password

        // Hash the password using BCrypt
        string hash = BCrypt.Net.BCrypt.HashPassword(password);
        Console.WriteLine("Hash: " + hash);

        // Verify the password against the hash
        bool isValid = BCrypt.Net.BCrypt.Verify("123", hash);
        Console.WriteLine("Matched: " + isValid); // True if password matches
    }
}
