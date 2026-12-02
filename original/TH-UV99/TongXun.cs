using System;
using System.ComponentModel;
using System.Drawing;
using System.IO.Ports;
using System.Text;
using System.Threading;
using System.Timers;
using System.Windows.Forms;

namespace _8890DTest
{
	// Token: 0x02000019 RID: 25
	public partial class TongXun : Form
	{
		// Token: 0x0600038B RID: 907 RVA: 0x0006E3C0 File Offset: 0x0006C5C0
		public TongXun()
		{
			string[,] array = new string[2, 17];
			array[0, 0] = "当前串口";
			array[0, 1] = "：被占用,请选择其它串口！";
			array[0, 2] = "逻辑出错步聚:";
			array[0, 3] = "通信失败";
			array[0, 4] = "通信超时，请检查串口和波特率是否正确！";
			array[0, 5] = "非0XFD结束符！";
			array[0, 6] = "非握手应答指应";
			array[0, 7] = "非波特率应答指令";
			array[0, 8] = "读写频密码不正确！";
			array[0, 9] = "非读写频应答指令！";
			array[0, 10] = "非读频应答指令！";
			array[0, 11] = "非写频应答指令！";
			array[0, 12] = "通信成功!";
			array[0, 13] = "非通讯结束应答指令";
			array[0, 14] = "数据非法异常！";
			array[0, 15] = "通信超时";
			array[0, 16] = "非法异常";
			array[1, 0] = "Comport";
			array[1, 1] = "：Occupancy!";
			array[1, 2] = "Logic code Error:";
			array[1, 3] = "Connect Error";
			array[1, 4] = "Communication timed out, please check the com and baud rate correct or not !";
			array[1, 5] = "Connect Error";
			array[1, 6] = "Connect Error";
			array[1, 7] = "Connect Error";
			array[1, 8] = "Code Error！";
			array[1, 9] = "Connect Error！";
			array[1, 10] = "Connect Error！";
			array[1, 11] = "Connect Error！";
			array[1, 12] = "Succeed!";
			array[1, 13] = "Connect Error";
			array[1, 14] = "Connect Error！";
			array[1, 15] = "Connect Error";
			array[1, 16] = "Connect Error";
			this.MessBoxName = array;
			this.components = null;
			//base..ctor();
			this.InitializeComponent();
			base.StartPosition = FormStartPosition.CenterScreen;
			base.ControlBox = false;
		}

		// Token: 0x17000003 RID: 3
		// (get) Token: 0x0600038C RID: 908 RVA: 0x0006E674 File Offset: 0x0006C874
		protected override CreateParams CreateParams
		{
			get
			{
				CreateParams createParams = base.CreateParams;
				createParams.ClassStyle |= 512;
				return createParams;
			}
		}

		// Token: 0x0600038D RID: 909 RVA: 0x0006E6A4 File Offset: 0x0006C8A4
		private void serialPortResSetPro()
		{
			this.serialPort1.PortName = "COM1";
			this.serialPort1.BaudRate = Convert.ToInt32(Class1.Gibaudradio, 10);
			this.serialPort1.DataBits = 8;
			this.serialPort1.StopBits = StopBits.One;
			this.serialPort1.Parity = Parity.None;
			this.serialPort1.RtsEnable = true;
			this.serialPort1.DtrEnable = true;
			this.serialPort1.Encoding = Encoding.ASCII;
		}

		// Token: 0x0600038E RID: 910 RVA: 0x0006E730 File Offset: 0x0006C930
		private void load_GroupBox1Pro()
		{
			this.button1.Text = TongXun.ContlrName[Class1.English_En, 0];
			this.button2.Text = TongXun.ContlrName[Class1.English_En, 1];
			this.button3.Text = TongXun.ContlrName[Class1.English_En, 2];
			this.label1.Text = "接收/发射个数:";
			this.label1.Visible = false;
			this.label2.Text = "0/0";
			this.label2.Visible = false;
			this.radioButton1.Text = "单线写频";
			this.radioButton1.Checked = false;
			this.radioButton1.Visible = false;
			this.radioButton2.Text = "双线写频";
			this.radioButton2.Checked = true;
			this.radioButton2.Visible = false;
		}

