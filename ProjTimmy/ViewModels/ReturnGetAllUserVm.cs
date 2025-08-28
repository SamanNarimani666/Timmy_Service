using ProjTimmy.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjTimmy.ViewModels
{
    public class ReturnGetAllUserVm
    {
        public string ret { get; set; }
        public string sn { get; set; }
        public bool result { get; set; }
        public int count { get; set; }
        public int index { get; set; }
        public int enrollid { get; set; }
        public EnBackupNum backupnum { get; set; }
        public int admin { get; set; }
        public string record { get; set; }
    }
}
