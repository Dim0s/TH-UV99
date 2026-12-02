using System;
using System.ComponentModel;
using System.Drawing;
using System.IO.Ports;
using System.Threading;
using System.Timers;
using System.Windows.Forms;

namespace _8890DTest
{
	// Token: 0x02000016 RID: 22
	public partial class 模拟参数总体调节 : Form
	{
		// Token: 0x060002A2 RID: 674 RVA: 0x0004DF28 File Offset: 0x0004C128
		private void TimerResPro()
		{
			模拟参数总体调节.aTimer = new System.Timers.Timer(10000.0);
			模拟参数总体调节.aTimer.Elapsed += this.OnTimedEvent;
			模拟参数总体调节.aTimer.Interval = 1000.0;
			模拟参数总体调节.aTimer.Enabled = false;
		}

		// Token: 0x060002A3 RID: 675 RVA: 0x0004DF80 File Offset: 0x0004C180
		private void TimeRestartPro()
		{
			模拟参数总体调节.aTimer.Enabled = false;
			模拟参数总体调节.aTimer.Interval = 3000.0;
			模拟参数总体调节.aTimer.Enabled = true;
		}

		// Token: 0x060002A4 RID: 676 RVA: 0x0004DFB0 File Offset: 0x0004C1B0
		private void OnTimedEvent(object source, ElapsedEventArgs e)
		{
			this.GbAtLineMod = false;
			if (this.serialPort1.IsOpen)
			{
				this.serialPort1.Close();
			}
			模拟参数总体调节.aTimer.Enabled = false;
			if (this.GbFirComEn)
			{
				MessageBox.Show("通信失败，请检查连接或选择正确串口！", "RadioName");
			}
			else
			{
				MessageBox.Show("通信超时", "RadioName");
			}
			base.Invoke(new EventHandler(this.ControlResPro1));
		}

		// Token: 0x060002A5 RID: 677 RVA: 0x0004E031 File Offset: 0x0004C231
		private void ControlResPro()
		{
			模拟参数总体调节.aTimer.Enabled = false;
			this.button1.Enabled = true;
			this.button2.Enabled = true;
			this.button3.Enabled = true;
		}

		// Token: 0x060002A6 RID: 678 RVA: 0x0004E068 File Offset: 0x0004C268
		private void ControlResPro1(object sender, EventArgs e)
		{
			模拟参数总体调节.aTimer.Enabled = false;
			for (int i = 0; i <= 6; i++)
			{
				this.Button_Arr[i].Enabled = true;
			}
			if ((this.GbPTTon && this.CommuCt <= 4) || (this.GbRxEnable && this.CommuCt <= 2))
			{
				this.GbPTTon = false;
				this.GbRxEnable = false;
			}
			else
			{
				this.GbAdjEn = false;
				base.Invoke(new EventHandler(this.CtrlSet));
			}
		}

		// Token: 0x060002A7 RID: 679 RVA: 0x0004E100 File Offset: 0x0004C300
		private void LoadControlResPro(object sender, EventArgs e)
		{
			模拟参数总体调节.aTimer.Enabled = false;
			for (int i = 0; i <= 6; i++)
			{
				this.Button_Arr[i].Enabled = false;
			}
			this.Button_Arr[2].Enabled = true;
			for (int i = 0; i <= 20; i++)
			{
				this.Label_Arr[i].Enabled = true;
			}
			this.GbAdjEn = false;
			this.GbRxEnable = false;
			this.GbPTTon = false;
			this.button1.Text = "开始发射调节";
			this.button2.Text = "开始接收调节";
		}

		// Token: 0x060002A8 RID: 680 RVA: 0x0004E1A8 File Offset: 0x0004C3A8
		public 模拟参数总体调节()
		{
			this.InitializeComponent();
			base.StartPosition = FormStartPosition.CenterScreen;
		}

		// Token: 0x060002A9 RID: 681 RVA: 0x0004E2F4 File Offset: 0x0004C4F4
		private void textBox1_TextChanged(object sender, EventArgs e)
		{
			if (!this.GbAdjEn && (!this.GbPTTon || this.CommuCt > 4) && (!this.GbRxEnable || this.CommuCt > 2))
			{
				if (!this.serialPort1.IsOpen)
				{
					try
					{
						this.serialPort1.Open();
						this.AdjContrlEnPro();
						this.ComTempStr = "##调节项目:频率  指令:3030   长度:3034##";
						base.Invoke(new EventHandler(this.ComuDis));
						string freDataPro = this.GetFreDataPro();
						this.GiCurComm = freDataPro;
						this.SendComDatPro(freDataPro, 18, 7);
					}
					catch
					{
					}
				}
			}
		}

		// Token: 0x060002AA RID: 682 RVA: 0x0004E3B4 File Offset: 0x0004C5B4
		private void button2_Click(object sender, EventArgs e)
		{
			if (!this.GbRxEnable)
			{
				this.GbRxEnable = true;
				if (this.GbPTTon)
				{
					this.GbPTTon = false;
					try
					{
						if (this.GbTestMod)
						{
							byte b = this.OpenWkorkComPro();
							if (b == 0)
							{
								return;
							}
							this.CommuItem = 3;
							this.listBox1.Items.Add("/**********************退出调试项模式*************************/");
							this.SendComDatPro("FEFEEEEFF355563838093039FD", 13, 7);
						}
					}
					catch
					{
					}
				}
				for (int i = 2; i <= 15; i++)
				{
					this.Numer_Arr[i].Enabled = false;
					this.Label_Arr[i].Enabled = false;
				}
				this.button2.Text = "结束接收调节";
				this.button1.Text = "开始发射调节";
				this.Numer_Arr[0].Enabled = true;
				this.Numer_Arr[1].Enabled = true;
				this.Label_Arr[0].Enabled = true;
				this.Label_Arr[1].Enabled = true;
				for (int i = 16; i <= 19; i++)
				{
					this.Numer_Arr[i].Enabled = true;
					this.Label_Arr[i].Enabled = true;
				}
			}
			else
			{
				this.GbRxEnable = false;
				for (int i = 2; i <= 15; i++)
				{
					this.Numer_Arr[i].Enabled = true;
					this.Label_Arr[i].Enabled = true;
				}
				this.button2.Text = "开始接收调节";
				try
				{
					if (this.GbTestMod)
					{
						byte b = this.OpenWkorkComPro();
						if (b != 0)
						{
							this.CommuItem = 3;
							this.listBox1.Items.Add("/**********************退出调试项模式*************************/");
							this.SendComDatPro("FEFEEEEFF355563838093039FD", 13, 7);
						}
					}
				}
				catch
				{
				}
			}
		}

		// Token: 0x060002AB RID: 683 RVA: 0x0004E5E0 File Offset: 0x0004C7E0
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

		// Token: 0x060002AC RID: 684 RVA: 0x0004E678 File Offset: 0x0004C878
		private void ComuDis(object sender, EventArgs e)
		{
			if (this.ComunicationDisEn)
			{
				string comTempStr = this.ComTempStr;
				this.listBox1.Items.Add(comTempStr);
				this.listBox1.SelectedIndex = this.listBox1.Items.Count - 1;
			}
		}

		// Token: 0x060002AD RID: 685 RVA: 0x0004E6CC File Offset: 0x0004C8CC
		private void CtrlSet(object sender, EventArgs e)
		{
			if (this.GbRxEnable)
			{
				this.Label_Arr[0].Enabled = false;
				for (int i = 0; i <= 6; i++)
				{
					this.Label_Arr[i].Enabled = false;
				}
				for (int i = 0; i <= 6; i++)
				{
					this.Numer_Arr[i].Enabled = false;
				}
				this.Numer_Arr[1].Enabled = true;
			}
			else if (this.GbPTTon)
			{
				for (int i = 0; i <= 6; i++)
				{
					this.Label_Arr[i].Enabled = true;
				}
				this.Label_Arr[1].Enabled = false;
				for (int i = 0; i <= 6; i++)
				{
					this.Numer_Arr[i].Enabled = true;
				}
				this.Numer_Arr[1].Enabled = false;
			}
		}

