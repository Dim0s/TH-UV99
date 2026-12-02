using System;
using System.ComponentModel;
using System.Drawing;
using System.IO.Ports;
using System.Timers;
using System.Windows.Forms;

namespace _8890DTest
{
	// Token: 0x02000009 RID: 9
	public partial class Cmx138Set : Form
	{
		// Token: 0x0600010B RID: 267 RVA: 0x00014808 File Offset: 0x00012A08
		public Cmx138Set()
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
			this.WriteCt_OneTm = "3230";
			this.ConOneTmReadCt = 32;
			this.ConOneTmWriteCt = 32;
			this.Con138BegAdd = 6448;
			this.Con138BegLine = 6;
			this.ConTestReadDataTm = 1;
			this.ConTestWriteDataTm = 1;
			this.GiFilePathName = "TestModDef.icf";
			this.OnlyOneLine = false;
			this.ComFail = false;
			this.GbTestMod = false;
			this.GbAtLineMod = false;
			this.GbItemAjdEn = false;
			this.CurrentCom = 6;
			this.SendByte = 0;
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

		// Token: 0x0600010C RID: 268 RVA: 0x00015BB8 File Offset: 0x00013DB8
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

		// Token: 0x0600010D RID: 269 RVA: 0x00015C23 File Offset: 0x00013E23
		private void TimerResPro()
		{
			Cmx138Set.aTimer1 = new System.Timers.Timer(10000.0);
			Cmx138Set.aTimer1.Elapsed += this.OnTimedEvent;
			Cmx138Set.aTimer1.Enabled = false;
		}

		// Token: 0x0600010E RID: 270 RVA: 0x00015C5C File Offset: 0x00013E5C
		private void TimeRestartPro()
		{
			Cmx138Set.aTimer1.Enabled = false;
			Cmx138Set.aTimer1.Interval = 2000.0;
			Cmx138Set.aTimer1.Enabled = true;
		}

		// Token: 0x0600010F RID: 271 RVA: 0x00015C8C File Offset: 0x00013E8C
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
			Cmx138Set.aTimer1.Enabled = false;
			MessageBox.Show("通信超时", "RadioName");
			base.Invoke(new EventHandler(this.CtrLResAllPro));
		}

		// Token: 0x06000110 RID: 272 RVA: 0x00015CE8 File Offset: 0x00013EE8
		private void load_GroupBox4Pro()
		{
			this.groupBox4.Text = "";
			this.label1.Text = "串口选择:";
			this.button3.Text = "重新检测端口";
		}

		// Token: 0x06000111 RID: 273 RVA: 0x00015D20 File Offset: 0x00013F20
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

		// Token: 0x06000112 RID: 274 RVA: 0x00015DB8 File Offset: 0x00013FB8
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

		// Token: 0x06000113 RID: 275 RVA: 0x00015E6C File Offset: 0x0001406C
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

