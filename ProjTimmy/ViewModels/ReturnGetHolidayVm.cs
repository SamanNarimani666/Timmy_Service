using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjTimmy.ViewModels
{
    public class Holiday
    {
        public string name { get; set; }
        public string startday { get; set; }
        public string endday { get; set; }
        public int shift { get; set; }
        public int dayzone { get; set; }
    }

    public class ReturnGetHolidayVm
    {
        public string ret { get; set; }
        public string sn { get; set; }
        public bool result { get; set; }
        public List<Holiday> holidays { get; set; }
    }

}
