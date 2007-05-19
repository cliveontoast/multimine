using System;
using System.Collections.Generic;
using System.Windows.Forms;
using System.Drawing;
namespace Multimine
{
	public sealed class Drawer
	{
		#region "Singleton"
		static readonly Drawer instance = new Drawer();

		// Explicit static constructor to tell C# compiler
		// not to mark type as beforefieldinit
		static Drawer()
		{
		}

		public static Drawer Instance
		{
			get
			{
				return instance;
			}
		}

		#endregion 

		private Dictionary<IForm, Graphics> drawers;

		Drawer()
		{
			drawers = new Dictionary<IForm, Graphics>();
		}

		private delegate Graphics InvokeGetGraphics(IForm form);
		
		public Graphics GetGraphics(IForm form)
		{
			lock (drawers)
			{
				if (drawers.ContainsKey(form))
				{
					//bool hi = true;
					throw new Exception("Someone has checked out the graphics object for the form already. They may have forgotten to released it");
				}
				Graphics g = null;
				if (form.InvokeRequired)
				{
					InvokeGetGraphics invokeGetGraphics = new InvokeGetGraphics(GetGraphics);
					if (invokeGetGraphics == null)
						throw new Exception("couldn't get invoke graphics object");
					object invokedG = form.Invoke(invokeGetGraphics, form);
					if (invokedG == null)
						throw new Exception("Invoked graphics didn't get the graphics");
					g = (Graphics)invokedG;
				}
				else
				{
					g = Graphics.FromHwnd(form.Handle);
				}

				return SetGraphics(form, g);
			}
		}

        //public bool HasGraphics(IForm form)
        //{
        //    return drawers.ContainsKey(form);
        //}

		public Graphics SetGraphics(IForm form, Graphics g)
		{
			lock (drawers)
			{
                if (drawers.ContainsKey(form))
                {
                    throw new Exception("Somehow the drawers already have a Graphics, and Set is being called twice :/");
                }
				drawers.Add(form, g);
				return g;
			}
		}

        public void UnSetGraphics(IForm form, Graphics g)
        {
            lock (drawers)
            {
                if (!drawers.ContainsKey(form))
                    throw new Exception("This form cannot be found in the list of drawers... Bummer");

                drawers.Remove(form);
            }
        }

		public void ReleaseGraphics(IForm form)
		{
			lock (drawers)
			{
				if (!drawers.ContainsKey(form))
					throw new Exception("This form cannot be found in the list of drawers... Bummer");


				drawers[form].Dispose();
				drawers.Remove(form);
			}
		}
	}
}
