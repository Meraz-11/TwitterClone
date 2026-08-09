using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TwitterClone.Domain.Entities
{
    public class Notification
    {
        private Guid _id;
        private Guid _userId;
        private string _type;
        private bool _isRead;
        private DateTime _createdAt;

        public Notification()
        {
            _id = Guid.NewGuid();
            _userId = Guid.NewGuid();
            _createdAt = DateTime.Now;
        }

        public Guid Id
        {
            get { return _id; }
        }
        public Guid UserId
        {
            get { return _userId; }
        }

        public string Type
        {
            set { _type = value; }
            get { return _type; }
        }

        public bool IsRead
        {
            set { _isRead = value; }
            get { return _isRead;}
        }

        public DateTime CreatedAt
        {
            get { return DateTime.Now; }
        }
    }
}
