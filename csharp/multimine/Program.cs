using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace multimine
{
    static class Program
    {
		private static readonly log4net.ILog _log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
			_log.Info("starting Multimine");
			try
			{
				Application.EnableVisualStyles();
				Application.SetCompatibleTextRenderingDefault(false);
				Application.Run(new Form1());
			}
			catch (Exception ex)
			{
				_log.Fatal("Multimine crashed.", ex);
			}
			
        }
    }
}