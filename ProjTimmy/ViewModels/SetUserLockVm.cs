using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjTimmy.ViewModels
{
    public class SetUserLockVm
    {
        public int count { get; set; }
        
        public List<SetUserLockRecordVm> record { get; set; }
    }
    public class SetUserLockRecordVm
    {
        public int weekzone { get; set; }
        public int weekzone2 { get; set; }
        public int weekzone3 { get; set; }
        public int weekzone4 { get; set; }
        public int group { get; set; }
        public string starttime { get; set; }
        public string endtime { get; set; }
    }
}
