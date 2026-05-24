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
    public class recpyController : ControllerBase
    {
        Irecpey_bll _Irecpey_bll;
        IRecpey _IRecpey;
         public recpyController(Irecpey_bll irecpey_bll)
        {
            _Irecpey_bll = irecpey_bll;
        }

        [HttpGet("getall")]

        public ActionResult<List<Recpydto>> get()
        {
            return Ok(_Irecpey_bll.getall());
        }
        [HttpPost("add")]
        public ActionResult<int> add(Recpydto a)
        {
            return Ok(_Irecpey_bll.add(a));
        }
        [HttpDelete("my dell")]
        public ActionResult<bool> dell(Recpy Recpy)
        {
            return Ok(_IRecpey.Mydell(Recpy));
        }
        [HttpGet("get by users/{id}")]
        public ActionResult<List<Recpydto>> getallusere(int id)
        {
            return Ok(_Irecpey_bll.Get_by_userCode(id));
        }

    }
}
