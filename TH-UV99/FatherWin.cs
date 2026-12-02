using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.IO.Ports;
using System.Reflection;
using System.Text;
using System.Windows.Forms;

namespace _8890DTest
{
	// Token: 0x0200000C RID: 12
	public partial class FatherWin : Form
	{
		// Token: 0x17000002 RID: 2
		// (get) Token: 0x0600014B RID: 331 RVA: 0x0001A4D4 File Offset: 0x000186D4
		// (set) Token: 0x0600014C RID: 332 RVA: 0x0001A4EC File Offset: 0x000186EC
		public int SetCurrentRow
		{
			get
			{
				return this.CurrentRow;
			}
			set
			{
				this.CurrentRow = value;
			}
		}

		// Token: 0x0600014D RID: 333 RVA: 0x0001A4F8 File Offset: 0x000186F8
		public FatherWin()
		{
			string[,] array = new string[2, 6];
			array[0, 0] = "新 建";
			array[0, 1] = "打 开";
			array[0, 2] = "保 存";
			array[0, 3] = "读 频";
			array[0, 4] = "写 频";
			array[0, 5] = " 关 于.....";
			array[1, 0] = "New";
			array[1, 1] = "Open";
			array[1, 2] = "Save";
			array[1, 3] = "Read";
			array[1, 4] = "Write";
			array[1, 5] = " About.....";
			this.toolStripName = array;
			array = new string[2, 6];
			array[0, 0] = "文 件";
			array[0, 1] = "新 建";
			array[0, 2] = "打 开";
			array[0, 3] = "保 存";
			array[0, 4] = "另 存 为 ";
			array[0, 5] = "退 出";
			array[1, 0] = "File";
			array[1, 1] = "New";
			array[1, 2] = "Open";
			array[1, 3] = "Save";
			array[1, 4] = "Save As";
			array[1, 5] = "Exit";
			this.MenuStrip1Name = array;
			array = new string[2, 5];
			array[0, 0] = "编 程";
			array[0, 1] = "读 频";
			array[0, 2] = "写 频";
			array[0, 3] = "编 程 密 码";
			array[0, 4] = "机 型 信 息";
			array[1, 0] = "Program";
			array[1, 1] = "Read";
			array[1, 2] = "Write";
			array[1, 3] = "Program Code";
			array[1, 4] = "Radio Information";
			this.MenuStrip2Name = array;
			array = new string[2, 10];
			array[0, 0] = "设 置";
			array[0, 1] = "选 择 端 口";
			array[0, 2] = "波 特 率 选 择(&B)";
			array[0, 3] = "语 言 选 择";
			array[0, 4] = "中 文(Chinese)";
			array[0, 5] = "英 文(English)";
			array[0, 6] = "新液晶测试模式";
			array[0, 7] = "Set1846S参数";
			array[0, 8] = "旧液晶总体参数调节";
			array[0, 9] = "旧液晶测试模式";
			array[1, 0] = "Setting";
			array[1, 1] = "ComPort Select";
			array[1, 2] = "Bit Rate";
			array[1, 3] = "Language";
			array[1, 4] = "Chinese(中文)";
			array[1, 5] = "English(英 文)";
			array[1, 6] = "New Test mod";
			array[1, 7] = "Set1846S";
			array[1, 8] = "Old Basis Adj";
			array[1, 9] = "Old Test mod";
			this.MenuStrip3Name = array;
			array = new string[2, 2];
			array[0, 0] = "帮 助";
			array[0, 1] = "关 于 ... ...";
			array[1, 0] = "Help";
			array[1, 1] = "About ... ...";
			this.MenuStrip4Name = array;
			array = new string[2, 5];
			array[0, 0] = "当前串口";
			array[0, 1] = "：被占用,请选择其它串口！";
			array[0, 2] = "当前文件禁止修改！请保存为其它名称！";
			array[0, 3] = "软件末注册,请先注册,谢谢！";
			array[0, 4] = "请先读频";
			array[1, 0] = "Comport";
			array[1, 1] = "：Occupancy!";
			array[1, 2] = "File Can Not Edit,Please Save As Other File!";
			array[1, 3] = "Please Regedit SoftWare!";
			array[1, 4] = "Read First！";
			this.MessBoxName = array;
			this.components = null;
			//base..ctor();
			this.InitializeComponent();
			base.StartPosition = FormStartPosition.CenterScreen;
		}

		// Token: 0x0600014E RID: 334 RVA: 0x0001A910 File Offset: 0x00018B10
		private void SaveDialogFilePro()
		{
			SaveFileDialog saveFileDialog = new SaveFileDialog();
			saveFileDialog.RestoreDirectory = true;
			saveFileDialog.Filter = "（*.icf）|*.icf|（*.*）|*.*";
			saveFileDialog.FileName = "ConFile.icf";
			if (saveFileDialog.ShowDialog(this) == DialogResult.OK)
			{
				string a = this.ChinfWin.GiFilePath + "DefaulFile.icf";
				string fileName = saveFileDialog.FileName;
				if (a != fileName)
				{
					this.ChinfWin.GiCurFileName = fileName;
					this.FileAdd.Text = fileName;
					this.ChinfWin.SaveDataFile(fileName);
				}
				else
				{
					string text = this.MessBoxName[Class1.English_En, 2];
					MessageBox.Show(text, Class1.RadioName);
				}
			}
		}

		// Token: 0x0600014F RID: 335 RVA: 0x0001A9D0 File Offset: 0x00018BD0
		private void ShowNewForm(object sender, EventArgs e)
		{
			this.ChinfWin.MdiParent = this;
			this.ChinfWin.Show();
			if (Class1.ReadForDis_En == 0)
			{
				this.ChinfWin.Hide();
			}
			else
			{
				this.ChinfWin.Show();
			}
			this.ChinfWin.WindowState = FormWindowState.Maximized;
			this.ChinfWin.ContrlVisibleDisPro();
			this.ChinfWin.SaveAllDataToTempFile(this.ChinfWin.GiFilePath + "DefaulFile.icf");
			this.FileAdd.Text = "";
			this.ChinfWin.dataGridView1.FirstDisplayedScrollingRowIndex = 0;
			this.ChinfWin.LoadFileDataDisPro();
		}