		// Token: 0x0600038F RID: 911 RVA: 0x0006E824 File Offset: 0x0006CA24
		private void TongXun_Load(object sender, EventArgs e)
		{
			base.Icon = new Icon(Class1.MainFilePath + "logo.ico");
			this.load_GroupBox1Pro();
			this.serialPortResSetPro();
			this.TimerResPro();
			this.OnlyOneLine = this.radioButton1.Checked;
			if (this.GbReadMod)
			{
				this.button1_Click(sender, e);
			}
			else if (this.GbWriteMod)
			{
				this.button2_Click(sender, e);
			}
			this.checkBox1.Visible = Class1.GbTestModEn;
			this.checkBox1.Checked = Class1.GbAutoWriteEn;
			this.checkBox1.Text = TongXun.ContlrName[Class1.English_En, 8];
		}

		// Token: 0x06000390 RID: 912 RVA: 0x0006E8E0 File Offset: 0x0006CAE0
		private byte OpenWkorkComPro()
		{
			byte result;
			try
			{
				this.serialPort1.BaudRate = Convert.ToInt32(Class1.Gibaudradio, 10);
				this.serialPort1.PortName = "COM" + this.CurrentCom;
				this.serialPort1.Open();
				result = 1;
			}
			catch
			{
				string text = this.MessBoxName[Class1.English_En, 0] + this.CurrentCom + this.MessBoxName[Class1.English_En, 1];
				MessageBox.Show(text, Class1.RadioName);
				result = 0;
			}
			return result;
		}

		// Token: 0x06000391 RID: 913 RVA: 0x0006E990 File Offset: 0x0006CB90
		private void ComuDis(object sender, EventArgs e)
		{
			if (this.ComunicationDisEn)
			{
				string comTempStr = this.ComTempStr;
				this.listBox1.Items.Add(comTempStr);
				this.listBox1.SelectedIndex = this.listBox1.Items.Count - 1;
			}
		}

		// Token: 0x06000392 RID: 914 RVA: 0x0006E9E4 File Offset: 0x0006CBE4
		private void SendComDatPro(string TempStr, int SendByteCt, int AckByteCt)
		{
			byte[] array = new byte[SendByteCt];
			try
			{
				Thread.Sleep(this.GbCommDelay);
				this.ComTempStr = "TX: " + TempStr;
				base.Invoke(new EventHandler(this.ComuDis));
				for (int i = 0; i < SendByteCt; i++)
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
					this.SendByte = SendByteCt;
				}
				this.serialPort1.ReceivedBytesThreshold = AckByteCt + this.SendByte;
				this.serialPort1.Write(array, 0, SendByteCt);
				this.TimeRestartPro();
			}
			catch
			{
				string text = this.MessBoxName[Class1.English_En, 2] + this.CommuCt;
				MessageBox.Show(text, Class1.RadioName);
			}
		}

		// Token: 0x06000393 RID: 915 RVA: 0x0006EB00 File Offset: 0x0006CD00
		private void SendBaudComDatPro()
		{
			string str;
			if (Class1.Gibaudradio == "9600")
			{
				str = "00";
			}
			else if (Class1.Gibaudradio == "19200")
			{
				str = "01";
			}
			else if (Class1.Gibaudradio == "38400")
			{
				str = "02";
			}
			else if (Class1.Gibaudradio == "56000")
			{
				str = "03";
			}
			else if (Class1.Gibaudradio == "57600")
			{
				str = "04";
			}
			else
			{
				str = "00";
			}
			string tempStr = "FEFEEEEFE65556393901FD".Substring(0, "FEFEEEEFE65556393901FD".Length - 4) + str + "FD";
			this.SendComDatPro(tempStr, 11, 7);
			this.serialPort1.Close();
			this.serialPort1.BaudRate = Convert.ToInt32(Class1.Gibaudradio, 10);
			this.serialPort1.Open();
			this.SendByte = 0;
			this.serialPort1.ReceivedBytesThreshold = 7;
		}

		// Token: 0x06000394 RID: 916 RVA: 0x0006EC24 File Offset: 0x0006CE24
		private byte GetDataTxRxBytePro(int SendRxCt)
		{
			int num = 13 + SendRxCt;
			return (byte)num;
		}

		// Token: 0x06000395 RID: 917 RVA: 0x0006EC44 File Offset: 0x0006CE44
		private void SendReadDatAddComPro()
		{
			if (this.IicAddress >= this.ConMaxReadAdrr)
			{
				this.CommuCt = 5;
				this.SendComDatPro("FEFEEEEFE555563939FD", 10, 7);
			}
			else
			{
				string str = Class1.DataToStrPro((long)this.IicAddress, 8) + Class1.DataToStrPro((long)this.ConOneTmReadCt, 4);
				string tempStr = "FEFEEEEFEB" + str + "FD";
				int dataTxRxBytePro = (int)this.GetDataTxRxBytePro(this.ConOneTmReadCt);
				this.SendComDatPro(tempStr, 12, dataTxRxBytePro);
			}
		}

