using System;
using System.IO;
using System.Xml;
using log4net;
using log4net.Config;

namespace SuperSocket.SocketBase.Logging;

public class Log4NetLogFactory : LogFactoryBase
{
    public Log4NetLogFactory()
        : this("log4net.config")
    {
    }

    public Log4NetLogFactory(string log4netConfig)
        : base(log4netConfig)
    {
        if (!base.IsSharedConfig)
        {
            XmlConfigurator.Configure(new FileInfo(base.ConfigFile));
            return;
        }
        XmlDocument xmlDocument = new XmlDocument();
        xmlDocument.Load(base.ConfigFile);
        XmlElement documentElement = xmlDocument.DocumentElement;
        XmlNode xmlNode = documentElement.SelectSingleNode("logger[@name='Performance']");
        if (xmlNode != null)
        {
            documentElement.RemoveChild(xmlNode);
        }
        XmlConfigurator.Configure(documentElement);
    }

    public override ILog GetLog(string name)
    {
        //var log = base.GetLog(name);
        //return LogManager.GetLogger(name);//as SuperSocket.SocketBase.Logging.ILog;

          return new customLog();
    }

    public class customLog : ILog
    {
        public bool IsDebugEnabled { get; set; }


        public bool IsErrorEnabled { get; set; }

        public bool IsFatalEnabled { get; set; }

        public bool IsInfoEnabled { get; set; }

        public bool IsWarnEnabled { get; set; }

        public void Debug(object message)
        {
            //Console.WriteLine(message);
        }

        public void Debug(object message, Exception exception)
        {
           // Console.WriteLine(message);
        }

        public void DebugFormat(string format, object arg0)
        {
            try
            {
                Console.WriteLine(arg0.ToString());
            }
            catch (Exception e) { }
        }

        public void DebugFormat(string format, params object[] args)
        {
            try
            {
                Console.WriteLine(args[0].ToString());
            }
            catch (Exception e) { }
        }

        public void DebugFormat(IFormatProvider provider, string format, params object[] args)
        {
            try
            {
                Console.WriteLine(args[0].ToString());
            }
            catch (Exception e) { }
        }

        public void DebugFormat(string format, object arg0, object arg1)
        {
            try
            {
                Console.WriteLine(arg0.ToString());
            }
            catch (Exception e) { }
        }

        public void DebugFormat(string format, object arg0, object arg1, object arg2)
        {
            try
            {
                Console.WriteLine(arg0.ToString());
            }
            catch (Exception e) { }
        }

        public void Error(object message)
        {
          // Console.WriteLine(message.ToString());
        }

        public void Error(object message, Exception exception)
        {
           // Console.WriteLine(message.ToString());
        }

        public void ErrorFormat(string format, object arg0)
        {
            try
            {
                Console.WriteLine(arg0.ToString());
            }
            catch (Exception e) { }
        }

        public void ErrorFormat(string format, params object[] args)
        {
            try
            {
                Console.WriteLine(args[0].ToString());
            }
            catch (Exception e) { }
        }

        public void ErrorFormat(IFormatProvider provider, string format, params object[] args)
        {
            try
            {
                Console.WriteLine(args[0].ToString());
            }
            catch (Exception e) { }
        }

        public void ErrorFormat(string format, object arg0, object arg1)
        {
            try
            {
                Console.WriteLine(arg0.ToString());
            }
            catch (Exception e) { }
        }

        public void ErrorFormat(string format, object arg0, object arg1, object arg2)
        {
            try
            {
                Console.WriteLine(arg0.ToString());
            }
            catch (Exception e) { }
        }

        public void Fatal(object message)
        {
            this.Error(message);
        }

        public void Fatal(object message, Exception exception)
        {
            this.Error(message, exception);
        }

        public void FatalFormat(string format, object arg0)
        {
            throw new NotImplementedException();
        }

        public void FatalFormat(string format, params object[] args)
        {
            throw new NotImplementedException();
        }

        public void FatalFormat(IFormatProvider provider, string format, params object[] args)
        {
            throw new NotImplementedException();
        }

        public void FatalFormat(string format, object arg0, object arg1)
        {
            throw new NotImplementedException();
        }

        public void FatalFormat(string format, object arg0, object arg1, object arg2)
        {
            throw new NotImplementedException();
        }

        public void Info(object message)
        {
           // Console.WriteLine(message);
        }

        public void Info(object message, Exception exception)
        {
            throw new NotImplementedException();
        }

        public void InfoFormat(string format, object arg0)
        {
            throw new NotImplementedException();
        }

        public void InfoFormat(string format, params object[] args)
        {
            throw new NotImplementedException();
        }

        public void InfoFormat(IFormatProvider provider, string format, params object[] args)
        {
            throw new NotImplementedException();
        }

        public void InfoFormat(string format, object arg0, object arg1)
        {
            throw new NotImplementedException();
        }

        public void InfoFormat(string format, object arg0, object arg1, object arg2)
        {
            throw new NotImplementedException();
        }

        public void Warn(object message)
        {
            throw new NotImplementedException();
        }

        public void Warn(object message, Exception exception)
        {
            throw new NotImplementedException();
        }

        public void WarnFormat(string format, object arg0)
        {
            throw new NotImplementedException();
        }

        public void WarnFormat(string format, params object[] args)
        {
            throw new NotImplementedException();
        }

        public void WarnFormat(IFormatProvider provider, string format, params object[] args)
        {
            throw new NotImplementedException();
        }

        public void WarnFormat(string format, object arg0, object arg1)
        {
            throw new NotImplementedException();
        }

        public void WarnFormat(string format, object arg0, object arg1, object arg2)
        {
            throw new NotImplementedException();
        }
    }
}
