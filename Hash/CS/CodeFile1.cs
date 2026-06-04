using BCrypt.Net;
using System;
using System.Security.Cryptography.X509Certificates;
using System.Text;
class Program
{
    public class Register
    {
        private string Username;
        private string Password;
        private string Salt = BCrypt.Net.BCrypt.GenerateSalt();
        private string Hashed_Password;
        public void Set_Username(string New_Username)
        {
            Username = New_Username;
        }
        public void Set_Password(string New_Password)
        {
            Password = New_Password;
        }
        public void Set_Hashed_Password(string New_Hashed_Password)
        {
            Hashed_Password = New_Hashed_Password;
        }
        public string Get_Username()
        {
            return Username;
        }
        public string Get_Password()
        {
            return Password;
        }
        public string Get_Salt()
        {
            return Salt;
        }
        public string Get_Hashed_Password()
        {
            return Hashed_Password;
        }
    }
    static void Main()
    {
        Encoding.GetEncoding(1251);
        string Choise = "0";
        bool Exit = false;
        Register New_Register = new Register();
        while (!Exit)
        {
            Console.Clear();
            Console.WriteLine("0. Выход\n1. Создание аккаунта\n2. Верификация пользователя");
            Choise = Console.ReadLine();
            if (Choise == "0")
            {
                Exit = true;
            }
            if (Choise == "1")
            {
                Register_Function(New_Register);
            }
            if (Choise == "2")
            {
                Verification_Function(New_Register);
            }
        }
    }
    static void Register_Function(Register New_Register)
    {
        Console.Clear();
        Console.WriteLine("Введите имя");
        string Username = Console.ReadLine();
        New_Register.Set_Username(Username);
        Console.WriteLine("Введите пароль");
        string Password = Console.ReadLine();
        New_Register.Set_Password(Password);
        string Hashed_Password = BCrypt.Net.BCrypt.HashPassword(New_Register.Get_Password(), New_Register.Get_Salt());
        New_Register.Set_Hashed_Password(Hashed_Password);
        Console.WriteLine("Для продолжения нажмите любую клавишу...");
        Console.ReadKey();
    }
    static void Verification_Function(Register New_Register)
    {
        Console.Clear();
        Console.WriteLine("Введите пароль");
        string Entered_Password = Console.ReadLine();
        if (BCrypt.Net.BCrypt.HashPassword(Entered_Password, New_Register.Get_Salt()) == New_Register.Get_Hashed_Password())
        {
            Console.WriteLine("Правильный пароль!");
        }
        else
        {
            Console.WriteLine("Неправильный пароль!");
        }
        Console.WriteLine("Для продолжения нажмите любую клавишу...");
        Console.ReadKey();
    }
}