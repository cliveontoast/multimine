//using System;
//using System.Collections.Generic;
//using log4net;
//namespace Multimine
//{
//    public sealed class Logger
//    {
//        public enum LogLevel
//        {
//            Debug,
//            Warning,
//            Error,
//            Fatal,
//            Info
//        }
//        #region "Singleton"
//        public static readonly Logger Instance = new Logger();
//        #endregion

//        private Dictionary<Type, ILog> loggers;

//        Logger()
//        {
//            loggers = new Dictionary<Type, ILog>();
//        }
//        public void Log(object instance, LogLevel level, string message)
//        {
//            Log(instance.GetType(), level, message, null);
//        }
//        public void Log(Type instance, LogLevel level, string message)
//        {
//            Log(instance.GetType(), level, message, null);
//        }
//        public void Log(object instance, LogLevel level, string message, Exception ex)
//        {
//            Log(instance.GetType(), level, message, ex);
//        }

//        public void Log(Type type, LogLevel level, string message, Exception ex)
//        {
//            if (!loggers.ContainsKey(type))
//            {
//                lock (loggers)
//                {
//                    loggers.Add(type, log4net.LogManager.GetLogger(type));
//                }
//            }
//            Log(loggers[type], level, message, ex);
//        }

//        private void Log(ILog log, LogLevel level, string message, Exception ex)
//        {
//            lock (log)
//            {
//                switch (level)
//                {
//                    case LogLevel.Debug:

//                        log.Debug(message, ex);
//                        break;

//                    case LogLevel.Error:

//                        log.Error(message, ex);
//                        break;

//                    case LogLevel.Fatal:

//                        log.Fatal(message, ex);
//                        break;

//                    case LogLevel.Warning:

//                        log.Warn(message, ex);
//                        break;

//                    case LogLevel.Info:
//                        log.Info(message, ex);
//                        break;
//                }
//            }
//        }
//    }
//}
