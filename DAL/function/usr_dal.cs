using DAL.Interface;
using DAL.models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.func
{
    public class usr_dal: IUser
    {
        TEHILAֹAZANIRECPYContext _TEHILAֹAZANIRECPYContext;
        public usr_dal(TEHILAֹAZANIRECPYContext TEHILAֹAZANIRECPYContext)
        {
            _TEHILAֹAZANIRECPYContext = TEHILAֹAZANIRECPYContext;
        }


        public List<User> GetAll()
        {
            return _TEHILAֹAZANIRECPYContext.Users.ToList();   
        }

        public int Myadd(User User)
        {
            try
            {
                _TEHILAֹAZANIRECPYContext.Users.Add(User);
                _TEHILAֹAZANIRECPYContext.SaveChanges();
                return User.Code;
            }
            catch
            {
                return -1;  
            }
        }

        public bool Mydell(User User)
        {
           
            try
            {
               _TEHILAֹAZANIRECPYContext.Users.Remove(User);
                _TEHILAֹAZANIRECPYContext.SaveChanges();
                return true;
            }
            catch
            {
                return false;
            }
            
        }

        public bool Myupdate(User User)
        {
            try
            {
                _TEHILAֹAZANIRECPYContext.Users.Update(User);
                _TEHILAֹAZANIRECPYContext.SaveChanges();
                return true;
            }
            catch
            {
                return false;
            }

        }
    }
}