		// Token: 0x060002AE RID: 686 RVA: 0x0004E7C0 File Offset: 0x0004C9C0
		private void SendComDatPro(string TempStr, byte SendByteCt, byte AckByteCt)
		{
			byte[] array = new byte[(int)SendByteCt];
			Thread.Sleep(this.GbCommDelay);
			this.ComTempStr = "TX: " + TempStr;
			base.Invoke(new EventHandler(this.ComuDis));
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
		}

		// Token: 0x060002AF RID: 687 RVA: 0x0004E87C File Offset: 0x0004CA7C
		private string GetUp_DownDataPro(NumericUpDown numericUpDownContrl, int length)
		{
			string text;
			try
			{
				text = numericUpDownContrl.Value.ToString();
				text = Class1.ConvertString(text, 10, 16);
			}
			catch
			{
				text = "55";
			}
			if (text.Length < length)
			{
				int num = length - text.Length;
				for (int i = 0; i < num; i++)
				{
					text = "0" + text;
				}
			}
			text = Class1.StrToAscii(text);
			return text;
		}

		// Token: 0x060002B0 RID: 688 RVA: 0x0004E90C File Offset: 0x0004CB0C
		private string GetFreDataPro()
		{
			string text;
			try
			{
				text = "400.000";
			}
			catch
			{
				text = "400.000";
			}
			text = Class2.ChgRxFreToDataPro(text);
			text = Class1.StrToAscii(text);
			text = "FEFEEEEFA030303034" + text + "FD";
			return text;
		}

		// Token: 0x060002B1 RID: 689 RVA: 0x0004E964 File Offset: 0x0004CB64
		private void button1_Click(object sender, EventArgs e)
		{
			if (!this.GbPTTon)
			{
				this.GbRxEnable = false;
				this.GbPTTon = true;
				for (int i = 2; i <= 15; i++)
				{
					this.Numer_Arr[i].Enabled = true;
					this.Label_Arr[i].Enabled = true;
				}
				this.button1.Text = "结束发射调节";
				this.button2.Text = "开始接收调节";
				this.Numer_Arr[0].Enabled = false;
				this.Numer_Arr[1].Enabled = false;
				this.Label_Arr[0].Enabled = false;
				this.Label_Arr[1].Enabled = false;
				for (int i = 16; i <= 19; i++)
				{
					this.Numer_Arr[i].Enabled = false;
					this.Label_Arr[i].Enabled = false;
				}
			}
			else
			{
				try
				{
					if (this.GbTestMod)
					{
						byte b = this.OpenWkorkComPro();
						if (b == 0)
						{
							return;
						}
						this.CommuItem = 3;
						this.listBox1.Items.Add("/**********************退出调试项模式*************************/");
						this.SendComDatPro("FEFEEEEFF355563838093039FD", 13, 7);
					}
				}
				catch
				{
				}
				this.GbPTTon = false;
				this.Numer_Arr[0].Enabled = true;
				this.Numer_Arr[1].Enabled = true;
				this.Label_Arr[0].Enabled = true;
				this.Label_Arr[1].Enabled = true;
				for (int i = 16; i <= 19; i++)
				{
					this.Numer_Arr[i].Enabled = true;
					this.Label_Arr[i].Enabled = true;
				}
				this.button1.Text = "开始发射调节";
			}
		}

		// Token: 0x060002B2 RID: 690 RVA: 0x0004EB54 File Offset: 0x0004CD54
		private void AdjContrlEnPro()
		{
			this.GbAdjEn = true;
			if (this.GbPTTon)
			{
				this.CommuCt = 4;
			}
			else if (this.GbRxEnable)
			{
				this.CommuCt = 2;
			}
		}

		// Token: 0x060002B3 RID: 691 RVA: 0x0004EB94 File Offset: 0x0004CD94
		private void numericUpDown1_ValueChanged(object sender, EventArgs e)
		{
			if (!this.GbAdjEn && this.CommuCt > 4)
			{
				if (!this.serialPort1.IsOpen)
				{
					try
					{
						this.serialPort1.Open();
						this.AdjContrlEnPro();
						this.ComTempStr = "##调节项目:频率微调  指令:3132   长度:3031##";
						base.Invoke(new EventHandler(this.ComuDis));
						string text = this.GetUp_DownDataPro(this.numericUpDown1, 2);
						text = "FEFEEEEFA031323031" + text + "FD";
						this.SendComDatPro(text, 12, 7);
					}
					catch
					{
					}
				}
			}
		}

		// Token: 0x060002B4 RID: 692 RVA: 0x0004EC48 File Offset: 0x0004CE48
		private void numericUpDown2_ValueChanged(object sender, EventArgs e)
		{
			if (this.GbRxEnable)
			{
				if (!this.GbAdjEn && this.CommuCt > 2)
				{
					if (!this.serialPort1.IsOpen)
					{
						try
						{
							this.serialPort1.Open();
							this.AdjContrlEnPro();
							this.ComTempStr = "##调节项目:静噪调节  指令:3133   长度:3031##";
							base.Invoke(new EventHandler(this.ComuDis));
							string text = this.GetUp_DownDataPro(this.numericUpDown2, 2);
							text = "FEFEEEEFA031333031" + text + "FD";
							this.SendComDatPro(text, 12, 7);
						}
						catch
						{
						}
					}
				}
			}
		}

		// Token: 0x060002B5 RID: 693 RVA: 0x0004ED0C File Offset: 0x0004CF0C
		private void numericUpDown5_ValueChanged(object sender, EventArgs e)
		{
			if (!this.GbAdjEn && this.CommuCt > 4)
			{
				if (!this.serialPort1.IsOpen)
				{
					try
					{
						this.serialPort1.Open();
						this.AdjContrlEnPro();
						this.ComTempStr = "##调节项目:高功调节  指令:3135   长度:3031##";
						base.Invoke(new EventHandler(this.ComuDis));
						string text = this.GetUp_DownDataPro(this.numericUpDown5, 2);
						text = "FEFEEEEFA031353031" + text + "FD";
						this.SendComDatPro(text, 12, 7);
					}
					catch
					{
					}
				}
			}
		}

		// Token: 0x060002B6 RID: 694 RVA: 0x0004EDC0 File Offset: 0x0004CFC0
		private void numericUpDown3_ValueChanged(object sender, EventArgs e)
		{
			if (!this.GbAdjEn && this.CommuCt > 4)
			{
				if (!this.serialPort1.IsOpen)
				{
					try
					{
						this.serialPort1.Open();
						this.AdjContrlEnPro();
						this.ComTempStr = "##调节项目:频偏调节  指令:3136   长度:3031##";
						base.Invoke(new EventHandler(this.ComuDis));
						string text = this.GetUp_DownDataPro(this.numericUpDown3, 2);
						text = "FEFEEEEFA031363031" + text + "FD";
						this.SendComDatPro(text, 12, 7);
					}
					catch
					{
					}
				}
			}
		}

		// Token: 0x060002B7 RID: 695 RVA: 0x0004EE74 File Offset: 0x0004D074
		private void numericUpDown4_ValueChanged(object sender, EventArgs e)
		{
			if (!this.GbAdjEn && this.CommuCt > 4)
			{
				if (!this.serialPort1.IsOpen)
				{
					try
					{
						this.serialPort1.Open();
						this.AdjContrlEnPro();
						this.ComTempStr = "##调节项目:低功调节  指令:3134   长度:3031##";
						base.Invoke(new EventHandler(this.ComuDis));
						string text = this.GetUp_DownDataPro(this.numericUpDown4, 2);
						text = "FEFEEEEFA031343031" + text + "FD";
						this.SendComDatPro(text, 12, 7);
					}
					catch
					{
					}
				}
			}
		}

