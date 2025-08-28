using ProjTimmy.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjTimmy.ViewModels
{

    public class records
    {
        public int enrollid { get; set; }
        public string admin { get; set; }
        public EnBackupNum backupnum { get; set; }
        public string name { get; set; }= string.Empty;
    }

    //public class Record<T> : Record where T : class
    //{
    //    public T record { get; set; }= null;
    //}
}
