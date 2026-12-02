using System;
using System.ComponentModel;
using System.Drawing;
using System.IO.Ports;
using System.Threading;
using System.Timers;
using System.Windows.Forms;

namespace _8890DTest
{
	// Token: 0x02000013 RID: 19
	public partial class Set_18461S : Form
	{
		// Token: 0x06000231 RID: 561 RVA: 0x0003F508 File Offset: 0x0003D708
		public Set_18461S()
		{
			string[,] array = new string[55, 6];
			array[0, 0] = "1";
			array[0, 1] = "频率微调";
			array[0, 2] = "255";
			array[0, 3] = "202";
			array[0, 4] = "400M+25KHZ";
			array[0, 5] = "否";
			array[1, 0] = "2";
			array[1, 1] = "接收调谐1";
			array[1, 2] = "255";
			array[1, 3] = "202";
			array[1, 4] = "400M+25KHZ";
			array[1, 5] = "否";
			array[2, 0] = "3";
			array[2, 1] = "接收调谐2";
			array[2, 2] = "255";
			array[2, 3] = "202";
			array[2, 4] = "400M+25KHZ";
			array[2, 5] = "否";
			array[3, 0] = "4";
			array[3, 1] = "接收调谐3";
			array[3, 2] = "255";
			array[3, 3] = "202";
			array[3, 4] = "400M+25KHZ";
			array[3, 5] = "否";
			array[4, 0] = "5";
			array[4, 1] = "1级静噪宽1";
			array[4, 2] = "255";
			array[4, 3] = "202";
			array[4, 4] = "400M+25KHZ";
			array[4, 5] = "否";
			array[5, 0] = "6";
			array[5, 1] = "1级静噪宽2";
			array[5, 2] = "255";
			array[5, 3] = "202";
			array[5, 4] = "400M+25KHZ";
			array[5, 5] = "否";
			array[6, 0] = "7";
			array[6, 1] = "1级静噪宽3";
			array[6, 2] = "255";
			array[6, 3] = "202";
			array[6, 4] = "400M+25KHZ";
			array[6, 5] = "否";
			array[7, 0] = "8";
			array[7, 1] = "1级静噪窄1";
			array[7, 2] = "255";
			array[7, 3] = "202";
			array[7, 4] = "400M+25KHZ";
			array[7, 5] = "否";
			array[8, 0] = "9";
			array[8, 1] = "1级静噪窄2";
			array[8, 2] = "255";
			array[8, 3] = "202";
			array[8, 4] = "400M+25KHZ";
			array[8, 5] = "否";
			array[9, 0] = "10";
			array[9, 1] = "1级静噪窄3";
			array[9, 2] = "255";
			array[9, 3] = "202";
			array[9, 4] = "400M+25KHZ";
			array[9, 5] = "否";
			array[10, 0] = "11";
			array[10, 1] = "9级静噪宽1";
			array[10, 2] = "255";
			array[10, 3] = "202";
			array[10, 4] = "400M+25KHZ";
			array[10, 5] = "否";
			array[11, 0] = "12";
			array[11, 1] = "9级静噪宽2";
			array[11, 2] = "255";
			array[11, 3] = "202";
			array[11, 4] = "400M+25KHZ";
			array[11, 5] = "否";
			array[12, 0] = "13";
			array[12, 1] = "9级静噪宽3";
			array[12, 2] = "255";
			array[12, 3] = "202";
			array[12, 4] = "400M+25KHZ";
			array[12, 5] = "否";
			array[13, 0] = "14";
			array[13, 1] = "9级静噪窄1";
			array[13, 2] = "255";
			array[13, 3] = "202";
			array[13, 4] = "400M+25KHZ";
			array[13, 5] = "否";
			array[14, 0] = "15";
			array[14, 1] = "9级静噪窄2";
			array[14, 2] = "255";
			array[14, 3] = "202";
			array[14, 4] = "400M+25KHZ";
			array[14, 5] = "否";
			array[15, 0] = "16";
			array[15, 1] = "9级静噪窄3";
			array[15, 2] = "255";
			array[15, 3] = "202";
			array[15, 4] = "400M+25KHZ";
			array[15, 5] = "否";
			array[16, 0] = "17";
			array[16, 1] = "低功率1";
			array[16, 2] = "255";
			array[16, 3] = "202";
			array[16, 4] = "400M+25KHZ";
			array[16, 5] = "否";
			array[17, 0] = "18";
			array[17, 1] = "低功率2";
			array[17, 2] = "255";
			array[17, 3] = "202";
			array[17, 4] = "400M+25KHZ";
			array[17, 5] = "否";
			array[18, 0] = "19";
			array[18, 1] = "低功率3";
			array[18, 2] = "255";
			array[18, 3] = "202";
			array[18, 4] = "400M+25KHZ";
			array[18, 5] = "否";
			array[19, 0] = "20";
			array[19, 1] = "中功率1";
			array[19, 2] = "255";
			array[19, 3] = "202";
			array[19, 4] = "400M+25KHZ";
			array[19, 5] = "否";
			array[20, 0] = "21";
			array[20, 1] = "中功率2";
			array[20, 2] = "255";
			array[20, 3] = "202";
			array[20, 4] = "400M+25KHZ";
			array[20, 5] = "否";
			array[21, 0] = "22";
			array[21, 1] = "中功率3";
			array[21, 2] = "255";
			array[21, 3] = "202";
			array[21, 4] = "400M+25KHZ";
			array[21, 5] = "否";
			array[22, 0] = "23";
			array[22, 1] = "高功率1";
			array[22, 2] = "255";
			array[22, 3] = "202";
			array[22, 4] = "400M+25KHZ";
			array[22, 5] = "否";
			array[23, 0] = "24";
			array[23, 1] = "高功率2";
			array[23, 2] = "255";
			array[23, 3] = "202";
			array[23, 4] = "400M+25KHZ";
			array[23, 5] = "否";
			array[24, 0] = "25";
			array[24, 1] = "高功率3";
			array[24, 2] = "255";
			array[24, 3] = "202";
			array[24, 4] = "400M+25KHZ";
			array[24, 5] = "否";
			array[25, 0] = "26";
			array[25, 1] = "频偏宽1";
			array[25, 2] = "255";
			array[25, 3] = "202";
			array[25, 4] = "400M+25KHZ";
			array[25, 5] = "否";
			array[26, 0] = "27";
			array[26, 1] = "频偏宽2";
			array[26, 2] = "255";
			array[26, 3] = "202";
			array[26, 4] = "400M+25KHZ";
			array[26, 5] = "否";
			array[27, 0] = "28";
			array[27, 1] = "频偏宽3";
			array[27, 2] = "255";
			array[27, 3] = "202";
			array[27, 4] = "400M+25KHZ";
			array[27, 5] = "否";
			array[28, 0] = "29";
			array[28, 1] = "频偏窄1";
			array[28, 2] = "255";
			array[28, 3] = "202";
			array[28, 4] = "400M+25KHZ";
			array[28, 5] = "否";
			array[29, 0] = "30";
			array[29, 1] = "频偏窄2";
			array[29, 2] = "255";
			array[29, 3] = "202";
			array[29, 4] = "400M+25KHZ";
			array[29, 5] = "否";
			array[30, 0] = "31";
			array[30, 1] = "频偏窄3";
			array[30, 2] = "255";
			array[30, 3] = "202";
			array[30, 4] = "400M+25KHZ";
			array[30, 5] = "否";
			array[31, 0] = "32";
			array[31, 1] = "DCS宽1";
			array[31, 2] = "255";
			array[31, 3] = "202";
			array[31, 4] = "400M+25KHZ";
			array[31, 5] = "否";
			array[32, 0] = "33";
			array[32, 1] = "DCS宽2";
			array[32, 2] = "255";
			array[32, 3] = "202";
			array[32, 4] = "400M+25KHZ";
			array[32, 5] = "否";
			array[33, 0] = "34";
			array[33, 1] = "DCS宽3";
			array[33, 2] = "255";
			array[33, 3] = "202";
			array[33, 4] = "400M+25KHZ";
			array[33, 5] = "否";
			array[34, 0] = "35";
			array[34, 1] = "DCS窄1";
			array[34, 2] = "255";
			array[34, 3] = "202";
			array[34, 4] = "400M+25KHZ";
			array[34, 5] = "否";
			array[35, 0] = "36";
			array[35, 1] = "DCS窄2";
			array[35, 2] = "255";
			array[35, 3] = "202";
			array[35, 4] = "400M+25KHZ";
			array[35, 5] = "否";
			array[36, 0] = "37";
			array[36, 1] = "DCS窄3";
			array[36, 2] = "255";
			array[36, 3] = "202";
			array[36, 4] = "400M+25KHZ";
			array[36, 5] = "否";
			array[37, 0] = "38";
			array[37, 1] = "Ctc 67HZ 宽1";
			array[37, 2] = "255";
			array[37, 3] = "202";
			array[37, 4] = "400M+25KHZ";
			array[37, 5] = "否";
			array[38, 0] = "39";
			array[38, 1] = "Ctc 67HZ 宽2";
			array[38, 2] = "255";
			array[38, 3] = "202";
			array[38, 4] = "400M+25KHZ";
			array[38, 5] = "否";
			array[39, 0] = "40";
			array[39, 1] = "Ctc 67HZ 宽3";
			array[39, 2] = "255";
			array[39, 3] = "202";
			array[39, 4] = "400M+25KHZ";
			array[39, 5] = "否";
			array[40, 0] = "41";
			array[40, 1] = "Ctc 156.7HZ 宽1";
			array[40, 2] = "255";
			array[40, 3] = "202";
			array[40, 4] = "400M+25KHZ";
			array[40, 5] = "否";
			array[41, 0] = "42";
			array[41, 1] = "Ctc 156.7HZ 宽2";
			array[41, 2] = "255";
			array[41, 3] = "202";
			array[41, 4] = "400M+25KHZ";
			array[41, 5] = "否";
			array[42, 0] = "43";
			array[42, 1] = "Ctc 156.7HZ 宽3";
			array[42, 2] = "255";
			array[42, 3] = "202";
			array[42, 4] = "400M+25KHZ";
			array[42, 5] = "否";
			array[43, 0] = "44";
			array[43, 1] = "Ctc 254.1HZ 宽1";
			array[43, 2] = "255";
			array[43, 3] = "202";
			array[43, 4] = "400M+25KHZ";
			array[43, 5] = "否";
			array[44, 0] = "45";
			array[44, 1] = "Ctc 254.1HZ 宽2";
			array[44, 2] = "255";
			array[44, 3] = "202";
			array[44, 4] = "400M+25KHZ";
			array[44, 5] = "否";
			array[45, 0] = "46";
			array[45, 1] = "Ctc 254.1HZ 宽3";
			array[45, 2] = "255";
			array[45, 3] = "202";
			array[45, 4] = "400M+25KHZ";
			array[45, 5] = "否";
			array[46, 0] = "47";
			array[46, 1] = "Ctc 67HZ 窄1";
			array[46, 2] = "255";
			array[46, 3] = "202";
			array[46, 4] = "400M+25KHZ";
			array[46, 5] = "否";
			array[47, 0] = "48";
			array[47, 1] = "Ctc 67HZ 窄2";
			array[47, 2] = "255";
			array[47, 3] = "202";
			array[47, 4] = "400M+25KHZ";
			array[47, 5] = "否";
			array[48, 0] = "49";
			array[48, 1] = "Ctc 67HZ 窄3";
			array[48, 2] = "255";
			array[48, 3] = "202";
			array[48, 4] = "400M+25KHZ";
			array[48, 5] = "否";
			array[49, 0] = "50";
			array[49, 1] = "Ctc 156.7HZ 窄1";
			array[49, 2] = "255";
			array[49, 3] = "202";
			array[49, 4] = "400M+25KHZ";
			array[49, 5] = "否";
			array[50, 0] = "51";
			array[50, 1] = "Ctc 156.7HZ 窄2";
			array[50, 2] = "255";
			array[50, 3] = "202";
			array[50, 4] = "400M+25KHZ";
			array[50, 5] = "否";
			array[51, 0] = "52";
			array[51, 1] = "Ctc 156.7HZ 窄3";
			array[51, 2] = "255";
			array[51, 3] = "202";
			array[51, 4] = "400M+25KHZ";
			array[51, 5] = "否";
			array[52, 0] = "53";
			array[52, 1] = "Ctc 254.1HZ 窄1";
			array[52, 2] = "255";
			array[52, 3] = "202";
			array[52, 4] = "400M+25KHZ";
			array[52, 5] = "否";
			array[53, 0] = "54";
			array[53, 1] = "Ctc 254.1HZ 窄2";
			array[53, 2] = "255";
			array[53, 3] = "202";
			array[53, 4] = "400M+25KHZ";
			array[53, 5] = "否";
			array[54, 0] = "55";
			array[54, 1] = "Ctc 254.1HZ 窄3";
			array[54, 2] = "255";
			array[54, 3] = "202";
			array[54, 4] = "400M+25KHZ";
			array[54, 5] = "否";
			this.ConStrTable = array;
			this.VolumeLev = new string[]
			{
				"255",
				"238",
				"252",
				"221",
				"248",
				"187",
				"136",
				"128",
				"00"
			};
			this.ReadCt_OneTm = "3230";
			this.ConOneTmReadCt = 32;
			this.ConOneTmWriteCt = 32;
			this.BaudRadio = "9600";
			this.Con1846BegAdd = 6432;
			this.Con1846BegLine = 4;
			this.ConTestReadDataTm = 1;
			this.ConTestWriteDataTm = 1;
			this.GiFilePathName = "TestModDef.icf";
			this.OnlyOneLine = false;
			this.ComFail = false;
			this.GbTestMod = false;
			this.GbAtLineMod = false;
			this.CurrentCom = 6;
			this.SendByte = 0;
			this.CurrAdjItem = 0;
			this.RxBuffer = new byte[200];
			this.CommuCt = 0;
			this.CommuItem = 0;
			this.ConEntTestCom = "FEFEEEEFF026980000000000FD";
			this.ConExitTestCom = "FEFEEEEFF126980000000000FD";
			this.ConWriTestCom = "FEFEEEEFF226980000000000FD";
			this.ConExtWriModCom = "FEFEEEEFF726980000000000FD";
			this.ConEntItemCom = "FEFEEEEFFA26980000";
			this.ConExitItemCom = "FEFEEEEFF326980000093039FD";
			this.ConAutoAdjCom = "FEFEEEEFF826980000";
			this.ConPttpressCom = "FEFEEEEFF426980000";
			this.ConPttupCom = "FEFEEEEFF526980000";
			this.ConKeyDatTestCom = "FEFEEEEFF626980000093039FD";
			this.ConTxReadCom = "FEFEEEEFEB";
			this.ConTxWriteCom = "FEFEEEEFE4";
			this.ConAckCom = "FEFEEFEEE600FD";
			this.ConReadDatAckCom = "FEFEEFEEE4";
			this.components = null;
			//base..ctor();
			this.InitializeComponent();
			base.StartPosition = FormStartPosition.CenterScreen;
		}

