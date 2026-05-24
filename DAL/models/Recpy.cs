using System;
using System.Collections.Generic;

namespace DAL.models
{
    public partial class Recpy
    {
        public Recpy()
        {
            IngridensRecpies = new HashSet<IngridensRecpy>();
        }

        public int CodeRespy { get; set; }
        public string? Name { get; set; }
        public string? Disscrib { get; set; }
        public string? Levels { get; set; }
        public string? Time { get; set; }
        public string? Meels { get; set; }
        public string? Instructions { get; set; }
        public int? Code { get; set; }
        public string? Img { get; set; }

        public virtual User? CodeNavigation { get; set; }
        public virtual ICollection<IngridensRecpy> IngridensRecpies { get; set; }
    }
}
