using gestion_utilisateur.Model;
using gestion_utilisateur.Severvice;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace gestion_utilisateur.Controller
{
    public class UsersController
    {
        private IUsersService service;

        public UsersController(IUsersService service)
        {
            this.service = service;
        }

        public void CreateUser()
        {
            Console.Write("Id: ");
            long id = long.Parse(Console.ReadLine());

            Console.Write("First Name: ");
            string firstName = Console.ReadLine();

            Console.Write("Last Name: ");
            string lastName = Console.ReadLine();

            Console.Write("Email: ");
            string email = Console.ReadLine();

            service.Create(new Users (id, firstName, lastName, email));
            Console.WriteLine("Utilisateur ajouté !");
        }

        public void ListUsers()
        {
            var users = service.GetAll();
            foreach (var user in users)
            {
                Console.WriteLine(user.ToString());
            }
        }

        public void UpdateUser()
        {
            Console.Write("Id à modifier: ");
            long id = long.Parse(Console.ReadLine());

            Console.Write("Nouveau First Name: ");
            string firstName = Console.ReadLine();

            Console.Write("Nouveau Last Name: ");
            string lastName = Console.ReadLine();

            Console.Write("Nouvel Email: ");
            string email = Console.ReadLine();

            service.Update(new Users(id, firstName, lastName, email));
            Console.WriteLine("Utilisateur modifié !");
        }

        public void DeleteUser()
        {
            Console.Write("Id à supprimer: ");
            long id = long.Parse(Console.ReadLine());

            service.Delete(id);
            Console.WriteLine("Utilisateur supprimé !");
        }
    }
}