		// Token: 0x06000232 RID: 562 RVA: 0x000408AC File Offset: 0x0003EAAC
		private void CtrLResAllPro(object sender, EventArgs e)
		{
			this.GbTestMod = false;
			this.button1.Text = "进入测试模式";
			this.button1.Enabled = true;
			this.button2.Enabled = false;
			this.button9.Enabled = false;
			this.button3.Text = "重新检测端口";
			this.button3.Enabled = true;
		}

		// Token: 0x06000233 RID: 563 RVA: 0x00040917 File Offset: 0x0003EB17
		private void TimerResPro()
		{
			Set_18461S.aTimer1 = new System.Timers.Timer(10000.0);
			Set_18461S.aTimer1.Elapsed += this.OnTimedEvent;
			Set_18461S.aTimer1.Enabled = false;
		}

		// Token: 0x06000234 RID: 564 RVA: 0x00040950 File Offset: 0x0003EB50
		private void TimeRestartPro()
		{
			Set_18461S.aTimer1.Enabled = false;
			Set_18461S.aTimer1.Interval = 2000.0;
			Set_18461S.aTimer1.Enabled = true;
		}

		// Token: 0x06000235 RID: 565 RVA: 0x00040980 File Offset: 0x0003EB80
		private void OnTimedEvent(object source, ElapsedEventArgs e)
		{
			if (!this.GbAtLineMod)
			{
				this.serialPort1.Close();
			}
			else
			{
				this.GbAtLineMod = false;
			}
			Set_18461S.aTimer1.Enabled = false;
			MessageBox.Show("通信超时", "RadioName");
			base.Invoke(new EventHandler(this.CtrLResAllPro));
		}

