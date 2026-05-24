using DAL.models;
using DTO.repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.interfaces
{
    public interface IngrientRecpies_bll
{
        List<IngridensRecpydto> getall();
        int add(IngridensRecpydto IngridensRecpydto);
        List<IngridensRecpydto> Get_by_idRecly(int id);
        bool addIngridiensToRecepy(List<IngridensRecpydto> list);
    }
}
