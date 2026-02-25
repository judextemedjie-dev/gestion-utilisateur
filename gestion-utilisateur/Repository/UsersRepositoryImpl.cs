using gestion_utilisateur.Model;
//using gestion_utilisateur.Repository.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace gestion_utilisateur.Repository
{

    public class UserRepositoryImpl : IUsersRepository
    {
        public UserRepositoryImpl() { }
        private List<Users> users = new List<Users>();

        public void Save(Users user)
        {
            users.Add(user);
        }

        public List<Users> GetAllUsers()
        {
            return users;
        }

        public Users GetUserById(long id)
        {
            return users.FirstOrDefault(u => u.GetId() == id);
        }

        public void UpdateUser(Users user)
        {
            var existingUser = GetUserById(user.GetId());

            if (existingUser != null)
            {
                existingUser.SetFirstName(user.GetFirstName());
                existingUser.SetLastName(user.GetLastName());
                existingUser.SetEmail(user.GetEmail());
            }
        }

        public void DeleteUser(long id)
        {
            var user = GetUserById(id);
            if (user != null)
            {
                users.Remove(user);
            }

        }

        public List<Users> GetAll()
        {
            throw new NotImplementedException();
        }

        public Users GetUsersById(long id)
        {
            throw new NotImplementedException();
        }

        public void UpdateUsers(Users users)
        {
            throw new NotImplementedException();
        }

        public void DeleteUsers(long id)
        {
            throw new NotImplementedException();
        }
    }
}
