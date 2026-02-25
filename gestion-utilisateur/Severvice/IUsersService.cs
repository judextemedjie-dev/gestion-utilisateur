using gestion_utilisateur.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace gestion_utilisateur.Severvice
{
    public interface IUsersService
    {
        void Create(Users user);
        List<Users> GetAll();
        Users FindById(long id);
        void Update(Users user);
        void Delete(long id);
    }
}
