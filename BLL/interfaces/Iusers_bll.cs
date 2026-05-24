using DAL.models;
using DTO.repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.interfaces
{
    public interface Iusers_bll
    {
        List<Userdto> getall();
        bool add(Userdto user);
        Userdto GetUserByMailAndPassword(String mail,int password);
    }
}
