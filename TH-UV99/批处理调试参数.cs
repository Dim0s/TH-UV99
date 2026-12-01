using System;
using System.ComponentModel;
using System.Drawing;
using System.IO.Ports;
using System.Threading;
using System.Timers;
using System.Windows.Forms;

namespace _8890DTest
{
	// Token: 0x0200001B RID: 27
	public partial class 批处理调试参数 : Form
	{
		// Token: 0x060003B9 RID: 953 RVA: 0x00071904 File Offset: 0x0006FB04
		public 批处理调试参数()
		{
			this.InitializeComponent();
			base.StartPosition = FormStartPosition.CenterScreen;
		}

		// Token: 0x060003BA RID: 954 RVA: 0x00071AAE File Offset: 0x0006FCAE
		private void TimerResPro()
		{
			批处理调试参数.aTimer1 = new System.Timers.Timer(10000.0);
			批处理调试参数.aTimer1.Elapsed += this.OnTimedEvent;
			批处理调试参数.aTimer1.Enabled = false;
		}

		// Token: 0x060003BB RID: 955 RVA: 0x00071AE7 File Offset: 0x0006FCE7
		private void TimeRestartPro()
		{
			批处理调试参数.aTimer1.Enabled = false;
			批处理调试参数.aTimer1.Interval = 1200.0;
			批处理调试参数.aTimer1.Enabled = true;
		}

		// Token: 0x060003BC RID: 956 RVA: 0x00071B18 File Offset: 0x0006FD18
		private void OnTimedEvent(object source, ElapsedEventArgs e)
		{
			byte[] array = new byte[200];
			this.GbResSendTm++;
			if (this.GbResSendTm < 5)
			{
				if (this.serialPort1.IsOpen)
				{
					批处理调试参数.aTimer1.Enabled = false;
					批处理调试参数.aTimer1.Interval = 500.0;
					批处理调试参数.aTimer1.Enabled = true;
					this.serialPort1.DiscardInBuffer();
					this.SendComDatPro(this.CurrCommandStr, this.CurrSendByteCt, this.CurrAckByteCt);
				}
			}
			else
			{
				if (!this.GbAtLineMod)
				{
					this.serialPort1.Close();
				}
				else
				{
					this.GbAtLineMod = false;
				}
				批处理调试参数.aTimer1.Enabled = false;
				MessageBox.Show("通信超时", "RadioName");
				base.Invoke(new EventHandler(this.CtrLResAllPro));
			}
		}

		// Token: 0x060003BD RID: 957 RVA: 0x00071C08 File Offset: 0x0006FE08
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

		// Token: 0x060003BE RID: 958 RVA: 0x00071CA0 File Offset: 0x0006FEA0
		public void LoadFileDataDisPro()
		{
			string text = Class1.ReadFileDataPro(this.GiFilePathName);
			this.WriteDataBuf = text.Split(new char[]
			{
				'\r'
			});
		}

		// Token: 0x060003BF RID: 959 RVA: 0x00071CDF File Offset: 0x0006FEDF
		private void 批处理调试参数_Load(object sender, EventArgs e)
		{
			base.Icon = new Icon(Class1.MainFilePath + "logo.ico");
			this.TimerResPro();
			this.button3.Enabled = false;
			this.LoadFileDataDisPro();
		}

		// Token: 0x060003C0 RID: 960 RVA: 0x00071D18 File Offset: 0x0006FF18
		private void ComuDis(object sender, EventArgs e)
		{
			string comTempStr = this.ComTempStr;
			this.listBox1.Items.Add(comTempStr);
			this.listBox1.SelectedIndex = this.listBox1.Items.Count - 1;
		}

