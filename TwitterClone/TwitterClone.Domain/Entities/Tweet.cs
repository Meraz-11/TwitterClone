using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TwitterClone.Domain.Entities
{
    public class Tweet
    {
        private Guid _id;
        private Guid _authorId;
        private string _content;

        public Tweet()
        {
            _id = Guid.NewGuid();
            _authorId = Guid.NewGuid();
        }

        public Guid ID
        {
            get { return _id; }
        }
        public Guid AuthorId
        {
            get;
        }

        public string Content
        {
            get; set;
        }
        
    }
}
