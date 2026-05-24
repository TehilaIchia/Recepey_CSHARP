using System;
using System.Collections.Generic;

namespace DAL.models
{
    public partial class Ingidien
    {
        public Ingidien()
        {
            IngridensRecpies = new HashSet<IngridensRecpy>();
        }

        public int Id { get; set; }
        public string? Name { get; set; }

        public virtual ICollection<IngridensRecpy> IngridensRecpies { get; set; }
    }
}