		// Token: 0x060002B8 RID: 696 RVA: 0x0004EF28 File Offset: 0x0004D128
		private void numericUpDown6_ValueChanged(object sender, EventArgs e)
		{
			if (!this.GbAdjEn && this.CommuCt > 4)
			{
				if (!this.serialPort1.IsOpen)
				{
					try
					{
						this.serialPort1.Open();
						this.AdjContrlEnPro();
						this.ComTempStr = "##调节项目:数字亚音  指令:3137   长度:3031##";
						base.Invoke(new EventHandler(this.ComuDis));
						string text = this.GetUp_DownDataPro(this.numericUpDown6, 2);
						text = "FEFEEEEFA031373031" + text + "FD";
						this.SendComDatPro(text, 12, 7);
					}
					catch
					{
					}
				}
			}
		}

		// Token: 0x060002B9 RID: 697 RVA: 0x0004EFDC File Offset: 0x0004D1DC
		private void numericUpDown7_ValueChanged(object sender, EventArgs e)
		{
			if (!this.GbAdjEn && this.CommuCt > 4)
			{
				if (!this.serialPort1.IsOpen)
				{
					try
					{
						this.serialPort1.Open();
						this.AdjContrlEnPro();
						this.ComTempStr = "##调节项目:模拟亚音  指令:3138   长度:3031##";
						base.Invoke(new EventHandler(this.ComuDis));
						string text = this.GetUp_DownDataPro(this.numericUpDown7, 2);
						text = "FEFEEEEFA031383031" + text + "FD";
						this.SendComDatPro(text, 12, 7);
					}
					catch
					{
					}
				}
			}
		}

		// Token: 0x060002BA RID: 698 RVA: 0x0004F090 File Offset: 0x0004D290
		private void SetContrlAs_arrPro()
		{
			this.Label_Arr = new Label[21];
			this.Label_Arr[0] = this.label2;
			this.Label_Arr[1] = this.label13;
			this.Label_Arr[2] = this.label3;
			this.Label_Arr[3] = this.label9;
			this.Label_Arr[4] = this.label4;
			this.Label_Arr[5] = this.label14;
			this.Label_Arr[6] = this.label12;
			this.Label_Arr[7] = this.label15;
			this.Label_Arr[8] = this.label5;
			this.Label_Arr[9] = this.label16;
			this.Label_Arr[10] = this.label7;
			this.Label_Arr[11] = this.label17;
			this.Label_Arr[12] = this.label6;
			this.Label_Arr[13] = this.label18;
			this.Label_Arr[14] = this.label10;
			this.Label_Arr[15] = this.label11;
			this.Label_Arr[16] = this.label20;
			this.Label_Arr[17] = this.label21;
			this.Label_Arr[18] = this.label8;
			this.Label_Arr[19] = this.label1;
			this.Label_Arr[20] = this.label19;
			this.Numer_Arr = new NumericUpDown[20];
			this.Numer_Arr[0] = this.numericUpDown1;
			this.Numer_Arr[1] = this.numericUpDown2;
			this.Numer_Arr[2] = this.numericUpDown3;
			this.Numer_Arr[3] = this.numericUpDown4;
			this.Numer_Arr[4] = this.numericUpDown5;
			this.Numer_Arr[5] = this.numericUpDown6;
			this.Numer_Arr[6] = this.numericUpDown7;
			this.Numer_Arr[7] = this.numericUpDown8;
			this.Numer_Arr[8] = this.numericUpDown9;
			this.Numer_Arr[9] = this.numericUpDown10;
			this.Numer_Arr[10] = this.numericUpDown11;
			this.Numer_Arr[11] = this.numericUpDown12;
			this.Numer_Arr[12] = this.numericUpDown13;
			this.Numer_Arr[13] = this.numericUpDown14;
			this.Numer_Arr[14] = this.numericUpDown15;
			this.Numer_Arr[15] = this.numericUpDown16;
			this.Numer_Arr[16] = this.numericUpDown19;
			this.Numer_Arr[17] = this.numericUpDown20;
			this.Numer_Arr[0] = this.numericUpDown17;
			this.Numer_Arr[1] = this.numericUpDown18;
			this.Button_Arr = new Button[7];
			this.Button_Arr[0] = this.button1;
			this.Button_Arr[1] = this.button2;
			this.Button_Arr[2] = this.button3;
			this.Button_Arr[3] = this.button4;
			this.Button_Arr[4] = this.button5;
			this.Button_Arr[5] = this.button6;
			this.Button_Arr[6] = this.button7;
		}

		// Token: 0x060002BB RID: 699 RVA: 0x0004F37C File Offset: 0x0004D57C
		public void LoadFileDataDisPro()
		{
			string text = "";
			try
			{
				string text2 = Class1.ReadFileDataPro(this.GiFilePathName);
				this.WriteDataBuf = text2.Split(new char[]
				{
					'\r'
				});
				for (int i = 0; i < 2; i++)
				{
					string text3 = this.WriteDataBuf[i + 3];
					text3 = Class2.AutoAdd_n_Pro(text3);
					string a = text3.Substring(0, 1);
					if (a == "\n" || a == "n")
					{
						text += text3.Substring(7, text3.Length - 7);
					}
					else
					{
						text += text3.Substring(6, text3.Length - 6);
					}
				}
				string text4 = text;
				this.GiDefDataBuf = text4;
				this.GiCurrDataBuf = text4;
				this.DisDatatoGridViewXX();
			}
			catch
			{
			}
		}

		// Token: 0x060002BC RID: 700 RVA: 0x0004F484 File Offset: 0x0004D684
		private void AngSet_Load(object sender, EventArgs e)
		{
			base.Icon = new Icon(Class1.MainFilePath + "logo.ico");
			this.SetContrlAs_arrPro();
			for (int i = 0; i <= 6; i++)
			{
				this.Numer_Arr[i].Maximum = 127m;
				this.Numer_Arr[i].Hexadecimal = false;
			}
			this.Numer_Arr[0].Maximum = 255m;
			this.TimerResPro();
			this.comboBox1.SelectedIndex = 1;
			this.comboBox2.SelectedIndex = 1;
			this.comboBox5.SelectedIndex = 1;
			this.comboBox3.SelectedIndex = 1;
			Class1.GetAllTestDefFilePro(this.GiFilePathName);
			this.LoadFileDataDisPro();
		}

		// Token: 0x060002BD RID: 701 RVA: 0x0004F554 File Offset: 0x0004D754
		private void SetDisDataPro(int i, int ArrPt)
		{
			try
			{
				string value = this.GiCurrDataBuf.Substring(i * 2, 2);
				int value2 = Convert.ToInt32(value, 16);
				this.Numer_Arr[ArrPt].Value = value2;
			}
			catch
			{
				MessageBox.Show("读出的数据异常", Class1.RadioName);
			}
		}

