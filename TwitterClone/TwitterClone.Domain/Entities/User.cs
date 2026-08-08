using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TwitterClone.Domain.Entities
{
    public class User
    {
        private Guid _id;
        private string _firstname;
        private string _lastname;
        private string _email;

        public User()
        {
            _id = Guid.NewGuid();  // for set the value of _id, when i create a obj the id will be set automatically 
        }

        public Guid ID
        {
            get { return _id; }
        }

        public string Firstname
        {
            set { _firstname = value; }
            get { return _firstname; }
        }

        public string Lastname
        {
            get; set;              // Exactly same work done like Firstname. If we dont manupulate the value of the feild then. 
        }

        public string Email
        {
            get; set;
        }
    }
}
