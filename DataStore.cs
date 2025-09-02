using System.Collections.Generic;
using AutoMechRepair.Models;
using System.Linq;

namespace AutoMechRepair
{
    public static class DataStore
    {
        public static List<Vehicle> Vehicles = new List<Vehicle>();
        public static List<Part> Parts = new List<Part>();
        public static List<User> Users = new List<User>() { new User { Username = "admin", Password = "admin" } };
        public static List<Invoice> Invoices = new List<Invoice>();

        public static bool AuthenticateUser(string username, string password)
        {
            return Users.Any(u => u.Username == username && u.Password == password);
        }

        public static void AddUser(string username, string password)
        {
            Users.Add(new User { Username = username, Password = password });
        }

        public static void DeleteUser(string username)
        {
            Users.RemoveAll(u => u.Username == username);
        }
    }
}