		// Token: 0x060002BE RID: 702 RVA: 0x0004F5BC File Offset: 0x0004D7BC
		private void DisDatatoGridViewXX()
		{
			try
			{
				this.SetDisDataPro(0, 0);
				string value = this.GiCurrDataBuf.Substring(2, 2);
				int num = Convert.ToInt32(value, 16);
				num &= 127;
				this.numericUpDown18.Value = num;
				value = this.GiCurrDataBuf.Substring(4, 2);
				num = Convert.ToInt32(value, 16);
				if (num == 160)
				{
					num = 0;
				}
				else if (num == 224)
				{
					num = 1;
				}
				else
				{
					num = 1;
				}
				this.comboBox1.SelectedIndex = num;
				value = this.GiCurrDataBuf.Substring(6, 2);
				num = Convert.ToInt32(value, 16);
				num &= 1;
				this.comboBox2.SelectedIndex = num;
				value = this.GiCurrDataBuf.Substring(8, 2);
				num = Convert.ToInt32(value, 16);
				if (num >= 128)
				{
					num = 52;
				}
				this.numericUpDown21.Value = num;
				value = this.GiCurrDataBuf.Substring(10, 2);
				num = Convert.ToInt32(value, 16);
				if (num >= 128)
				{
					num = 52;
				}
				this.numericUpDown22.Value = num;
				value = this.GiCurrDataBuf.Substring(12, 2);
				num = Convert.ToInt32(value, 16);
				if (num >= 63)
				{
					num = 55;
				}
				this.numericUpDown26.Value = num;
				value = this.GiCurrDataBuf.Substring(14, 2);
				num = Convert.ToInt32(value, 16);
				if (num >= 63)
				{
					num = 48;
				}
				this.numericUpDown27.Value = num;
				value = this.GiCurrDataBuf.Substring(16, 2);
				num = Convert.ToInt32(value, 16);
				if (num >= 63)
				{
					num = 8;
				}
				this.numericUpDown28.Value = num;
				value = this.GiCurrDataBuf.Substring(18, 2);
				num = Convert.ToInt32(value, 16);
				if (num >= 63)
				{
					num = 42;
				}
				this.numericUpDown29.Value = num;
				value = this.GiCurrDataBuf.Substring(20, 2);
				num = Convert.ToInt32(value, 16);
				if (num >= 63)
				{
					num = 12;
				}
				this.numericUpDown23.Value = num;
				value = this.GiCurrDataBuf.Substring(22, 2);
				num = Convert.ToInt32(value, 16);
				if (num >= 63)
				{
					num = 31;
				}
				this.numericUpDown24.Value = num;
				value = this.GiCurrDataBuf.Substring(24, 2);
				num = Convert.ToInt32(value, 16);
				if (num >= 63)
				{
					num = 3;
				}
				this.numericUpDown25.Value = num;
				value = this.GiCurrDataBuf.Substring(26, 2);
				num = Convert.ToInt32(value, 16);
				int num2 = num & 15;
				if (num2 >= 3)
				{
					this.comboBox3.SelectedIndex = 3;
				}
				else
				{
					this.comboBox3.SelectedIndex = num2;
				}
				int num3 = num & 16;
				if (num3 == 0)
				{
					this.checkBox2.Checked = true;
				}
				else
				{
					this.checkBox2.Checked = false;
				}
				int num4 = num & 32;
				if (num4 == 0)
				{
					this.checkBox3.Checked = true;
				}
				else
				{
					this.checkBox3.Checked = false;
				}
				num4 = (num & 64);
				if (num4 == 0)
				{
					this.checkBox1.Checked = true;
				}
				else
				{
					this.checkBox1.Checked = false;
				}
				num4 = (num & 128);
				if (num4 == 0)
				{
					this.checkBox4.Checked = true;
				}
				else
				{
					this.checkBox4.Checked = false;
				}
				value = this.GiCurrDataBuf.Substring(28, 2);
				num = Convert.ToInt32(value, 16);
				if (num >= 128)
				{
					num = 64;
				}
				this.numericUpDown30.Value = num;
				value = this.GiCurrDataBuf.Substring(30, 2);
				num = Convert.ToInt32(value, 16);
				if (num >= 128)
				{
					num = 96;
				}
				this.numericUpDown31.Value = num;
				value = this.GiCurrDataBuf.Substring(32, 2);
				num = Convert.ToInt32(value, 16);
				if (num >= 128)
				{
					num = 77;
				}
				this.numericUpDown32.Value = num;
				value = this.GiCurrDataBuf.Substring(34, 2);
				num = Convert.ToInt32(value, 16);
				if (num >= 128)
				{
					num = 57;
				}
				this.numericUpDown33.Value = num;
				value = this.GiCurrDataBuf.Substring(36, 2);
				num = Convert.ToInt32(value, 16);
				this.numericUpDown34.Value = num;
				value = this.GiCurrDataBuf.Substring(38, 2);
				num = Convert.ToInt32(value, 16);
				if (num >= 128)
				{
					num = 57;
				}
				this.numericUpDown36.Value = num;
				value = this.GiCurrDataBuf.Substring(40, 2);
				num = Convert.ToInt32(value, 16);
				this.numericUpDown35.Value = num;
			}
			catch
			{
				MessageBox.Show("读出的数据异常", Class1.RadioName);
			}
		}

		// Token: 0x060002BF RID: 703 RVA: 0x0004FB2C File Offset: 0x0004DD2C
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

		// Token: 0x060002C0 RID: 704 RVA: 0x0004FBC4 File Offset: 0x0004DDC4
		private string SendWriteDatAddComPro()
		{
			string text = "";
			string result;
			if ((int)this.CommuCt <= this.GiTestWriteDataTm)
			{
				if (1 == this.CommuCt)
				{
					this.ComTempStr = "##保存数据1: 长度:3031##";
					base.Invoke(new EventHandler(this.ComuDis));
					text = this.GiDefDataBuf.Substring(0, this.GiDefDataBuf.Length);
					this.IicAddress = this.ConAdjTetBegAdd;
				}
				string text2 = Class1.DataToStrPro((long)this.IicAddress, 8) + Class1.DataToStrPro((long)this.ConOneTmReadCt, 4);
				text2 += text;
				text2 += this.GetChkSum_AddrPro(text2);
				text = "FEFEEEEFE4" + text2 + "FD";
				result = text;
			}
			else
			{
				result = "";
			}
			return result;
		}

