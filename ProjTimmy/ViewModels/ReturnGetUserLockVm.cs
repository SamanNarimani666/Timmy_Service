using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjTimmy.ViewModels
{
    public class ReturnGetUserLockVm
    {
        public string ret { get; set; }
        public int enrollid { get; set; }
        public string sn { get; set; }
        public bool result { get; set; }
        public int reason { get; set; }
        public string msg { get; set; }
    }
}
