using System;

namespace Almoxarifado.Security
{
    public static class PasswordHasher
    {
        private const int DefaultWorkFactor = 12;

        public static string HashPassword(string senha)
        {
            if (string.IsNullOrWhiteSpace(senha))
                throw new ArgumentException("Senha não pode ser vazia");

            return BCrypt.Net.BCrypt.HashPassword(senha, DefaultWorkFactor);
        }
    }
}