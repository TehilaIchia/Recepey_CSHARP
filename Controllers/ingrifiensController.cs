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
    public class ingrifiensController : ControllerBase
    {
        Iingriduntce_bll _Iingriduntce_bll;
        Iingriduentce _Iingriduentce;
        public ingrifiensController(Iingriduntce_bll iingriduntce_bll)
        {
            _Iingriduntce_bll = iingriduntce_bll;
        }
        [HttpGet("getall")]
        public ActionResult<List<Ingidiendto>> get()
        {
            return Ok(_Iingriduntce_bll.getall());
        }
        [HttpPost("add")]
        public ActionResult<int> add(Ingidiendto v)
        {
          return Ok(_Iingriduntce_bll.add(v));
        }
        [HttpDelete("my dell")]
        public ActionResult<bool> dell(Ingidien IngridensRecpy)
        {
            return Ok(_Iingriduentce.Mydell(IngridensRecpy));
        }
    }
}
