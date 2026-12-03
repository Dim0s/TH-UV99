using System;
using System.Windows.Forms;

namespace _8890DTest
{
	// Token: 0x0200000E RID: 14
	internal static class Program
	{
		// Token: 0x0600019A RID: 410 RVA: 0x0001E6FF File Offset: 0x0001C8FF
		[STAThread]
		private static void Main()
		{
			Application.EnableVisualStyles();
			Application.Run(new FatherWin());
		}
	}
}