		// Token: 0x06000150 RID: 336 RVA: 0x0001AA8C File Offset: 0x00018C8C
		private void OpenFile(object sender, EventArgs e)
		{
			this.ChinfWin.MdiParent = this;
			if (Class1.ReadForDis_En == 0)
			{
				this.ChinfWin.Hide();
			}
			else
			{
				this.ChinfWin.Show();
			}
			this.ChinfWin.WindowState = FormWindowState.Maximized;
			this.ChinfWin.ContrlVisibleDisPro();
			this.openFileDialog1.CheckFileExists = true;
			this.openFileDialog1.CheckPathExists = true;
			this.openFileDialog1.Multiselect = true;
			this.openFileDialog1.ReadOnlyChecked = true;
			this.openFileDialog1.ShowHelp = true;
			this.openFileDialog1.Filter = "（*.icf）|*.icf|（*.*）|*.*";
			this.openFileDialog1.FileName = "ConFile.icf";
			this.openFileDialog1.ShowDialog();
		}

		// Token: 0x06000151 RID: 337 RVA: 0x0001AB58 File Offset: 0x00018D58
		private void SaveAsToolStripMenuItem_Click(object sender, EventArgs e)
		{
			this.SaveDialogFilePro();
		}

		// Token: 0x06000152 RID: 338 RVA: 0x0001AB62 File Offset: 0x00018D62
		private void ExitToolsStripMenuItem_Click(object sender, EventArgs e)
		{
			base.Close();
		}

		// Token: 0x06000153 RID: 339 RVA: 0x0001AB6C File Offset: 0x00018D6C
		private void CutToolStripMenuItem_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x06000154 RID: 340 RVA: 0x0001AB6F File Offset: 0x00018D6F
		private void CopyToolStripMenuItem_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x06000155 RID: 341 RVA: 0x0001AB72 File Offset: 0x00018D72
		private void PasteToolStripMenuItem_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x06000156 RID: 342 RVA: 0x0001AB75 File Offset: 0x00018D75
		private void ToolBarToolStripMenuItem_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x06000157 RID: 343 RVA: 0x0001AB78 File Offset: 0x00018D78
		private void StatusBarToolStripMenuItem_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x06000158 RID: 344 RVA: 0x0001AB7B File Offset: 0x00018D7B
		private void CascadeToolStripMenuItem_Click(object sender, EventArgs e)
		{
			base.LayoutMdi(MdiLayout.Cascade);
		}

		// Token: 0x06000159 RID: 345 RVA: 0x0001AB86 File Offset: 0x00018D86
		private void TileVerticalToolStripMenuItem_Click(object sender, EventArgs e)
		{
			base.LayoutMdi(MdiLayout.TileVertical);
		}

		// Token: 0x0600015A RID: 346 RVA: 0x0001AB91 File Offset: 0x00018D91
		private void TileHorizontalToolStripMenuItem_Click(object sender, EventArgs e)
		{
			base.LayoutMdi(MdiLayout.TileHorizontal);
		}

		// Token: 0x0600015B RID: 347 RVA: 0x0001AB9C File Offset: 0x00018D9C
		private void ArrangeIconsToolStripMenuItem_Click(object sender, EventArgs e)
		{
			base.LayoutMdi(MdiLayout.ArrangeIcons);
		}

		// Token: 0x0600015C RID: 348 RVA: 0x0001ABA8 File Offset: 0x00018DA8
		private void CloseAllToolStripMenuItem_Click(object sender, EventArgs e)
		{
			foreach (Form form in base.MdiChildren)
			{
				form.Close();
			}
		}

		// Token: 0x0600015D RID: 349 RVA: 0x0001ABDD File Offset: 0x00018DDD
		private void editMenu_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x0600015E RID: 350 RVA: 0x0001ABE0 File Offset: 0x00018DE0
		private void viewMenu_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x0600015F RID: 351 RVA: 0x0001ABE4 File Offset: 0x00018DE4
		private void MenuResetPro()
		{
			if (Class1.Gibaudradio == "9600")
			{
				this.toolStripMenuItem3.Checked = true;
			}
			else if (Class1.Gibaudradio == "19200")
			{
				this.toolStripMenuItem4.Checked = true;
			}
			else if (Class1.Gibaudradio == "38400")
			{
				this.toolStripMenuItem5.Checked = true;
			}
			else if (Class1.Gibaudradio == "57600")
			{
				this.toolStripMenuItem6.Checked = true;
			}
			else if (Class1.Gibaudradio == "115200")
			{
				this.toolStripMenuItem7.Checked = true;
			}
			else
			{
				Class1.Gibaudradio = "9600";
				this.toolStripMenuItem3.Checked = true;
			}
		}

		// Token: 0x06000160 RID: 352 RVA: 0x0001ACCC File Offset: 0x00018ECC
		private void loadStatusStripPro()
		{
			this.Text = Class1.RadioName;
			this.CommSelect.Text = "COM" + this.CurrentCom;
			this.FileAdd.Text = "";
			this.FileAdd.Spring = true;
			this.FileAdd.BorderSides = (ToolStripStatusLabelBorderSides.Left | ToolStripStatusLabelBorderSides.Right);
			DateTime now = DateTime.Now;
			this.SysTime.Text = now.ToString();
		}

