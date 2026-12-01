namespace _8890DTest
{
	// Token: 0x0200000C RID: 12
	public partial class FatherWin : global::System.Windows.Forms.Form
	{
		// Token: 0x06000192 RID: 402 RVA: 0x0001CAD8 File Offset: 0x0001ACD8
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06000193 RID: 403 RVA: 0x0001CB10 File Offset: 0x0001AD10
		private void InitializeComponent()
		{
			this.components = new global::System.ComponentModel.Container();
			global::System.ComponentModel.ComponentResourceManager componentResourceManager = new global::System.ComponentModel.ComponentResourceManager(typeof(global::_8890DTest.FatherWin));
			this.menuStrip = new global::System.Windows.Forms.MenuStrip();
			this.fileMenu = new global::System.Windows.Forms.ToolStripMenuItem();
			this.newToolStripMenuItem = new global::System.Windows.Forms.ToolStripMenuItem();
			this.openToolStripMenuItem = new global::System.Windows.Forms.ToolStripMenuItem();
			this.toolStripSeparator3 = new global::System.Windows.Forms.ToolStripSeparator();
			this.saveToolStripMenuItem = new global::System.Windows.Forms.ToolStripMenuItem();
			this.saveAsToolStripMenuItem = new global::System.Windows.Forms.ToolStripMenuItem();
			this.toolStripSeparator4 = new global::System.Windows.Forms.ToolStripSeparator();
			this.toolStripSeparator5 = new global::System.Windows.Forms.ToolStripSeparator();
			this.exitToolStripMenuItem = new global::System.Windows.Forms.ToolStripMenuItem();
			this.toolStripMenuItem1 = new global::System.Windows.Forms.ToolStripMenuItem();
			this.读频ToolStripMenuItem = new global::System.Windows.Forms.ToolStripMenuItem();
			this.写频ToolStripMenuItem = new global::System.Windows.Forms.ToolStripMenuItem();
			this.密码ToolStripMenuItem = new global::System.Windows.Forms.ToolStripMenuItem();
			this.机型信息ToolStripMenuItem = new global::System.Windows.Forms.ToolStripMenuItem();
			this.toolsMenu = new global::System.Windows.Forms.ToolStripMenuItem();
			this.手动选择端口ToolStripMenuItem = new global::System.Windows.Forms.ToolStripMenuItem();
			this.波特率选择ToolStripMenuItem = new global::System.Windows.Forms.ToolStripMenuItem();
			this.toolStripMenuItem3 = new global::System.Windows.Forms.ToolStripMenuItem();
			this.toolStripMenuItem4 = new global::System.Windows.Forms.ToolStripMenuItem();
			this.toolStripMenuItem5 = new global::System.Windows.Forms.ToolStripMenuItem();
			this.toolStripMenuItem6 = new global::System.Windows.Forms.ToolStripMenuItem();
			this.toolStripMenuItem7 = new global::System.Windows.Forms.ToolStripMenuItem();
			this.语言选择ToolStripMenuItem = new global::System.Windows.Forms.ToolStripMenuItem();
			this.中文ToolStripMenuItem = new global::System.Windows.Forms.ToolStripMenuItem();
			this.简体ToolStripMenuItem = new global::System.Windows.Forms.ToolStripMenuItem();
			this.繁体ToolStripMenuItem = new global::System.Windows.Forms.ToolStripMenuItem();
			this.英文ToolStripMenuItem = new global::System.Windows.Forms.ToolStripMenuItem();
			this.总体参数调节ToolStripMenuItem = new global::System.Windows.Forms.ToolStripMenuItem();
			this.optionsToolStripMenuItem = new global::System.Windows.Forms.ToolStripMenuItem();
			this.set1846S参数ToolStripMenuItem = new global::System.Windows.Forms.ToolStripMenuItem();
			this.字库IC提取数据ToolStripMenuItem = new global::System.Windows.Forms.ToolStripMenuItem();
			this.自动频率生成ToolStripMenuItem = new global::System.Windows.Forms.ToolStripMenuItem();
			this.批写默认值ToolStripMenuItem = new global::System.Windows.Forms.ToolStripMenuItem();
			this.是ToolStripMenuItem = new global::System.Windows.Forms.ToolStripMenuItem();
			this.否ToolStripMenuItem = new global::System.Windows.Forms.ToolStripMenuItem();
			this.生成写频文件ToolStripMenuItem = new global::System.Windows.Forms.ToolStripMenuItem();
			this.旧液晶测试模式ToolStripMenuItem = new global::System.Windows.Forms.ToolStripMenuItem();
			this.helpMenu = new global::System.Windows.Forms.ToolStripMenuItem();
			this.toolStripSeparator8 = new global::System.Windows.Forms.ToolStripSeparator();
			this.aboutToolStripMenuItem = new global::System.Windows.Forms.ToolStripMenuItem();
			this.gPS开关ToolStripMenuItem = new global::System.Windows.Forms.ToolStripMenuItem();
			this.toolStrip = new global::System.Windows.Forms.ToolStrip();
			this.newToolStripButton = new global::System.Windows.Forms.ToolStripButton();
			this.openToolStripButton = new global::System.Windows.Forms.ToolStripButton();
			this.saveToolStripButton = new global::System.Windows.Forms.ToolStripButton();
			this.toolStripSeparator1 = new global::System.Windows.Forms.ToolStripSeparator();
			this.printToolStripButton = new global::System.Windows.Forms.ToolStripButton();
			this.printPreviewToolStripButton = new global::System.Windows.Forms.ToolStripButton();
			this.toolStripSeparator2 = new global::System.Windows.Forms.ToolStripSeparator();
			this.helpToolStripButton = new global::System.Windows.Forms.ToolStripButton();
			this.statusStrip = new global::System.Windows.Forms.StatusStrip();
			this.CommSelect = new global::System.Windows.Forms.ToolStripStatusLabel();
			this.FileAdd = new global::System.Windows.Forms.ToolStripStatusLabel();
			this.SysTime = new global::System.Windows.Forms.ToolStripStatusLabel();
			this.openFileDialog1 = new global::System.Windows.Forms.OpenFileDialog();
			this.toolTip = new global::System.Windows.Forms.ToolTip(this.components);
			this.serialPort1 = new global::System.IO.Ports.SerialPort(this.components);
			this.timer1 = new global::System.Windows.Forms.Timer(this.components);
			this.menuStrip.SuspendLayout();
			this.toolStrip.SuspendLayout();
			this.statusStrip.SuspendLayout();
			base.SuspendLayout();
			this.menuStrip.Items.AddRange(new global::System.Windows.Forms.ToolStripItem[]
			{
				this.fileMenu,
				this.toolStripMenuItem1,
				this.toolsMenu,
				this.helpMenu
			});
			this.menuStrip.Location = new global::System.Drawing.Point(0, 0);
			this.menuStrip.Name = "menuStrip";
			this.menuStrip.Size = new global::System.Drawing.Size(1160, 25);
			this.menuStrip.TabIndex = 0;
			this.menuStrip.Text = "MenuStrip";
			this.menuStrip.ItemClicked += new global::System.Windows.Forms.ToolStripItemClickedEventHandler(this.menuStrip_ItemClicked);
			this.fileMenu.DropDownItems.AddRange(new global::System.Windows.Forms.ToolStripItem[]
			{
				this.newToolStripMenuItem,
				this.openToolStripMenuItem,
				this.toolStripSeparator3,
				this.saveToolStripMenuItem,
				this.saveAsToolStripMenuItem,
				this.toolStripSeparator4,
				this.toolStripSeparator5,
				this.exitToolStripMenuItem
			});
			this.fileMenu.ImageTransparentColor = global::System.Drawing.SystemColors.ActiveBorder;
			this.fileMenu.Name = "fileMenu";
			this.fileMenu.Size = new global::System.Drawing.Size(58, 21);
			this.fileMenu.Text = "文件(&F)";
			this.newToolStripMenuItem.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("newToolStripMenuItem.Image");
			this.newToolStripMenuItem.ImageTransparentColor = global::System.Drawing.Color.Black;
			this.newToolStripMenuItem.Name = "newToolStripMenuItem";
			this.newToolStripMenuItem.ShortcutKeys = (global::System.Windows.Forms.Keys)131150;
			this.newToolStripMenuItem.Size = new global::System.Drawing.Size(165, 22);
			this.newToolStripMenuItem.Text = "新建(&N)";
			this.newToolStripMenuItem.Click += new global::System.EventHandler(this.ShowNewForm);
			this.openToolStripMenuItem.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("openToolStripMenuItem.Image");
			this.openToolStripMenuItem.ImageTransparentColor = global::System.Drawing.Color.Black;
			this.openToolStripMenuItem.Name = "openToolStripMenuItem";
			this.openToolStripMenuItem.ShortcutKeys = (global::System.Windows.Forms.Keys)131151;
			this.openToolStripMenuItem.Size = new global::System.Drawing.Size(165, 22);
			this.openToolStripMenuItem.Text = "打开(&O)";
			this.openToolStripMenuItem.Click += new global::System.EventHandler(this.OpenFile);
			this.toolStripSeparator3.Name = "toolStripSeparator3";
			this.toolStripSeparator3.Size = new global::System.Drawing.Size(162, 6);
			this.saveToolStripMenuItem.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("saveToolStripMenuItem.Image");
			this.saveToolStripMenuItem.ImageTransparentColor = global::System.Drawing.Color.Black;
			this.saveToolStripMenuItem.Name = "saveToolStripMenuItem";
			this.saveToolStripMenuItem.ShortcutKeys = (global::System.Windows.Forms.Keys)131155;
			this.saveToolStripMenuItem.Size = new global::System.Drawing.Size(165, 22);
			this.saveToolStripMenuItem.Text = "保存(&S)";
			this.saveToolStripMenuItem.Click += new global::System.EventHandler(this.saveToolStripMenuItem_Click);
			this.saveAsToolStripMenuItem.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("saveAsToolStripMenuItem.Image");
			this.saveAsToolStripMenuItem.Name = "saveAsToolStripMenuItem";
			this.saveAsToolStripMenuItem.Size = new global::System.Drawing.Size(165, 22);
			this.saveAsToolStripMenuItem.Text = "另存为(&A)";
			this.saveAsToolStripMenuItem.Click += new global::System.EventHandler(this.SaveAsToolStripMenuItem_Click);
			this.toolStripSeparator4.Name = "toolStripSeparator4";
			this.toolStripSeparator4.Size = new global::System.Drawing.Size(162, 6);
			this.toolStripSeparator5.Name = "toolStripSeparator5";
			this.toolStripSeparator5.Size = new global::System.Drawing.Size(162, 6);
			this.exitToolStripMenuItem.Name = "exitToolStripMenuItem";
			this.exitToolStripMenuItem.Size = new global::System.Drawing.Size(165, 22);
			this.exitToolStripMenuItem.Text = "退出(&X)";
			this.exitToolStripMenuItem.Click += new global::System.EventHandler(this.ExitToolsStripMenuItem_Click);
			this.toolStripMenuItem1.DropDownItems.AddRange(new global::System.Windows.Forms.ToolStripItem[]
			{
				this.读频ToolStripMenuItem,
				this.写频ToolStripMenuItem,
				this.密码ToolStripMenuItem,
				this.机型信息ToolStripMenuItem
			});
			this.toolStripMenuItem1.Name = "toolStripMenuItem1";
			this.toolStripMenuItem1.Size = new global::System.Drawing.Size(44, 21);
			this.toolStripMenuItem1.Text = "克隆";
			this.读频ToolStripMenuItem.Name = "读频ToolStripMenuItem";
			this.读频ToolStripMenuItem.Size = new global::System.Drawing.Size(124, 22);
			this.读频ToolStripMenuItem.Text = "读频";
			this.读频ToolStripMenuItem.Click += new global::System.EventHandler(this.ReadCommunicationPro);
			this.写频ToolStripMenuItem.Name = "写频ToolStripMenuItem";
			this.写频ToolStripMenuItem.Size = new global::System.Drawing.Size(124, 22);
			this.写频ToolStripMenuItem.Text = "写频";
			this.写频ToolStripMenuItem.Click += new global::System.EventHandler(this.WriteCommunicationPro);
			this.密码ToolStripMenuItem.Name = "密码ToolStripMenuItem";
			this.密码ToolStripMenuItem.Size = new global::System.Drawing.Size(124, 22);
			this.密码ToolStripMenuItem.Text = "编程密码";
			this.密码ToolStripMenuItem.Click += new global::System.EventHandler(this.密码ToolStripMenuItem_Click);
			this.机型信息ToolStripMenuItem.Name = "机型信息ToolStripMenuItem";
			this.机型信息ToolStripMenuItem.Size = new global::System.Drawing.Size(124, 22);
			this.机型信息ToolStripMenuItem.Text = "机型信息";
			this.机型信息ToolStripMenuItem.Visible = false;
			this.toolsMenu.DropDownItems.AddRange(new global::System.Windows.Forms.ToolStripItem[]
			{
				this.手动选择端口ToolStripMenuItem,
				this.波特率选择ToolStripMenuItem,
				this.语言选择ToolStripMenuItem,
				this.总体参数调节ToolStripMenuItem,
				this.optionsToolStripMenuItem,
				this.set1846S参数ToolStripMenuItem,
				this.字库IC提取数据ToolStripMenuItem,
				this.自动频率生成ToolStripMenuItem,
				this.批写默认值ToolStripMenuItem,
				this.生成写频文件ToolStripMenuItem,
				this.旧液晶测试模式ToolStripMenuItem
			});
			this.toolsMenu.Name = "toolsMenu";
			this.toolsMenu.Size = new global::System.Drawing.Size(59, 21);
			this.toolsMenu.Text = "设置(&S)";
			this.手动选择端口ToolStripMenuItem.Name = "手动选择端口ToolStripMenuItem";
			this.手动选择端口ToolStripMenuItem.Size = new global::System.Drawing.Size(184, 22);
			this.手动选择端口ToolStripMenuItem.Text = "选择端口";
			this.手动选择端口ToolStripMenuItem.Click += new global::System.EventHandler(this.手动选择端口ToolStripMenuItem_Click);
			this.波特率选择ToolStripMenuItem.DropDownItems.AddRange(new global::System.Windows.Forms.ToolStripItem[]
			{
				this.toolStripMenuItem3,
				this.toolStripMenuItem4,
				this.toolStripMenuItem5,
				this.toolStripMenuItem6,
				this.toolStripMenuItem7
			});
			this.波特率选择ToolStripMenuItem.Name = "波特率选择ToolStripMenuItem";
			this.波特率选择ToolStripMenuItem.Size = new global::System.Drawing.Size(184, 22);
			this.波特率选择ToolStripMenuItem.Text = "波特率选择";
			this.toolStripMenuItem3.Name = "toolStripMenuItem3";
			this.toolStripMenuItem3.Size = new global::System.Drawing.Size(118, 22);
			this.toolStripMenuItem3.Text = "9600";
			this.toolStripMenuItem3.Visible = false;
			this.toolStripMenuItem3.Click += new global::System.EventHandler(this.toolStripMenuItem3_Click);
			this.toolStripMenuItem4.Name = "toolStripMenuItem4";
			this.toolStripMenuItem4.Size = new global::System.Drawing.Size(118, 22);
			this.toolStripMenuItem4.Text = "19200";
			this.toolStripMenuItem4.Visible = false;
			this.toolStripMenuItem4.Click += new global::System.EventHandler(this.toolStripMenuItem4_Click);
			this.toolStripMenuItem5.Name = "toolStripMenuItem5";
			this.toolStripMenuItem5.Size = new global::System.Drawing.Size(118, 22);
			this.toolStripMenuItem5.Text = "38400";
			this.toolStripMenuItem5.Visible = false;
			this.toolStripMenuItem5.Click += new global::System.EventHandler(this.toolStripMenuItem5_Click);
			this.toolStripMenuItem6.Name = "toolStripMenuItem6";
			this.toolStripMenuItem6.Size = new global::System.Drawing.Size(118, 22);
			this.toolStripMenuItem6.Text = "57600";
			this.toolStripMenuItem6.Click += new global::System.EventHandler(this.toolStripMenuItem6_Click);
			this.toolStripMenuItem7.Name = "toolStripMenuItem7";
			this.toolStripMenuItem7.Size = new global::System.Drawing.Size(118, 22);
			this.toolStripMenuItem7.Text = "115200";
			this.toolStripMenuItem7.Click += new global::System.EventHandler(this.toolStripMenuItem7_Click);
			this.语言选择ToolStripMenuItem.DropDownItems.AddRange(new global::System.Windows.Forms.ToolStripItem[]
			{
				this.中文ToolStripMenuItem,
				this.英文ToolStripMenuItem
			});
			this.语言选择ToolStripMenuItem.Name = "语言选择ToolStripMenuItem";
			this.语言选择ToolStripMenuItem.Size = new global::System.Drawing.Size(184, 22);
			this.语言选择ToolStripMenuItem.Text = "语言选择";
			this.中文ToolStripMenuItem.Checked = true;
			this.中文ToolStripMenuItem.CheckState = global::System.Windows.Forms.CheckState.Checked;
			this.中文ToolStripMenuItem.DropDownItems.AddRange(new global::System.Windows.Forms.ToolStripItem[]
			{
				this.简体ToolStripMenuItem,
				this.繁体ToolStripMenuItem
			});
			this.中文ToolStripMenuItem.Name = "中文ToolStripMenuItem";
			this.中文ToolStripMenuItem.Size = new global::System.Drawing.Size(100, 22);
			this.中文ToolStripMenuItem.Text = "中文";
			this.中文ToolStripMenuItem.Click += new global::System.EventHandler(this.中文ToolStripMenuItem_Click);
			this.简体ToolStripMenuItem.Name = "简体ToolStripMenuItem";
			this.简体ToolStripMenuItem.Size = new global::System.Drawing.Size(100, 22);
			this.简体ToolStripMenuItem.Text = "简体";
			this.简体ToolStripMenuItem.Click += new global::System.EventHandler(this.简体ToolStripMenuItem_Click);
			this.繁体ToolStripMenuItem.Name = "繁体ToolStripMenuItem";
			this.繁体ToolStripMenuItem.Size = new global::System.Drawing.Size(100, 22);
			this.繁体ToolStripMenuItem.Text = "繁体";
			this.繁体ToolStripMenuItem.Click += new global::System.EventHandler(this.繁体ToolStripMenuItem_Click);
			this.英文ToolStripMenuItem.Name = "英文ToolStripMenuItem";
			this.英文ToolStripMenuItem.Size = new global::System.Drawing.Size(100, 22);
			this.英文ToolStripMenuItem.Text = "英文";
			this.英文ToolStripMenuItem.Click += new global::System.EventHandler(this.英文ToolStripMenuItem_Click);
			this.总体参数调节ToolStripMenuItem.Name = "总体参数调节ToolStripMenuItem";
			this.总体参数调节ToolStripMenuItem.Size = new global::System.Drawing.Size(184, 22);
			this.总体参数调节ToolStripMenuItem.Text = "旧液晶总体参数调节";
			this.总体参数调节ToolStripMenuItem.Visible = false;
			this.总体参数调节ToolStripMenuItem.Click += new global::System.EventHandler(this.总体参数调节ToolStripMenuItem_Click);
			this.optionsToolStripMenuItem.Name = "optionsToolStripMenuItem";
			this.optionsToolStripMenuItem.Size = new global::System.Drawing.Size(184, 22);
			this.optionsToolStripMenuItem.Text = "新液晶测试模式";
			this.optionsToolStripMenuItem.Click += new global::System.EventHandler(this.optionsToolStripMenuItem_Click);
			this.set1846S参数ToolStripMenuItem.Name = "set1846S参数ToolStripMenuItem";
			this.set1846S参数ToolStripMenuItem.Size = new global::System.Drawing.Size(184, 22);
			this.set1846S参数ToolStripMenuItem.Text = "Set1846S参数";
			this.set1846S参数ToolStripMenuItem.Visible = false;
			this.set1846S参数ToolStripMenuItem.Click += new global::System.EventHandler(this.set1846S参数ToolStripMenuItem_Click);
			this.字库IC提取数据ToolStripMenuItem.Name = "字库IC提取数据ToolStripMenuItem";
			this.字库IC提取数据ToolStripMenuItem.Size = new global::System.Drawing.Size(184, 22);
            this.字库IC提取数据ToolStripMenuItem.Text = "Extracting data font ICs";
			this.字库IC提取数据ToolStripMenuItem.Visible = false;
			this.字库IC提取数据ToolStripMenuItem.Click += new global::System.EventHandler(this.字库IC提取数据ToolStripMenuItem_Click);
			this.自动频率生成ToolStripMenuItem.Name = "自动频率生成ToolStripMenuItem";
			this.自动频率生成ToolStripMenuItem.Size = new global::System.Drawing.Size(184, 22);
            this.自动频率生成ToolStripMenuItem.Text = "Automatic Frequency Generation";
			this.自动频率生成ToolStripMenuItem.Visible = false;
			this.自动频率生成ToolStripMenuItem.Click += new global::System.EventHandler(this.自动频率生成ToolStripMenuItem_Click);
			this.批写默认值ToolStripMenuItem.DropDownItems.AddRange(new global::System.Windows.Forms.ToolStripItem[]
			{
				this.是ToolStripMenuItem,
				this.否ToolStripMenuItem
			});
			this.批写默认值ToolStripMenuItem.Name = "批写默认值ToolStripMenuItem";
			this.批写默认值ToolStripMenuItem.Size = new global::System.Drawing.Size(184, 22);
            this.批写默认值ToolStripMenuItem.Text = "Batch-set default values";
			this.是ToolStripMenuItem.Name = "是ToolStripMenuItem";
			this.是ToolStripMenuItem.Size = new global::System.Drawing.Size(88, 22);
            this.是ToolStripMenuItem.Text = "yes";
			this.是ToolStripMenuItem.Click += new global::System.EventHandler(this.是ToolStripMenuItem_Click);
			this.否ToolStripMenuItem.Name = "否ToolStripMenuItem";
			this.否ToolStripMenuItem.Size = new global::System.Drawing.Size(88, 22);
            this.否ToolStripMenuItem.Text = "no";
			this.否ToolStripMenuItem.Click += new global::System.EventHandler(this.否ToolStripMenuItem_Click);
			this.生成写频文件ToolStripMenuItem.Name = "生成写频文件ToolStripMenuItem";
			this.生成写频文件ToolStripMenuItem.Size = new global::System.Drawing.Size(184, 22);
            this.生成写频文件ToolStripMenuItem.Text = "Generate frequency programming file";
			this.生成写频文件ToolStripMenuItem.Click += new global::System.EventHandler(this.生成写频文件ToolStripMenuItem_Click);
			this.旧液晶测试模式ToolStripMenuItem.Name = "旧液晶测试模式ToolStripMenuItem";
			this.旧液晶测试模式ToolStripMenuItem.Size = new global::System.Drawing.Size(184, 22);
            this.旧液晶测试模式ToolStripMenuItem.Text = "Legacy LCD Test Mode";
			this.旧液晶测试模式ToolStripMenuItem.Click += new global::System.EventHandler(this.旧液晶测试模式ToolStripMenuItem_Click);
			this.helpMenu.DropDownItems.AddRange(new global::System.Windows.Forms.ToolStripItem[]
			{
				this.toolStripSeparator8,
				this.aboutToolStripMenuItem,
				this.gPS开关ToolStripMenuItem
			});
			this.helpMenu.Name = "helpMenu";
			this.helpMenu.Size = new global::System.Drawing.Size(61, 21);
			this.helpMenu.Text = "Help(&H)";
			this.toolStripSeparator8.Name = "toolStripSeparator8";
			this.toolStripSeparator8.Size = new global::System.Drawing.Size(176, 6);
			this.aboutToolStripMenuItem.Name = "aboutToolStripMenuItem";
			this.aboutToolStripMenuItem.Size = new global::System.Drawing.Size(179, 22);
            this.aboutToolStripMenuItem.Text = "about(&A) ... ...";
			this.aboutToolStripMenuItem.Click += new global::System.EventHandler(this.aboutToolStripMenuItem_Click);
			this.gPS开关ToolStripMenuItem.Name = "gPS开关ToolStripMenuItem";
			this.gPS开关ToolStripMenuItem.ShortcutKeys = (global::System.Windows.Forms.Keys)262267;
			this.gPS开关ToolStripMenuItem.Size = new global::System.Drawing.Size(179, 22);
            this.gPS开关ToolStripMenuItem.Text = "GPS switch";
			this.gPS开关ToolStripMenuItem.Visible = false;
			this.gPS开关ToolStripMenuItem.Click += new global::System.EventHandler(this.gPS开关ToolStripMenuItem_Click);
			this.toolStrip.ImageScalingSize = new global::System.Drawing.Size(32, 32);
			this.toolStrip.Items.AddRange(new global::System.Windows.Forms.ToolStripItem[]
			{
				this.newToolStripButton,
				this.openToolStripButton,
				this.saveToolStripButton,
				this.toolStripSeparator1,
				this.printToolStripButton,
				this.printPreviewToolStripButton,
				this.toolStripSeparator2,
				this.helpToolStripButton
			});
			this.toolStrip.Location = new global::System.Drawing.Point(0, 25);
			this.toolStrip.Name = "toolStrip";
			this.toolStrip.Size = new global::System.Drawing.Size(1160, 39);
			this.toolStrip.TabIndex = 1;
			this.toolStrip.Text = "ToolStrip";
			this.newToolStripButton.DisplayStyle = global::System.Windows.Forms.ToolStripItemDisplayStyle.Image;
			this.newToolStripButton.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("newToolStripButton.Image");
			this.newToolStripButton.ImageTransparentColor = global::System.Drawing.Color.Black;
			this.newToolStripButton.Name = "newToolStripButton";
			this.newToolStripButton.Size = new global::System.Drawing.Size(36, 36);
			this.newToolStripButton.Text = "新建";
			this.newToolStripButton.Click += new global::System.EventHandler(this.ShowNewForm);
			this.openToolStripButton.DisplayStyle = global::System.Windows.Forms.ToolStripItemDisplayStyle.Image;
			this.openToolStripButton.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("openToolStripButton.Image");
			this.openToolStripButton.ImageTransparentColor = global::System.Drawing.Color.Black;
			this.openToolStripButton.Name = "openToolStripButton";
			this.openToolStripButton.Size = new global::System.Drawing.Size(36, 36);
			this.openToolStripButton.Text = "打开";
			this.openToolStripButton.Click += new global::System.EventHandler(this.OpenFile);
			this.saveToolStripButton.DisplayStyle = global::System.Windows.Forms.ToolStripItemDisplayStyle.Image;
			this.saveToolStripButton.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("saveToolStripButton.Image");
			this.saveToolStripButton.ImageTransparentColor = global::System.Drawing.Color.Black;
			this.saveToolStripButton.Name = "saveToolStripButton";
			this.saveToolStripButton.Size = new global::System.Drawing.Size(36, 36);
			this.saveToolStripButton.Text = "保存";
			this.saveToolStripButton.Click += new global::System.EventHandler(this.saveToolStripMenuItem_Click);
			this.toolStripSeparator1.Name = "toolStripSeparator1";
			this.toolStripSeparator1.Size = new global::System.Drawing.Size(6, 39);
			this.printToolStripButton.DisplayStyle = global::System.Windows.Forms.ToolStripItemDisplayStyle.Image;
			this.printToolStripButton.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("printToolStripButton.Image");
			this.printToolStripButton.ImageTransparentColor = global::System.Drawing.Color.Black;
			this.printToolStripButton.Name = "printToolStripButton";
			this.printToolStripButton.Size = new global::System.Drawing.Size(36, 36);
			this.printToolStripButton.Text = "读频";
			this.printToolStripButton.Click += new global::System.EventHandler(this.ReadCommunicationPro);
			this.printPreviewToolStripButton.DisplayStyle = global::System.Windows.Forms.ToolStripItemDisplayStyle.Image;
			this.printPreviewToolStripButton.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("printPreviewToolStripButton.Image");
			this.printPreviewToolStripButton.ImageTransparentColor = global::System.Drawing.Color.Black;
			this.printPreviewToolStripButton.Name = "printPreviewToolStripButton";
			this.printPreviewToolStripButton.Size = new global::System.Drawing.Size(36, 36);
			this.printPreviewToolStripButton.Text = "写频";
			this.printPreviewToolStripButton.Click += new global::System.EventHandler(this.WriteCommunicationPro);
			this.toolStripSeparator2.Name = "toolStripSeparator2";
			this.toolStripSeparator2.Size = new global::System.Drawing.Size(6, 39);
			this.helpToolStripButton.DisplayStyle = global::System.Windows.Forms.ToolStripItemDisplayStyle.Image;
			this.helpToolStripButton.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("helpToolStripButton.Image");
			this.helpToolStripButton.ImageTransparentColor = global::System.Drawing.Color.Black;
			this.helpToolStripButton.Name = "helpToolStripButton";
			this.helpToolStripButton.Size = new global::System.Drawing.Size(36, 36);
			this.helpToolStripButton.Text = "本机信息";
			this.helpToolStripButton.Click += new global::System.EventHandler(this.helpToolStripButton_Click);
			this.statusStrip.Items.AddRange(new global::System.Windows.Forms.ToolStripItem[]
			{
				this.CommSelect,
				this.FileAdd,
				this.SysTime
			});
			this.statusStrip.Location = new global::System.Drawing.Point(0, 599);
			this.statusStrip.Name = "statusStrip";
			this.statusStrip.Size = new global::System.Drawing.Size(1160, 26);
			this.statusStrip.TabIndex = 2;
			this.statusStrip.Text = "StatusStrip";
			this.CommSelect.Name = "CommSelect";
			this.CommSelect.Size = new global::System.Drawing.Size(52, 21);
			this.CommSelect.Text = "COM15";
			this.FileAdd.BorderSides = global::System.Windows.Forms.ToolStripStatusLabelBorderSides.Left;
			this.FileAdd.Name = "FileAdd";
			this.FileAdd.Size = new global::System.Drawing.Size(28, 21);
			this.FileAdd.Text = "C:\\";
			this.FileAdd.TextAlign = global::System.Drawing.ContentAlignment.TopLeft;
			this.SysTime.Name = "SysTime";
			this.SysTime.Size = new global::System.Drawing.Size(131, 21);
			this.SysTime.Text = "toolStripStatusLabel2";
			this.openFileDialog1.FileName = "openFileDialog1";
			this.openFileDialog1.FileOk += new global::System.ComponentModel.CancelEventHandler(this.openFileDialog1_FileOk);
			this.timer1.Tick += new global::System.EventHandler(this.timer1_Tick);
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(6f, 12f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.ClientSize = new global::System.Drawing.Size(1160, 625);
			base.Controls.Add(this.statusStrip);
			base.Controls.Add(this.toolStrip);
			base.Controls.Add(this.menuStrip);
			base.Icon = (global::System.Drawing.Icon)componentResourceManager.GetObject("$this.Icon");
			base.IsMdiContainer = true;
			base.MainMenuStrip = this.menuStrip;
			base.Name = "FatherWin";
			this.Text = "MDIParent1";
			base.Load += new global::System.EventHandler(this.MDIParent1_Load);
			base.FormClosed += new global::System.Windows.Forms.FormClosedEventHandler(this.MDIParent1_FormClosed);
			base.FormClosing += new global::System.Windows.Forms.FormClosingEventHandler(this.FatherWin_FormClosing);
			this.menuStrip.ResumeLayout(false);
			this.menuStrip.PerformLayout();
			this.toolStrip.ResumeLayout(false);
			this.toolStrip.PerformLayout();
			this.statusStrip.ResumeLayout(false);
			this.statusStrip.PerformLayout();
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x0400017E RID: 382
		private global::System.ComponentModel.IContainer components;

		// Token: 0x0400017F RID: 383
		private global::System.Windows.Forms.MenuStrip menuStrip;

		// Token: 0x04000180 RID: 384
		private global::System.Windows.Forms.ToolStrip toolStrip;

		// Token: 0x04000181 RID: 385
		private global::System.Windows.Forms.ToolStripSeparator toolStripSeparator1;

		// Token: 0x04000182 RID: 386
		private global::System.Windows.Forms.ToolStripSeparator toolStripSeparator2;

		// Token: 0x04000183 RID: 387
		private global::System.Windows.Forms.ToolStripSeparator toolStripSeparator3;

		// Token: 0x04000184 RID: 388
		private global::System.Windows.Forms.ToolStripSeparator toolStripSeparator4;

		// Token: 0x04000185 RID: 389
		private global::System.Windows.Forms.ToolStripSeparator toolStripSeparator5;

		// Token: 0x04000186 RID: 390
		private global::System.Windows.Forms.ToolStripSeparator toolStripSeparator8;

		// Token: 0x04000187 RID: 391
		private global::System.Windows.Forms.ToolStripMenuItem aboutToolStripMenuItem;

		// Token: 0x04000188 RID: 392
		private global::System.Windows.Forms.ToolStripMenuItem fileMenu;

		// Token: 0x04000189 RID: 393
		private global::System.Windows.Forms.ToolStripMenuItem newToolStripMenuItem;

		// Token: 0x0400018A RID: 394
		private global::System.Windows.Forms.ToolStripMenuItem openToolStripMenuItem;

		// Token: 0x0400018B RID: 395
		private global::System.Windows.Forms.ToolStripMenuItem saveToolStripMenuItem;

		// Token: 0x0400018C RID: 396
		private global::System.Windows.Forms.ToolStripMenuItem saveAsToolStripMenuItem;

		// Token: 0x0400018D RID: 397
		private global::System.Windows.Forms.ToolStripMenuItem exitToolStripMenuItem;

		// Token: 0x0400018E RID: 398
		private global::System.Windows.Forms.ToolStripMenuItem toolsMenu;

		// Token: 0x0400018F RID: 399
		private global::System.Windows.Forms.ToolStripMenuItem optionsToolStripMenuItem;

		// Token: 0x04000190 RID: 400
		private global::System.Windows.Forms.ToolStripMenuItem helpMenu;

		// Token: 0x04000191 RID: 401
		private global::System.Windows.Forms.ToolStripButton newToolStripButton;

		// Token: 0x04000192 RID: 402
		private global::System.Windows.Forms.ToolStripButton openToolStripButton;

		// Token: 0x04000193 RID: 403
		private global::System.Windows.Forms.ToolStripButton saveToolStripButton;

		// Token: 0x04000194 RID: 404
		private global::System.Windows.Forms.ToolStripButton printToolStripButton;

		// Token: 0x04000195 RID: 405
		private global::System.Windows.Forms.ToolStripButton printPreviewToolStripButton;

		// Token: 0x04000196 RID: 406
		private global::System.Windows.Forms.ToolStripButton helpToolStripButton;

		// Token: 0x04000197 RID: 407
		private global::System.Windows.Forms.StatusStrip statusStrip;

		// Token: 0x04000198 RID: 408
		private global::System.Windows.Forms.OpenFileDialog openFileDialog1;

		// Token: 0x04000199 RID: 409
		private global::System.Windows.Forms.ToolTip toolTip;

		// Token: 0x0400019A RID: 410
		private global::System.Windows.Forms.ToolStripMenuItem 手动选择端口ToolStripMenuItem;

		// Token: 0x0400019B RID: 411
		private global::System.Windows.Forms.ToolStripStatusLabel CommSelect;

		// Token: 0x0400019C RID: 412
		private global::System.Windows.Forms.ToolStripMenuItem toolStripMenuItem1;

		// Token: 0x0400019D RID: 413
		private global::System.Windows.Forms.ToolStripMenuItem 读频ToolStripMenuItem;

		// Token: 0x0400019E RID: 414
		private global::System.Windows.Forms.ToolStripMenuItem 写频ToolStripMenuItem;

		// Token: 0x0400019F RID: 415
		private global::System.Windows.Forms.ToolStripMenuItem 机型信息ToolStripMenuItem;

		// Token: 0x040001A0 RID: 416
		private global::System.IO.Ports.SerialPort serialPort1;

		// Token: 0x040001A1 RID: 417
		private global::System.Windows.Forms.ToolStripMenuItem 波特率选择ToolStripMenuItem;

		// Token: 0x040001A2 RID: 418
		private global::System.Windows.Forms.ToolStripMenuItem toolStripMenuItem3;

		// Token: 0x040001A3 RID: 419
		private global::System.Windows.Forms.ToolStripMenuItem toolStripMenuItem4;

		// Token: 0x040001A4 RID: 420
		private global::System.Windows.Forms.ToolStripMenuItem toolStripMenuItem5;

		// Token: 0x040001A5 RID: 421
		private global::System.Windows.Forms.ToolStripMenuItem toolStripMenuItem6;

		// Token: 0x040001A6 RID: 422
		private global::System.Windows.Forms.ToolStripMenuItem toolStripMenuItem7;

		// Token: 0x040001A7 RID: 423
		private global::System.Windows.Forms.ToolStripStatusLabel SysTime;

		// Token: 0x040001A8 RID: 424
		private global::System.Windows.Forms.Timer timer1;

		// Token: 0x040001A9 RID: 425
		private global::System.Windows.Forms.ToolStripStatusLabel FileAdd;

		// Token: 0x040001AA RID: 426
		private global::System.Windows.Forms.ToolStripMenuItem set1846S参数ToolStripMenuItem;

		// Token: 0x040001AB RID: 427
		private global::System.Windows.Forms.ToolStripMenuItem 总体参数调节ToolStripMenuItem;

		// Token: 0x040001AC RID: 428
		private global::System.Windows.Forms.ToolStripMenuItem 语言选择ToolStripMenuItem;

		// Token: 0x040001AD RID: 429
		private global::System.Windows.Forms.ToolStripMenuItem 中文ToolStripMenuItem;

		// Token: 0x040001AE RID: 430
		private global::System.Windows.Forms.ToolStripMenuItem 英文ToolStripMenuItem;

		// Token: 0x040001AF RID: 431
		private global::System.Windows.Forms.ToolStripMenuItem 密码ToolStripMenuItem;

		// Token: 0x040001B0 RID: 432
		private global::System.Windows.Forms.ToolStripMenuItem gPS开关ToolStripMenuItem;

		// Token: 0x040001B1 RID: 433
		private global::System.Windows.Forms.ToolStripMenuItem 字库IC提取数据ToolStripMenuItem;

		// Token: 0x040001B2 RID: 434
		private global::System.Windows.Forms.ToolStripMenuItem 简体ToolStripMenuItem;

		// Token: 0x040001B3 RID: 435
		private global::System.Windows.Forms.ToolStripMenuItem 繁体ToolStripMenuItem;

		// Token: 0x040001B4 RID: 436
		private global::System.Windows.Forms.ToolStripMenuItem 自动频率生成ToolStripMenuItem;

		// Token: 0x040001B5 RID: 437
		private global::System.Windows.Forms.ToolStripMenuItem 批写默认值ToolStripMenuItem;

		// Token: 0x040001B6 RID: 438
		private global::System.Windows.Forms.ToolStripMenuItem 是ToolStripMenuItem;

		// Token: 0x040001B7 RID: 439
		private global::System.Windows.Forms.ToolStripMenuItem 否ToolStripMenuItem;

		// Token: 0x040001B8 RID: 440
		private global::System.Windows.Forms.ToolStripMenuItem 生成写频文件ToolStripMenuItem;

		// Token: 0x040001B9 RID: 441
		private global::System.Windows.Forms.ToolStripMenuItem 旧液晶测试模式ToolStripMenuItem;
	}
}
