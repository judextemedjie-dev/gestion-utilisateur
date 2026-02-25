using gestion_utilisateur.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace gestion_utilisateur.Repository
{
    //definir les operations d'acces aux données
    public interface IUsersRepository
    {
        void Save(Users users);
            List<Users> GetAll ();
        Users GetUsersById(long id);
        void UpdateUsers (Users users);
        void DeleteUsers (long id);
        List<Users> GetAllUsers();
        Users GetUserById(long id);
        void UpdateUser(Users user);
        void DeleteUser(long id);
    }
}