		// Token: 0x06000161 RID: 353 RVA: 0x0001AD54 File Offset: 0x00018F54
		private void loadMenuNameSetPro()
		{
			this.newToolStripButton.Text = this.toolStripName[Class1.English_En, 0];
			this.openToolStripButton.Text = this.toolStripName[Class1.English_En, 1];
			this.saveToolStripButton.Text = this.toolStripName[Class1.English_En, 2];
			this.printToolStripButton.Text = this.toolStripName[Class1.English_En, 3];
			this.printPreviewToolStripButton.Text = this.toolStripName[Class1.English_En, 4];
			this.helpToolStripButton.Text = this.toolStripName[Class1.English_En, 5];
			this.fileMenu.Text = this.MenuStrip1Name[Class1.English_En, 0];
			this.newToolStripMenuItem.Text = this.MenuStrip1Name[Class1.English_En, 1];
			this.openToolStripMenuItem.Text = this.MenuStrip1Name[Class1.English_En, 2];
			this.saveToolStripMenuItem.Text = this.MenuStrip1Name[Class1.English_En, 3];
			this.saveAsToolStripMenuItem.Text = this.MenuStrip1Name[Class1.English_En, 4];
			this.exitToolStripMenuItem.Text = this.MenuStrip1Name[Class1.English_En, 5];
			this.toolStripMenuItem1.Text = this.MenuStrip2Name[Class1.English_En, 0];
			this.读频ToolStripMenuItem.Text = this.MenuStrip2Name[Class1.English_En, 1];
			this.写频ToolStripMenuItem.Text = this.MenuStrip2Name[Class1.English_En, 2];
			this.密码ToolStripMenuItem.Text = this.MenuStrip2Name[Class1.English_En, 3];
			this.机型信息ToolStripMenuItem.Text = this.MenuStrip2Name[Class1.English_En, 4];
			this.toolsMenu.Text = this.MenuStrip3Name[Class1.English_En, 0];
			this.手动选择端口ToolStripMenuItem.Text = this.MenuStrip3Name[Class1.English_En, 1];
			this.波特率选择ToolStripMenuItem.Text = this.MenuStrip3Name[Class1.English_En, 2];
			this.语言选择ToolStripMenuItem.Text = this.MenuStrip3Name[Class1.English_En, 3];
			this.中文ToolStripMenuItem.Text = this.MenuStrip3Name[Class1.English_En, 4];
			this.英文ToolStripMenuItem.Text = this.MenuStrip3Name[Class1.English_En, 5];
			this.optionsToolStripMenuItem.Text = this.MenuStrip3Name[Class1.English_En, 6];
			this.set1846S参数ToolStripMenuItem.Text = this.MenuStrip3Name[Class1.English_En, 7];
			this.总体参数调节ToolStripMenuItem.Text = this.MenuStrip3Name[Class1.English_En, 8];
			this.旧液晶测试模式ToolStripMenuItem.Text = this.MenuStrip3Name[Class1.English_En, 9];
			this.helpMenu.Text = this.MenuStrip4Name[Class1.English_En, 0];
			this.aboutToolStripMenuItem.Text = this.MenuStrip4Name[Class1.English_En, 1];
		}

		// Token: 0x06000162 RID: 354 RVA: 0x0001B0AC File Offset: 0x000192AC
		public static void GetSettingFilePro(string FileNameTemp)
		{
			if (!File.Exists(FileNameTemp))
			{
				using (FileStream fileStream = File.Create(FileNameTemp))
				{
					string s = "[setup]\rlanguage=english\r\ntestmode=0\r\nFactory=0\r\npassword=0\r\nRadioName=TH-8600\r\nCompanyName=TYT INC.(C)\r\nSoftVer=Ver1.0\r\nCompleteTime=2016.08.05\rCOMSelect=COM4\rBaudradio=57600\r\nGpsmode=Disable\r\nlanguagemenu=1\r\njstdefault=0\r\nvoiceencrypt=1\r\ntimesetting=0\r\ngpssystem=0\r\r";
					byte[] bytes = new UTF8Encoding(true).GetBytes(s);
					fileStream.Write(bytes, 0, bytes.Length);
				}
			}
		}

