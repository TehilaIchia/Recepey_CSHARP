using DAL.models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Interface
{
    public interface IUser
    {
        List<User> GetAll();
        int Myadd(User User);
        bool Mydell(User User);
        bool Myupdate(User User);
    }
}