		// Token: 0x06000236 RID: 566 RVA: 0x000409DC File Offset: 0x0003EBDC
		private void load_GroupBox4Pro()
		{
			this.groupBox4.Text = "";
			this.label1.Text = "串口选择:";
			this.button3.Text = "重新检测端口";
		}

		// Token: 0x06000237 RID: 567 RVA: 0x00040A14 File Offset: 0x0003EC14
		private void load_GroupBox6Pro()
		{
			this.groupBox6.Text = "";
			this.button1.Text = "进入测试模式";
			this.button1.Enabled = true;
			this.button2.Text = "批写测试数据";
			this.button2.Enabled = false;
			this.button8.Text = "退出";
			this.button8.Enabled = true;
			this.button9.Text = "写入当前值";
			this.button9.Enabled = false;
		}

		// Token: 0x06000238 RID: 568 RVA: 0x00040AAC File Offset: 0x0003ECAC
		private void LookCurComNo()
		{
			string text = Class1.ReadFileDataPro(this.GiFilePathName);
			this.WriteDataBuf = text.Split(new char[]
			{
				'\r'
			});
			int i;
			for (i = 0; i < this.comboBox1.Items.Count; i++)
			{
				if (this.WriteDataBuf[0] == this.comboBox1.Items[i].ToString())
				{
					break;
				}
			}
			if (i >= this.comboBox1.Items.Count)
			{
				this.comboBox1.SelectedIndex = 0;
			}
			else
			{
				this.comboBox1.SelectedIndex = i;
			}
		}

		// Token: 0x06000239 RID: 569 RVA: 0x00040B60 File Offset: 0x0003ED60
		private void GetCurComNo()
		{
			string text = this.comboBox1.Text;
			if (text != "")
			{
				text = text.Substring(3, text.Length - 3);
				this.CurrentCom = Convert.ToInt32(text, 10);
			}
			else
			{
				MessageBox.Show("当前无可用端口", "RadioName");
			}
		}

