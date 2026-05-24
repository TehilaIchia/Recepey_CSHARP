using DAL.models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Interface
{
    public interface Iingriduentce
    {
        List<Ingidien> GetAll();
        int Myadd(Ingidien ingidien);
        bool Mydell(Ingidien ingidien);   
        bool Myupdate(Ingidien ingidien);
    }
}