		// Token: 0x06000163 RID: 355 RVA: 0x0001B114 File Offset: 0x00019314
		private void GetSettingFielPro()
		{
			FatherWin.GetSettingFilePro("setting.ini");
			string text = Class1.ReadFileDataPro("setting.ini");
			string[] array = text.Split(new char[]
			{
				'\r'
			});
			int num = Class1.LookStringPt(array[1], "=");
			string text2 = array[1].Substring(num + 1, array[1].Length - num - 1);
			Class1.English_En = 0;
			this.中文ToolStripMenuItem.Checked = true;
			this.英文ToolStripMenuItem.Checked = false;
			if (text2 == "english")
			{
				this.中文ToolStripMenuItem.Checked = false;
				this.英文ToolStripMenuItem.Checked = true;
				Class1.English_En = 1;
			}
			num = Class1.LookStringPt(array[2], "=");
			text2 = array[2].Substring(num + 1, array[2].Length - num - 1);
			Class1.GbTestModEn = false;
			if (text2 == "TestAll")
			{
				Class1.GbTestModEn = true;
			}
			num = Class1.LookStringPt(array[3], "=");
			text2 = array[3].Substring(num + 1, array[3].Length - num - 1);
			Class1.FactoryEn = false;
			if (text2 == "FactoryEn")
			{
				Class1.FactoryEn = true;
			}
			num = Class1.LookStringPt(array[5], "=");
			text2 = array[5].Substring(num + 1, array[5].Length - num - 1);
			Class1.RadioName = text2;
			num = Class1.LookStringPt(array[6], "=");
			text2 = array[6].Substring(num + 1, array[6].Length - num - 1);
			Class1.CompanyName = text2;
			num = Class1.LookStringPt(array[7], "=");
			text2 = array[7].Substring(num + 1, array[7].Length - num - 1);
			num = Class1.LookStringPt(array[8], "=");
			text2 = array[8].Substring(num + 1, array[8].Length - num - 1);
			num = Class1.LookStringPt(array[9], "=");
			text2 = array[9].Substring(num + 1, array[9].Length - num - 1);
			text2 = text2.Substring(3, text2.Length - 3);
			this.CurrentCom = (int)Convert.ToInt16(text2, 10);
			num = Class1.LookStringPt(array[10], "=");
			Class1.Gibaudradio = array[10].Substring(num + 1, array[10].Length - num - 1);
			num = Class1.LookStringPt(array[11], "=");
			text2 = array[11].Substring(num + 1, array[11].Length - num - 1);
			Class1.GpsEable = text2;
			num = Class1.LookStringPt(array[12], "=");
			text2 = array[12].Substring(num + 1, array[12].Length - num - 1);
			Class1.LanguageDisEable = text2;
			num = Class1.LookStringPt(array[13], "=");
			text2 = array[13].Substring(num + 1, array[13].Length - num - 1);
			if (text2 == "ARRVIN")
			{
				Class1.LanguageDisEable = "Enable1";
				Class1.FactoryEn = true;
				Class1.GbTestModEn = true;
				Class1.GbOwnUsedEn = true;
			}
			else
			{
				Class1.GbOwnUsedEn = false;
			}
			num = Class1.LookStringPt(array[17], "=");
			text2 = array[17].Substring(num + 1, array[17].Length - num - 1);
			Class1.GIFontSel = 0;
			this.简体ToolStripMenuItem.Checked = true;
			this.繁体ToolStripMenuItem.Checked = false;
			if (text2 == "Traditional")
			{
				this.简体ToolStripMenuItem.Checked = false;
				this.繁体ToolStripMenuItem.Checked = true;
				Class1.GIFontSel = 1;
			}
			num = Class1.LookStringPt(array[18], "=");
			text2 = array[18].Substring(num + 1, array[18].Length - num - 1);
			Class1.ReadForDis_En = 0;
			if (text2 == "Off Course")
			{
				Class1.ReadForDis_En = 1;
			}
			num = Class1.LookStringPt(array[19], "=");
			text2 = array[19].Substring(num + 1, array[19].Length - num - 1);
			Class1.ReadForWrite_En = 0;
			if (text2 == "Yes1")
			{
				Class1.ReadForWrite_En = 1;
			}
			num = Class1.LookStringPt(array[20], "=");
			text2 = array[20].Substring(num + 1, array[20].Length - num - 1);
			if (text2 == "true")
			{
				Class1.GbAutoWriteEn = true;
			}
			else
			{
				Class1.GbAutoWriteEn = false;
			}
			num = Class1.LookStringPt(array[21], "=");
			text2 = array[21].Substring(num + 1, array[21].Length - num - 1);
			if (text2 == "false")
			{
				Class1.GbRadioVisable = false;
			}
			else
			{
				Class1.GbRadioVisable = true;
			}
			num = Class1.LookStringPt(array[22], "=");
			text2 = array[22].Substring(num + 1, array[22].Length - num - 1);
			if (text2 == "true")
			{
				Class1.GbBlueEn = true;
			}
			else if (Class1.FactoryEn || Class1.GbTestModEn || Class1.GbOwnUsedEn)
			{
				Class1.GbBlueEn = true;
			}
			else
			{
				Class1.GbBlueEn = false;
			}
			num = Class1.LookStringPt(array[23], "=");
			text2 = array[23].Substring(num + 1, array[23].Length - num - 1);
			if (text2 == "true")
			{
				Class1.GbMicLevEn = true;
			}
			else if (Class1.FactoryEn || Class1.GbTestModEn || Class1.GbOwnUsedEn)
			{
				Class1.GbMicLevEn = true;
			}
			else
			{
				Class1.GbMicLevEn = false;
			}
			num = Class1.LookStringPt(array[24], "=");
			text2 = array[24].Substring(num + 1, array[24].Length - num - 1);
			if (text2 == "true")
			{
				Class1.GbKeyFunEn = true;
			}
			else if (Class1.FactoryEn || Class1.GbTestModEn || Class1.GbOwnUsedEn)
			{
				Class1.GbKeyFunEn = true;
			}
			else
			{
				Class1.GbKeyFunEn = false;
			}
		}

		// Token: 0x06000164 RID: 356 RVA: 0x0001B748 File Offset: 0x00019948
		private void SaveIcoFilePro()
		{
			string path = "logo.ico";
			Icon icon = base.Icon;
			FileStream fileStream = new FileStream(path, FileMode.Create, FileAccess.Write);
			icon.Save(fileStream);
			fileStream.Flush();
			fileStream.Close();
		}

		// Token: 0x06000165 RID: 357 RVA: 0x0001B784 File Offset: 0x00019984
		private void MDIParent1_Load(object sender, EventArgs e)
		{
			Class1.ReadForWrite_En = 0;
			this.GetSettingFielPro();
			string completeTime = File.GetLastWriteTime(base.GetType().Assembly.Location).ToString();
			string softVer = Assembly.GetExecutingAssembly().GetName().Version.ToString();
			Class1.SoftVer = softVer;
			Class1.CompleteTime = completeTime;
			if (Class1.GbTestModEn || Class1.FactoryEn)
			{
                string text = System.IO.Path.Combine(Application.StartupPath, "SetUV88.dll");
				if (!File.Exists(text))
				{
					string text2 = this.MessBoxName[Class1.English_En, 3];
					MessageBox.Show(text2, Class1.RadioName);
					RegditWin regditWin = new RegditWin();
					regditWin.FileNameTemp = text;
					regditWin.ShowDialog(this);
					regditWin.Dispose();
				}
				if (!File.Exists(text))
				{
					base.Close();
					return;
				}
			}
			if (!File.Exists("logo.ico"))
			{
				this.SaveIcoFilePro();
			}
			this.FileAdd.Text = "0";
			this.ChinfWin.GiFilePath = AppDomain.CurrentDomain.BaseDirectory;
			Class1.MainFilePath = this.ChinfWin.GiFilePath;
			base.Icon = new Icon(Class1.MainFilePath + "logo.ico");
			this.helpToolStripButton.Image = Image.FromFile("pictureBoxImag.jpg");
			this.loadMenuNameSetPro();
			this.FileAdd.Text = "0";
			Class1.FatherWinClos = false;
			Class1.GetFreDefFilePro("DefaulFile.icf");
			string text3 = Class1.ReadFileDataPro("DefaulFile.icf");
			string[] n = text3.Split(new char[]
			{
				'\r'
			});
			Class1.AutoFileAdd_nPro("DefaulFile.icf", n);
			this.ChinfWin.MdiParent = this;
			this.ChinfWin.WindowState = FormWindowState.Maximized;
			this.ChinfWin.Show();
			this.MenuResetPro();
			this.loadStatusStripPro();
			this.timer1.Interval = 500;
			this.timer1.Enabled = true;
			if (!Class1.FactoryEn)
			{
				this.旧液晶测试模式ToolStripMenuItem.Visible = false;
				this.生成写频文件ToolStripMenuItem.Visible = false;
				this.总体参数调节ToolStripMenuItem.Visible = false;
			}
			else
			{
				this.旧液晶测试模式ToolStripMenuItem.Visible = true;
				this.生成写频文件ToolStripMenuItem.Visible = true;
				this.总体参数调节ToolStripMenuItem.Visible = true;
				Class1.ReadForDis_En = 1;
				Class1.ReadForWrite_En = 1;
			}
			if (!Class1.GbTestModEn)
			{
				this.旧液晶测试模式ToolStripMenuItem.Visible = false;
				this.批写默认值ToolStripMenuItem.Visible = false;
				this.optionsToolStripMenuItem.Visible = false;
				this.set1846S参数ToolStripMenuItem.Visible = false;
			}
			else
			{
				this.批写默认值ToolStripMenuItem.Visible = false;
				this.optionsToolStripMenuItem.Visible = true;
				this.set1846S参数ToolStripMenuItem.Visible = false;
				this.旧液晶测试模式ToolStripMenuItem.Visible = true;
			}
			if (Class1.LanguageDisEable == "Enable1")
			{
				this.语言选择ToolStripMenuItem.Visible = true;
			}
			else
			{
				this.语言选择ToolStripMenuItem.Visible = false;
			}
			this.语言选择ToolStripMenuItem.Visible = Class1.GbTestModEn;
			this.是ToolStripMenuItem.Checked = Class1.GbAutoWriteEn;
			if (!Class1.GbAutoWriteEn)
			{
				this.否ToolStripMenuItem.Checked = true;
			}
			if (Class1.GbOwnUsedEn)
			{
				this.自动频率生成ToolStripMenuItem.Visible = true;
				this.语言选择ToolStripMenuItem.Visible = true;
				this.optionsToolStripMenuItem.Visible = true;
				this.set1846S参数ToolStripMenuItem.Visible = false;
				this.字库IC提取数据ToolStripMenuItem.Visible = true;
				Class1.ReadForWrite_En = 1;
				this.批写默认值ToolStripMenuItem.Visible = false;
				this.生成写频文件ToolStripMenuItem.Visible = true;
			}
			if (Class1.English_En == 0)
			{
				Class1.ReadForWrite_En = 1;
				Class1.ReadForDis_En = 1;
			}
			if (Class1.ReadForDis_En == 0)
			{
				this.ChinfWin.Hide();
			}
			else
			{
				this.ChinfWin.Show();
			}
			this.UpdateTextPosition();
		}

