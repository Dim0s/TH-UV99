using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace _8890DTest
{
	// Token: 0x02000024 RID: 36
	public partial class VFO_CH : Form
	{
		// Token: 0x06000521 RID: 1313 RVA: 0x0008EFE8 File Offset: 0x0008D1E8
		public VFO_CH()
		{
			string[,] array = new string[2, 3];
			array[0, 0] = "当前频率超出范围，请重新输入！[";
			array[0, 1] = "第";
			array[0, 2] = "行数据非法！";
			array[1, 0] = "Frequency Out Off Rang  [";
			array[1, 1] = "No:";
			array[1, 2] = "Line Data Error!";
			this.MessBoxName = array;
			this.components = null;
			//base..ctor();
			this.InitializeComponent();
			base.StartPosition = FormStartPosition.CenterScreen;
		}

		// Token: 0x06000522 RID: 1314 RVA: 0x0008F08C File Offset: 0x0008D28C
		private void SetContrlAs_arr_P1Pro()
		{
			this.Label_Arr = new Label[23];
			this.Label_Arr[0] = this.label1;
			this.Label_Arr[1] = this.label3;
			this.Label_Arr[2] = this.label4;
			this.Label_Arr[3] = this.label197;
			this.Label_Arr[4] = this.label5;
			this.Label_Arr[5] = this.label2;
			this.Label_Arr[6] = this.label7;
			this.Label_Arr[7] = this.label8;
			this.Label_Arr[8] = this.label9;
			this.Label_Arr[9] = this.label12;
			this.Label_Arr[10] = this.label6;
			this.Label_Arr[11] = this.label14;
			this.Label_Arr[12] = this.label11;
			this.ComboBoxl_Arr = new ComboBox[13];
			this.ComboBoxl_Arr[0] = this.comboBox1;
			this.ComboBoxl_Arr[1] = this.comboBox2;
			this.ComboBoxl_Arr[2] = this.comboBox3;
			this.ComboBoxl_Arr[3] = this.comboBox5;
			this.ComboBoxl_Arr[4] = this.comboBox6;
			this.ComboBoxl_Arr[5] = this.comboBox7;
			this.ComboBoxl_Arr[6] = this.comboBox8;
			this.ComboBoxl_Arr[7] = this.comboBox9;
			this.ComboBoxl_Arr[8] = this.comboBox10;
			this.ComboBoxl_Arr[9] = this.comboBox4;
			this.ComboBoxl_Arr[10] = this.comboBox11;
			this.ComboBoxl_Arr[11] = this.comboBox155;
			this.TextBoxl_Arr = new TextBox[3];
			this.TextBoxl_Arr[0] = this.textBox1;
			this.TextBoxl_Arr[1] = this.textBox2;
			this.CheckBox_Arr = new CheckBox[6];
			this.CheckBox_Arr[0] = this.checkBox3;
			this.CheckBox_Arr[1] = this.checkBox4;
			this.CheckBox_Arr[2] = this.checkBox2;
			this.CheckBox_Arr[3] = this.checkBox5;
			this.CheckBox_Arr[4] = this.checkBox1;
			this.Button_Arr = new Button[2];
			this.Button_Arr[0] = this.button10;
			this.Button_Arr[1] = this.button9;
			this.GroupBox_Arr_P1 = new GroupBox[1];
			this.GroupBox_Arr_P1[0] = this.groupBox1;
		}

		// Token: 0x06000523 RID: 1315 RVA: 0x0008F2D5 File Offset: 0x0008D4D5
		private void SetContrlAs_arrPro()
		{
			this.SetContrlAs_arr_P1Pro();
		}

		// Token: 0x06000524 RID: 1316 RVA: 0x0008F2DF File Offset: 0x0008D4DF
		private void TextBoxResPro(TextBox Textbo, int length, string name)
		{
			Textbo.Text = name;
			Textbo.MaxLength = length;
			Textbo.TextAlign = HorizontalAlignment.Center;
			Textbo.Visible = true;
		}

		// Token: 0x06000525 RID: 1317 RVA: 0x0008F302 File Offset: 0x0008D502
		private void ComBoxResPro(ComboBox ComboBo, int Index)
		{
			ComboBo.SelectedIndex = Index;
			ComboBo.DropDownStyle = ComboBoxStyle.DropDownList;
			ComboBo.Visible = true;
		}

		// Token: 0x06000526 RID: 1318 RVA: 0x0008F31D File Offset: 0x0008D51D
		private void load_GroBoxX_textBoxPro(TextBox[] TextBoxl_Arr_X)
		{
			this.TextBoxResPro(TextBoxl_Arr_X[0], 9, "430.00000");
			this.TextBoxResPro(TextBoxl_Arr_X[1], 9, "0.60000");
			TextBoxl_Arr_X[1].Enabled = false;
		}

		// Token: 0x06000527 RID: 1319 RVA: 0x0008F34C File Offset: 0x0008D54C
		private void load_GroBoxX_LabelPro(Label[] Label_Arr_X)
		{
			for (int i = 0; i <= 12; i++)
			{
				Label_Arr_X[i].Text = VFO_CH.lableArrName[Class1.English_En, i];
			}
		}

		// Token: 0x06000528 RID: 1320 RVA: 0x0008F38C File Offset: 0x0008D58C
		private void load_CmbBoxNPro(ComboBox cmbHelp, string[] StrArr, int Number)
		{
			for (int i = 0; i <= Number; i++)
			{
				cmbHelp.Items.Add(StrArr[i]);
			}
			this.ComBoxResPro(cmbHelp, 0);
		}

		// Token: 0x06000529 RID: 1321 RVA: 0x0008F3C8 File Offset: 0x0008D5C8
		private void load_GroBoxX_comboBoxPro(ComboBox[] ComboBoxl_Arr_X)
		{
			string[] array = new string[104];
			公共控件操作.Load_CmbBoxNPro(ComboBoxl_Arr_X[0], Class1.CtcTone, 51);
			for (int i = 0; i < Class1.DcsTone.Length; i++)
			{
				array[i] = Class1.DcsTone[i] + "N";
			}
			公共控件操作.Load_CmbBoxNPro(ComboBoxl_Arr_X[0], array, 103);
			for (int i = 0; i < Class1.DcsTone.Length; i++)
			{
				array[i] = Class1.DcsTone[i] + "I";
			}
			公共控件操作.Load_CmbBoxNPro(ComboBoxl_Arr_X[0], array, 103);
			ComboBoxl_Arr_X[0].DropDownStyle = ComboBoxStyle.DropDown;
			ComboBoxl_Arr_X[0].MaxLength = 5;
			公共控件操作.Load_CmbBoxNPro(ComboBoxl_Arr_X[1], Class1.CtcTone, 51);
			for (int i = 0; i < Class1.DcsTone.Length; i++)
			{
				array[i] = Class1.DcsTone[i] + "N";
			}
			公共控件操作.Load_CmbBoxNPro(ComboBoxl_Arr_X[1], array, 103);
			for (int i = 0; i < Class1.DcsTone.Length; i++)
			{
				array[i] = Class1.DcsTone[i] + "I";
			}
			公共控件操作.Load_CmbBoxNPro(ComboBoxl_Arr_X[1], array, 103);
			ComboBoxl_Arr_X[1].DropDownStyle = ComboBoxStyle.DropDown;
			ComboBoxl_Arr_X[1].MaxLength = 3;
			公共控件操作.load_CmbBoxNProEng_Ch1(ComboBoxl_Arr_X[2], Class1.TxPower_EngCh, Class1.TxPower_EngCh.GetLength(1) - 1);
			this.load_CmbBoxNPro(ComboBoxl_Arr_X[9], Class1.ConStep, Class1.ConStep.Length - 1);
			公共控件操作.load_CmbBoxNProEng_Ch1(ComboBoxl_Arr_X[3], Class1.WideNar_EngCh, Class1.WideNar_EngCh.GetLength(1) - 1);
			公共控件操作.load_CmbBoxNProEng_Ch1(ComboBoxl_Arr_X[5], Class1.Spkind_EngCh, Class1.Spkind_EngCh.GetLength(1) - 1);
			ComboBoxl_Arr_X[5].Visible = false;
			公共控件操作.load_CmbBoxNProEng_Ch1(ComboBoxl_Arr_X[11], Class1.ScrChSet_EngCh, Class1.ScrChSet_EngCh.GetLength(1) - 1);
			公共控件操作.load_CmbBoxNProEng_Ch1(ComboBoxl_Arr_X[6], Class1.PttKind_EngCh, Class1.PttKind_EngCh.GetLength(1) - 1);
			公共控件操作.load_CmbBoxNProEng_Ch1(ComboBoxl_Arr_X[7], Class1.PttKind_EngCh, Class1.PttKind_EngCh.GetLength(1) - 1);
			ComboBoxl_Arr_X[7].Visible = false;
			公共控件操作.load_CmbBoxNProEng_Ch1(ComboBoxl_Arr_X[8], Class1.BusyKind_EngCh, Class1.BusyKind_EngCh.GetLength(1) - 1);
			公共控件操作.load_CmbBoxNProEng_Ch1(ComboBoxl_Arr_X[4], Class1.OptSig_EngCh, Class1.OptSig_EngCh.GetLength(1) - 1);
			公共控件操作.load_CmbBoxNProEng_Ch1(ComboBoxl_Arr_X[10], Class1.OffsetDir_EngCh, Class1.OffsetDir_EngCh.GetLength(1) - 1);
		}

		// Token: 0x0600052A RID: 1322 RVA: 0x0008F620 File Offset: 0x0008D820
		private void load_GroBoX_CheckBoxPro(CheckBox[] CheckBox_Arr_X)
		{
			for (int i = 0; i <= 4; i++)
			{
				CheckBox_Arr_X[i].Text = VFO_CH.ChekcBox_EngCh[Class1.English_En, i];
			}
			if (Class1.GpsEable == "Enable")
			{
				CheckBox_Arr_X[4].Visible = true;
				CheckBox_Arr_X[3].Visible = true;
			}
			else
			{
				CheckBox_Arr_X[4].Visible = false;
				CheckBox_Arr_X[3].Visible = false;
			}
		}

		// Token: 0x0600052B RID: 1323 RVA: 0x0008F6A0 File Offset: 0x0008D8A0
		private void load_GroBoX_ButtonPro(Button[] Button_Arr_X)
		{
			for (int i = 0; i <= 1; i++)
			{
				Button_Arr_X[i].Text = VFO_CH.Button_EngCh[Class1.English_En, i];
			}
		}

		// Token: 0x0600052C RID: 1324 RVA: 0x0008F6DC File Offset: 0x0008D8DC
		private void load_GroupBox1Pro()
		{
			this.load_GroBoxX_textBoxPro(this.TextBoxl_Arr);
			this.load_GroBoxX_LabelPro(this.Label_Arr);
			this.load_GroBoxX_comboBoxPro(this.ComboBoxl_Arr);
			this.load_GroBoX_CheckBoxPro(this.CheckBox_Arr);
			this.load_GroBoX_ButtonPro(this.Button_Arr);
			this.tabPage1.Text = "A_150M";
			this.tabPage2.Text = "A_245M";
			this.tabPage3.Text = "A_450M";
			this.tabPage4.Text = "B_150M";
			this.tabPage5.Text = "B_245M";
			this.tabPage6.Text = "B_450M";
			if (Class1.FreBandData[0, 0] == 0)
			{
			}
			if (Class1.FreBandData[1, 0] == 0)
			{
			}
			if (Class1.FreBandData[2, 0] == 0)
			{
			}
		}

		// Token: 0x0600052D RID: 1325 RVA: 0x0008F7DC File Offset: 0x0008D9DC
		private void DisCurrCh_XPro(string Datastr, int i, ComboBox[] ComboBoxl_Arr_X, TextBox[] TextBoxl_Arr_X, CheckBox[] CheckBox_Arr_X)
		{
			for (int j = 0; j <= 4; j++)
			{
				CheckBox_Arr_X[j].Checked = false;
			}
			bool flag = false;
			if (Datastr == "")
			{
				flag = true;
				Datastr = "A4CB9702A4CB9702FF0FFF0F00040620202020202020202020202020202020";
			}
			string text = Datastr.Substring(0, 8);
			text = Class2.StringChgPro(text, 4);
			string text2 = Datastr.Substring(8, 8);
			text2 = Class2.StringChgPro(text2, 4);
			string text3 = Datastr.Substring(16, 4);
			text3 = Class2.StringChgPro(text3, 2);
			string text4 = Datastr.Substring(20, 4);
			text4 = Class2.StringChgPro(text4, 2);
			string value = Datastr.Substring(24, 2);
			string value2 = Datastr.Substring(26, 2);
			string value3 = Datastr.Substring(28, 2);
			string text5 = Datastr.Substring(30, 8);
			try
			{
				int num = Convert.ToInt32(text, 16);
				int num2 = Convert.ToInt32(text2, 16);
				int num3 = Convert.ToInt32(text5, 16);
				int num4 = Convert.ToInt32(text3, 16);
				int num5 = Convert.ToInt32(text4, 16);
				text = Class2.StringChgFrePro(text, 5);
				TextBoxl_Arr_X[0].Text = text;
				text2 = Class2.StringChgFrePro(text2, 5);
				if (num > num2)
				{
					ComboBoxl_Arr_X[10].SelectedIndex = 1;
					num -= num2;
					double num6 = (double)num / 100000.0;
					if (num6 > 40.0)
					{
						num6 = 0.6;
					}
					text5 = num6.ToString();
					int num7 = Class1.LookStringPt(text5, ".");
					if (num7 < 0)
					{
						num7 = Class1.LookStringPt(text5, ",");
					}
					if (num7 >= 0)
					{
						string str = text5.Substring(0, num7);
						string text6 = text5.Substring(num7, text5.Length - num7);
						text6 = Class1.StrAutoAddEnd0Pro(text6, 6);
						text5 = str + text6;
						text5 = text5.Replace(",", ".");
					}
					else
					{
						text5 += ".00000";
					}
					TextBoxl_Arr_X[1].Text = text5;
				}
				else if (num < num2)
				{
					ComboBoxl_Arr_X[10].SelectedIndex = 2;
					num = num2 - num;
					double num6 = (double)num / 100000.0;
					if (num6 > 40.0)
					{
						num6 = 0.6;
					}
					text5 = num6.ToString();
					int num7 = Class1.LookStringPt(text5, ".");
					if (num7 < 0)
					{
						num7 = Class1.LookStringPt(text5, ",");
					}
					if (num7 >= 0)
					{
						string str = text5.Substring(0, num7);
						string text6 = text5.Substring(num7, text5.Length - num7);
						text6 = Class1.StrAutoAddEnd0Pro(text6, 6);
						text5 = str + text6;
						text5 = text5.Replace(",", ".");
					}
					else
					{
						text5 += ".00000";
					}
					TextBoxl_Arr_X[1].Text = text5;
				}
				else
				{
					ComboBoxl_Arr_X[10].SelectedIndex = 0;
					double num6 = (double)num3;
					if (num6 > 40.0)
					{
						num6 = 0.6;
					}
					text5 = num6.ToString();
					int num7 = Class1.LookStringPt(text5, ".");
					if (num7 < 0)
					{
						num7 = Class1.LookStringPt(text5, ",");
					}
					if (num7 >= 0)
					{
						string str = text5.Substring(0, num7);
						string text6 = text5.Substring(num7, text5.Length - num7);
						text6 = Class1.StrAutoAddEnd0Pro(text6, 6);
						text5 = str + text6;
						text5 = text5.Replace(",", ".");
					}
					else
					{
						text5 += ".00000";
					}
					TextBoxl_Arr_X[1].Text = text5;
				}
				int num8 = num4 & 61440;
				num8 >>= 12;
				ComboBoxl_Arr_X[11].SelectedIndex = num8;
				num8 = (num5 & 4096);
				num8 >>= 12;
				if (num8 != 0)
				{
					CheckBox_Arr_X[4].Checked = true;
				}
				num8 = (num5 & 49152);
				if ((num8 & 16384) != 0)
				{
					text3 = Class2.Rx_TxChgToSubDataPro(text3, 1);
				}
				else
				{
					text3 = Class2.Rx_TxChgToSubDataPro(text3, 0);
				}
				ComboBoxl_Arr_X[0].Text = text3;
				if ((num8 & 32768) != 0)
				{
					text4 = Class2.Rx_TxChgToSubDataPro(text4, 1);
				}
				else
				{
					text4 = Class2.Rx_TxChgToSubDataPro(text4, 0);
				}
				ComboBoxl_Arr_X[1].Text = text4;
				int num9 = Convert.ToInt32(value, 16);
				num8 = (num9 & 1);
				if (num8 != 0)
				{
					CheckBox_Arr_X[1].Checked = true;
				}
				num8 = (num9 & 2);
				if (num8 != 0)
				{
					CheckBox_Arr_X[0].Checked = true;
					CheckBox_Arr_X[2].Checked = false;
				}
				num8 = (num9 & 12);
				num8 >>= 2;
				ComboBoxl_Arr_X[8].SelectedIndex = num8;
				num8 = (num9 & 48);
				num8 >>= 4;
				ComboBoxl_Arr_X[3].SelectedIndex = num8;
				num8 = (num9 & 192);
				num8 >>= 6;
				ComboBoxl_Arr_X[2].SelectedIndex = num8;
				int num10 = Convert.ToInt32(value2, 16);
				num8 = (num10 & 1);
				if (num8 != 0)
				{
					CheckBox_Arr_X[3].Checked = true;
				}
				num8 = (num10 & 2);
				if (num8 != 0)
				{
					CheckBox_Arr_X[2].Checked = true;
					CheckBox_Arr_X[0].Checked = false;
				}
				num8 = (num10 & 24);
				num8 >>= 3;
				ComboBoxl_Arr_X[4].SelectedIndex = num8;
				num8 = (num10 & 224);
				num8 >>= 5;
				ComboBoxl_Arr_X[5].SelectedIndex = num8;
				int num11 = Convert.ToInt32(value3, 16);
				num8 = (num11 & 15);
				ComboBoxl_Arr_X[9].SelectedIndex = num8;
				num8 = (num11 & 48);
				num8 >>= 4;
				ComboBoxl_Arr_X[6].SelectedIndex = num8;
				num8 = (num11 & 192);
				num8 >>= 6;
				ComboBoxl_Arr_X[7].SelectedIndex = num8;
				if (flag)
				{
					TextBoxl_Arr_X[0].Text = "";
				}
			}
			catch
			{
				string text7 = this.MessBoxName[Class1.English_En, 1] + i + this.MessBoxName[Class1.English_En, 2];
				MessageBox.Show(text7, Class1.RadioName);
			}
		}

		// Token: 0x0600052E RID: 1326 RVA: 0x0008FE70 File Offset: 0x0008E070
		private void LoadCurChDataDisPro()
		{
			int i = this.GiCurChNum + 204;
			string datastr;
			try
			{
				string text = Class1.ReadFileDataPro(this.GiFileName1);
				string[] n = text.Split(new char[]
				{
					'\r'
				});
				datastr = Class2.GetOneChStringPro(n, i);
			}
			catch
			{
				datastr = "";
			}
			this.DisCurrCh_XPro(datastr, i, this.ComboBoxl_Arr, this.TextBoxl_Arr, this.CheckBox_Arr);
		}

		// Token: 0x0600052F RID: 1327 RVA: 0x0008FEF8 File Offset: 0x0008E0F8
		private void VFO_CH_Load(object sender, EventArgs e)
		{
			base.Icon = new Icon(Class1.MainFilePath + "logo.ico");
			this.SetContrlAs_arrPro();
			this.load_GroupBox1Pro();
			this.GiCurChNum = this.tabControl1.SelectedIndex;
			this.LoadCurChDataDisPro();
		}

		// Token: 0x06000530 RID: 1328 RVA: 0x0008FF48 File Offset: 0x0008E148
		private string ChgChStringXPro(ComboBox[] ComboBoxl_Arr_X, TextBox[] TextBoxl_Arr_X, CheckBox[] CheckBox_Arr_X)
		{
			string text = Class1.ReadFileDataPro(this.GiFileName1);
			string[] array = text.Split(new char[]
			{
				'\r'
			});
			string[] array2 = new string[]
			{
				Class2.ChgRxFreToDataPro(TextBoxl_Arr_X[0].Text),
				null,
				null,
				null,
				null,
				null,
				null,
				null,
				null,
				null,
				Class2.ChgRxFreToDataPro(TextBoxl_Arr_X[1].Text)
			};
			if (ComboBoxl_Arr_X[10].SelectedIndex == 0)
			{
				array2[1] = array2[0];
				array2[10] = array2[10] + "0000";
			}
			else if (ComboBoxl_Arr_X[10].SelectedIndex == 1)
			{
				string value = Class2.StringChgPro(array2[0], 4);
				int num = Convert.ToInt32(value, 16);
				value = Class2.StringChgPro(array2[10], 4);
				int num2 = Convert.ToInt32(value, 16);
				num -= num2;
				array2[1] = ((double)num / 100000.0).ToString();
				array2[1] = Class2.ChgRxFreToDataPro(array2[1]);
				array2[10] = array2[10] + "0000";
			}
			else if (ComboBoxl_Arr_X[10].SelectedIndex == 2)
			{
				string value = Class2.StringChgPro(array2[0], 4);
				int num = Convert.ToInt32(value, 16);
				value = Class2.StringChgPro(array2[10], 4);
				int num2 = Convert.ToInt32(value, 16);
				num += num2;
				array2[1] = ((double)num / 100000.0).ToString();
				array2[1] = Class2.ChgRxFreToDataPro(array2[1]);
				array2[10] = array2[10] + "0000";
			}
			array2[2] = ComboBoxl_Arr_X[0].Text;
			array2[3] = ComboBoxl_Arr_X[1].Text;
			int num3 = 0;
			int num4 = 0;
			int num5 = 0;
			int num6 = 0;
			if (CheckBox_Arr_X[4].Checked)
			{
				num4 = 1;
			}
			string a = array2[2].Substring(array2[2].Length - 1, 1);
			if (a == "I" || a == "i")
			{
				num5 = 1;
			}
			a = array2[3].Substring(array2[3].Length - 1, 1);
			if (a == "I" || a == "i")
			{
				num6 = 1;
			}
			num4 <<= 4;
			num3 |= num4;
			num5 <<= 6;
			num3 |= num5;
			num6 <<= 7;
			num3 |= num6;
			string text2 = Class1.DataToHexStr((long)num3);
			array2[2] = Class2.ChgSubToDataPro(array2[2]);
			array2[3] = Class2.ChgSubToDataPro(array2[3]);
			string text3 = array2[3].Substring(2, 2);
			int num7 = Convert.ToInt32(text3, 16);
			int num8 = ComboBoxl_Arr_X[11].SelectedIndex;
			num8 <<= 4;
			num7 &= 15;
			num7 |= num8;
			text3 = Class1.DataToHexStr((long)num7);
			int num9 = 0;
			if (CheckBox_Arr_X[1].Checked)
			{
				num9 = 1;
			}
			int num10 = 0;
			if (CheckBox_Arr_X[0].Checked)
			{
				num10 = 1;
			}
			int num11 = ComboBoxl_Arr_X[8].SelectedIndex;
			int num12 = ComboBoxl_Arr_X[3].SelectedIndex;
			int num13 = ComboBoxl_Arr_X[2].SelectedIndex;
			int num14 = num9;
			num10 <<= 1;
			num14 |= num10;
			num11 <<= 2;
			num14 |= num11;
			num12 <<= 4;
			num14 |= num12;
			num13 <<= 6;
			num14 |= num13;
			string text4 = Class1.DataToHexStr((long)num14);
			int num15 = 0;
			if (CheckBox_Arr_X[3].Checked)
			{
				num15 = 1;
			}
			int num16 = 0;
			if (CheckBox_Arr_X[2].Checked)
			{
				num16 = 1;
			}
			int num17 = 0;
			int num18 = ComboBoxl_Arr_X[4].SelectedIndex;
			int num19 = ComboBoxl_Arr_X[5].SelectedIndex;
			int num20 = num15;
			num16 <<= 1;
			num20 |= num16;
			num17 <<= 2;
			num20 |= num17;
			num18 <<= 3;
			num20 |= num18;
			num19 <<= 5;
			num20 |= num19;
			string text5 = Class1.DataToHexStr((long)num20);
			int selectedIndex = ComboBoxl_Arr_X[9].SelectedIndex;
			int num21 = ComboBoxl_Arr_X[6].SelectedIndex;
			int num22 = ComboBoxl_Arr_X[7].SelectedIndex;
			int num23 = selectedIndex;
			num21 <<= 4;
			num23 |= num21;
			num22 <<= 6;
			num23 |= num22;
			string text6 = Class1.DataToHexStr((long)num23);
			array2[0] = string.Concat(new string[]
			{
				array2[0],
				array2[1],
				array2[2].Substring(0, 2),
				text3.Substring(0, 1),
				array2[2].Substring(3, 1),
				array2[3].Substring(0, 2),
				text2.Substring(0, 1),
				array2[3].Substring(3, 1),
				text4,
				text5,
				text6,
				array2[10]
			});
			return Class1.Chga_z_ToA_Z(array2[0]);
		}

		// Token: 0x06000531 RID: 1329 RVA: 0x00090438 File Offset: 0x0008E638
		private void ChanelDataSavePro()
		{
			if (this.GDataChgen != 0)
			{
				int i = this.GiCurChNum + 204;
				string currStr = this.ChgChStringXPro(this.ComboBoxl_Arr, this.TextBoxl_Arr, this.CheckBox_Arr);
				Class1.SavOneChgDatPro(currStr, i, this.GiFileName1);
				this.GDataChgen = 0;
			}
		}

		// Token: 0x06000532 RID: 1330 RVA: 0x00090490 File Offset: 0x0008E690
		private void tabControl1_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.GDataChgen = 1;
			this.ChanelDataSavePro();
			this.GiCurChNum = this.tabControl1.SelectedIndex;
			int num = this.GiCurChNum % 3;
			if (Class1.FreBandData[num, 0] == 0)
			{
				this.groupBox1.Enabled = false;
			}
			else
			{
				this.groupBox1.Enabled = true;
			}
			this.LoadCurChDataDisPro();
			this.GDataChgen = 0;
		}

		// Token: 0x06000533 RID: 1331 RVA: 0x00090506 File Offset: 0x0008E706
		private void button10_Click(object sender, EventArgs e)
		{
			this.GDataChgen = 1;
			this.ChanelDataSavePro();
			base.Close();
		}

		// Token: 0x06000534 RID: 1332 RVA: 0x0009051E File Offset: 0x0008E71E
		private void button9_Click(object sender, EventArgs e)
		{
			base.Close();
		}

		// Token: 0x06000535 RID: 1333 RVA: 0x00090528 File Offset: 0x0008E728
		private void textBoxX_Enter(object sender, EventArgs e, TextBox[] TextBoxl_Arr_X, int FreBand)
		{
			this.GiRxFreTemp = TextBoxl_Arr_X[0].Text;
			if (this.GiRxFreTemp == "")
			{
				if (FreBand == 0 || FreBand == 2)
				{
					this.GiRxFreTemp = "136.02500";
				}
				else if (FreBand == 1 || FreBand == 3)
				{
					this.GiRxFreTemp = "435.02500";
				}
			}
		}

		// Token: 0x06000536 RID: 1334 RVA: 0x0009059C File Offset: 0x0008E79C
		private void textBox1_Enter(object sender, EventArgs e)
		{
			this.textBoxX_Enter(sender, e, this.TextBoxl_Arr, 0);
		}

		// Token: 0x06000537 RID: 1335 RVA: 0x000905B0 File Offset: 0x0008E7B0
		private void textBoxX_KeyPress(object sender, KeyPressEventArgs e, TextBox[] TextBoxl_Arr_X, Button[] Button_Arr_X, int FreBand)
		{
			int[] array = new int[3];
			int[] array2 = new int[3];
			int[] array3 = new int[3];
			int[] array4 = new int[3];
			bool handled = Class1.KeyUseFul0_9ChkPro(e.KeyChar);
			e.Handled = handled;
			if (e.KeyChar == '\r')
			{
				string text = TextBoxl_Arr_X[0].Text;
				text = Class2.DataUseFulFreChk(text, 0);
				if (text == "BandOver")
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
					if (FreBand == 0 || 2 == FreBand)
					{
						string text2 = string.Concat(new object[]
						{
							this.MessBoxName[Class1.English_En, 0],
							array[0],
							"M,",
							array2[0],
							"M]"
						});
					}
					else if (1 == FreBand || 3 == FreBand)
					{
						string text2 = string.Concat(new object[]
						{
							this.MessBoxName[Class1.English_En, 0],
							array[2],
							"M,",
							array2[2],
							"M]"
						});
					}
					TextBoxl_Arr_X[0].Text = this.GiRxFreTemp;
					TextBoxl_Arr_X[0].Focus();
				}
				else
				{
					Button_Arr_X[0].Focus();
				}
			}
		}

		// Token: 0x06000538 RID: 1336 RVA: 0x00090830 File Offset: 0x0008EA30
		private void textBoxX_Leave(object sender, EventArgs e, TextBox[] TextBoxl_Arr_X, int FreBand)
		{
			string text = TextBoxl_Arr_X[0].Text;
			int[] array = new int[3];
			int[] array2 = new int[3];
			int[] array3 = new int[3];
			int[] array4 = new int[3];
			text = Class2.DataUseFulFreChk5(text, 0, FreBand);
			if (text == "BandOver")
			{
				array[0] = Class1.FreBandData[FreBand, 0] / 100000;
				array2[0] = Class1.FreBandData[FreBand, 1] / 100000;
				array3[0] = Class1.FreBandData[FreBand, 2] / 100000;
				array4[0] = Class1.FreBandData[FreBand, 3] / 100000;
				MessageBox.Show(string.Concat(new object[]
				{
					"当前频率超出范围，请重新输入！[",
					array[0],
					"M,",
					array2[0],
					"M]"
				}), Class1.RadioName);
				TextBoxl_Arr_X[0].Text = this.GiRxFreTemp;
				TextBoxl_Arr_X[0].Focus();
			}
			else
			{
				text = text.Replace(",", ".");
				TextBoxl_Arr_X[0].Text = text;
				if (text == "")
				{
					text = this.GiRxFreTemp;
					TextBoxl_Arr_X[0].Text = text;
				}
			}
		}

		// Token: 0x06000539 RID: 1337 RVA: 0x00090990 File Offset: 0x0008EB90
		private void textBox1_Leave(object sender, EventArgs e)
		{
			int freBand = this.GiCurChNum % 3;
			this.textBoxX_Leave(sender, e, this.TextBoxl_Arr, freBand);
		}

		// Token: 0x0600053A RID: 1338 RVA: 0x000909B8 File Offset: 0x0008EBB8
		private void comboBox11_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (this.comboBox11.SelectedIndex >= 1)
			{
				this.textBox2.Enabled = true;
			}
			else
			{
				this.textBox2.Enabled = false;
			}
		}

		// Token: 0x0600053D RID: 1341 RVA: 0x00092478 File Offset: 0x00090678
		// Note: this type is marked as 'beforefieldinit'.
		static VFO_CH()
		{
			string[,] array = new string[2, 13];
			array[0, 0] = "接收频率";
			array[0, 1] = "接收亚音";
			array[0, 2] = "发射亚音";
			array[0, 3] = "扰    频";
			array[0, 4] = " 功率";
			array[0, 5] = "遇忙禁发";
			array[0, 6] = "步进";
			array[0, 7] = " 带宽";
			array[0, 8] = "可选信令";
			array[0, 9] = "DTMF PTTID";
			array[0, 10] = "5TONE PTTID";
			array[0, 11] = "  差频方向";
			array[0, 12] = "差频频率(MHZ)";
			array[1, 0] = "  Rx Fre";
			array[1, 1] = "  Decode";
			array[1, 2] = "  Encode";
			array[1, 3] = "Scramble";
			array[1, 4] = "Power";
			array[1, 5] = "  B_Lock";
			array[1, 6] = "Step";
			array[1, 7] = "Wide";
			array[1, 8] = " Signal";
			array[1, 9] = "DTMF PTTID";
			array[1, 10] = "5TONE PTTID";
			array[1, 11] = "Offset Dir";
			array[1, 12] = "  Offset Freq";
			VFO_CH.lableArrName = array;
			array = new string[2, 3];
			array[0, 0] = "信道信息";
			array[0, 1] = "模拟";
			array[0, 2] = "数字";
			array[1, 0] = "Chanel Inf";
			array[1, 1] = "Analog";
			array[1, 2] = "Digital";
			VFO_CH.GroupBox_EngCh = array;
			array = new string[2, 5];
			array[0, 0] = "倒频";
			array[0, 1] = "发射禁止";
			array[0, 2] = "脱网   ";
			array[0, 3] = "发射GPS信息    ";
			array[0, 4] = "接收GPS信息    ";
			array[1, 0] = "Rev ";
			array[1, 1] = "Tx Inh  ";
			array[1, 2] = "Talk Off";
			array[1, 3] = "TX GPS";
			array[1, 4] = "RX GPS";
			VFO_CH.ChekcBox_EngCh = array;
			array = new string[2, 2];
			array[0, 0] = "确定";
			array[0, 1] = "取消";
			array[1, 0] = "Enter";
			array[1, 1] = "Cancel";
			VFO_CH.Button_EngCh = array;
		}

		// Token: 0x04000905 RID: 2309
		private Label[] Label_Arr;

		// Token: 0x04000906 RID: 2310
		private ComboBox[] ComboBoxl_Arr;

		// Token: 0x04000907 RID: 2311
		private TextBox[] TextBoxl_Arr;

		// Token: 0x04000908 RID: 2312
		private CheckBox[] CheckBox_Arr;

		// Token: 0x04000909 RID: 2313
		private Button[] Button_Arr;

		// Token: 0x0400090A RID: 2314
		private GroupBox[] GroupBox_Arr_P1;

		// Token: 0x0400090B RID: 2315
		private Label[] Label_Arr_P1;

		// Token: 0x0400090C RID: 2316
		private ComboBox[] ComboBoxl_Arr_P1;

		// Token: 0x0400090D RID: 2317
		private TextBox[] TextBoxl_Arr_P1;

		// Token: 0x0400090E RID: 2318
		private CheckBox[] CheckBox_Arr_P1;

		// Token: 0x0400090F RID: 2319
		private Button[] Button_Arr_P1;

		// Token: 0x04000910 RID: 2320
		private Label[] Label_Arr_P2;

		// Token: 0x04000911 RID: 2321
		private ComboBox[] ComboBoxl_Arr_P2;

		// Token: 0x04000912 RID: 2322
		private TextBox[] TextBoxl_Arr_P2;

		// Token: 0x04000913 RID: 2323
		private CheckBox[] CheckBox_Arr_P2;

		// Token: 0x04000914 RID: 2324
		private Button[] Button_Arr_P2;

		// Token: 0x04000915 RID: 2325
		private GroupBox[] GroupBox_Arr_P2;

		// Token: 0x04000916 RID: 2326
		private Label[] Label_Arr_P3;

		// Token: 0x04000917 RID: 2327
		private ComboBox[] ComboBoxl_Arr_P3;

		// Token: 0x04000918 RID: 2328
		private TextBox[] TextBoxl_Arr_P3;

		// Token: 0x04000919 RID: 2329
		private CheckBox[] CheckBox_Arr_P3;

		// Token: 0x0400091A RID: 2330
		private Button[] Button_Arr_P3;

		// Token: 0x0400091B RID: 2331
		private GroupBox[] GroupBox_Arr_P3;

		// Token: 0x0400091C RID: 2332
		private Label[] Label_Arr_P4;

		// Token: 0x0400091D RID: 2333
		private ComboBox[] ComboBoxl_Arr_P4;

		// Token: 0x0400091E RID: 2334
		private TextBox[] TextBoxl_Arr_P4;

		// Token: 0x0400091F RID: 2335
		private CheckBox[] CheckBox_Arr_P4;

		// Token: 0x04000920 RID: 2336
		private Button[] Button_Arr_P4;

		// Token: 0x04000921 RID: 2337
		private GroupBox[] GroupBox_Arr_P4;

		// Token: 0x04000922 RID: 2338
		private Label[] Label_Arr_P5;

		// Token: 0x04000923 RID: 2339
		private ComboBox[] ComboBoxl_Arr_P5;

		// Token: 0x04000924 RID: 2340
		private TextBox[] TextBoxl_Arr_P5;

		// Token: 0x04000925 RID: 2341
		private CheckBox[] CheckBox_Arr_P5;

		// Token: 0x04000926 RID: 2342
		private Button[] Button_Arr_P5;

		// Token: 0x04000927 RID: 2343
		private GroupBox[] GroupBox_Arr_P5;

		// Token: 0x04000928 RID: 2344
		private Label[] Label_Arr_P6;

		// Token: 0x04000929 RID: 2345
		private ComboBox[] ComboBoxl_Arr_P6;

		// Token: 0x0400092A RID: 2346
		private TextBox[] TextBoxl_Arr_P6;

		// Token: 0x0400092B RID: 2347
		private CheckBox[] CheckBox_Arr_P6;

		// Token: 0x0400092C RID: 2348
		private Button[] Button_Arr_P6;

		// Token: 0x0400092D RID: 2349
		private GroupBox[] GroupBox_Arr_P6;

		// Token: 0x0400092E RID: 2350
		public string GiFileName1 = "8890D_TempFile.icf";

		// Token: 0x0400092F RID: 2351
		private string GiRxFreTemp;

		// Token: 0x04000930 RID: 2352
		private string GiShiftFreTemp;

		// Token: 0x04000931 RID: 2353
		private int GiCurChNum = 0;

		// Token: 0x04000932 RID: 2354
		private int GDataChgen = 0;

		// Token: 0x04000933 RID: 2355
		public static string[,] lableArrName;

		// Token: 0x04000934 RID: 2356
		public static string[,] GroupBox_EngCh;

		// Token: 0x04000935 RID: 2357
		public static string[,] ChekcBox_EngCh;

		// Token: 0x04000936 RID: 2358
		public static string[,] Button_EngCh;

		// Token: 0x04000937 RID: 2359
		private string[,] MessBoxName;
	}
}
