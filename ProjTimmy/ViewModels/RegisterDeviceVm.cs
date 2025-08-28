using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjTimmy.ViewModels
{
    public class RegisterDeviceVm
    {
        public string cmd { get; set; }
        public string sn { get; set; }
        public Root root { get; set; }
    }
    public class Root
    {
        
            public string modelname { get; set; }
            public int usersize { get; set; }
            public int facesize { get; set; }
            public int fpsize { get; set; }
            public int cardsize { get; set; }
            public int pwdsize { get; set; }
            public int logsize { get; set; }
            public int useduser { get; set; }
            public int usedface { get; set; }
            public int usedfp { get; set; }
            public int usedcard { get; set; }
            public int usedpwd { get; set; }
            public int usedlog { get; set; }
            public int usednewlog { get; set; }
            public int usedrtlog { get; set; }
            public int netinuse { get; set; }
            public int usb4g { get; set; }
            public string fpalgo { get; set; }
            public string firmware { get; set; }
            public string time { get; set; }
            public int intercom { get; set; }
            public int floors { get; set; }
            public int charid { get; set; }
            public int useosdp { get; set; }
            public int dislanguage { get; set; }
            public string mac { get; set; }
        

    }
}
