using System;
using System.Collections.Generic;
using System.Windows.Forms;
using Multimine;

namespace multimine
{
    static class Program
    {
		/// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
			Logger.Instance.Log(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType, Logger.LogLevel.Info,"starting Multimine", null);
			try
			{
				Application.EnableVisualStyles();
				Application.SetCompatibleTextRenderingDefault(false);
				Application.Run(new Form1());
			}
			catch (Exception ex)
			{
                Logger.Instance.Log(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType, Logger.LogLevel.Fatal, "Multimine crashed.", ex);
			}
			
        }
    }
}