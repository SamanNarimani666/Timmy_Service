using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjTimmy.ViewModels
{
    public class ReturnGetDeviceLockVm
    {
        public string ret { get; set; }
        public string sn { get; set; }
        public bool result { get; set; }
        public int opendelay { get; set; }
        public int doorsensor { get; set; }
        public int alarmdelay { get; set; }
        public int InputAlarm { get; set; }
        public int antpass { get; set; }
        public int interlock { get; set; }
        public int mutiopen { get; set; }
        public int tryalarm { get; set; }
        public int punchtimes { get; set; }
        public int tamper { get; set; }
        public int wgformat { get; set; }
        public int wgoutput { get; set; }
        public int cardformat { get; set; }
        public List<Dayzone> dayzone { get; set; }
        public List<Weekzone> weekzone { get; set; }
        public List<Lockgroup> lockgroup { get; set; }
        public List<Nopentime> nopentime { get; set; }
        public List<Visitortime> visitortime { get; set; }
    }

    public class Day
    {
        public string section { get; set; }
    }

    public class Dayzone
    {
        public List<Day> day { get; set; }
    }

    public class Lockgroup
    {
        public int group { get; set; }
    }

    public class Nopentime
    {
        public int day { get; set; }
    }

    
    public class Visitortime
    {
        public int day { get; set; }
    }

    public class Week
    {
        public int day { get; set; }
    }

    public class Weekzone
    {
        public List<Week> week { get; set; }
    }

}