		// Token: 0x06000114 RID: 276 RVA: 0x00015ECC File Offset: 0x000140CC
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
				str += text2.Substring(7, text2.Length - 7);
			}
		}

		// Token: 0x06000115 RID: 277 RVA: 0x00015F48 File Offset: 0x00014148
		private void TestModWin_Load(object sender, EventArgs e)
		{
			base.Icon = new Icon(Class1.MainFilePath + "logo.ico");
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

		// Token: 0x06000116 RID: 278 RVA: 0x00015FE8 File Offset: 0x000141E8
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
				string text2 = this.WriteDataBuf[i + 3 + this.Con138BegLine];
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
				this.WriteDataBuf[i + 3 + this.Con138BegLine] = text3 + text2;
			}
			Class1.SaveFileDataPro(this.GiFilePathName, this.WriteDataBuf);
		}

		// Token: 0x06000117 RID: 279 RVA: 0x000160EC File Offset: 0x000142EC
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
				string text2 = this.WriteDataBuf[i + 3 + this.ConTestWriteDataTm + this.Con138BegLine];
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
				this.WriteDataBuf[i + 3 + this.ConTestWriteDataTm + this.Con138BegLine] = text3 + text2;
			}
			Class1.SaveFileDataPro(this.GiFilePathName, this.WriteDataBuf);
		}

		// Token: 0x06000118 RID: 280 RVA: 0x000161FC File Offset: 0x000143FC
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

		// Token: 0x06000119 RID: 281 RVA: 0x00016254 File Offset: 0x00014454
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

		// Token: 0x0600011A RID: 282 RVA: 0x00016350 File Offset: 0x00014550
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

		// Token: 0x0600011B RID: 283 RVA: 0x000163E8 File Offset: 0x000145E8
		private void ComuDis(object sender, EventArgs e)
		{
			string comTempStr = this.ComTempStr;
			this.listBox1.Items.Add(comTempStr);
			this.listBox1.SelectedIndex = this.listBox1.Items.Count - 1;
		}

		// Token: 0x0600011C RID: 284 RVA: 0x00016430 File Offset: 0x00014630
		private void SendComDatPro(string TempStr, byte SendByteCt, byte AckByteCt)
		{
			byte[] array = new byte[(int)SendByteCt];
			try
			{
				this.ComTempStr = "TX: " + TempStr;
				for (int i = 0; i < (int)SendByteCt; i++)
				{
					string value = TempStr.Substring(2 * i, 2);
					array[i] = Convert.ToByte(value, 16);
				}
				this.SendByte = 0;
				if (this.OnlyOneLine)
				{
					this.SendByte = (int)SendByteCt;
				}
				this.serialPort1.ReceivedBytesThreshold = (int)AckByteCt + this.SendByte;
				this.serialPort1.Write(array, 0, (int)SendByteCt);
				this.TimeRestartPro();
				base.Invoke(new EventHandler(this.ComuDis));
			}
			catch
			{
				MessageBox.Show("SendComDatPro事件指令:" + this.CommuItem, Class1.RadioName);
			}
		}

		// Token: 0x0600011D RID: 285 RVA: 0x00016510 File Offset: 0x00014710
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
						this.IicAddress = this.Con138BegAdd;
						this.listBox1.Items.Clear();
						this.listBox1.Items.Add("/**********************进入测试模式*************************/");
						this.SendComDatPro(this.ConEntTestCom, 13, 7);
					}
				}
			}
			catch
			{
				MessageBox.Show("button1_Click事件异常", Class1.RadioName);
			}
		}

		// Token: 0x0600011E RID: 286 RVA: 0x00016618 File Offset: 0x00014818
		private byte GetDataTxRxBytePro(int TxRxCt)
		{
			int num = TxRxCt << 1;
			num = 14 + num;
			return (byte)num;
		}

		// Token: 0x0600011F RID: 287 RVA: 0x00016638 File Offset: 0x00014838
		private void SendReadDatAddComPro()
		{
			if ((int)this.CommuCt <= this.ConTestReadDataTm)
			{
				string str = Class1.DataToAscii((long)this.IicAddress, 4);
				string tempStr = this.ConTxReadCom + str + this.ReadCt_OneTm + "FD";
				byte dataTxRxBytePro = this.GetDataTxRxBytePro(this.ConOneTmReadCt);
				this.SendComDatPro(tempStr, 12, dataTxRxBytePro);
				this.IicAddress += this.ConOneTmReadCt;
			}
		}

		// Token: 0x06000120 RID: 288 RVA: 0x000166AC File Offset: 0x000148AC
		private void SendReadAdjDatComPro()
		{
			string str = Class1.DataToAscii((long)this.IicAddress, 4);
			string tempStr = this.ConTxReadCom + str + "3031FD";
			byte dataTxRxBytePro = this.GetDataTxRxBytePro(1);
			this.SendComDatPro(tempStr, 12, dataTxRxBytePro);
		}

		// Token: 0x06000121 RID: 289 RVA: 0x000166F0 File Offset: 0x000148F0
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

		// Token: 0x06000122 RID: 290 RVA: 0x00016788 File Offset: 0x00014988
		private void SendWriteDatAddComPro(byte CurrData)
		{
			if ((int)this.CommuCt <= this.ConTestWriteDataTm)
			{
				string text;
				if (CurrData == 1)
				{
					text = this.WriteDataBuf[(int)(this.CommuCt + 2) + this.ConTestWriteDataTm + this.Con138BegLine];
				}
				else
				{
					text = this.WriteDataBuf[(int)(this.CommuCt + 2) + this.Con138BegLine];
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
				text = Class1.StrHexAutoAdd0Pro((long)this.IicAddress, 4) + Class1.StrHexAutoAdd0Pro((long)this.ConOneTmWriteCt, 2);
				this.GiDefDataBuf += text2;
				text += text2;
				text += this.GetChkSum_AddrPro(text);
				text = Class1.StrToAscii(text);
				text2 = this.ConTxWriteCom + text + "FD";
				byte dataTxRxBytePro = this.GetDataTxRxBytePro(this.ConOneTmWriteCt);
				this.SendComDatPro(text2, dataTxRxBytePro, 7);
				this.IicAddress += this.ConOneTmWriteCt;
			}
		}

		// Token: 0x06000123 RID: 291 RVA: 0x000168D1 File Offset: 0x00014AD1
		private void ControlResPro()
		{
			Cmx138Set.aTimer1.Enabled = false;
		}

		// Token: 0x06000124 RID: 292 RVA: 0x000168E0 File Offset: 0x00014AE0
		private void DisDatatoFacePro(string StrTemp)
		{
			try
			{
				string value = StrTemp.Substring(0, 2);
				string value2 = StrTemp.Substring(2, 2);
				string value3 = StrTemp.Substring(4, 2);
				string value4 = StrTemp.Substring(6, 4);
				string value5 = StrTemp.Substring(10, 4);
				string value6 = StrTemp.Substring(14, 4);
				string value7 = StrTemp.Substring(18, 4);
				int num = Convert.ToInt32(value, 16);
				int num2 = num & 7;
				if (num2 < this.comboBox11.Items.Count)
				{
					this.comboBox11.SelectedIndex = num2;
				}
				else
				{
					this.comboBox11.SelectedIndex = 4;
				}
				num2 = (num & 112);
				num2 >>= 4;
				if (num2 < this.comboBox9.Items.Count)
				{
					this.comboBox9.SelectedIndex = num2;
				}
				else
				{
					this.comboBox9.SelectedIndex = 0;
				}
				int num3 = Convert.ToInt32(value2, 16);
				num2 = (num3 & 7);
				if (num2 < this.comboBox10.Items.Count)
				{
					this.comboBox10.SelectedIndex = num2;
				}
				else
				{
					this.comboBox10.SelectedIndex = 4;
				}
				num2 = (num3 & 112);
				num2 >>= 4;
				if (num2 < this.comboBox8.Items.Count)
				{
					this.comboBox8.SelectedIndex = num2;
				}
				else
				{
					this.comboBox8.SelectedIndex = 0;
				}
				int num4 = Convert.ToInt32(value3, 16);
				num2 = (num4 & 15);
				if (num2 < this.comboBox7.Items.Count)
				{
					this.comboBox7.SelectedIndex = num2;
				}
				else
				{
					this.comboBox7.SelectedIndex = 4;
				}
				num2 = (num4 & 240);
				num2 >>= 4;
				if (num2 < this.comboBox6.Items.Count)
				{
					this.comboBox6.SelectedIndex = num2;
				}
				else
				{
					this.comboBox6.SelectedIndex = 0;
				}
				int num5 = Convert.ToInt32(value4, 16);
				num2 = (num5 & 16383);
				this.textBox11.Text = num2.ToString();
				int num6 = Convert.ToInt32(value5, 16);
				num2 = (num6 & 16383);
				this.textBox10.Text = num2.ToString();
				int num7 = Convert.ToInt32(value6, 16);
				num2 = (num7 & 16383);
				this.textBox1.Text = num2.ToString();
				int num8 = Convert.ToInt32(value7, 16);
				num2 = (num8 & 16383);
				this.textBox2.Text = num2.ToString();
			}
			catch
			{
				MessageBox.Show("DisDatatoFacePro异常", Class1.RadioName);
			}
		}

		// Token: 0x06000125 RID: 293 RVA: 0x00016BC0 File Offset: 0x00014DC0
		private void SetCommuFailPro()
		{
			this.ComFail = true;
			base.Invoke(new EventHandler(this.CtrLResAllPro));
		}

		// Token: 0x06000126 RID: 294 RVA: 0x00016BE0 File Offset: 0x00014DE0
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
							this.IicAddress = this.Con138BegAdd;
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
								Cmx138Set.aTimer1.Enabled = false;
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
						Cmx138Set.aTimer1.Enabled = false;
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
							Cmx138Set.aTimer1.Enabled = false;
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
							Cmx138Set.aTimer1.Enabled = false;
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
				if (this.ComFail)
				{
					MessageBox.Show("DisplayText 异常" + this.CommuItem + this.CommuCt, Class1.RadioName);
				}
			}
		}

		// Token: 0x06000127 RID: 295 RVA: 0x00017174 File Offset: 0x00015374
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

		// Token: 0x06000128 RID: 296 RVA: 0x00017298 File Offset: 0x00015498
		private void GetDeafaulDataPro()
		{
			this.GiCurrDataBuf = "";
			for (int i = 0; i < this.ConTestWriteDataTm; i++)
			{
				string text = this.WriteDataBuf[i + 3 + this.Con138BegLine];
				string a = text.Substring(1, text.Length - 1);
				if (a == "n" || a == "/n")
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

		// Token: 0x06000129 RID: 297 RVA: 0x00017350 File Offset: 0x00015550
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
					this.IicAddress = this.Con138BegAdd;
					this.CommuCt = 0;
					this.CommuItem = 2;
					this.GiDefDataBuf = "";
					this.listBox1.Items.Add("/**********************批写测试模式*************************/");
					this.SendComDatPro(this.ConWriTestCom, 13, 7);
				}
			}
			catch
			{
				MessageBox.Show("button2_Click事件异常", Class1.RadioName);
			}
		}

		// Token: 0x0600012A RID: 298 RVA: 0x0001741C File Offset: 0x0001561C
		private void button6_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x0600012B RID: 299 RVA: 0x0001741F File Offset: 0x0001561F
		private void button7_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x0600012C RID: 300 RVA: 0x00017424 File Offset: 0x00015624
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
				MessageBox.Show("button4_Click事件异常", Class1.RadioName);
			}
		}

		// Token: 0x0600012D RID: 301 RVA: 0x000174A8 File Offset: 0x000156A8
		private void button5_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x0600012E RID: 302 RVA: 0x000174AC File Offset: 0x000156AC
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

		// Token: 0x0600012F RID: 303 RVA: 0x0001752C File Offset: 0x0001572C
		private void EntItemComPro()
		{
		}

		// Token: 0x06000130 RID: 304 RVA: 0x0001752F File Offset: 0x0001572F
		private void dataGridView1_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
		{
			this.EntItemComPro();
		}

		// Token: 0x06000131 RID: 305 RVA: 0x00017539 File Offset: 0x00015739
		private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.GetCurComNo();
			this.SavCurComPro();
		}

		// Token: 0x06000132 RID: 306 RVA: 0x0001754A File Offset: 0x0001574A
		private void radioButton1_CheckedChanged(object sender, EventArgs e)
		{
		}

		// Token: 0x06000133 RID: 307 RVA: 0x0001754D File Offset: 0x0001574D
		private void trackBar1_ValueChanged(object sender, EventArgs e)
		{
		}

		// Token: 0x06000134 RID: 308 RVA: 0x00017550 File Offset: 0x00015750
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

		// Token: 0x06000135 RID: 309 RVA: 0x00017598 File Offset: 0x00015798
		private void dataGridView1_KeyPress(object sender, KeyPressEventArgs e)
		{
			if (e.KeyChar == '\r')
			{
				this.EntItemComPro();
			}
		}

		// Token: 0x06000136 RID: 310 RVA: 0x000175BE File Offset: 0x000157BE
		private void button8_Click(object sender, EventArgs e)
		{
			base.Close();
		}

		// Token: 0x06000137 RID: 311 RVA: 0x000175C8 File Offset: 0x000157C8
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

		// Token: 0x06000138 RID: 312 RVA: 0x000176B4 File Offset: 0x000158B4
		private string GetDataFromFacePro()
		{
			int selectedIndex = this.comboBox11.SelectedIndex;
			int num = this.comboBox9.SelectedIndex;
			int num2 = selectedIndex;
			num <<= 4;
			num2 |= num;
			string text = Class1.DataToHexStr((long)num2);
			int selectedIndex2 = this.comboBox10.SelectedIndex;
			int num3 = this.comboBox8.SelectedIndex;
			int num4 = selectedIndex2;
			num3 <<= 4;
			num4 |= num3;
			string text2 = Class1.DataToHexStr((long)num4);
			int selectedIndex3 = this.comboBox7.SelectedIndex;
			int num5 = this.comboBox6.SelectedIndex;
			int num6 = selectedIndex3;
			num5 <<= 4;
			num6 |= num5;
			string text3 = Class1.DataToHexStr((long)num6);
			string text4 = Class1.StrHexAutoAdd0Pro((long)Convert.ToInt32(this.textBox11.Text, 10), 4);
			string text5 = Class1.StrHexAutoAdd0Pro((long)Convert.ToInt32(this.textBox10.Text, 10), 4);
			string text6 = Class1.StrHexAutoAdd0Pro((long)Convert.ToInt32(this.textBox1.Text, 10), 4);
			string text7 = Class1.StrHexAutoAdd0Pro((long)Convert.ToInt32(this.textBox2.Text, 10), 4);
			string str = string.Concat(new string[]
			{
				text,
				text2,
				text3,
				text4,
				text5,
				text6,
				text7
			});
			return str + "000000000000000000000000000000000000000000";
		}

		// Token: 0x06000139 RID: 313 RVA: 0x00017818 File Offset: 0x00015A18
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
					this.IicAddress = this.Con138BegAdd;
					this.CommuItem = 3;
					this.GiDefDataBuf = "";
					this.listBox1.Items.Add("/**********************写入当前值*************************/");
					this.SendComDatPro(this.ConWriTestCom, 13, 7);
				}
			}
			catch
			{
				MessageBox.Show("button2_Click事件异常", Class1.RadioName);
			}
		}

		// Token: 0x0600013A RID: 314 RVA: 0x000178EC File Offset: 0x00015AEC
		private void comboBox3_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.comboBox2.SelectedIndex = this.comboBox3.SelectedIndex;
		}

		// Token: 0x0600013B RID: 315 RVA: 0x00017908 File Offset: 0x00015B08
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

		// Token: 0x0600013C RID: 316 RVA: 0x0001793B File Offset: 0x00015B3B
		private void groupBox3_MouseCaptureChanged(object sender, EventArgs e)
		{
			this.listBox1.Visible = !this.listBox1.Visible;
		}

		// Token: 0x0600013D RID: 317 RVA: 0x00017958 File Offset: 0x00015B58
		private void textBox11_TextChanged(object sender, EventArgs e)
		{
		}

		// Token: 0x04000103 RID: 259
		private static System.Timers.Timer aTimer1;

		// Token: 0x04000104 RID: 260
		public string BaudRadio = "9600";

		// Token: 0x04000105 RID: 261
		private string[,] ConStrTable;

		// Token: 0x04000106 RID: 262
		private string[] VolumeLev;

		// Token: 0x04000107 RID: 263
		private string ReadCt_OneTm;

		// Token: 0x04000108 RID: 264
		private string WriteCt_OneTm;

		// Token: 0x04000109 RID: 265
		private int ConOneTmReadCt;

		// Token: 0x0400010A RID: 266
		private int ConOneTmWriteCt;

		// Token: 0x0400010B RID: 267
		private int Con138BegAdd;

		// Token: 0x0400010C RID: 268
		private int Con138BegLine;

		// Token: 0x0400010D RID: 269
		private int ConTestReadDataTm;

		// Token: 0x0400010E RID: 270
		private int ConTestWriteDataTm;

		// Token: 0x0400010F RID: 271
		public string GiFilePathName;

		// Token: 0x04000110 RID: 272
		private string GiCurrDataBuf;

		// Token: 0x04000111 RID: 273
		private string GiDefDataBuf;

		// Token: 0x04000112 RID: 274
		private string ComTempStr;

		// Token: 0x04000113 RID: 275
		private string[] WriteDataBuf;

		// Token: 0x04000114 RID: 276
		private bool OnlyOneLine;

		// Token: 0x04000115 RID: 277
		private bool ComFail;

		// Token: 0x04000116 RID: 278
		private bool GbTestMod;

		// Token: 0x04000117 RID: 279
		private bool GbAtLineMod;

		// Token: 0x04000118 RID: 280
		private bool GbItemAjdEn;

		// Token: 0x04000119 RID: 281
		private int IicAddress;

		// Token: 0x0400011A RID: 282
		private int CurrentCom;

		// Token: 0x0400011B RID: 283
		private int SendByte;

		// Token: 0x0400011C RID: 284
		private int CurrAdjData;

		// Token: 0x0400011D RID: 285
		private int CurrAdjItem;

		// Token: 0x0400011E RID: 286
		private byte[] RxBuffer;

		// Token: 0x0400011F RID: 287
		private byte CommuCt;

		// Token: 0x04000120 RID: 288
		private byte CommuItem;

		// Token: 0x04000121 RID: 289
		private string ConEntTestCom;

		// Token: 0x04000122 RID: 290
		private string ConExitTestCom;

		// Token: 0x04000123 RID: 291
		private string ConWriTestCom;

		// Token: 0x04000124 RID: 292
		private string ConExtWriModCom;

		// Token: 0x04000125 RID: 293
		private string ConEntItemCom;

		// Token: 0x04000126 RID: 294
		private string ConExitItemCom;

		// Token: 0x04000127 RID: 295
		private string ConAutoAdjCom;

		// Token: 0x04000128 RID: 296
		private string ConPttpressCom;

		// Token: 0x04000129 RID: 297
		private string ConPttupCom;

		// Token: 0x0400012A RID: 298
		private string ConKeyDatTestCom;

		// Token: 0x0400012B RID: 299
		private string ConTxReadCom;

		// Token: 0x0400012C RID: 300
		private string ConTxWriteCom;

		// Token: 0x0400012D RID: 301
		private string ConAckCom;

		// Token: 0x0400012E RID: 302
		private string ConReadDatAckCom;
	}
}
