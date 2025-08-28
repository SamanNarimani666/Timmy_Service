using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjTimmy.ViewModels
{
    public class ReturnGetAllLogVm
    {
        public string ret { get; set; }
        public string sn { get; set; }
        public bool result { get; set; }
        public List<ReturnGetAllLogRecordVm> record { get; set; }
        public string reason { get; set; }
        public int count { get; set; }
        public int from { get; set; }
        public int to { get; set; }
        public string msg { get; set; }
    }
    public class ReturnGetAllLogRecordVm
    {
        public int enrollid { get; set; }
        public string name { get; set; }
        public string time { get; set; }
        public int mode { get; set; }
        public int inout { get; set; }
        public int @event { get; set; }
    }
}