		// Token: 0x0600023A RID: 570 RVA: 0x00040BC0 File Offset: 0x0003EDC0
		public void LoadFileDataDisPro()
		{
			string text = Class1.ReadFileDataPro(this.GiFilePathName);
			string str = "";
			this.WriteDataBuf = text.Split(new char[]
			{
				'\r'
			});
			for (int i = 0; i < this.ConTestWriteDataTm; i++)
			{
				string text2 = this.WriteDataBuf[i + 3];
				text2 = Class2.AutoAdd_n_Pro(text2);
				str += text2.Substring(7, text2.Length - 7);
			}
		}

		// Token: 0x0600023B RID: 571 RVA: 0x00040C44 File Offset: 0x0003EE44
		private void TestModWin_Load(object sender, EventArgs e)
		{
			base.Icon = new Icon(Class1.MainFilePath + "logo.ico");
			this.comboBox4.SelectedIndex = 1;
			this.TimerResPro();
			this.listBox1.Visible = false;
			this.groupBox7.Visible = false;
			this.load_GroupBox4Pro();
			this.load_GroupBox6Pro();
			Class1.GetTestDefFilePro(this.GiFilePathName);
			this.button3_Click(sender, e);
			this.GetCurComNo();
			if (this.comboBox4.SelectedIndex == 0)
			{
				this.OnlyOneLine = true;
			}
			else
			{
				this.OnlyOneLine = false;
			}
			this.LoadFileDataDisPro();
		}

		// Token: 0x0600023C RID: 572 RVA: 0x00040CF4 File Offset: 0x0003EEF4
		private void SavDefDataPro()
		{
			string text = Class1.ReadFileDataPro(this.GiFilePathName);
			this.WriteDataBuf = text.Split(new char[]
			{
				'\r'
			});
			int num = Class1.ConOneRowDatCt * 2;
			for (int i = 0; i < this.ConTestWriteDataTm; i++)
			{
				string text2 = this.WriteDataBuf[i + 3 + this.Con1846BegLine];
				text2 = Class2.AutoAdd_n_Pro(text2);
				string text3 = text2.Substring(0, 1);
				if (text3 == "n" || text3 == "\n")
				{
					text3 = text2.Substring(0, 7);
				}
				else
				{
					text3 = text2.Substring(0, 6);
				}
				text2 = this.GiDefDataBuf.Substring(i * num, num);
				this.WriteDataBuf[i + 3 + this.Con1846BegLine] = text3 + text2;
			}
			Class1.SaveFileDataPro(this.GiFilePathName, this.WriteDataBuf);
		}

		// Token: 0x0600023D RID: 573 RVA: 0x00040DF8 File Offset: 0x0003EFF8
		private void SavCurDataPro(string StrTemp)
		{
			string text = Class1.ReadFileDataPro(this.GiFilePathName);
			this.WriteDataBuf = text.Split(new char[]
			{
				'\r'
			});
			int num = Class1.ConOneRowDatCt * 2;
			for (int i = 0; i < this.ConTestWriteDataTm; i++)
			{
				string text2 = this.WriteDataBuf[i + 3 + this.ConTestWriteDataTm + this.Con1846BegLine];
				text2 = Class2.AutoAdd_n_Pro(text2);
				string text3 = text2.Substring(0, 1);
				if (text3 == "n" || text3 == "\n")
				{
					text3 = text2.Substring(0, 7);
				}
				else
				{
					text3 = text2.Substring(0, 6);
				}
				text2 = StrTemp.Substring(i * num, num);
				text2 = Class1.Chga_z_ToA_Z(text2);
				this.WriteDataBuf[i + 3 + this.ConTestWriteDataTm + this.Con1846BegLine] = text3 + text2;
			}
			Class1.SaveFileDataPro(this.GiFilePathName, this.WriteDataBuf);
		}

		// Token: 0x0600023E RID: 574 RVA: 0x00040F0C File Offset: 0x0003F10C
		private void SavCurComPro()
		{
			string text = Class1.ReadFileDataPro(this.GiFilePathName);
			this.WriteDataBuf = text.Split(new char[]
			{
				'\r'
			});
			this.WriteDataBuf[0] = this.comboBox1.Text;
			Class1.SaveFileDataPro(this.GiFilePathName, this.WriteDataBuf);
		}

		// Token: 0x0600023F RID: 575 RVA: 0x00040F64 File Offset: 0x0003F164
		private void button3_Click(object sender, EventArgs e)
		{
			if (this.GbTestMod)
			{
				this.GiCurrDataBuf = this.GetDataFromFacePro();
				this.GiDefDataBuf = this.GiCurrDataBuf;
				this.SavDefDataPro();
			}
			else
			{
				this.comboBox1.Items.Clear();
				for (int i = 1; i <= 32; i++)
				{
					try
					{
						string item = "COM" + i;
						this.serialPort1.PortName = "COM" + i;
						this.serialPort1.Open();
						this.serialPort1.Close();
						this.comboBox1.Items.Add(item);
					}
					catch
					{
					}
				}
				this.LookCurComNo();
				this.comboBox1.DropDownStyle = ComboBoxStyle.DropDownList;
				this.comboBox1.Visible = true;
			}
		}

		// Token: 0x06000240 RID: 576 RVA: 0x00041060 File Offset: 0x0003F260
		private byte OpenWkorkComPro()
		{
			byte result;
			try
			{
				this.serialPort1.BaudRate = Convert.ToInt32(this.BaudRadio, 10);
				this.serialPort1.PortName = "COM" + this.CurrentCom;
				this.serialPort1.Open();
				result = 1;
			}
			catch
			{
				MessageBox.Show("当前串口" + this.CurrentCom + "：被占用!请选择其它串口！", "RadioName");
				result = 0;
			}
			return result;
		}

		// Token: 0x06000241 RID: 577 RVA: 0x000410F8 File Offset: 0x0003F2F8
		private void ComuDis(object sender, EventArgs e)
		{
			string comTempStr = this.ComTempStr;
			this.listBox1.Items.Add(comTempStr);
			this.listBox1.SelectedIndex = this.listBox1.Items.Count - 1;
		}