		// Token: 0x06000396 RID: 918 RVA: 0x0006ECCC File Offset: 0x0006CECC
		private string GetChkSum_AddrPro(string TempStr1)
		{
			byte[] array = new byte[this.ConOneTmWriteCt + 6];
			string[] array2 = new string[this.ConOneTmWriteCt + 6];
			int i;
			for (i = 0; i < this.ConOneTmWriteCt + 6; i++)
			{
				array2[i] = TempStr1.Substring(2 * i, 2);
			}
			for (i = 0; i < this.ConOneTmWriteCt + 6; i++)
			{
				array[i] = Convert.ToByte(array2[i], 16);
			}
			byte b = Class1.GetChkSumPro(array);
			i = 256 - (int)b;
			b = (byte)i;
			TempStr1 = Convert.ToString(b, 16);
			i = TempStr1.Length;
			if (i == 1)
			{
				TempStr1 = "0" + TempStr1;
			}
			TempStr1 = Class1.Chga_z_ToA_Z(TempStr1);
			return TempStr1;
		}

		// Token: 0x06000397 RID: 919 RVA: 0x0006ED90 File Offset: 0x0006CF90
		private void SendWriteDatAddComPro()
		{
			try
			{
				if (this.IicAddress >= this.ConMaxWriteAdrr)
				{
					this.CommuCt = 5;
					this.SendComDatPro("FEFEEEEFE555563939FD", 10, 7);
				}
				else
				{
					string text = this.WriteDataBuf[this.IicAddress / this.ConOneRowDatCt + this.FielBegRow];
					int num = this.ConOneTmWriteCt << 1;
					if (this.IicAddress % this.ConOneRowDatCt == 0)
					{
						string a = text.Substring(0, 1);
						if (a == "n" || a == "\n")
						{
							text = text.Substring(7, num);
						}
						else
						{
							text = text.Substring(6, num);
						}
					}
					else
					{
						text = text.Substring(text.Length - num, num);
					}
					text = Class1.StrHexAutoAdd0Pro((long)this.IicAddress, 8) + Class1.StrHexAutoAdd0Pro((long)this.ConOneTmWriteCt, 4) + text;
					text += this.GetChkSum_AddrPro(text);
					string tempStr = "FEFEEEEFE4" + text + "FD";
					byte dataTxRxBytePro = this.GetDataTxRxBytePro(this.ConOneTmWriteCt);
					this.SendComDatPro(tempStr, (int)dataTxRxBytePro, 7);
					this.IicAddress += this.ConOneTmWriteCt;
					if (this.IicAddress == 5760)
					{
						if (!Class1.EditEn)
						{
							this.IicAddress = 6464;
						}
						else
						{
							this.IicAddress = 5760;
						}
					}
					else if (this.IicAddress >= 5808 && this.IicAddress < 6464)
					{
						this.IicAddress = 6464;
					}
				}
			}
			catch
			{
			}
		}

		// Token: 0x06000398 RID: 920 RVA: 0x0006EF6C File Offset: 0x0006D16C
		private void button1_Click(object sender, EventArgs e)
		{
			try
			{
				byte b = this.OpenWkorkComPro();
				if (b != 0)
				{
					this.GbCommDelay = (int)Convert.ToInt16(this.textBox1.Text, 10);
					this.Text = TongXun.ContlrName[Class1.English_En, 0];
					this.listBox1.Items.Clear();
					this.GbReadMod = true;
					this.GbWriteMod = false;
					this.CommuCt = 0;
					this.button1.Enabled = false;
					this.button2.Enabled = false;
					this.button3.Enabled = false;
					this.DataBuffer = "";
					this.GbFirComEn = true;
					Thread.Sleep(500);
					this.SendComDatPro("FEFEEEEFE055563939FD", 10, 36);
				}
			}
			catch
			{
				string text = this.MessBoxName[Class1.English_En, 16];
				MessageBox.Show(text, Class1.RadioName);
			}
		}

		// Token: 0x06000399 RID: 921 RVA: 0x0006F078 File Offset: 0x0006D278
		private void ControlResPro1(object sender, EventArgs e)
		{
			this.button1.Enabled = true;
			this.button2.Enabled = true;
			this.button3.Enabled = true;
		}

