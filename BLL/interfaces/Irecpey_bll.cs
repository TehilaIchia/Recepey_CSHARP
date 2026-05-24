using DAL.models;
using DTO.repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.interfaces
{
    public interface Irecpey_bll
    {
        List<Recpydto> getall();
        int add(Recpydto dto);
        List<Recpydto> Get_by_userCode(int id);

    }
}