		// Token: 0x06000242 RID: 578 RVA: 0x00041140 File Offset: 0x0003F340
		private void SendComDatPro(string TempStr, byte SendByteCt, int AckByteCt)
		{
			byte[] array = new byte[(int)SendByteCt];
			try
			{
				this.ComTempStr = "TX: " + TempStr;
				base.Invoke(new EventHandler(this.ComuDis));
				for (int i = 0; i < (int)SendByteCt; i++)
				{
					string value = TempStr.Substring(2 * i, 2);
					array[i] = Convert.ToByte(value, 16);
				}
				this.SendByte = 0;
				for (int j = 0; j < 80; j++)
				{
					this.RxBuffer[j] = 0;
				}
				if (Class1.GbOnlyOneLine)
				{
					this.SendByte = (int)SendByteCt;
				}
				this.serialPort1.ReceivedBytesThreshold = AckByteCt + this.SendByte;
				this.serialPort1.Write(array, 0, (int)SendByteCt);
				this.TimeRestartPro();
			}
			catch
			{
				MessageBox.Show("SendComDatPro事件指令:" + this.CommuItem, Class1.RadioName);
			}
		}

		// Token: 0x06000243 RID: 579 RVA: 0x00041240 File Offset: 0x0003F440
		private void button1_Click(object sender, EventArgs e)
		{
			try
			{
				byte b = this.OpenWkorkComPro();
				if (b != 0)
				{
					this.button1.Enabled = false;
					if (this.GbTestMod)
					{
						this.GbTestMod = false;
						this.CommuItem = 1;
						this.listBox1.Items.Add("/**********************退出测试模式*************************/");
						this.SendComDatPro(this.ConExitTestCom, 13, 7);
					}
					else
					{
						this.GbTestMod = true;
						this.CommuItem = 0;
						this.CommuCt = 0;
						this.GiCurrDataBuf = "";
						this.IicAddress = this.Con1846BegAdd;
						this.listBox1.Items.Clear();
						this.listBox1.Items.Add("/**********************进入测试模式*************************/");
						Thread.Sleep(1000);
						this.SendComDatPro(this.ConEntTestCom, 13, 7);
					}
				}
			}
			catch
			{
				MessageBox.Show("button1_Click事件异常", Class1.RadioName);
			}
		}

		// Token: 0x06000244 RID: 580 RVA: 0x00041354 File Offset: 0x0003F554
		private byte GetDataTxRxBytePro(int TxRxCt)
		{
			int num = 13 + TxRxCt;
			return (byte)num;
		}

		// Token: 0x06000245 RID: 581 RVA: 0x00041374 File Offset: 0x0003F574
		private void SendReadDatAddComPro()
		{
			if ((int)this.CommuCt <= this.ConTestReadDataTm)
			{
				string str = Class1.DataToStrPro((long)this.IicAddress, 8) + Class1.DataToStrPro((long)this.ConOneTmReadCt, 4);
				string tempStr = this.ConTxReadCom + str + "FD";
				int dataTxRxBytePro = (int)this.GetDataTxRxBytePro(this.ConOneTmReadCt);
				this.SendComDatPro(tempStr, 12, dataTxRxBytePro);
				this.IicAddress += this.ConOneTmReadCt;
			}
		}

		// Token: 0x06000246 RID: 582 RVA: 0x000413F4 File Offset: 0x0003F5F4
		private void SendReadAdjDatComPro()
		{
			string str = Class1.DataToAscii((long)this.IicAddress, 4);
			string tempStr = this.ConTxReadCom + str + "3031FD";
			byte dataTxRxBytePro = this.GetDataTxRxBytePro(1);
			this.SendComDatPro(tempStr, 12, (int)dataTxRxBytePro);
		}

		// Token: 0x06000247 RID: 583 RVA: 0x00041438 File Offset: 0x0003F638
		private string GetChkSum_AddrPro(string TempStr1)
		{
			byte[] array = new byte[this.ConOneTmWriteCt + 3];
			string[] array2 = new string[this.ConOneTmWriteCt + 3];
			int i;
			for (i = 0; i < this.ConOneTmWriteCt + 3; i++)
			{
				array2[i] = TempStr1.Substring(2 * i, 2);
			}
			for (i = 0; i < this.ConOneTmWriteCt + 3; i++)
			{
				array[i] = Convert.ToByte(array2[i], 16);
			}
			byte b = Class1.GetChkSumPro(array);
			i = 256 - (int)b;
			b = (byte)i;
			TempStr1 = Class1.DataToHexStr((long)((ulong)b));
			return TempStr1;
		}

		// Token: 0x06000248 RID: 584 RVA: 0x000414D0 File Offset: 0x0003F6D0
		private void SendWriteDatAddComPro(byte CurrData)
		{
			if ((int)this.CommuCt <= this.ConTestWriteDataTm)
			{
				string text;
				if (CurrData == 1)
				{
					text = this.WriteDataBuf[(int)(this.CommuCt + 2) + this.ConTestWriteDataTm + this.Con1846BegLine];
				}
				else
				{
					text = this.WriteDataBuf[(int)(this.CommuCt + 2) + this.Con1846BegLine];
				}
				string text2 = text.Substring(0, 1);
				if (text2 == "n" || text2 == "\n")
				{
					text2 = text.Substring(7, text.Length - 7);
				}
				else
				{
					text2 = text.Substring(6, text.Length - 6);
				}
				text = Class1.DataToStrPro((long)this.IicAddress, 8) + Class1.DataToStrPro((long)this.ConOneTmReadCt, 4);
				this.GiDefDataBuf += text2;
				text += text2;
				text += this.GetChkSum_AddrPro(text);
				text2 = this.ConTxWriteCom + text + "FD";
				byte dataTxRxBytePro = this.GetDataTxRxBytePro(this.ConOneTmWriteCt);
				this.SendComDatPro(text2, dataTxRxBytePro, 7);
				this.IicAddress += this.ConOneTmWriteCt;
			}
		}

		// Token: 0x06000249 RID: 585 RVA: 0x00041612 File Offset: 0x0003F812
		private void ControlResPro()
		{
			Set_18461S.aTimer1.Enabled = false;
		}

