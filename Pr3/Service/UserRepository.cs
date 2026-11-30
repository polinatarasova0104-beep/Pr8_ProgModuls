using System.Linq;
using Pr3.Models;

namespace kataev_rul.Services
{
    public static class UserRepository
    {
        public static user Find(string login, string password)
        {
            
            string hashedPassword = Hash.HashPassword(password);

            using (var db = new Студия_ЗвукозаписиEntities())
            {
                
                return db.user.FirstOrDefault(u => u.Login == login && u.Password == hashedPassword);
            }
        }
    }
}