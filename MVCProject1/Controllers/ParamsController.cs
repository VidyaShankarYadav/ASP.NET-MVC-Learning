using System.Web.Mvc;

namespace MVCProject1.Controllers
{
    public class ParamsController : Controller
    {
        // GET: Input
        public string Index1(int id)
        {
            return $"the value of index1 is : {id}";
        }
        public string Index2(int id=0)
        {
            return $"the value of index2 is : {id}";
        }
        public string Index3(int? id)
        {
            return $"the value of index3 is : {id}";
        }
        public string Index4(int? id,string name)
        {
            return $"the value of index3 is : {id} Name: {name}";
        }
        public string Index5(int id,string name)
        {
            return $"the value of index3 is : {id} Name: {name}";
        }
        public string Index6(string name,int id=10)
        {
            return $"the value of index6 is : {id} Name: {name}";
        }
        public string Index7(int? id,string name)
        {
            return $"the value of index3 is : {id} Name: {name}";
        }
        public string Index8(int Pid,string PName,double Price)
        {
            return $"the value of index3 is : {Pid} Name: {PName} Price: {Price}";
        }
        public string Index9()
        {
            int Pid=int.Parse(Request.QueryString["Pid"]);
            string PName = Request.QueryString["PName"];
            int Price = int.Parse(Request.QueryString["Price"]);
            return $"the value of index3 is : {Pid} Name: {PName} Price: {Price}";
        }
        public string Index10()
        {
            int Pid=int.Parse(Request["Pid"]);
            string PName = Request["PName"];
            int Price = int.Parse(Request["Price"]);
            return $"the value of index3 is : {Pid} Name: {PName} Price: {Price}";
        }
        public string Index11()
        {
            string Pwd=Request["Pwd"];
            string PName = Request["PName"];
            if (Pwd == "aman@123" && PName == "aman")
                return $"Password : {Pwd}\nName: {PName}";
            else
                return "In_valid user";
        }
    }
}