		// Token: 0x0600024A RID: 586 RVA: 0x00041624 File Offset: 0x0003F824
		private void DisDatatoFacePro(string StrTemp)
		{
			try
			{
				string value = StrTemp.Substring(0, 2);
				string value2 = StrTemp.Substring(2, 2);
				string value3 = StrTemp.Substring(4, 2);
				string text = StrTemp.Substring(6, 2);
				int num = Convert.ToInt32(value, 16);
				int num2 = num & 31;
				this.textBox3.Text = num2.ToString();
				int num3 = Convert.ToInt32(value2, 16);
				num2 = (num3 & 127);
				this.textBox4.Text = num2.ToString();
				int num4 = Convert.ToInt32(value3, 16);
				num2 = (num4 & 15);
				this.textBox5.Text = num2.ToString();
				num2 = (num4 & 48);
				num2 >>= 4;
				if (num2 < this.comboBox3.Items.Count)
				{
					this.comboBox3.SelectedIndex = num2;
				}
				num2 = (num4 & 192);
				num2 >>= 6;
				if (num2 < this.comboBox2.Items.Count)
				{
					this.comboBox2.SelectedIndex = num2;
				}
				text = Convert.ToInt32(text, 16).ToString();
				公共控件操作.LookCombo_XAddPtPro(this.comboBox5, this.VolumeLev, text);
			}
			catch
			{
			}
		}

		// Token: 0x0600024B RID: 587 RVA: 0x00041780 File Offset: 0x0003F980
		private void SetCommuFailPro()
		{
			this.ComFail = true;
			base.Invoke(new EventHandler(this.CtrLResAllPro));
		}

		// Token: 0x0600024C RID: 588 RVA: 0x000417A0 File Offset: 0x0003F9A0
		private void DisplayText(object sender, EventArgs e)
		{
			string text = "";
			this.ComFail = false;
			try
			{
				this.TimeRestartPro();
				string text2;
				for (int i = 0; i < this.serialPort1.ReceivedBytesThreshold; i++)
				{
					text2 = Class1.DataToHexStr((long)((ulong)this.RxBuffer[i]));
					text += text2;
				}
				text = Class1.Chga_z_ToA_Z(text);
				this.ComTempStr = "RX: " + text;
				base.Invoke(new EventHandler(this.ComuDis));
				text = text.Substring(2 * this.SendByte, text.Length - 2 * this.SendByte);
				text2 = text.Substring(text.Length - 2, 2);
				if (text2 != "FD")
				{
					this.SetCommuFailPro();
					if (this.ComFail)
					{
						MessageBox.Show("DisplayText_通信结束符非FD！", Class1.RadioName);
					}
				}
				switch (this.CommuItem)
				{
				case 0:
					if (0 == this.CommuCt)
					{
						text2 = text.Substring(0, 14);
						if (text2 == this.ConAckCom)
						{
							this.CommuCt += 1;
							this.IicAddress = this.Con1846BegAdd;
						}
						else
						{
							this.SetCommuFailPro();
							if (this.ComFail)
							{
								MessageBox.Show("DisplayText通信失败" + this.CommuItem + this.CommuCt, Class1.RadioName);
							}
						}
					}
					else
					{
						text2 = text.Substring(0, 10);
						if (text2 == this.ConReadDatAckCom)
						{
							text2 = text.Substring(10, text.Length - 11);
							text2 = Class1.AllAsciiToStr(text2);
							text2 = text2.Substring(6, text2.Length - 8);
							this.GiCurrDataBuf += text2;
							this.CommuCt += 1;
							if ((int)this.CommuCt > this.ConTestReadDataTm)
							{
								this.DisDatatoFacePro(this.GiCurrDataBuf);
								Set_18461S.aTimer1.Enabled = false;
								this.button1.Text = "退出测试模式";
								this.button1.Enabled = true;
								this.button2.Enabled = true;
								this.button3.Text = "保存为默认值";
								this.GbAtLineMod = false;
								this.button9.Enabled = true;
							}
						}
						else
						{
							this.SetCommuFailPro();
							if (this.ComFail)
							{
								MessageBox.Show("DisplayText通信失败" + this.CommuItem + this.CommuCt, Class1.RadioName);
							}
						}
					}
					break;
				case 1:
					text2 = text.Substring(0, 14);
					if (text2 == this.ConAckCom)
					{
						Set_18461S.aTimer1.Enabled = false;
						base.Invoke(new EventHandler(this.CtrLResAllPro));
						this.GbAtLineMod = false;
						this.button1.Focus();
					}
					else
					{
						this.SetCommuFailPro();
						if (this.ComFail)
						{
							MessageBox.Show("DisplayText通信失败" + this.CommuItem + this.CommuCt, Class1.RadioName);
						}
					}
					break;
				case 2:
					text2 = text.Substring(0, 14);
					if (text2 == this.ConAckCom)
					{
						this.CommuCt += 1;
						if ((int)this.CommuCt > this.ConTestWriteDataTm + 1)
						{
							Set_18461S.aTimer1.Enabled = false;
							this.GbAtLineMod = false;
							this.button2.Enabled = true;
							this.button8.Enabled = true;
							this.button9.Enabled = true;
							MessageBox.Show("批写成功", Class1.RadioName);
						}
					}
					else
					{
						this.SetCommuFailPro();
						if (this.ComFail)
						{
							MessageBox.Show("DisplayText通信失败" + this.CommuItem + this.CommuCt, Class1.RadioName);
						}
					}
					break;
				case 3:
					text2 = text.Substring(0, 14);
					if (text2 == this.ConAckCom)
					{
						this.CommuCt += 1;
						if ((int)this.CommuCt > this.ConTestWriteDataTm + 1)
						{
							Set_18461S.aTimer1.Enabled = false;
							this.GbAtLineMod = false;
							this.button2.Enabled = true;
							this.button8.Enabled = true;
							this.button9.Enabled = true;
							MessageBox.Show("写入当前值成功", Class1.RadioName);
						}
					}
					else
					{
						this.SetCommuFailPro();
						if (this.ComFail)
						{
							MessageBox.Show("DisplayText通信失败" + this.CommuItem + this.CommuCt, Class1.RadioName);
						}
					}
					break;
				}
			}
			catch
			{
				this.SetCommuFailPro();
			}
		}