		// Token: 0x06000166 RID: 358 RVA: 0x0001BBB0 File Offset: 0x00019DB0
		private void openFileDialog1_FileOk(object sender, CancelEventArgs e)
		{
			Class1.ReadForDis_En = 1;
			this.ChinfWin.Show();
			this.ChinfWin.SaveAllDataToTempFile1(this.openFileDialog1.FileName);
			this.ChinfWin.dataGridView1.FirstDisplayedScrollingRowIndex = 0;
			this.FileAdd.Text = this.openFileDialog1.FileName;
			this.ChinfWin.Show();
			this.ChinfWin.LoadFileDataDisPro();
		}

		// Token: 0x06000167 RID: 359 RVA: 0x0001BC28 File Offset: 0x00019E28
		private void MDIParent1_FormClosed(object sender, FormClosedEventArgs e)
		{
			File.Delete(this.ChinfWin.GiFileName);
			string text = this.ChinfWin.GiFileName;
			text += ".bak";
			File.Delete(text);
		}

		// Token: 0x06000168 RID: 360 RVA: 0x0001BC68 File Offset: 0x00019E68
		private void saveToolStripMenuItem_Click(object sender, EventArgs e)
		{
			string text = this.ChinfWin.GiCurFileName;
			this.ChinfWin.ContrlVisibleDisPro();
			int length = "DefaulFile.icf".Length;
			if (text.Length >= length)
			{
				text = text.Substring(text.Length - length, length);
				if (text == "DefaulFile.icf")
				{
					this.SaveDialogFilePro();
				}
				else
				{
					this.ChinfWin.SaveDataFile(this.ChinfWin.GiCurFileName);
				}
			}
			else
			{
				this.ChinfWin.SaveDataFile(text);
			}
		}

		// Token: 0x06000169 RID: 361 RVA: 0x0001BD60 File Offset: 0x00019F60
		private void RfeRangChk()
		{
			int[,] array = new int[,]
			{
				{
					136,
					240,
					400,
					400,
					200,
					245,
					144,
					144,
					420,
					430,
					430,
					430
				},
				{
					174,
					260,
					480,
					520,
					260,
					246,
					146,
					148,
					450,
					432,
					440,
					450
				}
			};
			for (int i = 0; i <= 11; i++)
			{
				array[0, i] *= 100000;
				array[1, i] *= 100000;
			}
			if (Class1.FreBandData[0, 0] >= array[0, 7] && Class1.FreBandData[0, 1] <= array[1, 7])
			{
				if (Class1.FreBandData[2, 0] >= array[0, 8] && Class1.FreBandData[2, 1] <= array[1, 8])
				{
					Class1.Vfo_En = 0;
				}
				else
				{
					Class1.Vfo_En = 1;
				}
			}
			else
			{
				Class1.Vfo_En = 1;
			}
		}

		// Token: 0x0600016A RID: 362 RVA: 0x0001BE4C File Offset: 0x0001A04C
		private void ReadCommunicationPro(object sender, EventArgs e)
		{
			try
			{
				this.ChinfWinComDisablePro();
				this.serialPort1.PortName = "COM" + this.CurrentCom;
				this.serialPort1.Open();
				this.serialPort1.Close();
				TongXun tongXun = new TongXun();
				tongXun.GbReadMod = true;
				tongXun.GbWriteMod = false;
				tongXun.GiFilePathName = this.ChinfWin.GiFilePath + "ConTempFile.icf";
				tongXun.CurrentCom = this.CurrentCom;
				tongXun.ShowDialog(this);
				if (tongXun.R_W_Succeed)
				{
					Class1.ReadForWrite_En = 1;
					Class1.ReadForDis_En = 1;
					this.ChinfWin.Show();
					this.ChinfWin.dataGridView1.FirstDisplayedScrollingRowIndex = 0;
					this.ChinfWin.LoadFileDataDisPro();
					this.RfeRangChk();
				}
			}
			catch
			{
				string text = this.MessBoxName[Class1.English_En, 0] + this.CurrentCom + this.MessBoxName[Class1.English_En, 1];
				MessageBox.Show(text, Class1.RadioName);
				this.手动选择端口ToolStripMenuItem_Click(sender, e);
			}
		}