		// Token: 0x060002C1 RID: 705 RVA: 0x0004FC9C File Offset: 0x0004DE9C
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
					MessageBox.Show("通信结束非FD！", Class1.RadioName);
					base.Invoke(new EventHandler(this.ControlResPro1));
				}
				else
				{
					switch (this.CommuItem)
					{
					case 0:
						text2 = text.Substring(0, 14);
						if (text2 == "FEFEEFEEE600FD")
						{
							this.CommuCt += 1;
							if (this.GbRxEnable)
							{
								switch (this.CommuCt)
								{
								case 1:
								{
									this.ComTempStr = "##调节项目:频率  指令:3030   长度:3034##";
									base.Invoke(new EventHandler(this.ComuDis));
									string text3 = this.GetFreDataPro();
									this.GiCurComm = text3;
									break;
								}
								case 2:
								{
									this.ComTempStr = "##调节项目:静噪调节  指令:3133   长度:3031##";
									base.Invoke(new EventHandler(this.ComuDis));
									string text3 = this.GetUp_DownDataPro(this.numericUpDown2, 2);
									this.GiCurComm = "FEFEEEEFA031333031" + text3 + "FD";
									break;
								}
								case 3:
									this.GbAtLineMod = false;
									模拟参数总体调节.aTimer.Enabled = false;
									base.Invoke(new EventHandler(this.CtrlSet));
									break;
								}
							}
							else if (this.GbPTTon)
							{
								switch (this.CommuCt)
								{
								case 1:
								{
									this.ComTempStr = "##调节项目:频率调节  指令:3132    长度:3031##";
									base.Invoke(new EventHandler(this.ComuDis));
									string text3 = this.GetUp_DownDataPro(this.numericUpDown1, 2);
									this.GiCurComm = "FEFEEEEFA031323031" + text3 + "FD";
									break;
								}
								case 2:
								{
									this.ComTempStr = "##调节项目:低功调节  指令:3134  长度:3031##";
									base.Invoke(new EventHandler(this.ComuDis));
									string text3 = this.GetUp_DownDataPro(this.numericUpDown4, 2);
									this.GiCurComm = "FEFEEEEFA031343031" + text3 + "FD";
									break;
								}
								case 3:
								{
									this.ComTempStr = "##调节项目:频偏调节  指令:3136   长度:3031##";
									base.Invoke(new EventHandler(this.ComuDis));
									string text3 = this.GetUp_DownDataPro(this.numericUpDown3, 2);
									this.GiCurComm = "FEFEEEEFA031363031" + text3 + "FD";
									break;
								}
								case 4:
									this.ComTempStr = "##调节项目:模拟发射  指令:3535   长度:3031##";
									base.Invoke(new EventHandler(this.ComuDis));
									this.GiCurComm = "FEFEEEEFA0353530313333FD";
									break;
								case 5:
									this.GbAtLineMod = false;
									模拟参数总体调节.aTimer.Enabled = false;
									this.ControlResPro();
									break;
								}
							}
						}
						else
						{
							this.ComFail = true;
							MessageBox.Show("应答信号出错！", Class1.RadioName);
							base.Invoke(new EventHandler(this.ControlResPro1));
						}
						break;
					case 1:
						this.CommuCt += 1;
						text2 = text.Substring(0, 14);
						if (text2 == "FEFEEFEEE600FD")
						{
							switch (this.CommuCt)
							{
							case 1:
								this.GiCurComm = this.SendWriteDatAddComPro();
								break;
							case 2:
								this.ComTempStr = "##保存成功##############";
								base.Invoke(new EventHandler(this.ComuDis));
								this.GiCurComm = "FEFEEEEFF755563838000000FD";
								this.GbAtLineMod = false;
								模拟参数总体调节.aTimer.Enabled = false;
								MessageBox.Show("写入成功！", Class1.RadioName);
								break;
							}
						}
						else
						{
							this.ComFail = true;
							MessageBox.Show("写入当前值应答信号出错！", Class1.RadioName);
							base.Invoke(new EventHandler(this.ControlResPro1));
						}
						break;
					case 2:
						if (0 == this.CommuCt)
						{
							text2 = text.Substring(0, 14);
							if (text2 == "FEFEEFEEE600FD")
							{
								this.CommuCt += 1;
								this.IicAddress = this.ConAdjTetBegAdd;
								this.ConOneTmReadCt = 32;
								string str = Class1.DataToStrPro((long)this.IicAddress, 8) + Class1.DataToStrPro((long)this.ConReadLength, 4);
								this.GiCurComm = "FEFEEEEFEB" + str + "FD";
							}
							else
							{
								this.ComFail = true;
								MessageBox.Show("写入当前值应答信号出错！", Class1.RadioName);
								base.Invoke(new EventHandler(this.ControlResPro1));
							}
						}
						else if (this.GiTestWriteDataTm == (int)this.CommuCt)
						{
							this.CommuCt += 1;
							text2 = text.Substring(0, 10);
							if (text2 == "FEFEEFEEE4")
							{
								text2 = text.Substring(10, text.Length - 11);
								text2 = text2.Substring(12, text2.Length - 12);
								this.GiCurrDataBuf = text2;
								this.DisDatatoGridViewXX();
								this.GbAtLineMod = false;
								模拟参数总体调节.aTimer.Enabled = false;
								base.Invoke(new EventHandler(this.ControlResPro1));
								MessageBox.Show("读取成功！", Class1.RadioName);
								this.GbTestMod = true;
							}
						}
						break;
					case 3:
						text2 = text.Substring(0, 14);
						if (text2 == "FEFEEFEEE600FD")
						{
							模拟参数总体调节.aTimer.Enabled = false;
							this.GbAtLineMod = false;
						}
						else if (this.ComFail)
						{
							MessageBox.Show("DisplayText通信失败" + this.CommuItem + this.CommuCt, Class1.RadioName);
						}
						break;
					case 7:
						if (0 == this.CommuCt)
						{
							text2 = text.Substring(0, 14);
							if (text2 == "FEFEEFEEE600FD")
							{
								this.CommuCt += 1;
								this.IicAddress = this.ConBatadjAddr;
							}
							else if (this.ComFail)
							{
								MessageBox.Show("DisplayText通信失败" + this.CommuItem + this.CommuCt, Class1.RadioName);
							}
						}
						else
						{
							text2 = text.Substring(0, 10);
							if (text2 == "FEFEEFEEE4")
							{
								模拟参数总体调节.aTimer.Enabled = false;
								text2 = text.Substring(10, text.Length - 12);
								text2 = text2.Substring(12, text2.Length - 14);
								this.CommuCt += 1;
								if (this.CommuCt > 1)
								{
									int value = Convert.ToInt32(text2, 16);
									this.GbAdjEn = true;
									this.Numer_Arr[0].Value = value;
									this.GbAtLineMod = false;
								}
							}
							else if (this.ComFail)
							{
								MessageBox.Show("DisplayText通信失败" + this.CommuItem + this.CommuCt, Class1.RadioName);
							}
						}
						break;
					case 8:
						text2 = text.Substring(0, 14);
						if (text2 == "FEFEEFEEE600FD")
						{
							模拟参数总体调节.aTimer.Enabled = false;
							this.GbAtLineMod = false;
							base.Invoke(new EventHandler(this.LoadControlResPro));
						}
						else if (this.ComFail)
						{
							MessageBox.Show("DisplayText通信失败" + this.CommuItem + this.CommuCt, Class1.RadioName);
						}
						break;
					}
				}
			}
			catch
			{
				this.ComFail = true;
				MessageBox.Show("语法错误！", "RadioName");
				this.ControlResPro();
			}
		}

		// Token: 0x060002C2 RID: 706 RVA: 0x000505C0 File Offset: 0x0004E7C0
		private byte GetDataTxRxBytePro(int TxRxCt)
		{
			int num = 13 + TxRxCt;
			return (byte)num;
		}

		// Token: 0x060002C3 RID: 707 RVA: 0x000505E0 File Offset: 0x0004E7E0
		private void SendReadAdjDatComPro()
		{
			string str = Class1.StrHexAutoAdd0Pro((long)this.IicAddress, 8);
			string tempStr = "FEFEEEEFEB" + str + "0001FD";
			byte dataTxRxBytePro = this.GetDataTxRxBytePro(1);
			this.SendComDatPro(tempStr, 12, dataTxRxBytePro);
		}

		// Token: 0x060002C4 RID: 708 RVA: 0x00050620 File Offset: 0x0004E820
		private void serialPort1_DataReceived(object sender, SerialDataReceivedEventArgs e)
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
					this.GbAdjEn = false;
				}
				else
				{
					this.GbAtLineMod = false;
				}
				byte commuItem = this.CommuItem;
				switch (commuItem)
				{
				case 0:
					if ((this.GbPTTon && this.CommuCt <= 4) || (this.GbRxEnable && this.CommuCt <= 2))
					{
						byte sendByteCt = (byte)(this.GiCurComm.Length / 2);
						this.SendComDatPro(this.GiCurComm, sendByteCt, 7);
					}
					else
					{
						base.Invoke(new EventHandler(this.ControlResPro1));
					}
					break;
				case 1:
					if (this.CommuCt <= 1)
					{
						byte sendByteCt = (byte)(this.GiCurComm.Length / 2);
						this.SendComDatPro(this.GiCurComm, sendByteCt, 7);
					}
					else
					{
						this.CommuItem = 0;
						base.Invoke(new EventHandler(this.ControlResPro1));
					}
					break;
				case 2:
					if (this.CommuCt <= 1)
					{
						byte dataTxRxBytePro = this.GetDataTxRxBytePro(this.ConReadLength);
						this.SendComDatPro(this.GiCurComm, 12, dataTxRxBytePro);
					}
					else
					{
						this.CommuItem = 0;
						base.Invoke(new EventHandler(this.ControlResPro1));
					}
					break;
				default:
					if (commuItem == 7)
					{
						if (this.CommuCt == 1)
						{
							this.SendReadAdjDatComPro();
						}
					}
					break;
				}
			}
		}

		// Token: 0x060002C5 RID: 709 RVA: 0x000507F8 File Offset: 0x0004E9F8
		private void comboBox5_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (this.comboBox5.SelectedIndex == 0)
			{
				this.OnlyOneLine = true;
			}
			else
			{
				this.OnlyOneLine = false;
			}
		}

		// Token: 0x060002C6 RID: 710 RVA: 0x0005082C File Offset: 0x0004EA2C
		private void button3_Click(object sender, EventArgs e)
		{
			try
			{
				byte b = this.OpenWkorkComPro();
				if (b != 0)
				{
					this.GbCommDelay = (int)Convert.ToInt16(this.textBox1.Text, 10);
					this.CommuCt = 0;
					this.CommuItem = 2;
					this.GiTestWriteDataTm = 1;
					this.listBox1.Items.Clear();
					this.GiCurrDataBuf = "";
					this.ComTempStr = "##读取当前内容##";
					base.Invoke(new EventHandler(this.ComuDis));
					Thread.Sleep(1000);
					this.SendComDatPro("FEFEEEEFF055563838000000FD", 13, 7);
				}
			}
			catch
			{
				MessageBox.Show("button2_Click事件异常", Class1.RadioName);
			}
		}

		// Token: 0x060002C7 RID: 711 RVA: 0x00050904 File Offset: 0x0004EB04
		private string GetUp_DownData1Pro(NumericUpDown numericUpDownContrl, byte length)
		{
			string text;
			try
			{
				text = numericUpDownContrl.Value.ToString();
			}
			catch
			{
				text = "64";
			}
			text = Class1.ConvertString(text, 10, 16);
			text = Class1.StrAutoAdd0Pro(text, length);
			return text;
		}

		// Token: 0x060002C8 RID: 712 RVA: 0x0005095C File Offset: 0x0004EB5C
		private string GetCurstrDataPro()
		{
			string str = "";
			str += this.GetUp_DownData1Pro(this.Numer_Arr[0], 2);
			str += this.GetUp_DownData1Pro(this.Numer_Arr[1], 2);
			if (0 == this.comboBox1.SelectedIndex)
			{
				str += "A0";
			}
			else
			{
				str += "E0";
			}
			if (1 == this.comboBox2.SelectedIndex)
			{
				str += "01";
			}
			else
			{
				str += "00";
			}
			str += this.GetUp_DownData1Pro(this.numericUpDown21, 2);
			str += this.GetUp_DownData1Pro(this.numericUpDown22, 2);
			str += this.GetUp_DownData1Pro(this.numericUpDown26, 2);
			str += this.GetUp_DownData1Pro(this.numericUpDown27, 2);
			str += this.GetUp_DownData1Pro(this.numericUpDown28, 2);
			str += this.GetUp_DownData1Pro(this.numericUpDown29, 2);
			str += this.GetUp_DownData1Pro(this.numericUpDown23, 2);
			str += this.GetUp_DownData1Pro(this.numericUpDown24, 2);
			str += this.GetUp_DownData1Pro(this.numericUpDown25, 2);
			int selectedIndex = this.comboBox3.SelectedIndex;
			int num;
			if (!this.checkBox2.Checked)
			{
				num = 1;
			}
			else
			{
				num = 0;
			}
			int num2;
			if (!this.checkBox3.Checked)
			{
				num2 = 1;
			}
			else
			{
				num2 = 0;
			}
			int num3;
			if (!this.checkBox1.Checked)
			{
				num3 = 1;
			}
			else
			{
				num3 = 0;
			}
			int num4;
			if (!this.checkBox4.Checked)
			{
				num4 = 1;
			}
			else
			{
				num4 = 0;
			}
			int num5 = selectedIndex;
			num <<= 4;
			num5 |= num;
			num2 <<= 5;
			num5 |= num2;
			num3 <<= 6;
			num5 |= num3;
			num4 <<= 7;
			num5 |= num4;
			string str2 = Class1.DataToHexStr((long)num5);
			str += str2;
			str += this.GetUp_DownData1Pro(this.numericUpDown30, 2);
			str += this.GetUp_DownData1Pro(this.numericUpDown31, 2);
			str += this.GetUp_DownData1Pro(this.numericUpDown32, 2);
			str += this.GetUp_DownData1Pro(this.numericUpDown33, 2);
			str += this.GetUp_DownData1Pro(this.numericUpDown34, 2);
			str += this.GetUp_DownData1Pro(this.numericUpDown36, 2);
			str += this.GetUp_DownData1Pro(this.numericUpDown35, 2);
			return str + "FFFFFFFFFFFFFFFFFFFFFF";
		}

		// Token: 0x060002C9 RID: 713 RVA: 0x00050C00 File Offset: 0x0004EE00
		private void button4_Click(object sender, EventArgs e)
		{
			try
			{
				byte b = this.OpenWkorkComPro();
				if (b != 0)
				{
					this.CommuCt = 0;
					this.CommuItem = 1;
					this.GbCommDelay = (int)Convert.ToInt16(this.textBox1.Text, 10);
					this.listBox1.Items.Clear();
					this.GiTestWriteDataTm = 1;
					string curstrDataPro = this.GetCurstrDataPro();
					this.GiDefDataBuf = curstrDataPro;
					this.ComTempStr = "##保存当前内容##";
					base.Invoke(new EventHandler(this.ComuDis));
					Thread.Sleep(1000);
					this.SendComDatPro("FEFEEEEFF255563838000000FD", 13, 7);
				}
			}
			catch
			{
				MessageBox.Show("button2_Click事件异常", Class1.RadioName);
			}
		}

		// Token: 0x060002CA RID: 714 RVA: 0x00050CDC File Offset: 0x0004EEDC
		private void AngSet_FormClosed(object sender, FormClosedEventArgs e)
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
							string value = "FEFEEEEFF155563838000000FD".Substring(2 * i, 2);
							array[i] = Convert.ToByte(value, 16);
						}
						this.serialPort1.ReceivedBytesThreshold = 50;
						this.serialPort1.Write(array, 0, 13);
						do
						{
							b = (byte)this.serialPort1.BytesToWrite;
						}
						while (b != 0);
						this.serialPort1.Close();
					}
				}
			}
			catch
			{
				MessageBox.Show("TestModWin_Leavek事件异常", Class1.RadioName);
			}
		}

		// Token: 0x060002CB RID: 715 RVA: 0x00050DD8 File Offset: 0x0004EFD8
		private void label10_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x060002CC RID: 716 RVA: 0x00050DDC File Offset: 0x0004EFDC
		private void EnterItemModPro(string StrTemp, string StrTemp1, string StrTemp2)
		{
			this.GbAdjEn = true;
			StrTemp = "FEFEEEEFFA5556" + StrTemp1 + StrTemp + "FD";
			if (StrTemp2 == "是")
			{
				this.CommuItem = 7;
				this.CommuCt = 0;
			}
			else
			{
				this.CommuItem = 3;
			}
			this.SendComDatPro(StrTemp, 13, 7);
		}

		// Token: 0x060002CD RID: 717 RVA: 0x00050E3C File Offset: 0x0004F03C
		private void numericUpDown17_ValueChanged(object sender, EventArgs e)
		{
			if (this.GbTestMod)
			{
				this.GbRxEnable = true;
			}
			if (this.GbRxEnable && !this.GbAdjEn)
			{
				try
				{
					byte b = this.OpenWkorkComPro();
					if (b != 0)
					{
						this.EnterItemModPro("02203030", "30", "是");
					}
				}
				catch
				{
				}
			}
		}

		// Token: 0x060002CE RID: 718 RVA: 0x00050EBC File Offset: 0x0004F0BC
		private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
		{
			if ((this.GbRxEnable && !this.GbAdjEn) || (this.GbPTTon && !this.GbAdjEn))
			{
				try
				{
					byte b = this.OpenWkorkComPro();
					if (b != 0)
					{
						switch (this.comboBox1.SelectedIndex)
						{
						case 0:
							this.EnterItemModPro("02224130", "30", "否");
							break;
						case 1:
							this.EnterItemModPro("02224530", "30", "否");
							break;
						case 2:
							this.EnterItemModPro("02223630", "30", "否");
							break;
						}
					}
				}
				catch
				{
				}
			}
		}

		// Token: 0x060002CF RID: 719 RVA: 0x00050F94 File Offset: 0x0004F194
		private void numericUpDownX_ValueChanged(NumericUpDown numericUpDownContrl, string StrList, string StrRang)
		{
			if (this.GbPTTon && !this.GbAdjEn)
			{
				try
				{
					byte b = this.OpenWkorkComPro();
					if (b != 0)
					{
						string text = this.GetUp_DownDataPro(numericUpDownContrl, 2);
						text = StrList + text;
						this.EnterItemModPro(text, StrRang, "否");
					}
				}
				catch
				{
				}
			}
		}

		// Token: 0x060002D0 RID: 720 RVA: 0x00051008 File Offset: 0x0004F208
		private void numericUpDownX_ValueChangedRx(NumericUpDown numericUpDownContrl, string StrList, string StrRang)
		{
			if (this.GbRxEnable && !this.GbAdjEn)
			{
				try
				{
					byte b = this.OpenWkorkComPro();
					if (b != 0)
					{
						string text = this.GetUp_DownDataPro(numericUpDownContrl, 2);
						text = StrList + text;
						this.EnterItemModPro(text, StrRang, "否");
					}
				}
				catch
				{
				}
			}
		}

		// Token: 0x060002D1 RID: 721 RVA: 0x0005107C File Offset: 0x0004F27C
		private void numericUpDown3_ValueChanged_1(object sender, EventArgs e)
		{
			this.numericUpDownX_ValueChanged(this.numericUpDown3, "0200", "30");
		}

		// Token: 0x060002D2 RID: 722 RVA: 0x00051096 File Offset: 0x0004F296
		private void numericUpDown4_ValueChanged_1(object sender, EventArgs e)
		{
			this.numericUpDownX_ValueChanged(this.numericUpDown4, "0201", "30");
		}

		// Token: 0x060002D3 RID: 723 RVA: 0x000510B0 File Offset: 0x0004F2B0
		private void numericUpDown5_ValueChanged_1(object sender, EventArgs e)
		{
			this.numericUpDownX_ValueChanged(this.numericUpDown5, "0202", "30");
		}

		// Token: 0x060002D4 RID: 724 RVA: 0x000510CA File Offset: 0x0004F2CA
		private void numericUpDown9_ValueChanged(object sender, EventArgs e)
		{
			this.numericUpDownX_ValueChanged(this.numericUpDown9, "0203", "30");
		}

		// Token: 0x060002D5 RID: 725 RVA: 0x000510E4 File Offset: 0x0004F2E4
		private void numericUpDown11_ValueChanged(object sender, EventArgs e)
		{
			this.numericUpDownX_ValueChanged(this.numericUpDown11, "0204", "30");
		}

		// Token: 0x060002D6 RID: 726 RVA: 0x000510FE File Offset: 0x0004F2FE
		private void numericUpDown13_ValueChanged(object sender, EventArgs e)
		{
			this.numericUpDownX_ValueChanged(this.numericUpDown13, "0205", "30");
		}

		// Token: 0x060002D7 RID: 727 RVA: 0x00051118 File Offset: 0x0004F318
		private void numericUpDown15_ValueChanged(object sender, EventArgs e)
		{
			this.numericUpDownX_ValueChanged(this.numericUpDown15, "0206", "30");
		}

		// Token: 0x060002D8 RID: 728 RVA: 0x00051132 File Offset: 0x0004F332
		private void numericUpDown1_ValueChanged_1(object sender, EventArgs e)
		{
			this.numericUpDownX_ValueChangedRx(this.numericUpDown1, "0207", "30");
		}

		// Token: 0x060002D9 RID: 729 RVA: 0x0005114C File Offset: 0x0004F34C
		private void numericUpDown19_ValueChanged(object sender, EventArgs e)
		{
			this.numericUpDownX_ValueChangedRx(this.numericUpDown19, "0208", "30");
		}

		// Token: 0x060002DA RID: 730 RVA: 0x00051166 File Offset: 0x0004F366
		private void numericUpDown6_ValueChanged_1(object sender, EventArgs e)
		{
			this.numericUpDownX_ValueChanged(this.numericUpDown6, "0200", "32");
		}

		// Token: 0x060002DB RID: 731 RVA: 0x00051180 File Offset: 0x0004F380
		private void numericUpDown7_ValueChanged_1(object sender, EventArgs e)
		{
			this.numericUpDownX_ValueChanged(this.numericUpDown7, "0201", "32");
		}

		// Token: 0x060002DC RID: 732 RVA: 0x0005119A File Offset: 0x0004F39A
		private void numericUpDown8_ValueChanged(object sender, EventArgs e)
		{
			this.numericUpDownX_ValueChanged(this.numericUpDown8, "0202", "32");
		}

		// Token: 0x060002DD RID: 733 RVA: 0x000511B4 File Offset: 0x0004F3B4
		private void numericUpDown10_ValueChanged(object sender, EventArgs e)
		{
			this.numericUpDownX_ValueChanged(this.numericUpDown10, "0203", "32");
		}

		// Token: 0x060002DE RID: 734 RVA: 0x000511CE File Offset: 0x0004F3CE
		private void numericUpDown12_ValueChanged(object sender, EventArgs e)
		{
			this.numericUpDownX_ValueChanged(this.numericUpDown12, "0204", "32");
		}

		// Token: 0x060002DF RID: 735 RVA: 0x000511E8 File Offset: 0x0004F3E8
		private void numericUpDown14_ValueChanged(object sender, EventArgs e)
		{
			this.numericUpDownX_ValueChanged(this.numericUpDown14, "0205", "32");
		}

		// Token: 0x060002E0 RID: 736 RVA: 0x00051202 File Offset: 0x0004F402
		private void numericUpDown16_ValueChanged(object sender, EventArgs e)
		{
			this.numericUpDownX_ValueChanged(this.numericUpDown16, "0206", "32");
		}

		// Token: 0x060002E1 RID: 737 RVA: 0x0005121C File Offset: 0x0004F41C
		private void numericUpDown2_ValueChanged_1(object sender, EventArgs e)
		{
			this.numericUpDownX_ValueChangedRx(this.numericUpDown2, "0207", "32");
		}

		// Token: 0x060002E2 RID: 738 RVA: 0x00051236 File Offset: 0x0004F436
		private void numericUpDown20_ValueChanged(object sender, EventArgs e)
		{
			this.numericUpDownX_ValueChangedRx(this.numericUpDown20, "0208", "32");
		}

		// Token: 0x060002E3 RID: 739 RVA: 0x00051250 File Offset: 0x0004F450
		private void numericUpDown18_ValueChanged(object sender, EventArgs e)
		{
			this.numericUpDownX_ValueChangedRx(this.numericUpDown18, "0221", "30");
		}

		// Token: 0x060002E4 RID: 740 RVA: 0x0005126C File Offset: 0x0004F46C
		private void helpMenu_Click(object sender, EventArgs e)
		{
			车台调试使用说明 车台调试使用说明 = new 车台调试使用说明();
			车台调试使用说明.ShowDialog(this);
		}

		// Token: 0x060002E5 RID: 741 RVA: 0x00051288 File Offset: 0x0004F488
		private void aboutToolStripMenuItem_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x060002E6 RID: 742 RVA: 0x0005128C File Offset: 0x0004F48C
		private void button6_Click(object sender, EventArgs e)
		{
			string text = "";
			try
			{
				byte b = this.OpenWkorkComPro();
				if (b != 0)
				{
					this.CommuCt = 0;
					this.CommuItem = 1;
					this.GbCommDelay = (int)Convert.ToInt16(this.textBox1.Text, 10);
					this.listBox1.Items.Clear();
					this.GiTestWriteDataTm = 1;
					string text2 = Class1.ReadFileDataPro(this.GiFilePathName);
					this.WriteDataBuf = text2.Split(new char[]
					{
						'\r'
					});
					for (int i = 0; i < 1; i++)
					{
						string text3 = this.WriteDataBuf[i + 3];
						text3 = Class2.AutoAdd_n_Pro(text3);
						string a = text3.Substring(0, 1);
						if (a == "\n" || a == "n")
						{
							text += text3.Substring(7, text3.Length - 7);
						}
						else
						{
							text += text3.Substring(6, text3.Length - 6);
						}
					}
					string giDefDataBuf = text;
					this.GiDefDataBuf = giDefDataBuf;
					this.ComTempStr = "##保存当前内容##";
					base.Invoke(new EventHandler(this.ComuDis));
					Thread.Sleep(1000);
					this.SendComDatPro("FEFEEEEFF255563838000000FD", 13, 7);
				}
			}
			catch
			{
				MessageBox.Show("button2_Click事件异常", Class1.RadioName);
			}
		}

		// Token: 0x060002E7 RID: 743 RVA: 0x00051434 File Offset: 0x0004F634
		private void button5_Click(object sender, EventArgs e)
		{
			string text = Class1.ReadFileDataPro(this.GiFilePathName);
			this.WriteDataBuf = text.Split(new char[]
			{
				'\r'
			});
			this.GiDefDataBuf = this.GetCurstrDataPro();
			this.GiDefDataBuf = Class1.Chga_z_ToA_Z(this.GiDefDataBuf);
			int num = Class1.ConOneRowDatCt * 2;
			for (int i = 0; i < 1; i++)
			{
				string text2 = this.WriteDataBuf[i + 3];
				text2 = Class2.AutoAdd_n_Pro(text2);
				text2 = text2.Substring(0, 7);
				string str = this.GiDefDataBuf.Substring(i * num, num);
				this.WriteDataBuf[i + 3] = text2 + str;
			}
			Class1.SaveFileDataPro(this.GiFilePathName, this.WriteDataBuf);
		}

		// Token: 0x060002E8 RID: 744 RVA: 0x00051504 File Offset: 0x0004F704
		private void button7_Click(object sender, EventArgs e)
		{
			try
			{
				if (this.GbTestMod)
				{
					byte b = this.OpenWkorkComPro();
					if (b != 0)
					{
						this.GbTestMod = false;
						this.CommuItem = 8;
						this.listBox1.Items.Add("/**********************退出测试模式*************************/");
						Thread.Sleep(1000);
						this.SendComDatPro("FEFEEEEFF155563838000000FD", 13, 7);
					}
				}
			}
			catch
			{
			}
		}

		// Token: 0x060002E9 RID: 745 RVA: 0x00051590 File Offset: 0x0004F790
		private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (this.GbTestMod)
			{
				this.GbRxEnable = true;
			}
			if ((this.GbRxEnable && !this.GbAdjEn) || (this.GbPTTon && !this.GbAdjEn))
			{
				try
				{
					byte b = this.OpenWkorkComPro();
					if (b != 0)
					{
						switch (this.comboBox2.SelectedIndex)
						{
						case 0:
							this.EnterItemModPro("02230000", "30", "否");
							break;
						case 1:
							this.EnterItemModPro("02230100", "30", "否");
							break;
						}
					}
				}
				catch
				{
				}
			}
		}

		// Token: 0x060002EA RID: 746 RVA: 0x0005165C File Offset: 0x0004F85C
		private void helpMenu_DoubleClick(object sender, EventArgs e)
		{
		}

		// Token: 0x060002EB RID: 747 RVA: 0x0005165F File Offset: 0x0004F85F
		private void label8_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x060002EC RID: 748 RVA: 0x00051664 File Offset: 0x0004F864
		private void label8_DoubleClick(object sender, EventArgs e)
		{
			if (this.label32.Enabled)
			{
				this.label32.Enabled = false;
				this.label32.Visible = false;
				this.textBox1.Enabled = false;
				this.textBox1.Visible = false;
			}
			else
			{
				this.label32.Enabled = true;
				this.label32.Visible = true;
				this.textBox1.Enabled = true;
				this.textBox1.Visible = true;
			}
		}

		// Token: 0x060002ED RID: 749 RVA: 0x000516F2 File Offset: 0x0004F8F2
		private void checkBox1_CheckedChanged(object sender, EventArgs e)
		{
		}

		// Token: 0x060002EE RID: 750 RVA: 0x000516F8 File Offset: 0x0004F8F8
		private void comboBox3_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (this.comboBox3.SelectedIndex == 0)
			{
				this.checkBox2.Checked = true;
			}
			else
			{
				this.checkBox2.Checked = false;
			}
			if (this.comboBox3.SelectedIndex == 1)
			{
				this.checkBox1.Checked = true;
			}
			else
			{
				this.checkBox1.Checked = false;
			}
		}

		// Token: 0x040003A3 RID: 931
		private static System.Timers.Timer aTimer;

		// Token: 0x040003A4 RID: 932
		private bool GbRxEnable = false;

		// Token: 0x040003A5 RID: 933
		private bool GbPTTon = false;

		// Token: 0x040003A6 RID: 934
		private bool GbPTTOff = false;

		// Token: 0x040003A7 RID: 935
		private bool GbAdjEn = false;

		// Token: 0x040003A8 RID: 936
		private decimal CurrAdjData;

		// Token: 0x040003A9 RID: 937
		private Label[] Label_Arr;

		// Token: 0x040003AA RID: 938
		private NumericUpDown[] Numer_Arr;

		// Token: 0x040003AB RID: 939
		private int GbCommDelay = 15;

		// Token: 0x040003AC RID: 940
		private Button[] Button_Arr;

		// Token: 0x040003AD RID: 941
		private int FielBegRow = 3;

		// Token: 0x040003AE RID: 942
		private int ConOneRowDatCt = 32;

		// Token: 0x040003AF RID: 943
		private int ConReadLength = 21;

		// Token: 0x040003B0 RID: 944
		private int ConOneTmReadCt = 32;

		// Token: 0x040003B1 RID: 945
		private int ConOneTmWriteCt = 32;

		// Token: 0x040003B2 RID: 946
		private int ConMaxReadAdrr = 5823;

		// Token: 0x040003B3 RID: 947
		private int ConMaxWriteAdrr = 5759;

		// Token: 0x040003B4 RID: 948
		private int ConFreadjAddr = 512;

		// Token: 0x040003B5 RID: 949
		private int ConAdjTetBegAdd = 6400;

		// Token: 0x040003B6 RID: 950
		private int ConBatadjAddr = 6400;

		// Token: 0x040003B7 RID: 951
		public string GiFilePathName = "AllTestModDef.icf";

		// Token: 0x040003B8 RID: 952
		public string BaudRadio = "38400";

		// Token: 0x040003B9 RID: 953
		private string ConCodeBuf = "FAIL";

		// Token: 0x040003BA RID: 954
		private string GiCurComm = "";

		// Token: 0x040003BB RID: 955
		private int IicAddress;

		// Token: 0x040003BC RID: 956
		private string DataBuffer;

		// Token: 0x040003BD RID: 957
		private bool OnlyOneLine = false;

		// Token: 0x040003BE RID: 958
		private bool ComFail = false;

		// Token: 0x040003BF RID: 959
		public int CurrentCom = 1;

		// Token: 0x040003C0 RID: 960
		private int SendByte = 0;

		// Token: 0x040003C1 RID: 961
		public bool GbReadMod = true;

		// Token: 0x040003C2 RID: 962
		public bool GbWriteMod = false;

		// Token: 0x040003C3 RID: 963
		private bool GbAtLineMod = false;

		// Token: 0x040003C4 RID: 964
		private bool GbTestMod = false;

		// Token: 0x040003C5 RID: 965
		private byte[] RxBuffer = new byte[200];

		// Token: 0x040003C6 RID: 966
		private string[] WriteDataBuf;

		// Token: 0x040003C7 RID: 967
		private byte CommuItem = 0;

		// Token: 0x040003C8 RID: 968
		private byte CommuCt = 0;

		// Token: 0x040003C9 RID: 969
		private int GiTestWriteDataTm = 3;

		// Token: 0x040003CA RID: 970
		public bool R_W_Succeed = false;

		// Token: 0x040003CB RID: 971
		private string GiDefDataBuf;

		// Token: 0x040003CC RID: 972
		private string GiCurrDataBuf;

		// Token: 0x040003CD RID: 973
		private string ComTempStr;

		// Token: 0x040003CE RID: 974
		private bool ComunicationDisEn = true;

		// Token: 0x040003CF RID: 975
		private bool GbFirComEn = true;

		// Token: 0x040003D0 RID: 976
		private int CurRow;

		// Token: 0x040003D1 RID: 977
		private int CurCol;
	}
}