		// Token: 0x0600024D RID: 589 RVA: 0x00041CFC File Offset: 0x0003FEFC
		private void serialPort1_DataReceived(object sender, SerialDataReceivedEventArgs e)
		{
			this.serialPort1.Read(this.RxBuffer, 0, this.serialPort1.ReceivedBytesThreshold);
			this.GbAtLineMod = true;
			base.Invoke(new EventHandler(this.DisplayText));
			if (this.ComFail)
			{
				this.serialPort1.Close();
			}
			else if (!this.GbAtLineMod)
			{
				this.GbItemAjdEn = false;
				this.serialPort1.Close();
			}
			else
			{
				this.GbAtLineMod = false;
				switch (this.CommuItem)
				{
				case 0:
					this.SendReadDatAddComPro();
					break;
				case 2:
					if ((int)this.CommuCt == this.ConTestWriteDataTm + 1)
					{
						this.SendComDatPro(this.ConExtWriModCom, 13, 7);
					}
					else
					{
						this.SendWriteDatAddComPro(0);
					}
					break;
				case 3:
					if ((int)this.CommuCt == this.ConTestWriteDataTm + 1)
					{
						this.SendComDatPro(this.ConExtWriModCom, 13, 7);
					}
					else
					{
						this.SendWriteDatAddComPro(1);
					}
					break;
				}
			}
		}

		// Token: 0x0600024E RID: 590 RVA: 0x00041E20 File Offset: 0x00040020
		private void GetDeafaulDataPro()
		{
			this.GiCurrDataBuf = "";
			for (int i = 0; i < this.ConTestWriteDataTm; i++)
			{
				string text = this.WriteDataBuf[i + 3 + this.Con1846BegLine];
				string a = text.Substring(0, 1);
				if (a == "n" || a == "\n")
				{
					this.GiCurrDataBuf = text.Substring(7, text.Length - 7);
				}
				else
				{
					this.GiCurrDataBuf = text.Substring(6, text.Length - 6);
				}
			}
			this.DisDatatoFacePro(this.GiCurrDataBuf);
		}

		// Token: 0x0600024F RID: 591 RVA: 0x00041ECC File Offset: 0x000400CC
		private void button2_Click(object sender, EventArgs e)
		{
			try
			{
				byte b = this.OpenWkorkComPro();
				if (b != 0)
				{
					this.button2.Enabled = false;
					this.button8.Enabled = false;
					this.button9.Enabled = false;
					this.GetDeafaulDataPro();
					this.IicAddress = this.Con1846BegAdd;
					this.CommuCt = 0;
					this.CommuItem = 2;
					this.GiDefDataBuf = "";
					this.listBox1.Items.Add("/**********************批写测试模式*************************/");
					Thread.Sleep(1000);
					this.SendComDatPro(this.ConWriTestCom, 13, 7);
				}
			}
			catch
			{
			}
		}

		// Token: 0x06000250 RID: 592 RVA: 0x00041F94 File Offset: 0x00040194
		private void button6_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x06000251 RID: 593 RVA: 0x00041F97 File Offset: 0x00040197
		private void button7_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x06000252 RID: 594 RVA: 0x00041F9C File Offset: 0x0004019C
		private void button4_Click(object sender, EventArgs e)
		{
			try
			{
				byte b = this.OpenWkorkComPro();
				if (b != 0)
				{
					this.CommuItem = 4;
					this.CommuCt = 1;
					this.listBox1.Items.Add("/**********************退出当前调试选项*************************/");
					this.SendComDatPro(this.ConExitItemCom, 13, 7);
				}
			}
			catch
			{
			}
		}

		// Token: 0x06000253 RID: 595 RVA: 0x00042010 File Offset: 0x00040210
		private void button5_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x06000254 RID: 596 RVA: 0x00042014 File Offset: 0x00040214
		private string GetAdjItemDataPro1(string StrTemp)
		{
			try
			{
				this.CurrAdjData = Convert.ToInt32(StrTemp, 10);
			}
			catch
			{
				MessageBox.Show("GetAdjItemDataPro1_数据非法", Class1.RadioName);
				this.CurrAdjData = 0;
			}
			StrTemp = Class1.DataToHexStr((long)this.CurrAdjItem);
			string text = Class1.DataToHexStr((long)this.CurrAdjData);
			text = Class1.StrToAscii(text);
			StrTemp += text;
			return StrTemp;
		}

		// Token: 0x06000255 RID: 597 RVA: 0x00042094 File Offset: 0x00040294
		private void EntItemComPro()
		{
		}

		// Token: 0x06000256 RID: 598 RVA: 0x00042097 File Offset: 0x00040297
		private void dataGridView1_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
		{
			this.EntItemComPro();
		}

		// Token: 0x06000257 RID: 599 RVA: 0x000420A1 File Offset: 0x000402A1
		private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.GetCurComNo();
			this.SavCurComPro();
		}

		// Token: 0x06000258 RID: 600 RVA: 0x000420B2 File Offset: 0x000402B2
		private void radioButton1_CheckedChanged(object sender, EventArgs e)
		{
		}

		// Token: 0x06000259 RID: 601 RVA: 0x000420B5 File Offset: 0x000402B5
		private void trackBar1_ValueChanged(object sender, EventArgs e)
		{
		}

		// Token: 0x0600025A RID: 602 RVA: 0x000420B8 File Offset: 0x000402B8
		private void trackBar1_KeyPress(object sender, KeyPressEventArgs e)
		{
			if (e.KeyChar == '\r')
			{
				this.button4_Click(sender, e);
			}
			else if (e.KeyChar == '\u001b')
			{
				this.button5_Click(sender, e);
			}
		}

		// Token: 0x0600025B RID: 603 RVA: 0x00042100 File Offset: 0x00040300
		private void dataGridView1_KeyPress(object sender, KeyPressEventArgs e)
		{
			if (e.KeyChar == '\r')
			{
				this.EntItemComPro();
			}
		}

		// Token: 0x0600025C RID: 604 RVA: 0x00042126 File Offset: 0x00040326
		private void button8_Click(object sender, EventArgs e)
		{
			base.Close();
		}

		// Token: 0x0600025D RID: 605 RVA: 0x00042130 File Offset: 0x00040330
		private void TestModWin_FormClosed(object sender, FormClosedEventArgs e)
		{
			try
			{
				if (this.GbTestMod)
				{
					byte b = this.OpenWkorkComPro();
					if (b != 0)
					{
						this.GbTestMod = false;
						this.CommuItem = 1;
						byte[] array = new byte[13];
						for (int i = 0; i < 13; i++)
						{
							string value = this.ConExitTestCom.Substring(2 * i, 2);
							array[i] = Convert.ToByte(value, 16);
						}
						this.serialPort1.ReceivedBytesThreshold = 50;
						this.serialPort1.Write(array, 0, 13);
						if (this.serialPort1.IsOpen)
						{
							this.serialPort1.Close();
						}
					}
				}
			}
			catch
			{
				MessageBox.Show("TestModWin_Leavek事件异常", Class1.RadioName);
			}
		}