		// Token: 0x0600016B RID: 363 RVA: 0x0001BF8C File Offset: 0x0001A18C
		private void UpdateTextPosition()
		{
			Graphics graphics = base.CreateGraphics();
			double num = (double)((float)(base.Width / 2) - graphics.MeasureString(this.Text.Trim(), this.Font).Width / 2f);
			double num2 = (double)graphics.MeasureString(" ", this.Font).Width;
			string str = " ";
			double num3 = 0.0;
			while (num3 + num2 < num)
			{
				str += " ";
				num3 += num2;
			}
			this.Text = str + this.Text.Trim();
		}

		// Token: 0x0600016C RID: 364 RVA: 0x0001C03C File Offset: 0x0001A23C
		private void ChinfWinComDisablePro()
		{
			this.ChinfWin.comboBox1.Visible = false;
			this.ChinfWin.comboBox2.Visible = false;
			this.ChinfWin.comboBox3.Visible = false;
			this.ChinfWin.textBox1.Visible = false;
		}

		// Token: 0x0600016D RID: 365 RVA: 0x0001C094 File Offset: 0x0001A294
		private void WriteCommunicationPro(object sender, EventArgs e)
		{
			try
			{
				this.ChinfWinComDisablePro();
				if (Class1.GbOwnUsedEn || Class1.FactoryEn || Class1.ReadForWrite_En == 1)
				{
					this.serialPort1.PortName = "COM" + this.CurrentCom;
					this.serialPort1.Open();
					this.serialPort1.Close();
					new TongXun
					{
						GbWriteMod = true,
						GbReadMod = false,
						GiFilePathName = this.ChinfWin.GiFilePath + "ConTempFile.icf",
						CurrentCom = this.CurrentCom
					}.ShowDialog(this);
				}
				else
				{
					string text = this.MessBoxName[Class1.English_En, 4];
					MessageBox.Show(text, Class1.RadioName);
				}
			}
			catch
			{
				string text = this.MessBoxName[Class1.English_En, 0] + this.CurrentCom + this.MessBoxName[Class1.English_En, 1];
				MessageBox.Show(text, Class1.RadioName);
				this.手动选择端口ToolStripMenuItem_Click(sender, e);
			}
		}

		// Token: 0x0600016E RID: 366 RVA: 0x0001C1D0 File Offset: 0x0001A3D0
		private void 端口设置ToolStripMenuItem_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x0600016F RID: 367 RVA: 0x0001C1D4 File Offset: 0x0001A3D4
		private void 手动选择端口ToolStripMenuItem_Click(object sender, EventArgs e)
		{
			ComSet comSet = new ComSet();
			comSet.StrPath = this.ChinfWin.GiFilePath + "setting.ini";
			comSet.ShowDialog(this);
			this.CurrentCom = comSet.ChNumBer;
			this.CommSelect.Text = "COM" + this.CurrentCom.ToString();
		}

		// Token: 0x06000170 RID: 368 RVA: 0x0001C238 File Offset: 0x0001A438
		private void helpToolStripButton_Click(object sender, EventArgs e)
		{
			company_Information company_Information = new company_Information();
			company_Information.ShowDialog(this);
		}

		// Token: 0x06000171 RID: 369 RVA: 0x0001C254 File Offset: 0x0001A454
		private void menuStrip_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
		{
		}

		// Token: 0x06000172 RID: 370 RVA: 0x0001C257 File Offset: 0x0001A457
		private void toolBar1_ButtonClick(object sender, ToolBarButtonClickEventArgs e)
		{
		}

		// Token: 0x06000173 RID: 371 RVA: 0x0001C25C File Offset: 0x0001A45C
		private void SelectBaudradioPro()
		{
			if (this.toolStripMenuItem3.Checked)
			{
				Class1.Gibaudradio = "9600";
			}
			else if (this.toolStripMenuItem4.Checked)
			{
				Class1.Gibaudradio = "19200";
			}
			else if (this.toolStripMenuItem5.Checked)
			{
				Class1.Gibaudradio = "38400";
			}
			else if (this.toolStripMenuItem6.Checked)
			{
				Class1.Gibaudradio = "57600";
			}
			else if (this.toolStripMenuItem7.Checked)
			{
				Class1.Gibaudradio = "115200";
			}
			string giFileNameTemp = Class1.MainFilePath + "setting.ini";
			string text = Class1.ReadFileDataPro(giFileNameTemp);
			string[] array = text.Split(new char[]
			{
				'\r'
			});
			array[10] = "Baudradio=" + Class1.Gibaudradio;
			Class1.SaveFileDataPro(Class1.MainFilePath + "setting.ini", array);
		}

		// Token: 0x06000174 RID: 372 RVA: 0x0001C358 File Offset: 0x0001A558
		private void toolStripMenuItem4_Click(object sender, EventArgs e)
		{
			this.toolStripMenuItem3.Checked = false;
			this.toolStripMenuItem4.Checked = true;
			this.toolStripMenuItem5.Checked = false;
			this.toolStripMenuItem6.Checked = false;
			this.toolStripMenuItem7.Checked = false;
			this.SelectBaudradioPro();
		}

		// Token: 0x06000175 RID: 373 RVA: 0x0001C3B0 File Offset: 0x0001A5B0
		private void toolStripMenuItem3_Click(object sender, EventArgs e)
		{
			this.toolStripMenuItem3.Checked = true;
			this.toolStripMenuItem4.Checked = false;
			this.toolStripMenuItem5.Checked = false;
			this.toolStripMenuItem6.Checked = false;
			this.toolStripMenuItem7.Checked = false;
			this.SelectBaudradioPro();
		}

		// Token: 0x06000176 RID: 374 RVA: 0x0001C408 File Offset: 0x0001A608
		private void toolStripMenuItem5_Click(object sender, EventArgs e)
		{
			this.toolStripMenuItem3.Checked = false;
			this.toolStripMenuItem4.Checked = false;
			this.toolStripMenuItem5.Checked = true;
			this.toolStripMenuItem6.Checked = false;
			this.toolStripMenuItem7.Checked = false;
			this.SelectBaudradioPro();
		}

