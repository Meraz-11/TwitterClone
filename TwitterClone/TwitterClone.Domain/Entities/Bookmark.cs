using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TwitterClone.Domain.Entities
{
    public class Bookmark
    {
        private Guid _id;
        private Guid _userId;
        private Guid _tweetId;
        private DateTime _createdAt;

        public Bookmark()
        {
            _id = Guid.NewGuid();
            _createdAt = DateTime.Now;
        }

        public Guid Id
        {
            get {  return _id; }
        }

        public Guid UserId
        {
            get { return _userId; }
            set { _userId = value; }
        }
        public Guid TweetId
        {
            get { return _tweetId; }
            set { _tweetId = value; }
        }

        public DateTime CreatedAt
        {
            get { return DateTime.Now; }
        }
    }
}
