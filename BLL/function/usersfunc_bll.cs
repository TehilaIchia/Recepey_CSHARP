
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
    public class usersfunc_bll : Iusers_bll

    {
        static IMapper _Mapper;
        IUser _IUser;
        public usersfunc_bll(IUser iUser)
        {
            _IUser = iUser;
            var config = new MapperConfiguration(cfg =>
            {
                cfg.AddProfile<myprofil>();
            });
            _Mapper = (IMapper)config.CreateMapper();
        }

        public bool add(Userdto user)
        {
            try
            {
                _IUser.Myadd(_Mapper.Map<Userdto,User>(user));
                return true;
            }
            catch
            {
                return false;
            }
        }

        public List<Userdto> getall()
        {
            List<User> ls = _IUser.GetAll();

            return _Mapper.Map<List<User>, List<Userdto>>(ls);
        }

        public Userdto GetUserByMailAndPassword(string mail, int password)
        {
            User dto = new User();
            List<User> ls = _IUser.GetAll();
            for (int i = 0; i < ls.Count; i++)
            {
                if (ls[i].Mail == mail && ls[i].Password == password) { 
                dto = ls[i];
                return _Mapper.Map<User, Userdto>(dto); }
            }
            return null;
        }
    }
}
