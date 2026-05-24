using System;
using System.Collections.Generic;

namespace DAL.models
{
    public partial class User
    {
        public User()
        {
            Recpies = new HashSet<Recpy>();
        }

        public int Code { get; set; }
        public string FirstName { get; set; } = null!;
        public string LastName { get; set; } = null!;
        public string Mail { get; set; } = null!;
        public int Password { get; set; }

        public virtual ICollection<Recpy> Recpies { get; set; }
    }
}
