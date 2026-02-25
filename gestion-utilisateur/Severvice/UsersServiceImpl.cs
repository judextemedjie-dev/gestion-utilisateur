using gestion_utilisateur.Model;
using gestion_utilisateur.Repository;

namespace gestion_utilisateur.Severvice
{
    public class UserServiceImpl(IUsersRepository repository) : IUsersService
    {
        private IUsersRepository repository = repository;
       

        //public UserServiceImpl(IUserRepository repository1)
        //{
        //    this.repository1 = repository1;
        //}

        public void Create(Users user)
        {
            repository.Save(user);
        }

        public List<Users> GetAll()
        {
            return repository.GetAllUsers();
        }

        public Users FindById(long id)
        {
            return repository.GetUserById(id);
        }

        public void Update(Users user)
        {
            repository.UpdateUser(user);
        }

        public void Delete(long id)
        {
            repository.DeleteUser(id);
        }
    }
}
