using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace gestion_utilisateur.Model
{
    //les attributs sont private  ( encapsulation)
    public class Users
    {

        //les attributs de l'entiter users
        private long _Id;
        private string _FirstName;
        private string _LastName;
        private string _Email;
       
        // constructeur

        public Users (long Id, string FirstName, string LastName, string? email)
        {
           this._Id = Id;
            this._FirstName = FirstName;
            this._LastName = LastName;
            _Email = email;
            this._Email = string.Empty;
        }
        // getter
        public long GEtId
            { get { return _Id; } }
        public string GEtFirstName()
            { return _FirstName; }
        public string GetLastName()
            { return _LastName; }
        public string GetEmail ()
        { return _Email; }

       // setter
       public void SetFirstName(string firstName)
       { 
            _FirstName = firstName; 
        
       }
        public void SetlastName(string lastName)
        {
            _LastName = lastName;
        }
        public void SetEmail(string email)
        {
            _Email = email;
        }
        

        // les methodes ToString
        public override string ToString()

        {
            return $"Users [Id :{_Id} \n, FiestName :{_FirstName}, LastName :{_LastName}\n, Email :{_Email} ]";
        }

        internal static void Add(Users user)
        {
            throw new NotImplementedException();
        }

        internal static void Remove(Users user)
        {
            throw new NotImplementedException();
        }

        internal long GetId()
        {
            throw new NotImplementedException();
        }

        internal string GetFirstName()
        {
            throw new NotImplementedException();
        }

        internal void SetLastName(string v)
        {
            throw new NotImplementedException();
        }
    }

}
