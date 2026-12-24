using System;
using System.Collections.Generic;
using System.Windows.Forms;
using Multimine;

namespace multimine
{
    static class Program
    {
		private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

		/// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
			log.Info("Starting multimine");
			try
			{
				Console.WriteLine("pants");
				Application.EnableVisualStyles();
				Application.SetCompatibleTextRenderingDefault(false);
				Application.Run(new Form1());
			}
			catch (Exception ex)
			{
                log.Fatal("Multimine crashed", ex);
			}
			
        }
    }
}