using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjTimmy.ViewModels
{
    public class SetDeviceLockVm
    {

        public int opendelay {  get; set; } 
        public int doorsensor { get; set; }
        public int alarmdelay { get; set; }
        public int threat { get; set; }
        public int InputAlarm { get; set; }
        public int antpass { get; set; }
        public int interlock { get; set; }
        public int mutiopen { get; set; }
        public int tryalarm { get; set; }
        public int tamper  {  get; set; } 
        public int wgformat { get; set; }
        public int wgoutput { get; set; }
        public int cardoutput { get; set; }
    }
}
