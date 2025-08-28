using CloudDemo;
using Nancy.Json;
using Newtonsoft.Json;
using ProjTimmy.Enums;
using ProjTimmy.ViewModels;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace ProjTimmy
{
    public class Services
    {
        
        //public Services()
        //{
        //    WebSocketLoader.g_now_sn = SerialNumbers;
        //    //WebSocketLoader.MessageForShowInDevice = MessageForShowInDevice;
        //    //messageForShowInDevice = MessageForShowInDevice;

        //    //{
        //    //    strings
        //    //    //"AYRG18061463"
        //    //    //,"ZXQK02016213","ZXRD17017502"
        //    //};
        //}
        //public static string serialNumber;
        public static string messageForShowInDevice { get; set; }
        public static string path { get; set; } = @"c:\EnrollPhoto";
        public static string pathLog { get; set; }
        public static bool flagForSendLog { get; set; } = false;
        public string ConnectOrNotMessage { get; set; } = string.Empty;

        public  Action<ReturnGetUserInfoVm> ReturnGetUserInfo { get; set; }
        // public  Action<ReturnAddUserVm> ReturnAddUser { get; set; }
        public  Action<ReturnSendUserVm> ReturnSendUser { get; set; }
        public  Action<RegisterDeviceVm> RegisterDevice { get; set; }
        public static Action<byte[]> ReturnGetUserInfoForpic { get; set; }
        public Action<ReturnGetAllUserVm> ReturnGetAllUser { get; set; }
        public Action<ReturnGetUserListVm> ReturnGetUserList { get; set; }
        public Action<ReturnGetUserNameVm> ReturnGetUserName { get; set; }
        public Action<ReturnGetNewLogVm> ReturnGetNewLog { get; set; }
        public Action<ReturnGetAllLogVm> ReturnGetAllLog { get; set; }
        public Action<ResultVm> Result { get; set; }
        public Action<ReturnGetDeviceInfoVm> ReturnGetDeviceInfo { get; set; }
        public Action<ReturnGetDeviceLockVm> ReturnGetDeviceLock { get; set; }
        public Action<ReturnGetUserLockVm> ReturnGetUserLock { get; set; }
        public Action<ReturnGetHolidayVm> ReturnGetHoliday { get; set; }
        public Func<ReturnSendLogVm, ResponseObjectVm> ReturnSendLog { get; set; }


        public List<string> messages = new List<string>();
        //List<ReturnGetUserInfoVm> UserInfos = new List<ReturnGetUserInfoVm>();
        ReturnGetUserInfoVm returnGetUserInfoVm = new ReturnGetUserInfoVm();
        ReturnAddUserVm returnAddUserVm = new ReturnAddUserVm();
        ReturnSendUserVm returnSendUserVm = new ReturnSendUserVm();
        ReturnGetAllUserVm returnGetAllUserVm = new ReturnGetAllUserVm();
        RegisterDeviceVm registerDeviceVm = new RegisterDeviceVm();

        ReturnGetUserNameVm returnGetUserNameVm = new ReturnGetUserNameVm();
        ReturnGetNewLogVm returnGetNewLogVm = new ReturnGetNewLogVm();
        ReturnGetAllLogVm returnGetAllLogVm = new ReturnGetAllLogVm();
        ResultVm resultVm = new ResultVm();
        ReturnGetDeviceInfoVm returnGetDeviceInfoVm = new ReturnGetDeviceInfoVm();
        ReturnGetDeviceLockVm returnGetDeviceLockVm = new ReturnGetDeviceLockVm();
        ReturnGetUserLockVm returnGetUserLockVm = new ReturnGetUserLockVm();
        ReturnGetHolidayVm returnGetHolidayVm = new ReturnGetHolidayVm();
        ReturnSendLogVm returnSendLogVm = new ReturnSendLogVm();
        public string SN { get; set; }
        public int EnrollId { get; set; }
        public int BackUpNumber { get; set; }
        public async Task<List<string>> Connect()
        {
            string[] strings = null;
            //var thread = new Thread(new ThreadStart(() => CustomProg.Run(strings)));
            //thread.Start();

            //Thread myThread = new Thread(() =>
            //{
            //    CustomProg.Run(strings);
            //});
            //myThread.Start();

            ThreadPool.QueueUserWorkItem(state =>
            {
                CustomProg.Run(strings);
            });

            //Task.Run(() =>
            //{
            //    CustomProg.Run(strings);
            //});


            //CustomProg.Run(strings);

            //this.Invoke((MethodInvoker)delegate
            //{
            //    // کد مرتبط با UI
            //});


            //var worker = new BackgroundWorker();
            //worker.DoWork += (sender, e) =>
            //{
            //    CustomProg.Run(strings);
            //};
            //worker.RunWorkerAsync();
            if (!string.IsNullOrEmpty(Programes.ConnectOrNotMessage))
            {
                ConnectOrNotMessage = Programes.ConnectOrNotMessage;
            }

            await Task.Delay(120);
            WebSocketLoader.DisplayUser = delegate (string s) { Form1_DisplayMessage(s); };

            return messages;
        }
        public void GetUserList(string serialNumber)
        {
            WebSocketLoader.getuserlist(serialNumber);
            WebSocketLoader.DisplayUser = delegate (string s) { Form1_DisplayMessage(s); };
        }
        public List<string> GetDeviceList()
        {
            var t= WebSocketLoader._registeredDevices;
            return t.Values.ToList(); 
        }
        public void GetAllUsers(string serialNumber)
        {
            WebSocketLoader.getallusers(serialNumber);
            WebSocketLoader.DisplayUser = delegate (string s) { Form1_DisplayMessage(s); };

            //return allUserVm;
        }
        public void GetUserInfo(string serialNumber, int enrollNumber, EnBackupNum enBackupNum)
        {

            WebSocketLoader.getuserinfo(serialNumber, enrollNumber, enBackupNum);
            WebSocketLoader.DisplayUser = delegate (string s) { Form1_DisplayMessage(s); };

            //return userVm;
        }
        /// <summary>
        /// کامل نیست
        /// </summary>
        /// <param name = "sn" ></ param >
        /// < param name="enrollId"></param>
        /// <param name = "userName" ></ param >
        /// < param name="backUpNumber"></param>
        /// <param name = "admin" ></ param >
        /// < param name="cardData"></param>
        /// <param name = "fpData" ></ param >
        public void SetUserInfo(string serialNumber, int enrollid, string username, int backupnum, int admin, double? carddata, string? fpdata)
        {

            WebSocketLoader.setuserinfo(serialNumber,enrollid,username,backupnum,admin,carddata,fpdata);
            WebSocketLoader.DisplayUser = delegate (string s) { Form1_DisplayMessage(s); };

            //return userVm;
        }
        public void DeleteUser(string serialNumber, int enrollNumber, EnBackupNum enBackupNum)
        {

            WebSocketLoader.deleteuser(serialNumber, enrollNumber, enBackupNum);
            WebSocketLoader.DisplayUser = delegate (string s) { Form1_DisplayMessage(s); };

            //return userVm;
        }
        public void CleanUser(string serialNumber)
        {
            WebSocketLoader.cleanuser(serialNumber);
            WebSocketLoader.DisplayUser = delegate (string s) { Form1_DisplayMessage(s); };

            //return userVm;
        }
        public async void AddUser(string serialNumber,int enrollid,int backupnum, int admin,string username)
        {
            WebSocketLoader.adduser(serialNumber, enrollid,backupnum,admin,username);

 
            WebSocketLoader.DisplayUser = delegate (string s) { Form1_DisplayMessage(s); };

            //return userVm;
        }
        public void SetUserName(string serialNumber, SetUserNameVm setUserNameVm)
        {
            if (setUserNameVm.Count > 50)
                throw new Exception("حداکثر تعداد کاربران 50 نفر است");

            WebSocketLoader.setusername(serialNumber, setUserNameVm);
            WebSocketLoader.DisplayUser = delegate (string s) { Form1_DisplayMessage(s); };

            //return userVm;
        }
        public void EnableUser(string serialNumber, int enrollId, bool enFlag)
        {

            WebSocketLoader.enableuser(serialNumber, enrollId, enFlag);
            WebSocketLoader.DisplayUser = delegate (string s) { Form1_DisplayMessage(s); };

            //return userVm;
        }
        public void GetUserName(string serialNumber, int enrollId)
        {

            WebSocketLoader.getusername(serialNumber, enrollId);
            WebSocketLoader.DisplayUser = delegate (string s) { Form1_DisplayMessage(s); };

            //return userVm;
        }
        public void GetNewLog(string serialNumber)
        {

            WebSocketLoader.getnewlog(serialNumber);
            WebSocketLoader.DisplayUser = delegate (string s) { Form1_DisplayMessage(s); };

            //return userVm;
        }
        public void GetAllLog(string serialNumber, SetGetAllLogVm setGetAllLogVm)
        {

            WebSocketLoader.getalllog(serialNumber, setGetAllLogVm);
            WebSocketLoader.DisplayUser = delegate (string s) { Form1_DisplayMessage(s); };

            //return userVm;
        }
        public void CleanLog(string serialNumber)
        {

            WebSocketLoader.cleanlog(serialNumber);
            WebSocketLoader.DisplayUser = delegate (string s) { Form1_DisplayMessage(s); };

            //return userVm;
        }
        public void InitialSystem(string serialNumber)
        {

            WebSocketLoader.initsys(serialNumber);
            WebSocketLoader.DisplayUser = delegate (string s) { Form1_DisplayMessage(s); };

            //return userVm;
        }
        public void CleanAdmin(string serialNumber)
        {

            WebSocketLoader.cleanadmin(serialNumber);
            WebSocketLoader.DisplayUser = delegate (string s) { Form1_DisplayMessage(s); };

            //return userVm;
        }
        public void SetDeviceInfo(string serialNumber)
        {

            WebSocketLoader.setdevinfo(serialNumber);
            WebSocketLoader.DisplayUser = delegate (string s) { Form1_DisplayMessage(s); };

            //return userVm;
        }
        public void GetDeviceInfo(string serialNumber)
        {

            WebSocketLoader.getdevinfo(serialNumber);
            WebSocketLoader.DisplayUser = delegate (string s) { Form1_DisplayMessage(s); };

            //return userVm;
        }
        public void OpenDoor(string serialNumber)
        {

            WebSocketLoader.opendoor(serialNumber);
            WebSocketLoader.DisplayUser = delegate (string s) { Form1_DisplayMessage(s); };

            //return userVm;
        }
        public void SetDeviceLock(string serialNumber, SetDeviceLockVm setDeviceLockVm)
        {

            WebSocketLoader.setdevlock(serialNumber, setDeviceLockVm);
            WebSocketLoader.DisplayUser = delegate (string s) { Form1_DisplayMessage(s); };

            //return userVm;
        }
        public void GetDeviceLock(string serialNumber)
        {

            WebSocketLoader.getdevlock(serialNumber);
            WebSocketLoader.DisplayUser = delegate (string s) { Form1_DisplayMessage(s); };

            //return userVm;
        }
        public void GetUserLock(string serialNumber, int enrollId)
        {

            WebSocketLoader.getuserlock(serialNumber, enrollId);
            WebSocketLoader.DisplayUser = delegate (string s) { Form1_DisplayMessage(s); };

            //return userVm;
        }
        public void SetUserLock(string serialNumber, SetUserLockVm setUserLockVm)
        {

            WebSocketLoader.setuserlock(serialNumber, setUserLockVm);
            WebSocketLoader.DisplayUser = delegate (string s) { Form1_DisplayMessage(s); };

            //return userVm;
        }
        public void DeleteUserLock(string serialNumber, int enrollId)
        {

            WebSocketLoader.deleteuserlock(serialNumber, enrollId);
            WebSocketLoader.DisplayUser = delegate (string s) { Form1_DisplayMessage(s); };

            //return userVm;
        }
        public void CleanUserLock(string serialNumber)
        {

            WebSocketLoader.cleanuserlock(serialNumber);
            WebSocketLoader.DisplayUser = delegate (string s) { Form1_DisplayMessage(s); };

            //return userVm;
        }
        public void reboot(string serialNumber)
        {

            WebSocketLoader.reboot(serialNumber);
            WebSocketLoader.DisplayUser = delegate (string s) { Form1_DisplayMessage(s); };

            //return userVm;
        }
        public void SyncTime(string serialNumber)
        {

            WebSocketLoader.settime(serialNumber);
            WebSocketLoader.DisplayUser = delegate (string s) { Form1_DisplayMessage(s); };

            //return userVm;
        }
        public void DisableDevice(string serialNumber)
        {

            WebSocketLoader.disabledevice(serialNumber);
            WebSocketLoader.DisplayUser = delegate (string s) { Form1_DisplayMessage(s); };

            //return userVm;
        }
        public void EnableDevice(string serialNumber)
        {

            WebSocketLoader.enabledevice(serialNumber);
            WebSocketLoader.DisplayUser = delegate (string s) { Form1_DisplayMessage(s); };

            //return userVm;
        }
        public void GetHoliday(string serialNumber, int holidayIndex)
        {

            WebSocketLoader.getholiday(serialNumber, holidayIndex);
            WebSocketLoader.DisplayUser = delegate (string s) { Form1_DisplayMessage(s); };

            //return userVm;
        }
        public void SetHoliday(string serialNumber, int holidayindex, bool stn, int accessidcount, int[] accessidbuf)
        {

            WebSocketLoader.setholiday(serialNumber, holidayindex, stn, accessidcount, accessidbuf);
            WebSocketLoader.DisplayUser = delegate (string s) { Form1_DisplayMessage(s); };

            //return userVm;
        }
        public void DeleteHoliday(string serialNumber, int holidayindex)
        {

            WebSocketLoader.deleteholiday(serialNumber, holidayindex);
            WebSocketLoader.DisplayUser = delegate (string s) { Form1_DisplayMessage(s); };

            //return userVm;
        }
        public void CleanHoliday(string serialNumber)
        {

            WebSocketLoader.cleanholiday(serialNumber);
            WebSocketLoader.DisplayUser = delegate (string s) { Form1_DisplayMessage(s); };

            //return userVm;
        }
        public void SetUserProfile(string serialNumber, int enrollid, string userprofile)
        {

            WebSocketLoader.setuserprofile(serialNumber, enrollid, userprofile);
            WebSocketLoader.DisplayUser = delegate (string s) { Form1_DisplayMessage(s); };

            //return userVm;
        }
        public void GetUserProfile(string serialNumber, int enrollid)
        {

            WebSocketLoader.getuserprofile(serialNumber, enrollid);
            WebSocketLoader.DisplayUser = delegate (string s) { Form1_DisplayMessage(s); };

            //return userVm;
        }
        public void Getuserinfo(string serialNumber, int enrollid, EnBackupNum enBackupNum)
        {

            WebSocketLoader.getuserinfo(serialNumber, enrollid, enBackupNum);
            WebSocketLoader.DisplayUser = delegate (string s) { Form1_DisplayMessage(s); };

            //return userVm;
        }

        private dynamic Form1_DisplayMessage(string message)
        {
            //messages.Add(message);

            if (message.Contains("reg")&& message.Contains("modelname"))
            {

                registerDeviceVm = JsonConvert.DeserializeObject<RegisterDeviceVm>(message);

                //File.AppendAllText(@"D:\ZamanPardaz\soft\hamid\cloud sdk v2.2-1\CloudDemo\bin\Debug\GetAllUsers.txt", message);
                if (RegisterDevice != null)
                {
                    RegisterDevice.Invoke(registerDeviceVm);
                }
                return registerDeviceVm;
            }


            if (message.Contains("getuserlist"))
            {

                JavaScriptSerializer jss = new JavaScriptSerializer();
                ReturnGetUserListVm getuserlist = jss.Deserialize<ReturnGetUserListVm>(message);

                //File.AppendAllText(@"D:\ZamanPardaz\soft\hamid\cloud sdk v2.2-1\CloudDemo\bin\Debug\getuserlist.txt", message);

                if (ReturnGetUserList != null)
                {
                    ReturnGetUserList.Invoke(getuserlist);
                }
                return getuserlist;
            }
            if (message.Contains("setusername"))
            {

                resultVm = JsonConvert.DeserializeObject<ResultVm>(message);

                //File.AppendAllText(@"D:\ZamanPardaz\soft\hamid\cloud sdk v2.2-1\CloudDemo\bin\Debug\GetAllUsers.txt", message);
                if (Result != null)
                {
                    Result.Invoke(resultVm);
                }
                return resultVm;
            }

            if (message.Contains("getallusers"))
            {

                returnGetAllUserVm = JsonConvert.DeserializeObject<ReturnGetAllUserVm>(message);

                //File.AppendAllText(@"D:\ZamanPardaz\soft\hamid\cloud sdk v2.2-1\CloudDemo\bin\Debug\GetAllUsers.txt", message);
                if (ReturnGetAllUser != null)
                {
                    ReturnGetAllUser.Invoke(returnGetAllUserVm);
                }
                return returnGetAllUserVm;
            }

            //////////////////////////////////////////////////////////////
            ///////
            //if (message.Contains("adduser"))
            //{
            //    returnAddUserVm = JsonConvert.DeserializeObject<ReturnAddUserVm>(message);

            //    //File.WriteAllLines(@"D:\ZamanPardaz\soft\hamid\cloud sdk v2.2-1\CloudDemo\bin\Debug\userInfo.txt", new[] { message });
            //    if (ReturnAddUser != null)
            //    {
            //        ReturnAddUser.Invoke(returnAddUserVm);
            //    }
                
            //    return returnAddUserVm;
            //}
            if (message.Contains("senduser"))
            {
                //string path = @"c:\EnrollPhoto";
                if (!Directory.Exists(path))
                {

                    Directory.CreateDirectory(path);
                }
                pathLog = @"c:\EnrollPhoto\log";
                if (!Directory.Exists(pathLog))
                {

                    Directory.CreateDirectory(pathLog);
                }
                returnSendUserVm = JsonConvert.DeserializeObject<ReturnSendUserVm>(message);

                //File.WriteAllLines(@"D:\ZamanPardaz\soft\hamid\cloud sdk v2.2-1\CloudDemo\bin\Debug\userInfo.txt", new[] { message });
                if (ReturnSendUser != null)
                {
                    ReturnSendUser.Invoke(returnSendUserVm);
                }

                return returnSendUserVm;
            }
            //////////////////////
            if (message.Contains("getuserinfo"))
            {
                returnGetUserInfoVm = JsonConvert.DeserializeObject<ReturnGetUserInfoVm>(message);

                //File.WriteAllLines(@"D:\ZamanPardaz\soft\hamid\cloud sdk v2.2-1\CloudDemo\bin\Debug\userInfo.txt", new[] { message });
                if (ReturnGetUserInfo != null)
                {
                    ReturnGetUserInfo.Invoke(returnGetUserInfoVm);
                }
                //if (ReturnGetUserInfoForpic != null)
                //{
                //    ReturnGetUserInfoForpic.Invoke(Encoding.ASCII.GetBytes(returnGetUserInfoVm.record));
                //}
                return returnGetUserInfoVm;
            }
            if (message.Contains("devinfo") && message.Contains("sn") && message.Contains("dislanguage"))
            {
                RootVm rootVm = new RootVm();
                JavaScriptSerializer jss = new JavaScriptSerializer();
                returnGetDeviceInfoVm = jss.Deserialize<ReturnGetDeviceInfoVm>(message);

                //File.WriteAllLines(@"D:\ZamanPardaz\soft\Timmy\push\cloud sdk v2.2-1\CloudDemo\bin\Debug\ss-reg.txt", new[] { message });
                if (ReturnGetDeviceInfo != null)
                {
                    ReturnGetDeviceInfo.Invoke(returnGetDeviceInfoVm);
                }
                return returnGetDeviceInfoVm;
            }
            if (message.Contains("getusername"))
            {
                JavaScriptSerializer jss = new JavaScriptSerializer();
                returnGetUserNameVm = jss.Deserialize<ReturnGetUserNameVm>(message);

                //File.WriteAllLines(@"D:\ZamanPardaz\soft\Timmy\push\cloud sdk v2.2-1\CloudDemo\bin\Debug\ss-reg.txt", new[] { message });
                if (ReturnGetUserName != null)
                {
                    ReturnGetUserName.Invoke(returnGetUserNameVm);
                }
                return returnGetUserNameVm;
            }
            if (message.Contains("getnewlog"))
            {
                JavaScriptSerializer jss = new JavaScriptSerializer();
                returnGetNewLogVm = jss.Deserialize<ReturnGetNewLogVm>(message);

                //File.WriteAllText(@"D:\ZamanPardaz\soft\hamid\cloud sdk v2.2-1\CloudDemo\bin\Debug\getnewlog.txt", message);

                if (ReturnGetNewLog != null)
                {
                    ReturnGetNewLog.Invoke(returnGetNewLogVm);
                }
                return returnGetNewLogVm;
            }
            if (message.Contains("getalllog"))
            {
                JavaScriptSerializer jss = new JavaScriptSerializer();
                returnGetAllLogVm = jss.Deserialize<ReturnGetAllLogVm>(message);

                //File.WriteAllLines(@"D:\ZamanPardaz\soft\Timmy\push\cloud sdk v2.2-1\CloudDemo\bin\Debug\ss-reg.txt", new[] { message });
                if (ReturnGetAllLog != null)
                {
                    ReturnGetAllLog.Invoke(returnGetAllLogVm);
                }
                return returnGetAllLogVm;
            }
            if (message.Contains("cleanlog"))
            {
                JavaScriptSerializer jss = new JavaScriptSerializer();
                resultVm = jss.Deserialize<ResultVm>(message);

                //File.WriteAllLines(@"D:\ZamanPardaz\soft\Timmy\push\cloud sdk v2.2-1\CloudDemo\bin\Debug\ss-reg.txt", new[] { message });
                if (Result != null)
                {
                    Result.Invoke(resultVm);
                }
                return resultVm;
            }
            if (message.Contains("initsys"))
            {
                JavaScriptSerializer jss = new JavaScriptSerializer();
                resultVm = jss.Deserialize<ResultVm>(message);

                //File.WriteAllLines(@"D:\ZamanPardaz\soft\Timmy\push\cloud sdk v2.2-1\CloudDemo\bin\Debug\ss-reg.txt", new[] { message });
                if (Result != null)
                {
                    Result.Invoke(resultVm);
                }
                return resultVm;
            }
            if (message.Contains("cleanadmin"))
            {
                JavaScriptSerializer jss = new JavaScriptSerializer();
                resultVm = jss.Deserialize<ResultVm>(message);

                //File.WriteAllLines(@"D:\ZamanPardaz\soft\Timmy\push\cloud sdk v2.2-1\CloudDemo\bin\Debug\ss-reg.txt", new[] { message });
                if (Result != null)
                {
                    Result.Invoke(resultVm);
                }
                return resultVm;
            }
            if (message.Contains("setdevinfo"))
            {
                JavaScriptSerializer jss = new JavaScriptSerializer();
                resultVm = jss.Deserialize<ResultVm>(message);

                //File.WriteAllLines(@"D:\ZamanPardaz\soft\Timmy\push\cloud sdk v2.2-1\CloudDemo\bin\Debug\ss-reg.txt", new[] { message });
                if (Result != null)
                {
                    Result.Invoke(resultVm);
                }
                return resultVm;
            }
            if (message.Contains("getdevinfo"))
            {
                JavaScriptSerializer jss = new JavaScriptSerializer();
                returnGetDeviceInfoVm = jss.Deserialize<ReturnGetDeviceInfoVm>(message);

                //File.WriteAllLines(@"D:\ZamanPardaz\soft\Timmy\push\cloud sdk v2.2-1\CloudDemo\bin\Debug\ss-reg.txt", new[] { message });
                if (ReturnGetDeviceInfo != null)
                {
                    ReturnGetDeviceInfo.Invoke(returnGetDeviceInfoVm);
                }
                return returnGetDeviceInfoVm;
            }
            if (message.Contains("opendoor"))
            {
                JavaScriptSerializer jss = new JavaScriptSerializer();
                resultVm = jss.Deserialize<ResultVm>(message);

                //File.WriteAllLines(@"D:\ZamanPardaz\soft\Timmy\push\cloud sdk v2.2-1\CloudDemo\bin\Debug\ss-reg.txt", new[] { message });
                if (Result != null)
                {
                    Result.Invoke(resultVm);
                }
                return resultVm;
            }
            if (message.Contains("setdevlock"))
            {
                JavaScriptSerializer jss = new JavaScriptSerializer();
                resultVm = jss.Deserialize<ResultVm>(message);

                //File.WriteAllLines(@"D:\ZamanPardaz\soft\Timmy\push\cloud sdk v2.2-1\CloudDemo\bin\Debug\ss-reg.txt", new[] { message });
                if (Result != null)
                {
                    Result.Invoke(resultVm);
                }
                return resultVm;
            }
            if (message.Contains("getdevlock"))
            {
                JavaScriptSerializer jss = new JavaScriptSerializer();
                returnGetDeviceLockVm = jss.Deserialize<ReturnGetDeviceLockVm>(message);

                //File.WriteAllLines(@"D:\ZamanPardaz\soft\Timmy\push\cloud sdk v2.2-1\CloudDemo\bin\Debug\ss-reg.txt", new[] { message });
                if (ReturnGetDeviceLock != null)
                {
                    ReturnGetDeviceLock.Invoke(returnGetDeviceLockVm);
                }
                return returnGetDeviceLockVm;
            }
            if (message.Contains("getuserlock"))
            {
                JavaScriptSerializer jss = new JavaScriptSerializer();
                returnGetUserLockVm = jss.Deserialize<ReturnGetUserLockVm>(message);

                //File.WriteAllLines(@"D:\ZamanPardaz\soft\Timmy\push\cloud sdk v2.2-1\CloudDemo\bin\Debug\ss-reg.txt", new[] { message });
                if (ReturnGetUserLock != null)
                {
                    ReturnGetUserLock.Invoke(returnGetUserLockVm);
                }
                return returnGetUserLockVm;
            }
            if (message.Contains("setuserlock"))
            {
                JavaScriptSerializer jss = new JavaScriptSerializer();
                resultVm = jss.Deserialize<ResultVm>(message);

                //File.WriteAllLines(@"D:\ZamanPardaz\soft\Timmy\push\cloud sdk v2.2-1\CloudDemo\bin\Debug\ss-reg.txt", new[] { message });
                if (Result != null)
                {
                    Result.Invoke(resultVm);
                }
                return resultVm;
            }
            if (message.Contains("deleteuserlock"))
            {
                JavaScriptSerializer jss = new JavaScriptSerializer();
                resultVm = jss.Deserialize<ResultVm>(message);

                //File.WriteAllLines(@"D:\ZamanPardaz\soft\Timmy\push\cloud sdk v2.2-1\CloudDemo\bin\Debug\ss-reg.txt", new[] { message });
                if (Result != null)
                {
                    Result.Invoke(resultVm);
                }
                return resultVm;
            }
            if (message.Contains("cleanuserlock"))
            {
                JavaScriptSerializer jss = new JavaScriptSerializer();
                resultVm = jss.Deserialize<ResultVm>(message);

                //File.WriteAllLines(@"D:\ZamanPardaz\soft\Timmy\push\cloud sdk v2.2-1\CloudDemo\bin\Debug\ss-reg.txt", new[] { message });
                if (Result != null)
                {
                    Result.Invoke(resultVm);
                }
                return resultVm;
            }
            if (message.Contains("reboot"))
            {
                JavaScriptSerializer jss = new JavaScriptSerializer();
                resultVm = jss.Deserialize<ResultVm>(message);

                //File.WriteAllLines(@"D:\ZamanPardaz\soft\Timmy\push\cloud sdk v2.2-1\CloudDemo\bin\Debug\ss-reg.txt", new[] { message });
                if (Result != null)
                {
                    Result.Invoke(resultVm);
                }
                return resultVm;
            }
            if (message.Contains("settime"))
            {
                JavaScriptSerializer jss = new JavaScriptSerializer();
                resultVm = jss.Deserialize<ResultVm>(message);

                //File.WriteAllLines(@"D:\ZamanPardaz\soft\Timmy\push\cloud sdk v2.2-1\CloudDemo\bin\Debug\ss-reg.txt", new[] { message });
                if (Result != null)
                {
                    Result.Invoke(resultVm);
                }
                return resultVm;
            }
            if (message.Contains("disabledevice"))
            {
                JavaScriptSerializer jss = new JavaScriptSerializer();
                resultVm = jss.Deserialize<ResultVm>(message);

                //File.WriteAllLines(@"D:\ZamanPardaz\soft\Timmy\push\cloud sdk v2.2-1\CloudDemo\bin\Debug\ss-reg.txt", new[] { message });
                if (Result != null)
                {
                    Result.Invoke(resultVm);
                }
                return resultVm;
            }
            if (message.Contains("enabledevice"))
            {
                JavaScriptSerializer jss = new JavaScriptSerializer();
                resultVm = jss.Deserialize<ResultVm>(message);

                //File.WriteAllLines(@"D:\ZamanPardaz\soft\Timmy\push\cloud sdk v2.2-1\CloudDemo\bin\Debug\ss-reg.txt", new[] { message });
                if (Result != null)
                {
                    Result.Invoke(resultVm);
                }
                return resultVm;
            }
            if (message.Contains("getholiday"))
            {
                JavaScriptSerializer jss = new JavaScriptSerializer();
                returnGetHolidayVm = jss.Deserialize<ReturnGetHolidayVm>(message);

                //File.WriteAllLines(@"D:\ZamanPardaz\soft\Timmy\push\cloud sdk v2.2-1\CloudDemo\bin\Debug\ss-reg.txt", new[] { message });
                if (ReturnGetHoliday != null)
                {
                    ReturnGetHoliday.Invoke(returnGetHolidayVm);
                }
                return returnGetHolidayVm;
            }
            if (message.Contains("setholiday"))
            {
                JavaScriptSerializer jss = new JavaScriptSerializer();
                resultVm = jss.Deserialize<ResultVm>(message);

                //File.WriteAllLines(@"D:\ZamanPardaz\soft\Timmy\push\cloud sdk v2.2-1\CloudDemo\bin\Debug\ss-reg.txt", new[] { message });
                if (Result != null)
                {
                    Result.Invoke(resultVm);
                }
                return resultVm;
            }
            if (message.Contains("deleteholiday"))
            {
                JavaScriptSerializer jss = new JavaScriptSerializer();
                resultVm = jss.Deserialize<ResultVm>(message);

                //File.WriteAllLines(@"D:\ZamanPardaz\soft\Timmy\push\cloud sdk v2.2-1\CloudDemo\bin\Debug\ss-reg.txt", new[] { message });
                if (Result != null)
                {
                    Result.Invoke(resultVm);
                }
                return resultVm;
            }
            if (message.Contains("cleanholiday"))
            {
                JavaScriptSerializer jss = new JavaScriptSerializer();
                resultVm = jss.Deserialize<ResultVm>(message);

                //File.WriteAllLines(@"D:\ZamanPardaz\soft\Timmy\push\cloud sdk v2.2-1\CloudDemo\bin\Debug\ss-reg.txt", new[] { message });
                if (Result != null)
                {
                    Result.Invoke(resultVm);
                }
                return resultVm;
            }
            if (message.Contains("setuserprofile"))
            {
                JavaScriptSerializer jss = new JavaScriptSerializer();
                resultVm = jss.Deserialize<ResultVm>(message);

                //File.WriteAllLines(@"D:\ZamanPardaz\soft\Timmy\push\cloud sdk v2.2-1\CloudDemo\bin\Debug\ss-reg.txt", new[] { message });
                if (Result != null)
                {
                    Result.Invoke(resultVm);
                }
                return resultVm;
            }
            if (message.Contains("getuserprofile"))
            {
                JavaScriptSerializer jss = new JavaScriptSerializer();
                resultVm = jss.Deserialize<ResultVm>(message);

                //File.WriteAllLines(@"D:\ZamanPardaz\soft\Timmy\push\cloud sdk v2.2-1\CloudDemo\bin\Debug\ss-reg.txt", new[] { message });
                if (Result != null)
                {
                    Result.Invoke(resultVm);
                }
                
                return resultVm;
            }
            if (message.Contains("sendlog"))
            {
                WebSocketLoader.MessageForShowInDevice = messageForShowInDevice;

                WebSocketLoader.ResponseToSendLog = msg =>
                {
                    JavaScriptSerializer jss = new JavaScriptSerializer();
                    returnSendLogVm = jss.Deserialize<ReturnSendLogVm>(msg);

                    if (ReturnSendLog != null)
                    {
                        var result = ReturnSendLog.Invoke(returnSendLogVm);
                        return result;
                    }
                    return new ResponseObjectVm
                    {
                        Success = false,
                        Message = "ورود ناموفق"
                    };
                };

                //File.WriteAllLines(@"D:\ZamanPardaz\soft\Timmy\push\cloud sdk v2.2-1\CloudDemo\bin\Debug\ss-reg.txt", new[] { message });

                return returnSendLogVm;
            }
            return -1;
            //using (StreamWriter writer = new StreamWriter(@"D:\ZamanPardaz\soft\Timmy\push\cloud sdk v2.2-1\CloudDemo\bin\Debug\ss.txt"))
            //{

            //    writer.WriteLine(message.ToString());
            //}
            //Program.str = "stop";
        }

    }
}
