using System;
using System.Windows.Forms;

namespace FlaUPDataProject
{
	// Token: 0x02000007 RID: 7
	internal static class Program
	{
		// Token: 0x0600005E RID: 94 RVA: 0x00006AE2 File Offset: 0x00004CE2
		[STAThread]
		private static void Main()
		{
			Application.EnableVisualStyles();
			Application.SetCompatibleTextRenderingDefault(false);
			Application.Run(new Form1());
		}
	}
}