		// Token: 0x0600025E RID: 606 RVA: 0x0004221C File Offset: 0x0004041C
		private string GetDataFromFacePro()
		{
			string str = Class1.DataToHexStr((long)Convert.ToInt32(this.textBox3.Text, 10));
			string str2 = Class1.DataToHexStr((long)Convert.ToInt32(this.textBox4.Text, 10));
			int num = Convert.ToInt32(this.textBox5.Text, 10);
			int num2 = this.comboBox3.SelectedIndex;
			int num3 = this.comboBox2.SelectedIndex;
			int num4 = num;
			num2 <<= 4;
			num4 |= num2;
			num3 <<= 6;
			num4 |= num3;
			string str3 = Class1.DataToHexStr((long)num4);
			int num5 = Convert.ToInt32(this.comboBox5.Text, 16);
			string str4 = Class1.DataToHexStr((long)num5);
			string str5 = str + str2 + str3 + str4;
			return str5 + "00000000000000000000000000000000000000000000000000000000";
		}

		// Token: 0x0600025F RID: 607 RVA: 0x000422F4 File Offset: 0x000404F4
		private void button9_Click(object sender, EventArgs e)
		{
			string dataFromFacePro = this.GetDataFromFacePro();
			this.SavCurDataPro(dataFromFacePro);
			try
			{
				byte b = this.OpenWkorkComPro();
				if (b != 0)
				{
					this.button2.Enabled = false;
					this.button8.Enabled = false;
					this.button9.Enabled = false;
					this.CommuCt = 0;
					this.IicAddress = this.Con1846BegAdd;
					this.CommuItem = 3;
					this.GiDefDataBuf = "";
					this.listBox1.Items.Add("/**********************写入当前值*************************/");
					Thread.Sleep(1000);
					this.SendComDatPro(this.ConWriTestCom, 13, 7);
				}
			}
			catch
			{
			}
		}

		// Token: 0x06000260 RID: 608 RVA: 0x000423C4 File Offset: 0x000405C4
		private void comboBox3_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.comboBox2.SelectedIndex = this.comboBox3.SelectedIndex;
		}

		// Token: 0x06000261 RID: 609 RVA: 0x000423E0 File Offset: 0x000405E0
		private void comboBox4_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (this.comboBox4.SelectedIndex == 0)
			{
				this.OnlyOneLine = true;
			}
			else
			{
				this.OnlyOneLine = false;
			}
		}

		// Token: 0x06000262 RID: 610 RVA: 0x00042413 File Offset: 0x00040613
		private void groupBox3_MouseCaptureChanged(object sender, EventArgs e)
		{
			this.listBox1.Visible = !this.listBox1.Visible;
		}

		// Token: 0x0400022E RID: 558
		private static System.Timers.Timer aTimer1;

		// Token: 0x0400022F RID: 559
		private string[,] ConStrTable;

		// Token: 0x04000230 RID: 560
		private string[] VolumeLev;

		// Token: 0x04000231 RID: 561
		private string ReadCt_OneTm;

		// Token: 0x04000232 RID: 562
		private int ConOneTmReadCt;

		// Token: 0x04000233 RID: 563
		private int ConOneTmWriteCt;

		// Token: 0x04000234 RID: 564
		public string BaudRadio;

		// Token: 0x04000235 RID: 565
		private int Con1846BegAdd;

		// Token: 0x04000236 RID: 566
		private int Con1846BegLine;

		// Token: 0x04000237 RID: 567
		private int ConTestReadDataTm;

		// Token: 0x04000238 RID: 568
		private int ConTestWriteDataTm;

		// Token: 0x04000239 RID: 569
		public string GiFilePathName;

		// Token: 0x0400023A RID: 570
		private string GiCurrDataBuf;

		// Token: 0x0400023B RID: 571
		private string GiDefDataBuf;

		// Token: 0x0400023C RID: 572
		private string ComTempStr;

		// Token: 0x0400023D RID: 573
		private string[] WriteDataBuf;

		// Token: 0x0400023E RID: 574
		private bool OnlyOneLine;

		// Token: 0x0400023F RID: 575
		private bool ComFail;

		// Token: 0x04000240 RID: 576
		private bool GbTestMod;

		// Token: 0x04000241 RID: 577
		private bool GbAtLineMod;

		// Token: 0x04000242 RID: 578
		private bool GbItemAjdEn;

		// Token: 0x04000243 RID: 579
		private int IicAddress;

		// Token: 0x04000244 RID: 580
		private int CurrentCom;

		// Token: 0x04000245 RID: 581
		private int SendByte;

		// Token: 0x04000246 RID: 582
		private int CurrAdjData;

		// Token: 0x04000247 RID: 583
		private int CurrAdjItem;

		// Token: 0x04000248 RID: 584
		private byte[] RxBuffer;

		// Token: 0x04000249 RID: 585
		private byte CommuCt;

		// Token: 0x0400024A RID: 586
		private byte CommuItem;

		// Token: 0x0400024B RID: 587
		private string ConEntTestCom;

		// Token: 0x0400024C RID: 588
		private string ConExitTestCom;

		// Token: 0x0400024D RID: 589
		private string ConWriTestCom;

		// Token: 0x0400024E RID: 590
		private string ConExtWriModCom;

		// Token: 0x0400024F RID: 591
		private string ConEntItemCom;

		// Token: 0x04000250 RID: 592
		private string ConExitItemCom;

		// Token: 0x04000251 RID: 593
		private string ConAutoAdjCom;

		// Token: 0x04000252 RID: 594
		private string ConPttpressCom;

		// Token: 0x04000253 RID: 595
		private string ConPttupCom;

		// Token: 0x04000254 RID: 596
		private string ConKeyDatTestCom;

		// Token: 0x04000255 RID: 597
		private string ConTxReadCom;

		// Token: 0x04000256 RID: 598
		private string ConTxWriteCom;

		// Token: 0x04000257 RID: 599
		private string ConAckCom;

		// Token: 0x04000258 RID: 600
		private string ConReadDatAckCom;
	}
}
