using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.Resources;
using System.Runtime.CompilerServices;

namespace _8890DTest.Properties
{
	// Token: 0x02000021 RID: 33
	[CompilerGenerated]
	[GeneratedCode("System.Resources.Tools.StronglyTypedResourceBuilder", "2.0.0.0")]
	[DebuggerNonUserCode]
	internal class Resources
	{
		// Token: 0x06000455 RID: 1109 RVA: 0x0007EB1A File Offset: 0x0007CD1A
		internal Resources()
		{
		}

		// Token: 0x17000004 RID: 4
		// (get) Token: 0x06000456 RID: 1110 RVA: 0x0007EB28 File Offset: 0x0007CD28
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		internal static ResourceManager ResourceManager
		{
			get
			{
				if (object.ReferenceEquals(Resources.resourceMan, null))
				{
					ResourceManager resourceManager = new ResourceManager("_8890DTest.Properties.Resources", typeof(Resources).Assembly);
					Resources.resourceMan = resourceManager;
				}
				return Resources.resourceMan;
			}
		}

		// Token: 0x17000005 RID: 5
		// (get) Token: 0x06000457 RID: 1111 RVA: 0x0007EB74 File Offset: 0x0007CD74
		// (set) Token: 0x06000458 RID: 1112 RVA: 0x0007EB8B File Offset: 0x0007CD8B
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		internal static CultureInfo Culture
		{
			get
			{
				return Resources.resourceCulture;
			}
			set
			{
				Resources.resourceCulture = value;
			}
		}

		// Token: 0x17000006 RID: 6
		// (get) Token: 0x06000459 RID: 1113 RVA: 0x0007EB94 File Offset: 0x0007CD94
		internal static Bitmap 未标题_1_拷贝
		{
			get
			{
				object @object = Resources.ResourceManager.GetObject("未标题-1 拷贝", Resources.resourceCulture);
				return (Bitmap)@object;
			}
		}

		// Token: 0x040007B4 RID: 1972
		private static ResourceManager resourceMan;

		// Token: 0x040007B5 RID: 1973
		private static CultureInfo resourceCulture;
	}
}
