using System;
using System.Collections.Generic;

namespace DAL.models
{
    public partial class IngridensRecpy
    {
        public int CodeIngridensRespy { get; set; }
        public int? CodeRespy { get; set; }
        public int? CodeIngrdiens { get; set; }
        public string? Amount { get; set; }

        public virtual Ingidien? CodeIngrdiensNavigation { get; set; }
        public virtual Recpy? CodeRespyNavigation { get; set; }
    }
}
