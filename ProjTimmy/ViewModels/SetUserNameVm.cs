using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjTimmy.ViewModels
{
    public class SetUserNameVm
    {
        public int Count { get; set; }
        public List<SetUserNameRecordVm> record { get; set; }
    }
    public class SetUserNameRecordVm
    {
        public int EnrollId { get; set; }
        public string Name { get; set; }
    }
}