		// Token: 0x060003C1 RID: 961 RVA: 0x00071D60 File Offset: 0x0006FF60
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
				Thread.Sleep(30);
				this.TimeRestartPro();
				base.Invoke(new EventHandler(this.ComuDis));
			}
			catch
			{
				MessageBox.Show("SendComDatPro事件指令:" + this.CommuItem, Class1.RadioName);
			}
		}

		// Token: 0x060003C2 RID: 962 RVA: 0x00071E48 File Offset: 0x00070048
		private void FirSendComDatPro(string TempStr, byte SendByteCt, byte AckByteCt)
		{
			this.GbResSendTm = 0;
			this.CurrCommandStr = TempStr;
			this.CurrSendByteCt = SendByteCt;
			this.CurrAckByteCt = AckByteCt;
			this.SendComDatPro(TempStr, SendByteCt, AckByteCt);
		}

		// Token: 0x060003C3 RID: 963 RVA: 0x00071E74 File Offset: 0x00070074
		private void ComunicationStartPro()
		{
			try
			{
				byte b = this.OpenWkorkComPro();
				if (b != 0)
				{
					this.button1.Enabled = false;
					this.GbTestMod = true;
					if (this.GbReadMod)
					{
						this.CommuItem = 0;
						this.button4.Enabled = false;
					}
					else
					{
						this.CommuItem = 2;
						this.button4.Enabled = true;
					}
					this.CommuCt = 0;
					this.GiCurrDataBuf = "";
					this.progressBar1.Value = 0;
					this.IicAddress = this.ConTetBegAdd;
					this.listBox1.Items.Clear();
					this.listBox1.Items.Add("/**********************进入测试模式*************************/");
					this.FirSendComDatPro(this.ConEntTestCom, 13, 7);
				}
			}
			catch
			{
				MessageBox.Show("button1_Click事件异常", Class1.RadioName);
			}
		}

		// Token: 0x060003C4 RID: 964 RVA: 0x00071F78 File Offset: 0x00070178
		private void button1_Click(object sender, EventArgs e)
		{
			if (this.button4.Enabled)
			{
				this.GbReadMod = true;
			}
			this.ComunicationStartPro();
		}

		// Token: 0x060003C5 RID: 965 RVA: 0x00071FA8 File Offset: 0x000701A8
		private void CtrLResAllPro(object sender, EventArgs e)
		{
			this.GbTestMod = false;
			this.button1.Enabled = true;
			this.button2.Enabled = true;
			this.button3.Enabled = false;
		}

		// Token: 0x060003C6 RID: 966 RVA: 0x00071FD9 File Offset: 0x000701D9
		private void SetCommuFailPro()
		{
			this.ComFail = true;
			base.Invoke(new EventHandler(this.CtrLResAllPro));
		}

		// Token: 0x060003C7 RID: 967 RVA: 0x00071FF8 File Offset: 0x000701F8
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
					switch (this.CommuCt)
					{
					case 0:
						text2 = text.Substring(0, 14);
						if (text2 == this.ConAckCom)
						{
							this.CommuCt += 1;
							this.IicAddress = this.ConTetBegAdd;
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
					case 1:
					case 2:
					case 3:
					case 4:
					case 5:
					case 6:
					case 7:
					case 8:
					case 9:
					case 10:
						text2 = text.Substring(0, 10);
						if (text2 == this.ConReadDatAckCom)
						{
							text2 = text.Substring(10, text.Length - 11);
							text2 = Class1.AllAsciiToStr(text2);
							text2 = text2.Substring(6, text2.Length - 8);
							this.GiCurrDataBuf += text2;
							if (7 == this.CommuCt)
							{
								this.IicAddress = this.ConSct3258BegAdd;
							}
							this.CommuCt += 1;
							double num = (double)this.IicAddress * 100.0 / (double)this.ConMaxReadAdrr;
							if (num >= 100.0)
							{
								num = 100.0;
							}
							this.progressBar1.Value = (int)num;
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
					case 11:
						text2 = text.Substring(0, 10);
						if (text2 == this.ConReadDatAckCom)
						{
							text2 = text.Substring(10, text.Length - 11);
							text2 = Class1.AllAsciiToStr(text2);
							text2 = text2.Substring(6, text2.Length - 8);
							this.GiCurrDataBuf += text2;
							this.CommuCt += 1;
							批处理调试参数.aTimer1.Enabled = false;
							this.button1.Text = "读频";
							this.button1.Enabled = true;
							this.button2.Enabled = true;
							this.GbAtLineMod = false;
							this.button3.Enabled = true;
							this.button4.Enabled = true;
							MessageBox.Show("读频成功！", Class1.RadioName);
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
					break;
				case 1:
					text2 = text.Substring(0, 14);
					if (text2 == this.ConAckCom)
					{
						批处理调试参数.aTimer1.Enabled = false;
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
						if (8 == this.CommuCt)
						{
							this.IicAddress = this.ConSct3258BegAdd;
						}
						this.CommuCt += 1;
						double num = (double)this.IicAddress * 100.0 / (double)this.ConMaxWriteAdrr;
						if (num >= 100.0)
						{
							num = 100.0;
						}
						this.progressBar1.Value = (int)num;
						if ((int)this.CommuCt > this.ConTestWriteDataTm + 2)
						{
							批处理调试参数.aTimer1.Enabled = false;
							this.GbAtLineMod = false;
							this.button1.Enabled = true;
							this.button2.Enabled = true;
							this.button1.Text = "读频";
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

		// Token: 0x060003C8 RID: 968 RVA: 0x00072660 File Offset: 0x00070860
		private byte GetDataTxRxBytePro(int TxRxCt)
		{
			int num = TxRxCt << 1;
			num = 14 + num;
			return (byte)num;
		}

		// Token: 0x060003C9 RID: 969 RVA: 0x00072680 File Offset: 0x00070880
		private void SendReadDatAddComPro()
		{
			if ((int)this.CommuCt <= this.ConTestReadDataTm)
			{
				string str = Class1.DataToAscii((long)this.IicAddress, 4);
				string tempStr = this.ConTxReadCom + str + this.ReadCt_OneTm + "FD";
				byte dataTxRxBytePro = this.GetDataTxRxBytePro(this.ConOneTmReadCt);
				this.FirSendComDatPro(tempStr, 12, dataTxRxBytePro);
				this.IicAddress += this.ConOneTmReadCt;
			}
		}

		// Token: 0x060003CA RID: 970 RVA: 0x000726F4 File Offset: 0x000708F4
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

		// Token: 0x060003CB RID: 971 RVA: 0x0007278C File Offset: 0x0007098C
		private void SendWriteDatAddComPro(byte CurrData)
		{
			if ((int)this.CommuCt <= this.ConTestWriteDataTm + 1)
			{
				string text = this.WriteDataBuf[(int)(this.CommuCt + 1) + this.ConBegLine];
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
				this.FirSendComDatPro(text2, dataTxRxBytePro, 7);
				this.IicAddress += this.ConOneTmWriteCt;
			}
		}

		// Token: 0x060003CC RID: 972 RVA: 0x000728AC File Offset: 0x00070AAC
		private void serialPort1_DataReceived(object sender, SerialDataReceivedEventArgs e)
		{
			this.Listening = true;
			this.serialPort1.Read(this.RxBuffer, 0, this.serialPort1.ReceivedBytesThreshold);
			this.GbAtLineMod = true;
			base.Invoke(new EventHandler(this.DisplayText));
			if (this.ComFail)
			{
				this.serialPort1.Close();
			}
			else
			{
				if (!this.GbAtLineMod)
				{
					this.GbItemAjdEn = false;
					this.serialPort1.Close();
					return;
				}
				this.GbAtLineMod = false;
				switch (this.CommuItem)
				{
				case 0:
					this.SendReadDatAddComPro();
					break;
				case 2:
					if ((int)this.CommuCt == this.ConTestWriteDataTm + 2)
					{
						this.FirSendComDatPro(this.ConExtWriModCom, 13, 7);
					}
					else if (this.CommuCt == 1)
					{
						this.FirSendComDatPro(this.ConWriTestCom, 13, 7);
					}
					else
					{
						this.SendWriteDatAddComPro(0);
					}
					break;
				}
			}
			this.Listening = false;
		}

		// Token: 0x060003CD RID: 973 RVA: 0x000729CE File Offset: 0x00070BCE
		private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
		{
		}

		// Token: 0x060003CE RID: 974 RVA: 0x000729D4 File Offset: 0x00070BD4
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
				string text2 = this.WriteDataBuf[i + 3 + this.ConBegLine];
				text2 = Class2.AutoAdd_n_Pro(text2);
				text2 = text2.Substring(0, 7);
				string str = this.GiDefDataBuf.Substring(i * num, num);
				this.WriteDataBuf[i + 3 + this.ConBegLine] = text2 + str;
			}
			Class1.SaveFileDataPro(this.GiFilePathName, this.WriteDataBuf);
		}

		// Token: 0x060003CF RID: 975 RVA: 0x00072A9C File Offset: 0x00070C9C
		private void button3_Click(object sender, EventArgs e)
		{
			if (this.GbTestMod)
			{
				this.button3.Enabled = false;
				this.GiDefDataBuf = Class1.Chga_z_ToA_Z(this.GiCurrDataBuf);
				this.SavDefDataPro();
			}
		}

		// Token: 0x060003D0 RID: 976 RVA: 0x00072AE0 File Offset: 0x00070CE0
		private void button2_Click(object sender, EventArgs e)
		{
			if (this.serialPort1.IsOpen)
			{
				while (this.Listening)
				{
					Application.DoEvents();
					Thread.Sleep(10);
				}
				if (this.serialPort1.IsOpen)
				{
					this.serialPort1.Close();
				}
				批处理调试参数.aTimer1.Enabled = false;
				base.Close();
			}
			else
			{
				base.Close();
			}
		}

		// Token: 0x060003D1 RID: 977 RVA: 0x00072B5A File Offset: 0x00070D5A
		private void button4_Click(object sender, EventArgs e)
		{
			this.GbReadMod = false;
			this.ComunicationStartPro();
		}

		// Token: 0x040006B5 RID: 1717
		private static System.Timers.Timer aTimer1;

		// Token: 0x040006B6 RID: 1718
		private string ReadCt_OneTm = "3230";

		// Token: 0x040006B7 RID: 1719
		private int ConOneTmReadCt = 32;

		// Token: 0x040006B8 RID: 1720
		private int ConOneTmWriteCt = 32;

		// Token: 0x040006B9 RID: 1721
		private int ConTetBegAdd = 512;

		// Token: 0x040006BA RID: 1722
		private int ConSct3258BegAdd = 800;

		// Token: 0x040006BB RID: 1723
		private int Con1846BegAdd = 896;

		// Token: 0x040006BC RID: 1724
		private int Con1846BegLine = 7;

		// Token: 0x040006BD RID: 1725
		private int ConTestReadDataTm = 11;

		// Token: 0x040006BE RID: 1726
		private int ConTestWriteDataTm = 11;

		// Token: 0x040006BF RID: 1727
		public string BaudRadio = "9600";

		// Token: 0x040006C0 RID: 1728
		private int ConMaxReadAdrr = 896;

		// Token: 0x040006C1 RID: 1729
		private int ConMaxWriteAdrr = 896;

		// Token: 0x040006C2 RID: 1730
		public string GiFilePathName = "TestModDef.icf";

		// Token: 0x040006C3 RID: 1731
		private string GiCurrDataBuf;

		// Token: 0x040006C4 RID: 1732
		private string GiDefDataBuf;

		// Token: 0x040006C5 RID: 1733
		private string ComTempStr;

		// Token: 0x040006C6 RID: 1734
		private string[] WriteDataBuf;

		// Token: 0x040006C7 RID: 1735
		private bool Listening = false;

		// Token: 0x040006C8 RID: 1736
		private bool OnlyOneLine = false;

		// Token: 0x040006C9 RID: 1737
		private bool ComFail = false;

		// Token: 0x040006CA RID: 1738
		private bool GbTestMod = false;

		// Token: 0x040006CB RID: 1739
		private bool GbAtLineMod = false;

		// Token: 0x040006CC RID: 1740
		private bool GbItemAjdEn;

		// Token: 0x040006CD RID: 1741
		public bool GbReadMod = true;

		// Token: 0x040006CE RID: 1742
		private int IicAddress;

		// Token: 0x040006CF RID: 1743
		public int CurrentCom = 3;

		// Token: 0x040006D0 RID: 1744
		private int SendByte = 0;

		// Token: 0x040006D1 RID: 1745
		private int CurrAdjData;

		// Token: 0x040006D2 RID: 1746
		private int CurrAdjItem = 0;

		// Token: 0x040006D3 RID: 1747
		private int ConBegLine = 20;

		// Token: 0x040006D4 RID: 1748
		private byte[] RxBuffer = new byte[200];

		// Token: 0x040006D5 RID: 1749
		private byte CommuCt = 0;

		// Token: 0x040006D6 RID: 1750
		private byte CommuItem = 0;

		// Token: 0x040006D7 RID: 1751
		private int GbResSendTm;

		// Token: 0x040006D8 RID: 1752
		private string CurrCommandStr;

		// Token: 0x040006D9 RID: 1753
		private byte CurrSendByteCt;

		// Token: 0x040006DA RID: 1754
		private byte CurrAckByteCt;

		// Token: 0x040006DB RID: 1755
		private string ConEntTestCom = "FEFEEEEFF026980000000000FD";

		// Token: 0x040006DC RID: 1756
		private string ConExitTestCom = "FEFEEEEFF126980000000000FD";

		// Token: 0x040006DD RID: 1757
		private string ConWriTestCom = "FEFEEEEFF226980000000000FD";

		// Token: 0x040006DE RID: 1758
		private string ConExtWriModCom = "FEFEEEEFF726980000000000FD";

		// Token: 0x040006DF RID: 1759
		private string ConEntItemCom = "FEFEEEEFFA26980000";

		// Token: 0x040006E0 RID: 1760
		private string ConExitItemCom = "FEFEEEEFF326980000093039FD";

		// Token: 0x040006E1 RID: 1761
		private string ConAutoAdjCom = "FEFEEEEFF826980000";

		// Token: 0x040006E2 RID: 1762
		private string ConPttpressCom = "FEFEEEEFF426980000";

		// Token: 0x040006E3 RID: 1763
		private string ConPttupCom = "FEFEEEEFF526980000";

		// Token: 0x040006E4 RID: 1764
		private string ConKeyDatTestCom = "FEFEEEEFF626980000093039FD";

		// Token: 0x040006E5 RID: 1765
		private string ConTxReadCom = "FEFEEEEFEB";

		// Token: 0x040006E6 RID: 1766
		private string ConTxWriteCom = "FEFEEEEFE4";

		// Token: 0x040006E7 RID: 1767
		private string ConAckCom = "FEFEEFEEE600FD";

		// Token: 0x040006E8 RID: 1768
		private string ConReadDatAckCom = "FEFEEFEEE4";
	}
}
