using DAL.models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Interface
{
    public interface IngrientRecepies
    {
        List<IngridensRecpy> GetAll();
        int Myadd(IngridensRecpy IngridensRecpy);
        bool Mydell(IngridensRecpy IngridensRecpy);
        bool Myupdate(IngridensRecpy IngridensRecpy);   

    }
}
