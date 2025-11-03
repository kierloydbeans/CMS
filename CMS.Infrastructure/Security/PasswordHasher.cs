using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BCrypt.Net;
using CMS.Domain.Interfaces;

namespace CMS.Infrastructure.Security
{
    public class PasswordHasher : IPasswordHasher
    {
        public string HashPassword(string password)
        {
            return BCrypt.Net.BCrypt.HashPassword(password);
        }

        public bool VerifyPassword(string password, string hashedPassword)
        {
            // takes the user's input password and the stored hash.
            // hashes the input and compares it to the stored hash securely.
            return BCrypt.Net.BCrypt.Verify(password, hashedPassword);
        }
    }
}