		// Token: 0x06000177 RID: 375 RVA: 0x0001C460 File Offset: 0x0001A660
		private void toolStripMenuItem6_Click(object sender, EventArgs e)
		{
			this.toolStripMenuItem3.Checked = false;
			this.toolStripMenuItem4.Checked = false;
			this.toolStripMenuItem5.Checked = false;
			this.toolStripMenuItem6.Checked = true;
			this.toolStripMenuItem7.Checked = false;
			this.SelectBaudradioPro();
		}

		// Token: 0x06000178 RID: 376 RVA: 0x0001C4B8 File Offset: 0x0001A6B8
		private void toolStripMenuItem7_Click(object sender, EventArgs e)
		{
			this.toolStripMenuItem3.Checked = false;
			this.toolStripMenuItem4.Checked = false;
			this.toolStripMenuItem5.Checked = false;
			this.toolStripMenuItem6.Checked = false;
			this.toolStripMenuItem7.Checked = true;
			this.SelectBaudradioPro();
		}

		// Token: 0x06000179 RID: 377 RVA: 0x0001C510 File Offset: 0x0001A710
		private void timer1_Tick(object sender, EventArgs e)
		{
			DateTime now = DateTime.Now;
			this.SysTime.Text = now.ToString();
		}

		// Token: 0x0600017A RID: 378 RVA: 0x0001C540 File Offset: 0x0001A740
		private void optionsToolStripMenuItem_Click(object sender, EventArgs e)
		{
			AdjWin adjWin = new AdjWin();
			adjWin.ShowDialog(this);
		}

		// Token: 0x0600017B RID: 379 RVA: 0x0001C55C File Offset: 0x0001A75C
		private void set1846S参数ToolStripMenuItem_Click(object sender, EventArgs e)
		{
			new Set_18461S
			{
				BaudRadio = Class1.Gibaudradio
			}.ShowDialog(this);
		}

		// Token: 0x0600017C RID: 380 RVA: 0x0001C583 File Offset: 0x0001A783
		private void FatherWin_FormClosing(object sender, FormClosingEventArgs e)
		{
			e.Cancel = false;
		}

		// Token: 0x0600017D RID: 381 RVA: 0x0001C590 File Offset: 0x0001A790
		private void aboutToolStripMenuItem_Click(object sender, EventArgs e)
		{
			company_Information company_Information = new company_Information();
			company_Information.ShowDialog(this);
		}

		// Token: 0x0600017E RID: 382 RVA: 0x0001C5AC File Offset: 0x0001A7AC
		private void cmx138Set参数ToolStripMenuItem_Click(object sender, EventArgs e)
		{
			new Cmx138Set
			{
				BaudRadio = Class1.Gibaudradio
			}.ShowDialog(this);
		}

		// Token: 0x0600017F RID: 383 RVA: 0x0001C5D4 File Offset: 0x0001A7D4
		private void 总体参数调节ToolStripMenuItem_Click(object sender, EventArgs e)
		{
			new 模拟参数总体调节
			{
				BaudRadio = Class1.Gibaudradio,
				CurrentCom = this.CurrentCom
			}.ShowDialog(this);
		}

		// Token: 0x06000180 RID: 384 RVA: 0x0001C608 File Offset: 0x0001A808
		private void chgLanguaePeo()
		{
			string text = this.ChinfWin.GiFilePath + "setting.ini";
			string text2 = Class1.ReadFileDataPro(text);
			string[] array = text2.Split(new char[]
			{
				'\r'
			});
			if (Class1.English_En == 1)
			{
				text = "language=english";
			}
			else
			{
				text = "language=chinese";
			}
			array[1] = text;
			Class1.SaveFileDataPro(Class1.MainFilePath + "setting.ini", array);
		}

		// Token: 0x06000181 RID: 385 RVA: 0x0001C680 File Offset: 0x0001A880
		private void 英文ToolStripMenuItem_Click(object sender, EventArgs e)
		{
			this.中文ToolStripMenuItem.Checked = false;
			this.英文ToolStripMenuItem.Checked = true;
			Class1.English_En = 1;
			this.loadMenuNameSetPro();
			this.ChinfWin.LanguageChgSetPro();
			this.chgLanguaePeo();
		}

		// Token: 0x06000182 RID: 386 RVA: 0x0001C6BD File Offset: 0x0001A8BD
		private void 中文ToolStripMenuItem_Click(object sender, EventArgs e)
		{
			this.中文ToolStripMenuItem.Checked = true;
			this.英文ToolStripMenuItem.Checked = false;
			Class1.English_En = 0;
			this.loadMenuNameSetPro();
			this.ChinfWin.LanguageChgSetPro();
			this.chgLanguaePeo();
		}

		// Token: 0x06000183 RID: 387 RVA: 0x0001C6FC File Offset: 0x0001A8FC
		private void 密码ToolStripMenuItem_Click(object sender, EventArgs e)
		{
			new 编程密码
			{
				GiFileName1 = this.ChinfWin.GiFileName
			}.ShowDialog(this);
		}

		// Token: 0x06000184 RID: 388 RVA: 0x0001C72C File Offset: 0x0001A92C
		private void GpsButtonPro()
		{
			string text = this.ChinfWin.GiFilePath + "setting.ini";
			string text2 = Class1.ReadFileDataPro(text);
			string[] array = text2.Split(new char[]
			{
				'\r'
			});
			if (Class1.GpsEable == "Enable")
			{
				text = "Gpsmode=Disable";
				Class1.GpsEable = "Disable";
			}
			else
			{
				text = "Gpsmode=Enable";
				Class1.GpsEable = "Enable";
			}
			array[11] = text;
			Class1.SaveFileDataPro(Class1.MainFilePath + "setting.ini", array);
		}

		// Token: 0x06000185 RID: 389 RVA: 0x0001C7C4 File Offset: 0x0001A9C4
		private void gPS开关ToolStripMenuItem_Click(object sender, EventArgs e)
		{
			this.GpsButtonPro();
		}

