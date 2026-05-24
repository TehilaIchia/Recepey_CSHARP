using DAL.Interface;
using DAL.models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.function
{
    public class ingredients_dal : Iingriduentce
    {
        static TEHILAֹAZANIRECPYContext _TEHILAֹAZANIRECPYContext = new TEHILAֹAZANIRECPYContext();
       // TEHILAֹAZANIRECPYContext _TEHILAֹAZANIRECPYContext;
        public ingredients_dal(TEHILAֹAZANIRECPYContext TEHILAֹAZANIRECPYContext)
        {
            _TEHILAֹAZANIRECPYContext = TEHILAֹAZANIRECPYContext;
        }

        public List<Ingidien> GetAll()
        {
            return _TEHILAֹAZANIRECPYContext.Ingidiens.ToList();
        }

        public int Myadd(Ingidien ingidien)
        {
            try
            {
                _TEHILAֹAZANIRECPYContext.Ingidiens.Add(ingidien);
                _TEHILAֹAZANIRECPYContext.SaveChanges();
                //החזרת הקוד האוטומטי שנוסף
                return ingidien.Id;
            }
            catch
            {
                return -1;
            }
        }

        public bool Mydell(Ingidien ingidien)
        {
            try
            {
                _TEHILAֹAZANIRECPYContext.Ingidiens.Remove(ingidien);
                _TEHILAֹAZANIRECPYContext.SaveChanges();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public bool Myupdate(Ingidien ingidien)
        {
            try
            {
                _TEHILAֹAZANIRECPYContext.Ingidiens.Update(ingidien);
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
