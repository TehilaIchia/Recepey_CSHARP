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
    public class recpyfunc_bll : Irecpey_bll
    {
        static IMapper _Mapper;
   
        IRecpey _IRecpey;
         public recpyfunc_bll(IRecpey iRecpey)
        {
            _IRecpey = iRecpey;
            var config = new MapperConfiguration(cfg =>
            {
                cfg.AddProfile<myprofil>();
            });
            _Mapper = config.CreateMapper();

        }

        public int add(Recpydto dto)
        {
            Recpy k = _Mapper.Map<Recpydto, Recpy>(dto);
                _IRecpey.Myadd(k);
                return k.CodeRespy;
        }

        public List<Recpydto> getall()
        {
            List<Recpy> ls = _IRecpey.GetAll();
            return _Mapper.Map<List<Recpy>, List<Recpydto>>(ls);
        }

        public List<Recpydto> Get_by_userCode(int id)
        {
        
           List<Recpy> l= _IRecpey.GetAll();
           List<Recpy> lu=new List<Recpy>();
            for(int i = 0; i < l.Count; i++)
            {
                if (l[i].Code == id)
                {
                    lu.Add(l[i]);
                }
            }
            return _Mapper.Map<List<Recpy>, List<Recpydto>>(lu);
        }
    }
}
