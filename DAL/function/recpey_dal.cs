using DAL.Interface;
using DAL.models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.func
{
    public class recpey_dal : IRecpey
    {

        TEHILAֹAZANIRECPYContext _TEHILAֹAZANIRECPYContext;
        public recpey_dal(TEHILAֹAZANIRECPYContext TEHILAֹAZANIRECPYContext)
        {
            _TEHILAֹAZANIRECPYContext = TEHILAֹAZANIRECPYContext;
        }

    
        public List<Recpy> GetAll()
        {
            return _TEHILAֹAZANIRECPYContext.Recpies.Include(x=>x.CodeNavigation).ToList();

        }

        public bool Myadd(Recpy Recpy)
        {
            try
            {
                _TEHILAֹAZANIRECPYContext.Add(Recpy);
                _TEHILAֹAZANIRECPYContext.SaveChanges();
                return true;
            }
            catch
            {
                return false;
            }
        }

        

        public bool Mydell(Recpy Recpy)
        {
            try
            {
                _TEHILAֹAZANIRECPYContext.Recpies.Remove(Recpy);
                _TEHILAֹAZANIRECPYContext.SaveChanges();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public bool Myupdate(Recpy Recpy)
        {
            try
            {
                _TEHILAֹAZANIRECPYContext.Recpies.Update(Recpy);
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
