using System;
using System.Collections.Generic;
using System.Windows.Forms;
using System.Drawing;
namespace Multimine
{
	public class GraphicsCollection
	{
		private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);
		private readonly Dictionary<IForm, Graphics> d = new Dictionary<IForm, Graphics>();

		public bool ContainsKey(IForm form, string whosAsking)
		{

			return d.ContainsKey(form);
		}

		public void Add(IForm form, Graphics g, string message)
		{
			log.Info("Adding " + d.Count + " form " + form.GetHashCode() + " graphics " + g.GetHashCode() + " " + message);
			d.Add(form, g);
			log.Info("Added  " + d.Count + " form " + form.GetHashCode() + " graphics " + g.GetHashCode() + " " + message);
		}

		public Graphics this[IForm key] { get { return d[key]; } set { d[key] = value; } }

		public void Remove(IForm form, bool dispose, string message)
		{
			log.Info("Removing form " + d.Count + " form " + form.GetHashCode() + " graphics " + d[form].GetHashCode() + " " + message);
			if (dispose)
			{
				log.Info("Disposing " + d.Count + " form " + form.GetHashCode() + " graphics " + d[form].GetHashCode());
				d[form].Dispose();
			}
			int hash = d[form].GetHashCode();
			d.Remove(form);
			log.Info("Removed  form " + d.Count + " form " + form.GetHashCode() + " graphics " + hash);
		}
	}
}
