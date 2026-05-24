
using DAL.models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Interface
{
    public interface IRecpey
    {
        List<Recpy> GetAll();
        bool Myadd(Recpy Recpy);
        bool Mydell(Recpy Recpy);
        bool Myupdate(Recpy Recpy); 
    }
}
