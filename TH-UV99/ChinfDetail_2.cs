using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace _8890DTest
{
	// Token: 0x02000005 RID: 5
	public partial class ChinfDetail_2 : Form
	{
		// Token: 0x06000060 RID: 96 RVA: 0x0000AD04 File Offset: 0x00008F04
		public ChinfDetail_2()
		{
			string[,] array = new string[2, 3];
			array[0, 0] = "当前频率超出范围，请重新输入！[";
			array[0, 1] = "第";
			array[0, 2] = "行数据非法！";
			array[1, 0] = "Frequency Out Off Rang  [";
			array[1, 1] = "No:";
			array[1, 2] = "Line Data Error!";
			this.MessBoxName = array;
			this.GbChChangeen = false;
			this.GbFirDisEn = true;
			//base..ctor();
			this.InitializeComponent();
			base.StartPosition = FormStartPosition.CenterScreen;
		}

		// Token: 0x06000061 RID: 97 RVA: 0x0000ADAD File Offset: 0x00008FAD
		private void TextBoxResPro(TextBox Textbo, int length, string name)
		{
			Textbo.Text = name;
			Textbo.MaxLength = length;
			Textbo.TextAlign = HorizontalAlignment.Center;
			Textbo.Visible = true;
		}

		// Token: 0x06000062 RID: 98 RVA: 0x0000ADD0 File Offset: 0x00008FD0
		private void ComBoxResPro(ComboBox ComboBo, int Index)
		{
			ComboBo.SelectedIndex = Index;
			ComboBo.DropDownStyle = ComboBoxStyle.DropDownList;
			ComboBo.Visible = true;
		}

		// Token: 0x06000063 RID: 99 RVA: 0x0000ADEC File Offset: 0x00008FEC
		private void load_GroBox1_LabelPro()
		{
			for (int i = 0; i <= 15; i++)
			{
				this.Label_Arr[i].Text = ChinfDetail_2.lableArrName[Class1.English_En, i];
			}
		}

		// Token: 0x06000064 RID: 100 RVA: 0x0000AE2E File Offset: 0x0000902E
		private void load_GroBox1_textBoxPro()
		{
			this.TextBoxResPro(this.textBox1, 9, "400.00000");
			this.TextBoxResPro(this.textBox2, 9, "480.00000");
			this.TextBoxResPro(this.textBox3, 6, "MEM001");
		}

		// Token: 0x06000065 RID: 101 RVA: 0x0000AE6C File Offset: 0x0000906C
		private void load_CmbBoxNPro(ComboBox cmbHelp, string[] StrArr, int Number)
		{
			for (int i = 0; i <= Number; i++)
			{
				cmbHelp.Items.Add(StrArr[i]);
			}
			this.ComBoxResPro(cmbHelp, 0);
		}

		// Token: 0x06000066 RID: 102 RVA: 0x0000AEA8 File Offset: 0x000090A8
		private void load_GroBox1_comboBoxPro()
		{
			string[] array = new string[104];
			公共控件操作.Load_CmbBoxNPro(this.comboBox1, Class1.CtcTone, 51);
			for (int i = 0; i < Class1.DcsTone.Length; i++)
			{
				array[i] = Class1.DcsTone[i] + "N";
			}
			公共控件操作.Load_CmbBoxNPro(this.comboBox1, array, 103);
			for (int i = 0; i < Class1.DcsTone.Length; i++)
			{
				array[i] = Class1.DcsTone[i] + "I";
			}
			公共控件操作.Load_CmbBoxNPro(this.comboBox1, array, 103);
			this.comboBox1.DropDownStyle = ComboBoxStyle.DropDown;
			this.comboBox1.MaxLength = 5;
			公共控件操作.Load_CmbBoxNPro(this.comboBox2, Class1.CtcTone, 51);
			for (int i = 0; i < Class1.DcsTone.Length; i++)
			{
				array[i] = Class1.DcsTone[i] + "N";
			}
			公共控件操作.Load_CmbBoxNPro(this.comboBox2, array, 103);
			for (int i = 0; i < Class1.DcsTone.Length; i++)
			{
				array[i] = Class1.DcsTone[i] + "I";
			}
			公共控件操作.Load_CmbBoxNPro(this.comboBox2, array, 103);
			this.comboBox2.DropDownStyle = ComboBoxStyle.DropDown;
			this.comboBox2.MaxLength = 3;
			公共控件操作.load_CmbBoxNProEng_Ch1(this.comboBox3, Class1.TxPower_EngCh, Class1.TxPower_EngCh.GetLength(1) - 1);
			this.load_CmbBoxNPro(this.comboBox4, Class1.ConStep, Class1.ConStep.Length - 1);
			公共控件操作.load_CmbBoxNProEng_Ch1(this.comboBox5, Class1.WideNar_EngCh, Class1.WideNar_EngCh.GetLength(1) - 1);
			公共控件操作.load_CmbBoxNProEng_Ch1(this.comboBox7, Class1.Spkind_EngCh, Class1.Spkind_EngCh.GetLength(1) - 1);
			this.comboBox7.Visible = false;
			公共控件操作.load_CmbBoxNProEng_Ch1(this.comboBox8, Class1.PttKind_EngCh, Class1.PttKind_EngCh.GetLength(1) - 1);
			公共控件操作.load_CmbBoxNProEng_Ch1(this.comboBox9, Class1.PttKind_EngCh, Class1.PttKind_EngCh.GetLength(1) - 1);
			公共控件操作.load_CmbBoxNProEng_Ch1(this.comboBox10, Class1.BusyKind_EngCh, Class1.BusyKind_EngCh.GetLength(1) - 1);
			公共控件操作.load_CmbBoxNProEng_Ch1(this.comboBox11, Class1.ScanSkip_EngCh, Class1.ScanSkip_EngCh.GetLength(1) - 1);
			公共控件操作.load_CmbBoxNProEng_Ch1(this.comboBox6, Class1.OptSig_EngCh, Class1.OptSig_EngCh.GetLength(1) - 1);
			公共控件操作.load_CmbBoxNProEng_Ch1(this.comboBox14, Class1.ScrChSet_EngCh, Class1.ScrChSet_EngCh.GetLength(1) - 1);
		}

		// Token: 0x06000067 RID: 103 RVA: 0x0000B134 File Offset: 0x00009334
		private void load_GroupBox1Pro()
		{
			公共控件操作.numericUpDownXRes(this.numericUpDown1, 201, 0, 1);
			this.numericUpDown1.Enabled = true;
			this.load_GroBox1_textBoxPro();
			this.load_GroBox1_LabelPro();
			this.load_GroBox1_comboBoxPro();
			for (int i = 0; i <= 4; i++)
			{
				this.CheckBox_Arr[i].Text = ChinfDetail_2.ChekcBox_EngCh[Class1.English_En, i];
			}
		}

		// Token: 0x06000068 RID: 104 RVA: 0x0000B1AC File Offset: 0x000093AC
		private void SetCombo_XListPro(ComboBox comboBox_x, string[] ArrTemp, string StringTemp, bool AddEn)
		{
			int num = 0;
			if (AddEn)
			{
				comboBox_x.Items.Clear();
			}
			for (int i = 0; i < ArrTemp.Length; i++)
			{
				if (AddEn)
				{
					comboBox_x.Items.Add(ArrTemp[i]);
				}
				if (ArrTemp[i] == StringTemp)
				{
					num = i;
				}
			}
			if (num >= ArrTemp.Length)
			{
				comboBox_x.SelectedIndex = 0;
			}
			else
			{
				comboBox_x.SelectedIndex = num;
			}
		}

		// Token: 0x06000069 RID: 105 RVA: 0x0000B22C File Offset: 0x0000942C
		private void LookCombo_XAddPro(ComboBox comboBox_x, string[] ArrTemp, string StringTemp)
		{
			int num = ArrTemp.Length;
			for (int i = 0; i < ArrTemp.Length; i++)
			{
				if (ArrTemp[i] == StringTemp)
				{
					num = i;
					break;
				}
				StringTemp = Class2.DoubleDataChgPro(StringTemp);
				double num2 = Convert.ToDouble(StringTemp);
				ArrTemp[i] = Class2.DoubleDataChgPro(ArrTemp[i]);
				double num3 = Convert.ToDouble(ArrTemp[i]);
				if (num2 < num3)
				{
					num = i - 1;
					break;
				}
			}
			if (num >= ArrTemp.Length)
			{
				comboBox_x.SelectedIndex = 0;
			}
			else
			{
				comboBox_x.SelectedIndex = num;
			}
		}

		// Token: 0x0600006A RID: 106 RVA: 0x0000B2C4 File Offset: 0x000094C4
		private void DisCurrChPro(string Datastr, int i)
		{
			this.checkBox1.Checked = false;
			this.checkBox2.Checked = false;
			this.checkBox3.Checked = false;
			this.checkBox4.Checked = false;
			this.checkBox5.Checked = false;
			bool flag = false;
			if (Datastr == "")
			{
				flag = true;
				Datastr = "A4CB9702A4CB9702FF0FFF0F00040620202020202020202020202020202020";
				this.comboBox11.SelectedIndex = 0;
			}
			else
			{
				if (!this.textBox2.Enabled)
				{
					this.AllContrlEnablePro();
				}
				string text = Class1.ReadFileDataPro(this.GiFileName1);
				string[] array = text.Split(new char[]
				{
					'\r'
				});
				i = this.GiCurrentCh;
				string text2 = array[Class1.FielBegRow + Class1.ChSkipBegAddr / Class1.ConOneRowDatCt];
				text2 = Class2.AutoAdd_n_Pro(text2);
				int num = Class2.StringChUsefulPro(text2, i);
				if (num == 1)
				{
					this.comboBox11.SelectedIndex = 0;
				}
				else
				{
					this.comboBox11.SelectedIndex = 1;
				}
			}
			string text3 = Datastr.Substring(0, 8);
			text3 = Class2.StringChgPro(text3, 4);
			string text4 = Datastr.Substring(8, 8);
			text4 = Class2.StringChgPro(text4, 4);
			string text5 = Datastr.Substring(16, 4);
			text5 = Class2.StringChgPro(text5, 2);
			string text6 = Datastr.Substring(20, 4);
			text6 = Class2.StringChgPro(text6, 2);
			string value = Datastr.Substring(24, 2);
			string value2 = Datastr.Substring(26, 2);
			string value3 = Datastr.Substring(28, 2);
			string text7 = Datastr.Substring(30, 12);
			try
			{
				int num2 = Convert.ToInt32(text3, 16);
				num2 = Convert.ToInt32(text4, 16);
				int num3 = Convert.ToInt32(text5, 16);
				int num4 = Convert.ToInt32(text6, 16);
				string text8 = Datastr.Substring(30, 32);
				text8 = Class1.GBKTOHanzi_ChangePro(text8);
				if (text8 == "                ")
				{
					text8 = "";
				}
				this.textBox3.Text = text8;
				int num5 = num3 & 61440;
				num5 >>= 12;
				this.comboBox14.SelectedIndex = num5;
				num5 = (num4 & 4096);
				num5 >>= 12;
				if (num5 != 0)
				{
					this.checkBox6.Checked = true;
				}
				num5 = (num4 & 49152);
				if ((num5 & 16384) != 0)
				{
					text5 = Class2.Rx_TxChgToSubDataPro(text5, 1);
				}
				else
				{
					text5 = Class2.Rx_TxChgToSubDataPro(text5, 0);
				}
				this.comboBox1.Text = text5;
				if ((num5 & 32768) != 0)
				{
					text6 = Class2.Rx_TxChgToSubDataPro(text6, 1);
				}
				else
				{
					text6 = Class2.Rx_TxChgToSubDataPro(text6, 0);
				}
				this.comboBox2.Text = text6;
				int num6 = Convert.ToInt32(value, 16);
				num5 = (num6 & 1);
				if (num5 != 0)
				{
					this.checkBox4.Checked = true;
				}
				num5 = (num6 & 2);
				if (num5 != 0)
				{
					this.checkBox3.Checked = true;
					this.checkBox2.Checked = false;
				}
				num5 = (num6 & 12);
				num5 >>= 2;
				this.comboBox10.SelectedIndex = num5;
				num5 = (num6 & 48);
				num5 >>= 4;
				this.comboBox5.SelectedIndex = num5;
				num5 = (num6 & 192);
				num5 >>= 6;
				this.comboBox3.SelectedIndex = num5;
				int num7 = Convert.ToInt32(value2, 16);
				num5 = (num7 & 1);
				if (num5 != 0)
				{
					this.checkBox5.Checked = true;
				}
				num5 = (num7 & 2);
				if (num5 != 0)
				{
					this.checkBox2.Checked = true;
					this.checkBox3.Checked = false;
				}
				num5 = (num7 & 24);
				num5 >>= 3;
				this.comboBox6.SelectedIndex = num5;
				int num8 = Convert.ToInt32(value3, 16);
				num5 = (num8 & 15);
				this.comboBox4.SelectedIndex = num5;
				num5 = (num8 & 48);
				num5 >>= 4;
				this.comboBox8.SelectedIndex = num5;
				num5 = (num8 & 192);
				num5 >>= 6;
				this.comboBox9.SelectedIndex = num5;
				if (flag)
				{
					this.textBox1.Text = "";
					this.textBox2.Text = "";
					this.AllContrlDisablePro();
				}
			}
			catch
			{
				i++;
				string text9 = this.MessBoxName[Class1.English_En, 1] + i + this.MessBoxName[Class1.English_En, 2];
				MessageBox.Show(text9, Class1.RadioName);
			}
		}

		// Token: 0x0600006B RID: 107 RVA: 0x0000B790 File Offset: 0x00009990
		private void LoadCurChDataDisPro()
		{
			try
			{
			}
			catch
			{
			}
			string datastr = "98C7980298C79802FF0FFF0F00000620202020202020202020202020202020";
			this.DisCurrChPro(datastr, 0);
		}

		// Token: 0x0600006C RID: 108 RVA: 0x0000B7D0 File Offset: 0x000099D0
		private void load_WinDisplayPro()
		{
			this.LoadCurChDataDisPro();
		}

		// Token: 0x0600006D RID: 109 RVA: 0x0000B7DC File Offset: 0x000099DC
		private void SetContrlAs_arrPro()
		{
			this.Label_Arr = new Label[23];
			this.Label_Arr[0] = this.label18;
			this.Label_Arr[1] = this.label1;
			this.Label_Arr[2] = this.label2;
			this.Label_Arr[3] = this.label3;
			this.Label_Arr[4] = this.label4;
			this.Label_Arr[5] = this.label23;
			this.Label_Arr[6] = this.label5;
			this.Label_Arr[7] = this.label15;
			this.Label_Arr[8] = this.label7;
			this.Label_Arr[9] = this.label8;
			this.Label_Arr[10] = this.label9;
			this.Label_Arr[11] = this.label11;
			this.Label_Arr[12] = this.label12;
			this.Label_Arr[13] = this.label13;
			this.Label_Arr[14] = this.label6;
			this.Label_Arr[15] = this.label14;
			this.ComboBoxl_Arr = new ComboBox[13];
			this.ComboBoxl_Arr[0] = this.comboBox1;
			this.ComboBoxl_Arr[1] = this.comboBox2;
			this.ComboBoxl_Arr[2] = this.comboBox3;
			this.ComboBoxl_Arr[3] = this.comboBox4;
			this.ComboBoxl_Arr[4] = this.comboBox5;
			this.ComboBoxl_Arr[5] = this.comboBox6;
			this.ComboBoxl_Arr[6] = this.comboBox7;
			this.ComboBoxl_Arr[7] = this.comboBox8;
			this.ComboBoxl_Arr[8] = this.comboBox9;
			this.ComboBoxl_Arr[9] = this.comboBox10;
			this.ComboBoxl_Arr[10] = this.comboBox11;
			this.ComboBoxl_Arr[11] = this.comboBox12;
			this.ComboBoxl_Arr[12] = this.comboBox13;
			this.TextBoxl_Arr = new TextBox[3];
			this.TextBoxl_Arr[0] = this.textBox1;
			this.TextBoxl_Arr[1] = this.textBox2;
			this.TextBoxl_Arr[2] = this.textBox3;
			this.CheckBox_Arr = new CheckBox[6];
			this.CheckBox_Arr[0] = this.checkBox3;
			this.CheckBox_Arr[1] = this.checkBox4;
			this.CheckBox_Arr[2] = this.checkBox5;
			this.CheckBox_Arr[3] = this.checkBox6;
			this.CheckBox_Arr[4] = this.checkBox2;
			this.CheckBox_Arr[5] = this.checkBox1;
			this.GroupBox_Arr = new GroupBox[3];
			this.GroupBox_Arr[0] = this.groupBox3;
			this.GroupBox_Arr[1] = this.groupBox2;
			this.Button_Arr = new Button[2];
			this.Button_Arr[0] = this.button1;
			this.Button_Arr[1] = this.button2;
		}

		// Token: 0x0600006E RID: 110 RVA: 0x0000BA8C File Offset: 0x00009C8C
		private void ChinfDetail_Load(object sender, EventArgs e)
		{
			base.Icon = new Icon(Class1.MainFilePath + "logo.ico");
			this.SetContrlAs_arrPro();
			this.GbChChangeen = false;
			this.GbFirDisEn = true;
			for (int i = 0; i <= 1; i++)
			{
				this.GroupBox_Arr[i].Text = ChinfDetail_2.GroupBox_EngCh[Class1.English_En, i];
			}
			for (int i = 0; i <= 1; i++)
			{
				this.Button_Arr[i].Text = ChinfDetail_2.Button_EngCh[Class1.English_En, i];
			}
			this.load_GroupBox1Pro();
			this.load_WinDisplayPro();
			this.textBox3.MaxLength = 8;
			if (Class1.GpsEable == "Enable")
			{
				this.checkBox5.Visible = true;
				this.checkBox6.Visible = true;
			}
			else
			{
				this.checkBox5.Visible = false;
				this.checkBox6.Visible = false;
			}
			this.checkBox1.Visible = false;
			this.checkBox4.Visible = false;
			this.checkBox5.Visible = false;
			this.checkBox6.Visible = false;
			this.GbFirDisEn = false;
		}

		// Token: 0x0600006F RID: 111 RVA: 0x0000BBD6 File Offset: 0x00009DD6
		private void groupBox3_Enter(object sender, EventArgs e)
		{
		}

		// Token: 0x06000070 RID: 112 RVA: 0x0000BBDC File Offset: 0x00009DDC
		private string ChgChStringPro()
		{
			string text = "";
			string text2 = Class1.ReadFileDataPro(this.GiFileName1);
			string[] array = text2.Split(new char[]
			{
				'\r'
			});
			int giCurrentCh = this.GiCurrentCh;
			string result;
			if (this.textBox1.Text == "")
			{
				result = text;
			}
			else
			{
				string[] array2 = new string[]
				{
					"",
					"",
					this.comboBox1.Text,
					this.comboBox2.Text,
					null,
					null,
					null,
					null,
					null,
					null,
					Class1.hanziTOGbk_ChangePro(this.textBox3.Text, 8)
				};
				int num = 0;
				int num2 = 0;
				int num3 = 0;
				int num4 = 0;
				if (this.checkBox6.Checked)
				{
					num2 = 1;
				}
				string a = array2[2].Substring(array2[2].Length - 1, 1);
				if (a == "I" || a == "i")
				{
					num3 = 1;
				}
				a = array2[3].Substring(array2[3].Length - 1, 1);
				if (a == "I" || a == "i")
				{
					num4 = 1;
				}
				num2 <<= 4;
				num |= num2;
				num3 <<= 6;
				num |= num3;
				num4 <<= 7;
				num |= num4;
				string text3 = Class1.DataToHexStr((long)num);
				array2[2] = Class2.ChgSubToDataPro(array2[2]);
				array2[3] = Class2.ChgSubToDataPro(array2[3]);
				string text4 = array2[3].Substring(2, 2);
				int num5 = Convert.ToInt32(text4, 16);
				int num6 = this.comboBox14.SelectedIndex;
				num6 <<= 4;
				num5 &= 15;
				num5 |= num6;
				text4 = Class1.DataToHexStr((long)num5);
				int num7 = 0;
				if (this.checkBox4.Checked)
				{
					num7 = 1;
				}
				int num8 = 0;
				if (this.checkBox3.Checked)
				{
					num8 = 1;
				}
				int num9 = this.comboBox10.SelectedIndex;
				int num10 = this.comboBox5.SelectedIndex;
				int num11 = this.comboBox3.SelectedIndex;
				int num12 = num7;
				num8 <<= 1;
				num12 |= num8;
				num9 <<= 2;
				num12 |= num9;
				num10 <<= 4;
				num12 |= num10;
				num11 <<= 6;
				num12 |= num11;
				string text5 = Class1.DataToHexStr((long)num12);
				int num13 = 0;
				if (this.checkBox5.Checked)
				{
					num13 = 1;
				}
				int num14 = 0;
				if (this.checkBox2.Checked)
				{
					num14 = 1;
				}
				int num15 = 0;
				if (array2[10] != "20202020202020202020202020202020")
				{
					num15 = 1;
				}
				int num16 = this.comboBox6.SelectedIndex;
				int num17 = this.comboBox7.SelectedIndex;
				int num18 = num13;
				num14 <<= 1;
				num18 |= num14;
				num15 <<= 2;
				num18 |= num15;
				num16 <<= 3;
				num18 |= num16;
				num17 <<= 5;
				num18 |= num17;
				string text6 = Class1.DataToHexStr((long)num18);
				int selectedIndex = this.comboBox4.SelectedIndex;
				int num19 = this.comboBox8.SelectedIndex;
				int num20 = this.comboBox9.SelectedIndex;
				int num21 = selectedIndex;
				num19 <<= 4;
				num21 |= num19;
				num20 <<= 6;
				num21 |= num20;
				string text7 = Class1.DataToHexStr((long)num21);
				array2[0] = string.Concat(new string[]
				{
					array2[0],
					array2[1],
					array2[2].Substring(0, 2),
					text4.Substring(0, 1),
					array2[2].Substring(3, 1),
					array2[3].Substring(0, 2),
					text3.Substring(0, 1),
					array2[3].Substring(3, 1),
					text5,
					text6,
					text7,
					array2[10]
				});
				text = Class1.Chga_z_ToA_Z(array2[0]);
				result = text;
			}
			return result;
		}

		// Token: 0x06000071 RID: 113 RVA: 0x0000C010 File Offset: 0x0000A210
		private string FrechtoDataPro(int DataTemp)
		{
			string text = DataTemp.ToString();
			text = Class1.ConvertString(text, 10, 16);
			if (text.Length < 8)
			{
				DataTemp = 8 - text.Length;
				for (int i = 0; i < DataTemp; i++)
				{
					text = "0" + text;
				}
			}
			return Class2.StringChgPro(text, 4);
		}

		// Token: 0x06000072 RID: 114 RVA: 0x0000C078 File Offset: 0x0000A278
		private int GetFreData(string StrTemp)
		{
			StrTemp = Class2.DoubleDataChgPro(StrTemp);
			double num = Convert.ToDouble(StrTemp);
			num *= 100000.0;
			return (int)num;
		}

		// Token: 0x06000073 RID: 115 RVA: 0x0000C0AC File Offset: 0x0000A2AC
		private void SaveCurrenChData()
		{
			if (!(this.textBox1.Text == "") && !(this.textBox2.Text == ""))
			{
				int freData = this.GetFreData(this.textBox1.Text);
				int freData2 = this.GetFreData(this.textBox2.Text);
				int freData3 = this.GetFreData(this.textBox4.Text);
				for (int i = 0; i <= 199; i++)
				{
					int num = freData + freData3 * i;
					if (num > freData2)
					{
						break;
					}
					string text = this.FrechtoDataPro(num);
					string str = text;
					text += str;
					string text2 = this.ChgChStringPro();
					text2 = text + text2;
					Class1.SavOneChgDatPro(text2, i, this.GiFileName1);
					Class1.SavOneChgSkipSttPro(this.comboBox11.SelectedIndex, i, this.GiFileName1);
				}
			}
		}

		// Token: 0x06000074 RID: 116 RVA: 0x0000C1B7 File Offset: 0x0000A3B7
		private void button1_Click(object sender, EventArgs e)
		{
			base.Close();
			this.SaveCurrenChData();
		}

		// Token: 0x06000075 RID: 117 RVA: 0x0000C1C8 File Offset: 0x0000A3C8
		private void button2_Click(object sender, EventArgs e)
		{
			base.Close();
		}

		// Token: 0x06000076 RID: 118 RVA: 0x0000C1D4 File Offset: 0x0000A3D4
		private void textBox1_KeyPress(object sender, KeyPressEventArgs e)
		{
			string text = "";
			int[] array = new int[3];
			int[] array2 = new int[3];
			int[] array3 = new int[3];
			int[] array4 = new int[3];
			bool handled = Class1.KeyUseFul0_9ChkPro(e.KeyChar);
			e.Handled = handled;
			if (e.KeyChar == '\r')
			{
				string text2 = this.textBox1.Text;
				text2 = Class2.DataUseFulFreChk(text2, 0);
				if (text2 == "BandOver")
				{
					array[0] = Class1.FreBandData[0, 0] / 100000;
					array2[0] = Class1.FreBandData[0, 1] / 100000;
					array3[0] = Class1.FreBandData[0, 2] / 100000;
					array4[0] = Class1.FreBandData[0, 3] / 100000;
					array[1] = Class1.FreBandData[1, 0] / 100000;
					array2[1] = Class1.FreBandData[1, 1] / 100000;
					array3[1] = Class1.FreBandData[1, 2] / 100000;
					array4[1] = Class1.FreBandData[1, 3] / 100000;
					array[2] = Class1.FreBandData[2, 0] / 100000;
					array2[2] = Class1.FreBandData[2, 1] / 100000;
					array3[2] = Class1.FreBandData[2, 2] / 100000;
					array4[2] = Class1.FreBandData[2, 3] / 100000;
					if (array[0] != 0 && array2[0] != 0)
					{
						text = string.Concat(new object[]
						{
							this.MessBoxName[Class1.English_En, 0],
							array[0],
							"M,",
							array2[0],
							"M]"
						});
					}
					if (array[1] != 0 && array2[1] != 0)
					{
						text = string.Concat(new object[]
						{
							text,
							"||",
							array[1],
							"M,",
							array2[1],
							"M]"
						});
					}
					if (array[2] != 0 && array2[2] != 0)
					{
						text = string.Concat(new object[]
						{
							text,
							"||",
							array[2],
							"M,",
							array2[2],
							"M]"
						});
					}
					MessageBox.Show(text, Class1.RadioName);
					this.textBox1.Text = this.GiRxFreTemp;
					this.textBox1.Focus();
				}
				else
				{
					this.AllContrlEnablePro();
					this.textBox2.Focus();
				}
			}
		}

		// Token: 0x06000077 RID: 119 RVA: 0x0000C4BF File Offset: 0x0000A6BF
		private void comboBox7_TextChanged(object sender, EventArgs e)
		{
		}

		// Token: 0x06000078 RID: 120 RVA: 0x0000C4C4 File Offset: 0x0000A6C4
		private void comboBox7_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (!this.GbFirDisEn)
			{
				this.GbChChangeen = true;
			}
			if (this.comboBox1.Text == "OFF")
			{
				if (this.comboBox7.SelectedIndex == 1)
				{
					this.comboBox7.SelectedIndex = 0;
				}
				else if (this.comboBox7.SelectedIndex == 3 || this.comboBox7.SelectedIndex == 4)
				{
					this.comboBox7.SelectedIndex = 2;
				}
			}
			if (this.comboBox6.SelectedIndex == 0)
			{
				if (this.comboBox7.SelectedIndex == 2)
				{
					if (this.comboBox1.SelectedIndex <= 1)
					{
						this.comboBox7.SelectedIndex = 0;
					}
					else
					{
						this.comboBox7.SelectedIndex = 1;
					}
				}
				else if (this.comboBox7.SelectedIndex == 3 || this.comboBox7.SelectedIndex == 4)
				{
					if (this.comboBox1.Text == "OFF")
					{
						this.comboBox7.SelectedIndex = 0;
					}
					else
					{
						this.comboBox7.SelectedIndex = 1;
					}
				}
			}
		}

		// Token: 0x06000079 RID: 121 RVA: 0x0000C61C File Offset: 0x0000A81C
		private void checkBox2_CheckedChanged(object sender, EventArgs e)
		{
			if (!this.GbFirDisEn)
			{
				this.GbChChangeen = true;
			}
			if (this.checkBox2.Checked)
			{
				if (this.checkBox3.Checked)
				{
					this.checkBox3.Checked = false;
				}
			}
		}

		// Token: 0x0600007A RID: 122 RVA: 0x0000C670 File Offset: 0x0000A870
		private void checkBox3_CheckedChanged(object sender, EventArgs e)
		{
			if (!this.GbFirDisEn)
			{
				this.GbChChangeen = true;
			}
			if (this.checkBox3.Checked)
			{
				if (this.checkBox2.Checked)
				{
					this.checkBox2.Checked = false;
				}
			}
		}

		// Token: 0x0600007B RID: 123 RVA: 0x0000C6C4 File Offset: 0x0000A8C4
		private void AllContrlDisablePro()
		{
			for (int i = 1; i < 3; i++)
			{
				this.TextBoxl_Arr[i].Enabled = false;
			}
			for (int i = 0; i < 13; i++)
			{
				this.ComboBoxl_Arr[i].Enabled = false;
			}
			this.comboBox14.Enabled = false;
			for (int i = 1; i < 15; i++)
			{
				this.Label_Arr[i].Enabled = false;
			}
			for (int i = 1; i < 6; i++)
			{
				this.CheckBox_Arr[i].Enabled = false;
			}
		}

		// Token: 0x0600007C RID: 124 RVA: 0x0000C760 File Offset: 0x0000A960
		private void AllContrlEnablePro()
		{
			for (int i = 0; i < 3; i++)
			{
				this.TextBoxl_Arr[i].Enabled = true;
			}
			for (int i = 0; i < 12; i++)
			{
				this.ComboBoxl_Arr[i].Enabled = true;
			}
			this.comboBox14.Enabled = true;
			for (int i = 0; i < 15; i++)
			{
				this.Label_Arr[i].Enabled = true;
			}
			for (int i = 0; i < 6; i++)
			{
				this.CheckBox_Arr[i].Enabled = true;
			}
		}

		// Token: 0x0600007D RID: 125 RVA: 0x0000C7FC File Offset: 0x0000A9FC
		private void textBox1_Leave(object sender, EventArgs e)
		{
			string text = "";
			string text2 = this.textBox1.Text;
			int[] array = new int[3];
			int[] array2 = new int[3];
			int[] array3 = new int[3];
			int[] array4 = new int[3];
			string strTemp = text2;
			int num = Class2.DataUseFulFreChk02(text2);
			text2 = Class2.DataUseFulFreChk(text2, 0);
			if (text2 == "BandOver")
			{
				array[0] = Class1.FreBandData[0, 0] / 100000;
				array2[0] = Class1.FreBandData[0, 1] / 100000;
				array3[0] = Class1.FreBandData[0, 2] / 100000;
				array4[0] = Class1.FreBandData[0, 3] / 100000;
				array[1] = Class1.FreBandData[1, 0] / 100000;
				array2[1] = Class1.FreBandData[1, 1] / 100000;
				array3[1] = Class1.FreBandData[1, 2] / 100000;
				array4[1] = Class1.FreBandData[1, 3] / 100000;
				array[2] = Class1.FreBandData[2, 0] / 100000;
				array2[2] = Class1.FreBandData[2, 1] / 100000;
				array3[2] = Class1.FreBandData[2, 2] / 100000;
				array4[2] = Class1.FreBandData[2, 3] / 100000;
				if (array[0] != 0 && array2[0] != 0)
				{
					text = string.Concat(new object[]
					{
						this.MessBoxName[Class1.English_En, 0],
						array[0],
						"M,",
						array2[0],
						"M]"
					});
				}
				if (array[1] != 0 && array2[1] != 0)
				{
					text = string.Concat(new object[]
					{
						text,
						"||",
						array[1],
						"M,",
						array2[1],
						"M]"
					});
				}
				if (array[2] != 0 && array2[2] != 0)
				{
					text = string.Concat(new object[]
					{
						text,
						"||",
						array[2],
						"M,",
						array2[2],
						"M]"
					});
				}
				MessageBox.Show(text, Class1.RadioName);
				this.textBox1.Text = this.GiRxFreTemp;
				this.textBox1.Focus();
			}
			else
			{
				text2 = text2.Replace(",", ".");
				this.textBox1.Text = text2;
				if (text2 == "")
				{
					if (text2 != this.GiRxFreTemp)
					{
						this.GbChChangeen = true;
					}
					this.AllContrlDisablePro();
				}
				else
				{
					if (text2 != this.GiRxFreTemp)
					{
						this.GbChChangeen = true;
					}
					if (this.GiRxFreTemp == "")
					{
						this.AllContrlEnablePro();
						string text3 = this.textBox1.Text;
						string text4 = Class2.DataUseFulFreChk(strTemp, 2);
						if (text4 == "BandOver")
						{
							text4 = (Class1.FreBandData[num, 2] / 100000).ToString();
							text3 = Class2.DataUseFulFreChk(text4, 2);
						}
						this.textBox2.Text = text3;
					}
				}
			}
		}

		// Token: 0x0600007E RID: 126 RVA: 0x0000CBCA File Offset: 0x0000ADCA
		private void textBox1_Enter(object sender, EventArgs e)
		{
			this.GiRxFreTemp = this.textBox1.Text;
		}

		// Token: 0x0600007F RID: 127 RVA: 0x0000CBE0 File Offset: 0x0000ADE0
		private void textBox2_KeyPress(object sender, KeyPressEventArgs e)
		{
			string text = "";
			int[] array = new int[3];
			int[] array2 = new int[3];
			int[] array3 = new int[3];
			int[] array4 = new int[3];
			bool handled = Class1.KeyUseFul0_9ChkPro(e.KeyChar);
			e.Handled = handled;
			if (e.KeyChar == '\r')
			{
				string text2 = this.textBox2.Text;
				text2 = Class2.DataUseFulFreChk(text2, 2);
				if (text2 == "BandOver")
				{
					array[0] = Class1.FreBandData[0, 0] / 100000;
					array2[0] = Class1.FreBandData[0, 1] / 100000;
					array3[0] = Class1.FreBandData[0, 2] / 100000;
					array4[0] = Class1.FreBandData[0, 3] / 100000;
					array[1] = Class1.FreBandData[1, 0] / 100000;
					array2[1] = Class1.FreBandData[1, 1] / 100000;
					array3[1] = Class1.FreBandData[1, 2] / 100000;
					array4[1] = Class1.FreBandData[1, 3] / 100000;
					array[2] = Class1.FreBandData[2, 0] / 100000;
					array2[2] = Class1.FreBandData[2, 1] / 100000;
					array3[2] = Class1.FreBandData[2, 2] / 100000;
					array4[2] = Class1.FreBandData[2, 3] / 100000;
					if (array3[0] != 0 && array4[0] != 0)
					{
						text = string.Concat(new object[]
						{
							this.MessBoxName[Class1.English_En, 0],
							array3[0],
							"M,",
							array4[0],
							"M]"
						});
					}
					if (array3[1] != 0 && array4[1] != 0)
					{
						text = string.Concat(new object[]
						{
							text,
							"||",
							array3[1],
							"M,",
							array4[1],
							"M]"
						});
					}
					if (array3[2] != 0 && array4[2] != 0)
					{
						text = string.Concat(new object[]
						{
							text,
							"||",
							array3[2],
							"M,",
							array4[2],
							"M]"
						});
					}
					MessageBox.Show(text, Class1.RadioName);
					this.textBox2.Text = this.GiTxFreTemp;
					this.textBox2.Focus();
				}
				else
				{
					this.textBox2.Text = text2;
					this.textBox3.Focus();
				}
			}
		}

		// Token: 0x06000080 RID: 128 RVA: 0x0000CED8 File Offset: 0x0000B0D8
		private void textBox2_Leave(object sender, EventArgs e)
		{
			string text = "";
			string text2 = this.textBox2.Text;
			int[] array = new int[3];
			int[] array2 = new int[3];
			int[] array3 = new int[3];
			int[] array4 = new int[3];
			text2 = Class2.DataUseFulFreChk(text2, 2);
			if (text2 == "BandOver")
			{
				array[0] = Class1.FreBandData[0, 0] / 100000;
				array2[0] = Class1.FreBandData[0, 1] / 100000;
				array3[0] = Class1.FreBandData[0, 2] / 100000;
				array4[0] = Class1.FreBandData[0, 3] / 100000;
				array[1] = Class1.FreBandData[1, 0] / 100000;
				array2[1] = Class1.FreBandData[1, 1] / 100000;
				array3[1] = Class1.FreBandData[1, 2] / 100000;
				array4[1] = Class1.FreBandData[1, 3] / 100000;
				array[2] = Class1.FreBandData[2, 0] / 100000;
				array2[2] = Class1.FreBandData[2, 1] / 100000;
				array3[2] = Class1.FreBandData[2, 2] / 100000;
				array4[2] = Class1.FreBandData[2, 3] / 100000;
				if (array3[0] != 0 && array4[0] != 0)
				{
					text = string.Concat(new object[]
					{
						this.MessBoxName[Class1.English_En, 0],
						array3[0],
						"M,",
						array4[0],
						"M]"
					});
				}
				if (array3[1] != 0 && array4[1] != 0)
				{
					text = string.Concat(new object[]
					{
						text,
						"||",
						array3[1],
						"M,",
						array4[1],
						"M]"
					});
				}
				if (array3[2] != 0 && array4[2] != 0)
				{
					text = string.Concat(new object[]
					{
						text,
						"||",
						array3[2],
						"M,",
						array4[2],
						"M]"
					});
				}
				MessageBox.Show(text, Class1.RadioName);
				this.textBox2.Text = this.GiTxFreTemp;
				this.textBox2.Focus();
			}
			else
			{
				this.textBox2.Text = text2;
				if (this.GiTxFreTemp != text2)
				{
					this.GbChChangeen = true;
				}
			}
		}

		// Token: 0x06000081 RID: 129 RVA: 0x0000D1B9 File Offset: 0x0000B3B9
		private void textBox2_Enter(object sender, EventArgs e)
		{
			this.GiTxFreTemp = this.textBox2.Text;
		}

		// Token: 0x06000082 RID: 130 RVA: 0x0000D1D0 File Offset: 0x0000B3D0
		private void numericUpDown1_ValueChanged(object sender, EventArgs e)
		{
			if (this.GbChChangeen)
			{
				this.SaveCurrenChData();
			}
			this.GbChChangeen = false;
			公共控件操作.numericUpDown_ValueChanged(this.numericUpDown1);
			this.GiCurrentCh = (int)this.numericUpDown1.Value - 1;
			this.LoadCurChDataDisPro();
		}

		// Token: 0x06000083 RID: 131 RVA: 0x0000D224 File Offset: 0x0000B424
		private void comboBox1_Click(object sender, EventArgs e)
		{
			公共控件操作.LookCombo_XAdd_QtTDqtPro(this.comboBox1, this.comboBox1.Text);
		}

		// Token: 0x06000084 RID: 132 RVA: 0x0000D23E File Offset: 0x0000B43E
		private void comboBox2_Click(object sender, EventArgs e)
		{
			公共控件操作.LookCombo_XAdd_QtTDqtPro(this.comboBox2, this.comboBox2.Text);
		}

		// Token: 0x06000085 RID: 133 RVA: 0x0000D258 File Offset: 0x0000B458
		private void comboBox12_SelectedIndexChanged(object sender, EventArgs e)
		{
		}

		// Token: 0x06000086 RID: 134 RVA: 0x0000D25C File Offset: 0x0000B45C
		private void comboBox6_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (!this.GbFirDisEn)
			{
				this.GbChChangeen = true;
			}
			if (this.comboBox6.SelectedIndex >= 1)
			{
				if (this.comboBox1.SelectedIndex >= 1)
				{
					this.comboBox7.SelectedIndex = 3;
				}
				else
				{
					this.comboBox7.SelectedIndex = 2;
				}
			}
			else
			{
				string text = this.comboBox7.Text;
				if (text == Class1.Spkind_EngCh[Class1.English_En, 1])
				{
					this.comboBox7.SelectedIndex = 0;
				}
				else if (text == Class1.Spkind_EngCh[Class1.English_En, 2] || text == Class1.Spkind_EngCh[Class1.English_En, 3])
				{
					this.comboBox7.SelectedIndex = 1;
				}
			}
		}

		// Token: 0x06000087 RID: 135 RVA: 0x0000D34C File Offset: 0x0000B54C
		private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (!this.GbFirDisEn)
			{
				this.GbChChangeen = true;
			}
			string text = this.comboBox7.Text;
			string text2 = this.comboBox1.Text;
			this.comboBox2.Text = this.comboBox1.Text;
			if (text2 == "OFF")
			{
				if (text == Class1.Spkind_EngCh[Class1.English_En, 1])
				{
					this.comboBox7.Text = Class1.Spkind_EngCh[Class1.English_En, 0];
				}
				else if (text == Class1.Spkind_EngCh[Class1.English_En, 2] || text == Class1.Spkind_EngCh[Class1.English_En, 3])
				{
					this.comboBox7.Text = Class1.Spkind_EngCh[Class1.English_En, 2];
				}
			}
			else if (text == Class1.Spkind_EngCh[Class1.English_En, 0])
			{
				this.comboBox7.Text = Class1.Spkind_EngCh[Class1.English_En, 1];
			}
		}

		// Token: 0x06000088 RID: 136 RVA: 0x0000D48D File Offset: 0x0000B68D
		private void textBox3_KeyPress(object sender, KeyPressEventArgs e)
		{
			this.textBox3.MaxLength = Class1.InputLengthSetPro(this.textBox3.Text, 5);
		}

		// Token: 0x06000089 RID: 137 RVA: 0x0000D4AD File Offset: 0x0000B6AD
		private void textBox3_Enter(object sender, EventArgs e)
		{
			this.GiNameTemp = this.textBox3.Text;
		}

		// Token: 0x0600008A RID: 138 RVA: 0x0000D4C4 File Offset: 0x0000B6C4
		private void textBox3_Leave(object sender, EventArgs e)
		{
			if (this.GiNameTemp != this.textBox3.Text)
			{
				this.GbChChangeen = true;
			}
		}

		// Token: 0x0600008B RID: 139 RVA: 0x0000D4F8 File Offset: 0x0000B6F8
		private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (!this.GbFirDisEn)
			{
				this.GbChChangeen = true;
			}
		}

		// Token: 0x0600008C RID: 140 RVA: 0x0000D518 File Offset: 0x0000B718
		private void comboBox3_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (!this.GbFirDisEn)
			{
				this.GbChChangeen = true;
			}
		}

		// Token: 0x0600008D RID: 141 RVA: 0x0000D538 File Offset: 0x0000B738
		private void comboBox4_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (!this.GbFirDisEn)
			{
				this.GbChChangeen = true;
			}
		}

		// Token: 0x0600008E RID: 142 RVA: 0x0000D558 File Offset: 0x0000B758
		private void comboBox5_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (!this.GbFirDisEn)
			{
				this.GbChChangeen = true;
			}
		}

		// Token: 0x0600008F RID: 143 RVA: 0x0000D578 File Offset: 0x0000B778
		private void comboBox8_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (!this.GbFirDisEn)
			{
				this.GbChChangeen = true;
			}
		}

		// Token: 0x06000090 RID: 144 RVA: 0x0000D598 File Offset: 0x0000B798
		private void comboBox9_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (!this.GbFirDisEn)
			{
				this.GbChChangeen = true;
			}
		}

		// Token: 0x06000091 RID: 145 RVA: 0x0000D5B8 File Offset: 0x0000B7B8
		private void comboBox10_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (!this.GbFirDisEn)
			{
				this.GbChChangeen = true;
			}
		}

		// Token: 0x06000092 RID: 146 RVA: 0x0000D5D8 File Offset: 0x0000B7D8
		private void comboBox11_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (!this.GbFirDisEn)
			{
				this.GbChChangeen = true;
			}
		}

		// Token: 0x06000093 RID: 147 RVA: 0x0000D5F8 File Offset: 0x0000B7F8
		private void comboBox14_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (!this.GbFirDisEn)
			{
				this.GbChChangeen = true;
			}
		}

		// Token: 0x06000094 RID: 148 RVA: 0x0000D618 File Offset: 0x0000B818
		private void checkBox4_CheckedChanged(object sender, EventArgs e)
		{
			if (!this.GbFirDisEn)
			{
				this.GbChChangeen = true;
			}
		}

		// Token: 0x06000095 RID: 149 RVA: 0x0000D638 File Offset: 0x0000B838
		private void checkBox5_CheckedChanged(object sender, EventArgs e)
		{
			if (!this.GbFirDisEn)
			{
				this.GbChChangeen = true;
			}
		}

		// Token: 0x06000096 RID: 150 RVA: 0x0000D658 File Offset: 0x0000B858
		private void checkBox6_CheckedChanged(object sender, EventArgs e)
		{
			if (!this.GbFirDisEn)
			{
				this.GbChChangeen = true;
			}
		}

		// Token: 0x06000097 RID: 151 RVA: 0x0000D678 File Offset: 0x0000B878
		private void textBox4_KeyPress(object sender, KeyPressEventArgs e)
		{
			string text = "";
			int[] array = new int[3];
			int[] array2 = new int[3];
			int[] array3 = new int[3];
			int[] array4 = new int[3];
			bool handled = Class1.KeyUseFul0_9ChkPro(e.KeyChar);
			e.Handled = handled;
			if (e.KeyChar == '\r')
			{
				string text2 = this.textBox4.Text;
				text2 = Class2.DataUseFulFreChk(text2, 0);
				if (text2 == "BandOver")
				{
					array[0] = Class1.FreBandData[0, 0] / 100000;
					array2[0] = Class1.FreBandData[0, 1] / 100000;
					array3[0] = Class1.FreBandData[0, 2] / 100000;
					array4[0] = Class1.FreBandData[0, 3] / 100000;
					array[1] = Class1.FreBandData[1, 0] / 100000;
					array2[1] = Class1.FreBandData[1, 1] / 100000;
					array3[1] = Class1.FreBandData[1, 2] / 100000;
					array4[1] = Class1.FreBandData[1, 3] / 100000;
					array[2] = Class1.FreBandData[2, 0] / 100000;
					array2[2] = Class1.FreBandData[2, 1] / 100000;
					array3[2] = Class1.FreBandData[2, 2] / 100000;
					array4[2] = Class1.FreBandData[2, 3] / 100000;
					if (array[0] != 0 && array2[0] != 0)
					{
						text = string.Concat(new object[]
						{
							this.MessBoxName[Class1.English_En, 0],
							array[0],
							"M,",
							array2[0],
							"M]"
						});
					}
					if (array[1] != 0 && array2[1] != 0)
					{
						text = string.Concat(new object[]
						{
							text,
							"||",
							array[1],
							"M,",
							array2[1],
							"M]"
						});
					}
					if (array[2] != 0 && array2[2] != 0)
					{
						text = string.Concat(new object[]
						{
							text,
							"||",
							array[2],
							"M,",
							array2[2],
							"M]"
						});
					}
					MessageBox.Show(text, Class1.RadioName);
					this.textBox4.Text = this.GiRxFreTemp;
					this.textBox4.Focus();
				}
				else
				{
					this.AllContrlEnablePro();
					this.textBox2.Focus();
				}
			}
		}

		// Token: 0x06000098 RID: 152 RVA: 0x0000D964 File Offset: 0x0000BB64
		private void textBox4_Leave(object sender, EventArgs e)
		{
			string text = this.textBox4.Text;
			int[] array = new int[3];
			int[] array2 = new int[3];
			int[] array3 = new int[3];
			int[] array4 = new int[3];
			string text2 = Class2.DoubleDataChgPro(text);
			double num = Convert.ToDouble(text2);
			num *= 1000.0;
			if (num % 2.5 != 0.0 && num % 6.25 != 0.0)
			{
				int num2 = (int)(num / 2.5);
				int num3 = (int)(num / 6.25);
				num2 *= 250;
				num3 *= 625;
				if (num3 > num2)
				{
					num = (double)num3 / 100000.0;
				}
				else
				{
					num = (double)num2 / 100000.0;
				}
				text2 = num.ToString();
			}
			text2 = Class2.AutoAddFreBytePro(text2);
			this.textBox4.Text = text;
			if (this.GiTxFreTemp != text)
			{
				this.GbChChangeen = true;
			}
		}

		// Token: 0x06000099 RID: 153 RVA: 0x0000DA98 File Offset: 0x0000BC98
		// Note: this type is marked as 'beforefieldinit'.
		static ChinfDetail_2()
		{
			string[,] array = new string[2, 16];
			array[0, 0] = "信道号";
			array[0, 1] = "起始频率";
			array[0, 2] = "结束频率";
			array[0, 3] = "接收亚音";
			array[0, 4] = "发射亚音";
			array[0, 5] = "扰    频";
			array[0, 6] = " 功率";
			array[0, 7] = "遇忙禁发 ";
			array[0, 8] = "步进";
			array[0, 9] = " 带宽";
			array[0, 10] = "可选信令";
			array[0, 11] = "信道名称";
			array[0, 12] = "DTMF PTTID";
			array[0, 13] = "5TONE PTTID";
			array[0, 14] = "扫描";
			array[0, 15] = "频率累加步进";
			array[1, 0] = "Number";
			array[1, 1] = "  Start Fre";
			array[1, 2] = "  End Fre";
			array[1, 3] = "  Decode";
			array[1, 4] = "  Encode";
			array[1, 5] = "Scramble";
			array[1, 6] = "Power";
			array[1, 7] = "   B_Lock";
			array[1, 8] = "Step";
			array[1, 9] = "Wide";
			array[1, 10] = " Singnal";
			array[1, 11] = " Ch Name";
			array[1, 12] = "DTMF PTTID";
			array[1, 13] = "5TONE PTTID";
			array[1, 14] = "Scan";
			array[1, 15] = "Add Step";
			ChinfDetail_2.lableArrName = array;
			array = new string[2, 3];
			array[0, 0] = "信道信息";
			array[0, 1] = "模拟";
			array[0, 2] = "数字";
			array[1, 0] = "Chanel Inf";
			array[1, 1] = "Analog";
			array[1, 2] = "Digital";
			ChinfDetail_2.GroupBox_EngCh = array;
			array = new string[2, 5];
			array[0, 0] = "倒频";
			array[0, 1] = "发射禁止";
			array[0, 2] = " 发射GPS信息";
			array[0, 3] = "接收GPS信息    ";
			array[0, 4] = "脱网   ";
			array[1, 0] = "Rev ";
			array[1, 1] = "Tx Inh  ";
			array[1, 2] = "Tx Gps";
			array[1, 3] = "RX Gps";
			array[1, 4] = "Talk Off";
			ChinfDetail_2.ChekcBox_EngCh = array;
			array = new string[2, 2];
			array[0, 0] = "开始创";
			array[0, 1] = "取消";
			array[1, 0] = "Enter";
			array[1, 1] = "Cancel";
			ChinfDetail_2.Button_EngCh = array;
		}

		// Token: 0x04000088 RID: 136
		public int GiCurrentCh = 3;

		// Token: 0x04000089 RID: 137
		public string GiFileName1 = "8890D_TempFile.icf";

		// Token: 0x0400008A RID: 138
		public static string[,] lableArrName;

		// Token: 0x0400008B RID: 139
		public static string[,] GroupBox_EngCh;

		// Token: 0x0400008C RID: 140
		public static string[,] ChekcBox_EngCh;

		// Token: 0x0400008D RID: 141
		public static string[,] Button_EngCh;

		// Token: 0x0400008E RID: 142
		private string[,] MessBoxName;

		// Token: 0x0400008F RID: 143
		private string GiRxFreTemp;

		// Token: 0x04000090 RID: 144
		private string GiTxFreTemp;

		// Token: 0x04000091 RID: 145
		private string GiNameTemp;

		// Token: 0x04000092 RID: 146
		public bool GbChChangeen;

		// Token: 0x04000093 RID: 147
		public bool GbFirDisEn;

		// Token: 0x04000094 RID: 148
		private Label[] Label_Arr;

		// Token: 0x04000095 RID: 149
		private ComboBox[] ComboBoxl_Arr;

		// Token: 0x04000096 RID: 150
		private TextBox[] TextBoxl_Arr;

		// Token: 0x04000097 RID: 151
		private CheckBox[] CheckBox_Arr;

		// Token: 0x04000098 RID: 152
		private GroupBox[] GroupBox_Arr;

		// Token: 0x04000099 RID: 153
		private Button[] Button_Arr;
	}
}
