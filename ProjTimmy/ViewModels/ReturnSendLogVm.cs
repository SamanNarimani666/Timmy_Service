using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjTimmy.ViewModels
{
    public class Record
    {
        public int enrollid { get; set; }
        public string name { get; set; }
        public string time { get; set; }
        public int mode { get; set; }
        public int inout { get; set; }
        public int @event { get; set; }
    }

    public class ReturnSendLogVm
    {
        public string cmd { get; set; }
        public string sn { get; set; }
        public int count { get; set; }
        public int logindex { get; set; }
        public List<Record> record { get; set; }
    }
}
