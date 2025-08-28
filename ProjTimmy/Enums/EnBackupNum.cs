using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Schema;

namespace ProjTimmy.Enums
{
    public enum EnBackupNum
    {
        [Description("انگشت کوچک دست چپ")]
        LeftLittleFinger = 0,
        [Description("انگشت حلقه دست چپ")]
        LeftRingFinger = 1,
        [Description("انگشت وسط دست چپ")]
        LeftMiddleFinger = 2,
        [Description("انگشت اشاره دست چپ")]
        LeftPointFinger = 3,
        [Description("انگشت شست دست چپ")]
        LeftThumb = 4,
        [Description("انگشت کوچک دست راست")]
        RightLittleFinger = 5,
        [Description("انگشت حلقه دست راست")]
        RightRingFinger = 6,
        [Description("انگشت وسط دست راست")]
        RightMiddleFinger = 7,
        [Description("انگشت اشاره دست راست")]
        RightPointFinger = 8,
        [Description("انگشت شست دست راست")]
        RightThumb = 9,
        /// <summary>
        /// بزرگتر مساوی با 20 و کوچکتر از 28
        /// </summary>
        Face=20,
        Password=10,
        Card=11,
        /// <summary>
        /// AiFace
        /// </summary>
        [Description("عکس")]
        Photo =50


    }
}
