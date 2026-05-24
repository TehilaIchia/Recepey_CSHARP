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
    public class usersController : ControllerBase
    {
        Iusers_bll _Iusers_bll;
        IUser _IUser;

        public usersController(Iusers_bll Iusers_bll)
        {
            _Iusers_bll = Iusers_bll;
        }

        [HttpGet("getall")]
        public ActionResult<List<Userdto>> get()
        {
            return Ok(_Iusers_bll.getall());
        }
        [HttpPost("add")]
        public ActionResult<bool> add(Userdto v)
        {
            return Ok(_Iusers_bll.add(v));
        }
        [HttpDelete("my dell")]
        public ActionResult<bool> dell(User User)
        {
            return Ok(_IUser.Mydell(User));
        }
        [HttpGet("get by users/{mail}/{password}")]
        public ActionResult<List<Recpydto>> get_all_usere(String mail, int password)
        {
            return Ok(_Iusers_bll.GetUserByMailAndPassword(mail,password));
        }
    }
}
