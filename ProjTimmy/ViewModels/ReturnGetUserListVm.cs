using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjTimmy.ViewModels
{
    public class ReturnGetUserListVm
    {
        public string ret { get; set; }
        public string sn { get; set; }
        public bool result { get; set; }
        public int count { get; set; }
        public int from { get; set; }
        public int to { get; set; }
        public List<records> record { get; set; }

    }
    


}
