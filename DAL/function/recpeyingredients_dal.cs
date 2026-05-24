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
    public class recpeyingredients_dal: IngrientRecepies
    {

        TEHILAֹAZANIRECPYContext _TEHILAֹAZANIRECPYContext;
        public recpeyingredients_dal(TEHILAֹAZANIRECPYContext TEHILAֹAZANIRECPYContext)
        {
            _TEHILAֹAZANIRECPYContext = TEHILAֹAZANIRECPYContext;
        }

      

        public List<IngridensRecpy> GetAll()
        {
           return _TEHILAֹAZANIRECPYContext.IngridensRecpies.Include(k=>k.CodeIngrdiensNavigation).ToList();

        }

        public int Myadd(IngridensRecpy IngridensRecpy)
        {
            try
            {
                _TEHILAֹAZANIRECPYContext.IngridensRecpies.Add(IngridensRecpy);
                _TEHILAֹAZANIRECPYContext.SaveChanges();
                return IngridensRecpy.CodeIngridensRespy;
            }
            catch
            {
                return -1;
            }
        }

        public bool Mydell(IngridensRecpy IngridensRecpy)
        {
            try
            {
                _TEHILAֹAZANIRECPYContext.IngridensRecpies.Remove(IngridensRecpy);
                _TEHILAֹAZANIRECPYContext.SaveChanges();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public bool Myupdate(IngridensRecpy IngridensRecpy)
        {
            try
            {
                _TEHILAֹAZANIRECPYContext.IngridensRecpies.Update(IngridensRecpy);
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
