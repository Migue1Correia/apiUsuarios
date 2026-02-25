using System;
using BCrypt.Net;

namespace apiUsuarios.Service
{
    public class CryptoService
    {   // Método estático para criptografar uma senha usando o algoritmo BCrypt
        public static string EncryptPassword(string password) // Recebe a senha em texto plano como parâmetro e retorna a senha criptografada
        {

            return BCrypt.Net.BCrypt.HashPassword(password); // Utiliza o método HashPassword da biblioteca BCrypt para criptografar a senha e retorna o resultado
        }

        public static bool VerifyPassword(string password, string hashPassword) // Método estático para verificar se uma senha em texto plano corresponde a uma senha criptografada
        {

            return BCrypt.Net.BCrypt.Verify(password, hashPassword); // Utiliza o método Verify da biblioteca BCrypt para comparar a senha em texto plano com a senha criptografada e retorna true se corresponderem ou false caso contrário

        }
    }
}