		// Token: 0x0600039A RID: 922 RVA: 0x0006F0A4 File Offset: 0x0006D2A4
		private void TimerResPro()
		{
			TongXun.aTimer = new System.Timers.Timer(10000.0);
			TongXun.aTimer.Elapsed += this.OnTimedEvent;
			TongXun.aTimer.Interval = 1000.0;
			TongXun.aTimer.Enabled = false;
		}

		// Token: 0x0600039B RID: 923 RVA: 0x0006F0FC File Offset: 0x0006D2FC
		private void TimeRestartPro()
		{
			TongXun.aTimer.Enabled = false;
			TongXun.aTimer.Interval = 3000.0;
			TongXun.aTimer.Enabled = true;
		}

		// Token: 0x0600039C RID: 924 RVA: 0x0006F12C File Offset: 0x0006D32C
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
			TongXun.aTimer.Enabled = false;
			if (this.GbFirComEn)
			{
				string text = this.MessBoxName[Class1.English_En, 4];
				MessageBox.Show(text, Class1.RadioName);
			}
			else
			{
				string text = this.MessBoxName[Class1.English_En, 3];
				MessageBox.Show(text, Class1.RadioName);
			}
			base.Invoke(new EventHandler(this.ControlResPro1));
		}

		// Token: 0x0600039D RID: 925 RVA: 0x0006F1C7 File Offset: 0x0006D3C7
		private void ControlResPro()
		{
			TongXun.aTimer.Enabled = false;
			this.button1.Enabled = true;
			this.button2.Enabled = true;
			this.button3.Enabled = true;
		}

		// Token: 0x0600039E RID: 926 RVA: 0x0006F200 File Offset: 0x0006D400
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
					text2 = Convert.ToString(this.RxBuffer[i], 16);
					if (text2.Length == 1)
					{
						text2 = "0" + text2;
					}
					text += text2;
				}
				text = Class1.Chga_z_ToA_Z(text);
				this.ComTempStr = "RX: " + text;
				base.Invoke(new EventHandler(this.ComuDis));
				text = text.Substring(2 * this.SendByte, text.Length - 2 * this.SendByte);
				text2 = text.Substring(text.Length - 2, 2);
				if (text2 != "FD")
				{
					this.ComFail = true;
					string text3 = this.MessBoxName[Class1.English_En, 15];
					MessageBox.Show(text3, Class1.RadioName);
					this.ControlResPro();
				}
				else
				{
					switch (this.CommuCt)
					{
					case 0:
						text2 = text.Substring(0, 18);
						if (text2 == "FEFEEFEEE155563939")
						{
							this.GbFirComEn = false;
							text2 = text.Substring(text.Length - 14, 4);
							Class1.ConCodeBuf = text2;
							this.CommuCt = 2;
						}
						else
						{
							this.ComFail = true;
							string text3 = this.MessBoxName[Class1.English_En, 15];
							MessageBox.Show(text3, Class1.RadioName);
							this.ControlResPro();
						}
						break;
					case 1:
						text2 = text.Substring(0, 14);
						if (text2 == "FEFEEFEEE600FD")
						{
							if (Class1.ConCodeBuf == "3435")
							{
								this.CommuCt = 2;
							}
							else
							{
								this.CommuCt = 3;
							}
						}
						else
						{
							this.ComFail = true;
							string text3 = this.MessBoxName[Class1.English_En, 15];
							MessageBox.Show(text3, Class1.RadioName);
							this.ControlResPro();
						}
						break;
					case 2:
						text2 = text.Substring(0, 14);
						if (text2 == "FEFEEFEEE600FD")
						{
							this.CommuCt = 3;
						}
						else
						{
							TongXun.aTimer.Enabled = false;
							this.ComFail = true;
							string text3 = this.MessBoxName[Class1.English_En, 8];
							MessageBox.Show(text3, Class1.RadioName);
							this.ControlResPro();
						}
						break;
					case 3:
						text2 = text.Substring(0, 14);
						if (text2 == "FEFEEFEEE600FD")
						{
							this.IicAddress = 0;
							this.CommuCt = 4;
						}
						else
						{
							this.ComFail = true;
							string text3 = this.MessBoxName[Class1.English_En, 15];
							MessageBox.Show(text3, Class1.RadioName);
							this.ControlResPro();
						}
						break;
					case 4:
						if (this.GbReadMod)
						{
							text2 = text.Substring(0, 10);
							if (text2 == "FEFEEFEEE4")
							{
								text2 = text.Substring(10, text.Length - 12);
								int num = this.ConOneRowDatCt << 1;
								text2 = text2.Substring(0, text2.Length - 2);
								string text4 = text2.Substring(0, 12);
								text2 = text2.Substring(12, text2.Length - 12);
								if (this.IicAddress % this.ConOneRowDatCt == 0)
								{
									int num2 = text2.Length / num;
									int num3 = num2;
									if (text2.Length % num != 0)
									{
										num3++;
									}
									int j;
									for (j = 0; j < num2; j++)
									{
										text4 = Class1.StrHexAutoAdd0Pro((long)(this.IicAddress + this.ConOneRowDatCt * j), 8);
										text4 = text4.Substring(4, 4);
										text4 = Class1.Chga_z_ToA_Z(text4);
										this.DataBuffer = this.DataBuffer + "\n" + text4 + Class1.StrHexAutoAdd0Pro((long)this.ConOneRowDatCt, 2);
										text4 = text2.Substring(0, num);
										text4 = Class1.Chga_z_ToA_Z(text4);
										this.DataBuffer = this.DataBuffer + text4 + "\r";
										text2 = text2.Substring(num, text2.Length - num);
									}
									if (num3 > num2)
									{
										text4 = Class1.StrHexAutoAdd0Pro((long)(this.IicAddress + this.ConOneRowDatCt * j), 8);
										text4 = text4.Substring(4, 4);
										text4 = Class1.Chga_z_ToA_Z(text4);
										this.DataBuffer = this.DataBuffer + "\n" + text4 + Class1.StrHexAutoAdd0Pro((long)this.ConOneRowDatCt, 2);
										this.DataBuffer = this.DataBuffer + text2 + "\r";
									}
								}
								else
								{
									int num2 = this.IicAddress % this.ConOneRowDatCt;
									num2 <<= 1;
									text4 = text2.Substring(0, num2);
									text4 = Class1.Chga_z_ToA_Z(text4);
									this.DataBuffer = this.DataBuffer + text4 + "\r";
									text2 = text2.Substring(num2, text2.Length - num2);
									num2 = text2.Length / num;
									for (int j = 1; j < num2; j++)
									{
										text4 = Class1.StrHexAutoAdd0Pro((long)(this.IicAddress + this.ConOneRowDatCt * j), 8);
										text4 = text4.Substring(4, 4);
										text4 = Class1.Chga_z_ToA_Z(text4);
										this.DataBuffer = this.DataBuffer + "\n" + text4 + Class1.StrHexAutoAdd0Pro((long)this.ConOneRowDatCt, 2);
										text4 = text2.Substring(0, num);
										text4 = Class1.Chga_z_ToA_Z(text4);
										this.DataBuffer = this.DataBuffer + text4 + "\r";
										text2 = text2.Substring(num, text2.Length - num);
									}
								}
								this.IicAddress += this.ConOneTmReadCt;
								double num4 = (double)this.IicAddress * 100.0 / (double)this.ConMaxReadAdrr;
								if (num4 > 100.0)
								{
									num4 = 100.0;
								}
								this.progressBar1.Value = (int)num4;
							}
							else
							{
								this.ComFail = true;
								string text3 = this.MessBoxName[Class1.English_En, 15];
								MessageBox.Show(text3, Class1.RadioName);
								this.ControlResPro();
							}
						}
						else if (this.GbWriteMod)
						{
							text2 = text.Substring(0, 14);
							if (text2 == "FEFEEFEEE600FD")
							{
								double num4 = (double)this.IicAddress * 100.0 / (double)this.ConMaxReadAdrr;
								this.progressBar1.Value = (int)num4;
								this.ComFail = false;
							}
							else
							{
								this.ComFail = true;
								string text3 = this.MessBoxName[Class1.English_En, 15];
								MessageBox.Show(text3, Class1.RadioName);
								this.ControlResPro();
							}
						}
						break;
					case 5:
						text2 = text.Substring(0, 14);
						if (text2 == "FEFEEFEEE600FD")
						{
							TongXun.aTimer.Enabled = false;
							this.progressBar1.Value = 100;
							string text3 = this.MessBoxName[Class1.English_En, 12];
							MessageBox.Show(text3, Class1.RadioName);
							this.ControlResPro();
							this.progressBar1.Value = 0;
							this.ComFail = false;
						}
						else
						{
							this.ComFail = true;
							string text3 = this.MessBoxName[Class1.English_En, 15];
							MessageBox.Show(text3, Class1.RadioName);
							this.ControlResPro();
						}
						break;
					}
				}
			}
			catch
			{
				this.ComFail = true;
				string text3 = this.MessBoxName[Class1.English_En, 15];
				MessageBox.Show(text3, Class1.RadioName);
				this.ControlResPro();
			}
		}

		// Token: 0x0600039F RID: 927 RVA: 0x0006FA60 File Offset: 0x0006DC60
		private void SaveReadDataPro()
		{
			string text = Class1.ReadFileDataPro(this.GiFilePathName);
			string[] array = text.Split(new char[]
			{
				'\r'
			});
			text = this.DataBuffer.Substring(0, 1);
			if ("\n" == text || "n" == text)
			{
				this.DataBuffer = this.DataBuffer.Substring(1, this.DataBuffer.Length - 1);
			}
			string[] array2 = this.DataBuffer.Split(new char[]
			{
				'\n'
			});
			int num = Class1.FielBegRow;
			for (int i = 0; i <= array2.GetLength(0) - 1; i++)
			{
				string text2 = array2[i].Substring(0, 6);
				text2 = Class1.Chga_z_ToA_Z(text2);
				if (i == 135)
				{
					i = 135;
				}
				int j;
				for (j = num; j <= array.GetLength(0) - 1; j++)
				{
					if (array[j].Length >= 1)
					{
						string a = array[j].Substring(0, 1);
						string text3;
						if (a == "\n" || a == "n")
						{
							text3 = array[j].Substring(1, 6);
						}
						else
						{
							text3 = array[j].Substring(0, 6);
						}
						if (text3 == text2)
						{
							array[j] = "\n" + array2[i];
							num = j;
							break;
						}
					}
				}
				if (j == array.GetLength(0))
				{
					break;
				}
			}
			for (int i = 0; i <= array.GetLength(0) - 1; i++)
			{
				string text3 = array[i];
				if (text3.Length != 0)
				{
					text3 = text3.Substring(text3.Length - 1, 1);
					if (text3 == "\r")
					{
						array[i] = array[i].Substring(0, array[i].Length - 1);
					}
				}
			}
			Class1.SaveFileDataPro(this.GiFilePathName, array);
		}

		// Token: 0x060003A0 RID: 928 RVA: 0x0006FCA4 File Offset: 0x0006DEA4
		private void CloseWindPro(object sender, EventArgs e)
		{
			base.Close();
		}

		// Token: 0x060003A1 RID: 929 RVA: 0x0006FCB0 File Offset: 0x0006DEB0
		private void LoadCodeWindow(object sender, EventArgs e)
		{
			new 密码输入框
			{
				GiFileName1 = this.GiFilePathName,
				CodeTypePt = 0
			}.ShowDialog(this);
		}

		// Token: 0x060003A2 RID: 930 RVA: 0x0006FCE0 File Offset: 0x0006DEE0
		private void LoadCodeWindow1(object sender, EventArgs e)
		{
			new 密码输入框
			{
				GiFileName1 = this.GiFilePathName,
				CodeTypePt = 1
			}.ShowDialog(this);
		}

		// Token: 0x060003A3 RID: 931 RVA: 0x0006FD10 File Offset: 0x0006DF10
		private void LoadCodeWindow2(object sender, EventArgs e)
		{
			new 密码输入框
			{
				GiFileName1 = this.GiFilePathName,
				CodeTypePt = 2
			}.ShowDialog(this);
		}

		// Token: 0x060003A4 RID: 932 RVA: 0x0006FD40 File Offset: 0x0006DF40
		private void serialPort1_DataReceived(object sender, SerialDataReceivedEventArgs e)
		{
			int bytesToRead = this.serialPort1.BytesToRead;
			if (this.serialPort1.ReceivedBytesThreshold == bytesToRead)
			{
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
						this.serialPort1.Close();
					}
					else
					{
						this.GbAtLineMod = false;
					}
					switch (this.CommuCt)
					{
					case 0:
						this.SendComDatPro("FEFEEEEFE055563939FD", 10, 36);
						break;
					case 1:
						this.SendBaudComDatPro();
						break;
					case 2:
						if (Class1.ConCodeBuf == "3435")
						{
							TongXun.aTimer.Enabled = false;
							base.Invoke(new EventHandler(this.LoadCodeWindow));
							string tempStr = "FEFEEEEFE7" + Class1.GiRightCode + "FD";
							this.SendComDatPro(tempStr, 10, 7);
						}
						else
						{
							this.CommuCt = 3;
							if (this.GbReadMod)
							{
								this.SendComDatPro("FEFEEEEFE255563939FD", 10, 7);
							}
							else if (this.GbWriteMod)
							{
								this.SendComDatPro("FEFEEEEFE355563939FD", 10, 7);
							}
						}
						break;
					case 3:
						if (this.GbReadMod)
						{
							this.SendComDatPro("FEFEEEEFE255563939FD", 10, 7);
						}
						else if (this.GbWriteMod)
						{
							this.SendComDatPro("FEFEEEEFE355563939FD", 10, 7);
						}
						break;
					case 4:
						if (this.GbReadMod)
						{
							this.SendReadDatAddComPro();
						}
						else if (this.GbWriteMod)
						{
							this.SendWriteDatAddComPro();
						}
						break;
					case 5:
						if (this.GbReadMod)
						{
							this.SaveReadDataPro();
							this.R_W_Succeed = true;
						}
						this.serialPort1.Close();
						if (!this.ComunicationDisEn)
						{
							base.Invoke(new EventHandler(this.CloseWindPro));
						}
						break;
					}
				}
			}
		}

		// Token: 0x060003A5 RID: 933 RVA: 0x0006FF98 File Offset: 0x0006E198
		private void timer1_Tick(object sender, EventArgs e)
		{
			if (!this.GbAtLineMod)
			{
				this.serialPort1.Close();
			}
			else
			{
				this.GbAtLineMod = false;
			}
			TongXun.aTimer.Enabled = false;
			string text = this.MessBoxName[Class1.English_En, 3];
			MessageBox.Show(text, Class1.RadioName);
			this.button1.Enabled = true;
			this.button2.Enabled = true;
			this.button3.Enabled = true;
		}

		// Token: 0x060003A6 RID: 934 RVA: 0x00070018 File Offset: 0x0006E218
		private void button2_Click(object sender, EventArgs e)
		{
			try
			{
				if (Class1.GbAutoWriteEn)
				{
					new TestModWin
					{
						BaudRadio = Class1.Gibaudradio,
						CurrentCom = this.CurrentCom
					}.ShowDialog(this);
					Thread.Sleep(500);
				}
				byte b = this.OpenWkorkComPro();
				if (b != 0)
				{
					this.GbCommDelay = (int)Convert.ToInt16(this.textBox1.Text, 10);
					this.listBox1.Items.Clear();
					this.Text = TongXun.ContlrName[Class1.English_En, 1];
					this.GbWriteMod = true;
					this.GbReadMod = false;
					this.CommuCt = 0;
					this.button1.Enabled = false;
					this.button2.Enabled = false;
					this.button3.Enabled = false;
					string text = Class1.ReadFileDataPro(this.GiFilePathName);
					this.WriteDataBuf = text.Split(new char[]
					{
						'\r'
					});
					this.GbFirComEn = true;
					Thread.Sleep(500);
					this.SendComDatPro("FEFEEEEFE055563939FD", 10, 36);
				}
			}
			catch
			{
				string text2 = this.MessBoxName[Class1.English_En, 3];
				MessageBox.Show(text2, Class1.RadioName);
			}
		}

		// Token: 0x060003A7 RID: 935 RVA: 0x0007018C File Offset: 0x0006E38C
		private void button3_Click(object sender, EventArgs e)
		{
			this.serialPort1.Close();
			TongXun.aTimer.Enabled = false;
			base.Close();
		}

		// Token: 0x060003A8 RID: 936 RVA: 0x000701AE File Offset: 0x0006E3AE
		private void radioButton2_CheckedChanged(object sender, EventArgs e)
		{
		}

		// Token: 0x060003A9 RID: 937 RVA: 0x000701B1 File Offset: 0x0006E3B1
		private void groupBox1_Enter(object sender, EventArgs e)
		{
		}

		// Token: 0x060003AA RID: 938 RVA: 0x000701B4 File Offset: 0x0006E3B4
		private void TongXun_FormClosed(object sender, FormClosedEventArgs e)
		{
			this.serialPort1.Close();
			TongXun.aTimer.Enabled = false;
		}

		// Token: 0x060003AB RID: 939 RVA: 0x000701CF File Offset: 0x0006E3CF
		private void radioButton1_CheckedChanged(object sender, EventArgs e)
		{
			this.OnlyOneLine = this.radioButton1.Checked;
		}

		// Token: 0x060003AC RID: 940 RVA: 0x000701E4 File Offset: 0x0006E3E4
		private void groupBox3_MouseCaptureChanged(object sender, EventArgs e)
		{
			if (this.ComunicationDisEn)
			{
				base.Height -= this.listBox1.Height;
				this.listBox1.Visible = false;
				this.ComunicationDisEn = false;
				this.label3.Enabled = false;
				this.label3.Visible = false;
				this.textBox1.Enabled = false;
				this.textBox1.Visible = false;
			}
			else
			{
				base.Height += this.listBox1.Height;
				this.listBox1.Visible = true;
				this.ComunicationDisEn = true;
				this.label3.Enabled = true;
				this.label3.Visible = true;
				this.textBox1.Enabled = true;
				this.textBox1.Visible = true;
			}
		}

		// Token: 0x060003AD RID: 941 RVA: 0x000702C7 File Offset: 0x0006E4C7
		private void groupBox3_Enter(object sender, EventArgs e)
		{
		}

		// Token: 0x060003B0 RID: 944 RVA: 0x00070D3C File Offset: 0x0006EF3C
		// Note: this type is marked as 'beforefieldinit'.
		static TongXun()
		{
			string[,] array = new string[2, 9];
			array[0, 0] = "读频";
			array[0, 1] = "写频";
			array[0, 2] = "退出";
			array[0, 3] = "DTMF";
			array[0, 4] = "2 音";
			array[0, 5] = "5 音";
			array[0, 6] = "频段范围      ";
			array[0, 7] = "GPS 系统      ";
			array[0, 8] = "注意打勾时，写频前会先写调测数据!!!";
			array[1, 0] = "Read  ";
			array[1, 1] = "Write ";
			array[1, 2] = "Exit";
			array[1, 3] = "DTMF";
			array[1, 4] = "2Tone";
			array[1, 5] = "5Tone";
			array[1, 6] = "Frequency Rang";
			array[1, 7] = "GPS System      ";
			array[1, 8] = "Write test data  first!!!";
			TongXun.ContlrName = array;
		}

		// Token: 0x04000679 RID: 1657
		private const int CP_NOCLOSE_BUTTON = 512;

		// Token: 0x0400067A RID: 1658
		private static System.Timers.Timer aTimer;

		// Token: 0x0400067B RID: 1659
		private int GbCommDelay = 15;

		// Token: 0x0400067C RID: 1660
		private int FielBegRow = 3;

		// Token: 0x0400067D RID: 1661
		private int ConOneRowDatCt = 32;

		// Token: 0x0400067E RID: 1662
		private int ConOneTmReadCt = 32;

		// Token: 0x0400067F RID: 1663
		private int ConOneTmWriteCt = 32;

		// Token: 0x04000680 RID: 1664
		private int ConMaxReadAdrr = 8864;

		// Token: 0x04000681 RID: 1665
		private int ConMaxWriteAdrr = 8864;

		// Token: 0x04000682 RID: 1666
		public string GiFilePathName = "e:\\1.icf";

		// Token: 0x04000683 RID: 1667
		private int IicAddress;

		// Token: 0x04000684 RID: 1668
		private string DataBuffer;

		// Token: 0x04000685 RID: 1669
		private bool OnlyOneLine = false;

		// Token: 0x04000686 RID: 1670
		private bool ComFail = false;

		// Token: 0x04000687 RID: 1671
		public int CurrentCom = 6;

		// Token: 0x04000688 RID: 1672
		private int SendByte = 0;

		// Token: 0x04000689 RID: 1673
		public bool GbReadMod = true;

		// Token: 0x0400068A RID: 1674
		public bool GbWriteMod = false;

		// Token: 0x0400068B RID: 1675
		private bool GbAtLineMod = false;

		// Token: 0x0400068C RID: 1676
		private byte[] RxBuffer = new byte[200];

		// Token: 0x0400068D RID: 1677
		private string[] WriteDataBuf;

		// Token: 0x0400068E RID: 1678
		private byte CommuCt = 0;

		// Token: 0x0400068F RID: 1679
		public bool R_W_Succeed = false;

		// Token: 0x04000690 RID: 1680
		private string ComTempStr;

		// Token: 0x04000691 RID: 1681
		private bool ComunicationDisEn = false;

		// Token: 0x04000692 RID: 1682
		private bool GbFirComEn = true;

		// Token: 0x04000693 RID: 1683
		private string[,] MessBoxName;

		// Token: 0x04000694 RID: 1684
		public static string[,] ContlrName;
	}
}
