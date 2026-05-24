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
    
    public class ingridientsfunc_bll : Iingriduntce_bll
    {
        static IMapper _Mapper;

        Iingriduentce _Iingriduentce;

        public ingridientsfunc_bll(Iingriduentce Iingriduentce)
        {
            _Iingriduentce = Iingriduentce;

            var config = new MapperConfiguration(cfg =>
            {
                cfg.AddProfile<myprofil>();
            });
            _Mapper = config.CreateMapper();

        }

        public int add(Ingidiendto ingidiendto)
        {
            try
            {
                _Iingriduentce.Myadd(_Mapper.Map<Ingidiendto, Ingidien>(ingidiendto));
                return ingidiendto.Id;   
            }
            catch
            {
                return -1;  
            }
        }

        public List<Ingidiendto> getall()
        {

            List<Ingidien> ls = _Iingriduentce.GetAll();
            return _Mapper.Map<List<Ingidien>, List<Ingidiendto>>(ls);
        }

    }
}