		// Token: 0x06000186 RID: 390 RVA: 0x0001C7D0 File Offset: 0x0001A9D0
		private void 天翼写频软件接口ToolStripMenuItem_Click(object sender, EventArgs e)
		{
			if (FatherWin.p == null)
			{
				FatherWin.p = new Process();
				FatherWin.p.StartInfo.FileName = "Test.exe";
				base.Hide();
				FatherWin.p.Start();
				FatherWin.p.WaitForExit();
				base.Show();
			}
			else if (FatherWin.p.HasExited)
			{
				base.Hide();
				FatherWin.p.Start();
				FatherWin.p.WaitForExit();
				base.Show();
			}
			FatherWin.p.StartInfo.WindowStyle = ProcessWindowStyle.Normal;
		}

		// Token: 0x06000187 RID: 391 RVA: 0x0001C880 File Offset: 0x0001AA80
		private void 字库IC提取数据ToolStripMenuItem_Click(object sender, EventArgs e)
		{
			字库IC提取数据 字库IC提取数据 = new 字库IC提取数据();
			字库IC提取数据.ShowDialog(this);
		}

		// Token: 0x06000188 RID: 392 RVA: 0x0001C89C File Offset: 0x0001AA9C
		private void toolStripMenuItem8_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x06000189 RID: 393 RVA: 0x0001C8A0 File Offset: 0x0001AAA0
		private void chgLanguae_Tra_SimplePro()
		{
			string text = this.ChinfWin.GiFilePath + "setting.ini";
			string text2 = Class1.ReadFileDataPro(text);
			string[] array = text2.Split(new char[]
			{
				'\r'
			});
			if (Class1.GIFontSel == 1)
			{
				text = "Chinese=Traditional";
			}
			else
			{
				text = "Chinese=Simple";
			}
			array[17] = text;
			Class1.SaveFileDataPro(Class1.MainFilePath + "setting.ini", array);
		}

		// Token: 0x0600018A RID: 394 RVA: 0x0001C919 File Offset: 0x0001AB19
		private void 简体ToolStripMenuItem_Click(object sender, EventArgs e)
		{
			Class1.GIFontSel = 0;
			this.简体ToolStripMenuItem.Checked = true;
			this.繁体ToolStripMenuItem.Checked = false;
			this.chgLanguae_Tra_SimplePro();
		}

		// Token: 0x0600018B RID: 395 RVA: 0x0001C943 File Offset: 0x0001AB43
		private void 繁体ToolStripMenuItem_Click(object sender, EventArgs e)
		{
			Class1.GIFontSel = 1;
			this.繁体ToolStripMenuItem.Checked = true;
			this.简体ToolStripMenuItem.Checked = false;
			this.chgLanguae_Tra_SimplePro();
		}

		// Token: 0x0600018C RID: 396 RVA: 0x0001C96D File Offset: 0x0001AB6D
		private void 自动频率生成ToolStripMenuItem_Click(object sender, EventArgs e)
		{
			Class1.AutoChSet(156.05, "E:\\1234\\8890DTest\\8890DTest\\bin\\Debug\\ConTempFile.icf");
			this.saveToolStripMenuItem_Click(sender, e);
		}

		// Token: 0x0600018D RID: 397 RVA: 0x0001C990 File Offset: 0x0001AB90
		private void chgTestmodPro()
		{
			string text = this.ChinfWin.GiFilePath + "setting.ini";
			string text2 = Class1.ReadFileDataPro(text);
			string[] array = text2.Split(new char[]
			{
				'\r'
			});
			if (!Class1.GbAutoWriteEn)
			{
				text = "TestModFirst=false";
			}
			else
			{
				text = "TestModFirst=true";
			}
			array[20] = text;
			Class1.SaveFileDataPro(Class1.MainFilePath + "setting.ini", array);
		}

		// Token: 0x0600018E RID: 398 RVA: 0x0001CA03 File Offset: 0x0001AC03
		private void 否ToolStripMenuItem_Click(object sender, EventArgs e)
		{
			this.否ToolStripMenuItem.Checked = true;
			this.是ToolStripMenuItem.Checked = false;
			Class1.GbAutoWriteEn = false;
			this.chgTestmodPro();
		}

		// Token: 0x0600018F RID: 399 RVA: 0x0001CA2D File Offset: 0x0001AC2D
		private void 是ToolStripMenuItem_Click(object sender, EventArgs e)
		{
			this.否ToolStripMenuItem.Checked = false;
			this.是ToolStripMenuItem.Checked = true;
			Class1.GbAutoWriteEn = true;
			this.chgTestmodPro();
		}

		// Token: 0x06000190 RID: 400 RVA: 0x0001CA58 File Offset: 0x0001AC58
		private void 生成写频文件ToolStripMenuItem_Click(object sender, EventArgs e)
		{
			ChinfDetail_2 chinfDetail_ = new ChinfDetail_2();
			chinfDetail_.GiFileName1 = this.ChinfWin.GiFileName;
			chinfDetail_.ShowDialog(this);
			chinfDetail_.Dispose();
			this.ChinfWin.Show();
			this.ChinfWin.LoadFileDataDisPro();
		}

		// Token: 0x06000191 RID: 401 RVA: 0x0001CAA4 File Offset: 0x0001ACA4
		private void 旧液晶测试模式ToolStripMenuItem_Click(object sender, EventArgs e)
		{
			new TestModWin
			{
				BaudRadio = Class1.Gibaudradio,
				CurrentCom = this.CurrentCom
			}.ShowDialog(this);
		}

		// Token: 0x04000174 RID: 372
		private ChInformtion ChinfWin = new ChInformtion();

		// Token: 0x04000175 RID: 373
		private int CurrentRow = 12;

		// Token: 0x04000176 RID: 374
		private int CurrentCom = 1;

		// Token: 0x04000177 RID: 375
		private string[,] toolStripName;

		// Token: 0x04000178 RID: 376
		private string[,] MenuStrip1Name;

		// Token: 0x04000179 RID: 377
		private string[,] MenuStrip2Name;

		// Token: 0x0400017A RID: 378
		private string[,] MenuStrip3Name;

		// Token: 0x0400017B RID: 379
		private string[,] MenuStrip4Name;

		// Token: 0x0400017C RID: 380
		private string[,] MessBoxName;

		// Token: 0x0400017D RID: 381
		private static Process p;
	}
}
