using AutoMapper;
using BLL.interfaces;
using DAL.Interface;
using DAL.models;
using DTO.repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.function
{
    public class ingrientRecpiesfunc_bll : IngrientRecpies_bll

    {
        static IMapper _Mapper; 
        //הוספת משתנה המפנה לטבלת רכיבים
        Iingriduentce _IingriduentceDAL;
        IngrientRecepies _IngrientRecepies;
      

        public ingrientRecpiesfunc_bll(IngrientRecepies _IngrientRecepiesDAL, Iingriduentce _IingriduentceDAL)
        {
            _IngrientRecepies = _IngrientRecepiesDAL;
            this._IingriduentceDAL = _IingriduentceDAL;
            var config = new MapperConfiguration(cfg =>
            {
                cfg.AddProfile<myprofil>();
            });
            _Mapper = config.CreateMapper();
        }

        public int add(IngridensRecpydto IngridensRecpydto)
        {
            try
            {
                _IngrientRecepies.Myadd(_Mapper.Map<IngridensRecpydto, IngridensRecpy>(IngridensRecpydto));
                return IngridensRecpydto.CodeIngridensRespy;
            }
            catch
            {
                return -1;
            }
        }
        //הוספת רכיבים
        public bool addIngridiensToRecepy( List<IngridensRecpydto> list)
        {
            try
            {
                //מעבר בלולאה על הרכיבים למתכון 
                //בדיקה האם הרכיב קיים
                for (int i = 0; i < list.Count(); i++)
                {
                    if (list[i].CodeIngrdiens == 0)
                    {
                        //יצרתי רכיב חדש בו נירצה להציב את שם המתכון שהתגלה כ0
                        Ingidien newIngidien = new Ingidien() { Name = list[i].NameIngrdiens };
                        //הוספנו וקיבלנו את הקוד רכיב שנוסף
                        int codRechivnew = _IingriduentceDAL.Myadd(newIngidien);
                        ///עידכון הקוד שנוסף
                        list[i].CodeIngrdiens = codRechivnew;
                        //הוספת כל מערך הרכיבים לטבלה בדטביס

                    }
                    IngridensRecpy ir = _Mapper.Map<IngridensRecpydto, IngridensRecpy>(list[i]);
                    _IngrientRecepies.Myadd(ir);
                }
                return true;
            }
            catch (Exception ex)
            {
               return false;
            }


        }

        public List<IngridensRecpydto> getall()
        {

            List<IngridensRecpy> ls = _IngrientRecepies.GetAll();

            return _Mapper.Map<List<IngridensRecpy>, List<IngridensRecpydto>>(ls);
        }

        public List<IngridensRecpydto> Get_by_idRecly(int id)
        {
           List<IngridensRecpy> LIngridensRecpy = _IngrientRecepies.GetAll().Where(k=>k.CodeRespy==id).ToList();
           return _Mapper.Map<List<IngridensRecpy>, List<IngridensRecpydto>>(LIngridensRecpy);
        }

    }

}
