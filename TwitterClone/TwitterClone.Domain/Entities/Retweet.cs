using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TwitterClone.Domain.Entities
{
    public class Retweet
    {
        private Guid _id;
        private Guid _userId;
        private Guid _tweetId;
        private DateTime _createdAt;

        public Retweet()
        {
            _id = Guid.NewGuid();
            _userId = Guid.NewGuid();
            _tweetId = Guid.NewGuid();  
        }

        public Guid ID
        {
            get { return _id; }
        }

        public Guid UserId
        {
            get;
        }

        public Guid TweetId
        {
            get;
        }
        public DateTime CreatedAt
        {
            get;
        }

    }
}
