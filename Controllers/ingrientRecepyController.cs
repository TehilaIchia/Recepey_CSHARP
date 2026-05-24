using BLL.interfaces;
using DAL.Interface;
using DAL.models;
using DTO.repository;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Recepey.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ingrientRecepyController : ControllerBase
    {
        IngrientRecpies_bll _IngrientRecpies_bll;
        IngrientRecepies _IngrientRecepies;
         public ingrientRecepyController(IngrientRecpies_bll IngrientRecpies_bll)
        {
            _IngrientRecpies_bll = IngrientRecpies_bll;   
        }  
        [HttpGet("mygetall")]
        public ActionResult<List<IngridensRecpydto>> get()
        {
            return Ok(_IngrientRecpies_bll.getall());
        }
        [HttpPost("add")]
        public ActionResult<bool> add(IngridensRecpydto v)
        {
            return Ok(_IngrientRecpies_bll.add(v));
        }
        //[HttpDelete("my dell")]
        //public ActionResult<bool> dell(IngridensRecpy IngridensRecpy)
        //{
        //    return Ok(_IngrientRecepies.Mydell(IngridensRecpy));
        //}
        [HttpGet("getbyidrecipy/{id}")]
        public ActionResult<List<IngridensRecpydto>> get(int id)
        {
            return Ok(_IngrientRecpies_bll.Get_by_idRecly(id));
        }
        [HttpPost("addRechivim")]
        public ActionResult<bool> add(List<IngridensRecpydto> lr)
        {
            return Ok(_IngrientRecpies_bll.addIngridiensToRecepy(lr));
        }
    }
}
