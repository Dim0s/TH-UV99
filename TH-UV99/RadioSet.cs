using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace _8890DTest
{
	// Token: 0x0200001F RID: 31
	public partial class RadioSet : Form
	{
		// Token: 0x060003FB RID: 1019 RVA: 0x00077F24 File Offset: 0x00076124
		public RadioSet()
		{
			string[,] array = new string[2, 10];
			array[0, 0] = "0";
			array[0, 1] = "1";
			array[0, 2] = "2";
			array[0, 3] = "3";
			array[0, 4] = "4";
			array[0, 5] = "5";
			array[0, 6] = "6";
			array[0, 7] = "7";
			array[0, 8] = "8";
			array[0, 9] = "9";
			array[1, 0] = "0";
			array[1, 1] = "1";
			array[1, 2] = "2";
			array[1, 3] = "3";
			array[1, 4] = "4";
			array[1, 5] = "5";
			array[1, 6] = "6";
			array[1, 7] = "7";
			array[1, 8] = "8";
			array[1, 9] = "9";
			this.SqlLev_EngCh = array;
			array = new string[2, 4];
            array[0, 0] = "частота";
			array[0, 1] = "120";
			array[0, 2] = "180";
			array[0, 3] = "240";
			array[1, 0] = "Fre";
			array[1, 1] = "120";
			array[1, 2] = "180";
			array[1, 3] = "240";
			this.EndTail_EngCh = array;
			array = new string[2, 2];
            array[0, 0] = "закрытие";
            array[0, 1] = "Включать";
			array[1, 0] = "OFF";
			array[1, 1] = "ON";
			this.OnOFF_EngCh = array;
			array = new string[2, 3];
            array[0, 0] = "время";
            array[0, 1] = "несущая";
            array[0, 2] = "стоп";
			array[1, 0] = "To";
			array[1, 1] = "Co";
			array[1, 2] = "Stop";
			this.ScanKind_EngCh = array;
			array = new string[2, 4];
			array[0, 0] = "2S";
			array[0, 1] = "5S";
			array[0, 2] = "10S";
			array[0, 3] = "15S";
			array[1, 0] = "2S";
			array[1, 1] = "5S";
			array[1, 2] = "10S";
			array[1, 3] = "15S";
			this.ScanResumTm_EngCh = array;
			array = new string[2, 9];
            array[0, 0] = "закрытие";
			array[0, 1] = "30S";
			array[0, 2] = "60S";
			array[0, 3] = "90S";
			array[0, 4] = "120S";
			array[0, 5] = "150S";
			array[0, 6] = "180S";
			array[0, 7] = "210S";
			array[0, 8] = "240S";
			array[1, 0] = "OFF";
			array[1, 1] = "30S";
			array[1, 2] = "60S";
			array[1, 3] = "90S";
			array[1, 4] = "120S";
			array[1, 5] = "150S";
			array[1, 6] = "180S";
			array[1, 7] = "210S";
			array[1, 8] = "240S";
			this.TotTime_EngCh = array;
			array = new string[2, 3];
            array[0, 0] = "закрытие";
            array[0, 1] = "китайский";
            array[0, 2] = "Английский";
			array[1, 0] = "OFF";
			array[1, 1] = "CHINESE";
			array[1, 2] = "ENGLISH";
			this.Voice_EngCh = array;
			array = new string[2, 2];
            array[0, 0] = "закрытие";
            array[0, 1] = "Заканчивать";
			array[1, 0] = "OFF";
			array[1, 1] = "END";
			this.PttKind_EngCh = array;
			array = new string[2, 7];
			array[0, 0] = "1";
			array[0, 1] = "2";
			array[0, 2] = "3";
			array[0, 3] = "4";
			array[0, 4] = "5";
			array[0, 5] = "6";
			array[0, 6] = "7";
			array[1, 0] = "1";
			array[1, 1] = "2";
			array[1, 2] = "3";
			array[1, 3] = "4";
			array[1, 4] = "5";
			array[1, 5] = "6";
			array[1, 6] = "7";
			this.VOXLev_EngCh = array;
			array = new string[2, 10];
			array[0, 0] = "0.5S";
			array[0, 1] = "1.0S";
			array[0, 2] = "1.5S";
			array[0, 3] = "2.0S";
			array[0, 4] = "2.5S";
			array[0, 5] = "3.0S";
			array[0, 6] = "3.5S";
			array[0, 7] = "4.0S";
			array[0, 8] = "4.5S";
			array[0, 9] = "5.0S";
			array[1, 0] = "0.5S";
			array[1, 1] = "1.0S";
			array[1, 2] = "1.5S";
			array[1, 3] = "2.0S";
			array[1, 4] = "2.5S";
			array[1, 5] = "3.0S";
			array[1, 6] = "3.5S";
			array[1, 7] = "4.0S";
			array[1, 8] = "4.5S";
			array[1, 9] = "5.0S";
			this.VOXDlyTm_EngCh = array;
			array = new string[2, 4];
            array[0, 0] = "закрытие";
			array[0, 1] = "1:1";
			array[0, 2] = "1:2";
			array[0, 3] = "1:4";
			array[1, 0] = "OFF";
			array[1, 1] = "1:1";
			array[1, 2] = "1:2";
			array[1, 3] = "1:4";
			this.PowSave_EngCh = array;
			
			this.InitializeComponent();
			base.StartPosition = FormStartPosition.CenterScreen;
		}

		// Token: 0x060003FC RID: 1020 RVA: 0x000785F2 File Offset: 0x000767F2
		private void TextBoxResPro(TextBox Textbo, int length, string name)
		{
			Textbo.Text = name;
			Textbo.MaxLength = length;
			Textbo.TextAlign = HorizontalAlignment.Center;
			Textbo.Visible = true;
		}

		// Token: 0x060003FD RID: 1021 RVA: 0x00078615 File Offset: 0x00076815
		private void ComBoxResPro(ComboBox ComboBo, int Index)
		{
			ComboBo.SelectedIndex = Index;
			ComboBo.DropDownStyle = ComboBoxStyle.DropDownList;
			ComboBo.Visible = true;
		}

		// Token: 0x060003FE RID: 1022 RVA: 0x00078630 File Offset: 0x00076830
		private void load_CmbBoxNPro(ComboBox cmbHelp, string[] StrArr, int Number)
		{
			for (int i = 0; i <= Number; i++)
			{
				cmbHelp.Items.Add(StrArr[i]);
			}
			this.ComBoxResPro(cmbHelp, 0);
		}

		// Token: 0x060003FF RID: 1023 RVA: 0x0007866C File Offset: 0x0007686C
		private void load_CmbBoxNumPro(ComboBox cmbHelp)
		{
			for (int i = 0; i <= 15; i++)
			{
				cmbHelp.Items.Add(i);
			}
			this.ComBoxResPro(cmbHelp, 10);
		}

		// Token: 0x06000400 RID: 1024 RVA: 0x000786AC File Offset: 0x000768AC
		private void load_CmbBoxNumPro1(ComboBox cmbHelp, int BegNum, int MaxLine)
		{
			for (int i = BegNum; i <= MaxLine; i++)
			{
				cmbHelp.Items.Add(i);
			}
			this.ComBoxResPro(cmbHelp, 0);
		}

		// Token: 0x06000401 RID: 1025 RVA: 0x000786EC File Offset: 0x000768EC
		private void load_GroBox1_comboBoxPro()
		{
			this.TextBoxResPro(this.textBox2, 6, "");
			this.textBox2.Visible = false;
			this.label16.Visible = false;
			公共控件操作.load_CmbBoxNProEng_Ch1(this.comboBox1, Class1.ShowName_EngCh, Class1.ShowName_EngCh.GetLength(1) - 1);
			公共控件操作.load_CmbBoxNProEng_Ch1(this.comboBox2, Class1.SubMainDis_EngCh, Class1.SubMainDis_EngCh.GetLength(1) - 1);
			公共控件操作.load_CmbBoxNProEng_Ch1(this.comboBox3, Class1.SqlLevel_EngCh, Class1.SqlLevel_EngCh.GetLength(1) - 1);
			公共控件操作.load_CmbBoxNProEng_Ch1(this.comboBox4, Class1.CallKind_EngCh, Class1.CallKind_EngCh.GetLength(1) - 1);
			公共控件操作.load_CmbBoxNProEng_Ch1(this.comboBox5, Class1.AutopowOffKind_EngCh, Class1.AutopowOffKind_EngCh.GetLength(1) - 1);
			公共控件操作.load_CmbBoxNProEng_Ch1(this.comboBox6, Class1.TotKind_EngCh, Class1.TotKind_EngCh.GetLength(1) - 1);
			公共控件操作.load_CmbBoxNProEng_Ch1(this.comboBox7, Class1.BoolKind_EngCh, Class1.BoolKind_EngCh.GetLength(1) - 1);
			公共控件操作.load_CmbBoxNProEng_Ch1(this.comboBox8, Class1.LedKind_EngCh, Class1.LedKind_EngCh.GetLength(1) - 1);
			公共控件操作.load_CmbBoxNProEng_Ch1(this.comboBox25, Class1.KeylockKind_EngCh, Class1.KeylockKind_EngCh.GetLength(1) - 1);
			公共控件操作.load_CmbBoxNProEng_Ch1(this.comboBox9, Class1.LIGlLevel_EngCh, Class1.LIGlLevel_EngCh.GetLength(1) - 1);
			公共控件操作.load_CmbBoxNProEng_Ch1(this.comboBox10, Class1.ScanKind_EngCh, Class1.ScanKind_EngCh.GetLength(1) - 1);
			公共控件操作.load_CmbBoxNProEng_Ch1(this.comboBox11, Class1.ScanResumTm_EngCh, Class1.ScanResumTm_EngCh.GetLength(1) - 1);
			公共控件操作.load_CmbBoxNProEng_Ch1(this.comboBox12, Class1.EndTail_EngCh, Class1.EndTail_EngCh.GetLength(1) - 1);
			公共控件操作.load_CmbBoxNProEng_Ch1(this.comboBox13, Class1.DoubleWatch_EngCh, Class1.DoubleWatch_EngCh.GetLength(1) - 1);
			this.load_CmbBoxNPro(this.comboBox14, Class1.KeyDefine, 7);
			this.load_CmbBoxNPro(this.comboBox15, Class1.KeyDefine, 7);
			this.load_CmbBoxNPro(this.comboBox16, Class1.KeyDefine, 7);
			this.load_CmbBoxNPro(this.comboBox18, Class1.KeyDefine, 7);
			公共控件操作.load_CmbBoxNProEng_Ch1(this.comboBox20, Class1.LanguageSel_EngCh, Class1.LanguageSel_EngCh.GetLength(1) - 1);
			公共控件操作.load_CmbBoxNProEng_Ch1(this.comboBox21, Class1.PttKind_EngCh1, Class1.PttKind_EngCh1.GetLength(1) - 1);
			公共控件操作.load_CmbBoxNProEng_Ch1(this.comboBox22, Class1.Power_EngCh, Class1.Power_EngCh.GetLength(1) - 1);
			公共控件操作.load_CmbBoxNProEng_Ch1(this.comboBox24, Class1.PttTxKind_EngCh, Class1.PttTxKind_EngCh.GetLength(1) - 1);
			公共控件操作.load_CmbBoxNProEng_Ch1(this.comboBox28, Class1.BoolKind_EngCh, Class1.BoolKind_EngCh.GetLength(1) - 1);
			公共控件操作.Load_CmbBoxNumberPro(this.comboBox27, 1, 1, 6);
			公共控件操作.load_CmbBoxNProEng_Ch1(this.comboBox26, Class1.VOXDlyTm_EngCh, Class1.VOXDlyTm_EngCh.GetLength(1) - 1);
			公共控件操作.load_CmbBoxNProEng_Ch1(this.comboBox34, Class1.BuleHoldTm_EngCh, Class1.BuleHoldTm_EngCh.GetLength(1) - 1);
			this.load_CmbBoxNumPro1(this.comboBox35, 1, 5);
			this.load_CmbBoxNumPro1(this.comboBox33, 1, 5);
			公共控件操作.load_CmbBoxNProEng_Ch1(this.comboBox37, Class1.BulePttTpyeHoldTm_EngCh, Class1.BulePttTpyeHoldTm_EngCh.GetLength(1) - 1);
			公共控件操作.load_CmbBoxNProEng_Ch1(this.comboBox36, Class1.BoolKind_EngCh, Class1.BoolKind_EngCh.GetLength(1) - 1);
			if (!Class1.FactoryEn)
			{
				公共控件操作.load_CmbBoxNProEng_Ch1(this.comboBox23, Class1.LogKind_EngCh, Class1.LogKind_EngCh.GetLength(1) - 2);
				this.comboBox22.Visible = false;
				this.label25.Visible = false;
			}
			else
			{
				公共控件操作.load_CmbBoxNProEng_Ch1(this.comboBox23, Class1.LogKind_EngCh, Class1.LogKind_EngCh.GetLength(1) - 1);
				this.comboBox22.Visible = true;
				this.label25.Visible = true;
			}
			公共控件操作.load_CmbBoxNProEng_Ch1(this.comboBox19, Class1.RadioKind_EngCh, Class1.RadioKind_EngCh.GetLength(1) - 1);
			公共控件操作.load_CmbBoxNProEng_Ch1(this.comboBox29, Class1.KeyMode_EngCh, Class1.KeyMode_EngCh.GetLength(1) - 1);
			公共控件操作.load_CmbBoxNProEng_Ch1(this.comboBox30, Class1.SaveMode_EngCh, Class1.SaveMode_EngCh.GetLength(1) - 1);
			公共控件操作.load_CmbBoxNProEng_Ch1(this.comboBox31, Class1.BoolKind_EngCh, Class1.BoolKind_EngCh.GetLength(1) - 1);
			公共控件操作.load_CmbBoxNProEng_Ch1(this.comboBox32, Class1.BoolKind_EngCh, Class1.BoolKind_EngCh.GetLength(1) - 1);
			this.comboBox23.Visible = false;
			this.load_CmbBoxNumPro(this.comboBox17);
			公共控件操作.load_CmbBoxNProEng_Ch1(this.comboBox38, Class1.KeyDefine_EngCh, Class1.KeyDefine_EngCh.GetLength(1) - 1);
			公共控件操作.load_CmbBoxNProEng_Ch1(this.comboBox39, Class1.KeyDefine_EngCh, Class1.KeyDefine_EngCh.GetLength(1) - 1);
			公共控件操作.load_CmbBoxNProEng_Ch1(this.comboBox40, Class1.KeyDefine_EngCh, Class1.KeyDefine_EngCh.GetLength(1) - 1);
			公共控件操作.load_CmbBoxNProEng_Ch1(this.comboBox41, Class1.KeyDefine_EngCh, Class1.KeyDefine_EngCh.GetLength(1) - 1);
			公共控件操作.Load_CmbBoxNumberPro(this.comboBox42, 1, 1, 7);
			公共控件操作.load_CmbBoxNProEng_Ch1(this.comboBox43, Class1.RxLight_EngCh, Class1.RxLight_EngCh.GetLength(1) - 1);
		}

		// Token: 0x06000402 RID: 1026 RVA: 0x00078C28 File Offset: 0x00076E28
		private void DisSetDataPro(string Datastr)
		{
			string text = Datastr.Substring(0, 24);
			string value = Datastr.Substring(0, 2);
			string value2 = Datastr.Substring(2, 2);
			string value3 = Datastr.Substring(4, 2);
			string text2 = Datastr.Substring(8, 2);
			string text3 = Datastr.Substring(10, 2);
			string value4 = Datastr.Substring(14, 2);
			string value5 = Datastr.Substring(16, 2);
			string value6 = Datastr.Substring(18, 2);
			string value7 = Datastr.Substring(20, 2);
			string value8 = Datastr.Substring(24, 2);
			string value9 = Datastr.Substring(26, 2);
			string value10 = Datastr.Substring(28, 2);
			string value11 = Datastr.Substring(30, 2);
			string value12 = Datastr.Substring(32, 2);
			string value13 = Datastr.Substring(36, 2);
			string text4 = Datastr.Substring(38, 2);
			string value14 = Datastr.Substring(40, 2);
			string value15 = Datastr.Substring(42, 2);
			string value16 = Datastr.Substring(44, 2);
			string text5 = Datastr.Substring(52, 12);
			try
			{
				int num = Convert.ToInt32(value, 16);
				int num2 = num & 15;
				if (num2 >= 14)
				{
					num2 = 0;
				}
				this.comboBox38.SelectedIndex = num2;
				num2 = (num & 240);
				num2 >>= 4;
				if (num2 >= 14)
				{
					num2 = 0;
				}
				this.comboBox40.SelectedIndex = num2;
				num = Convert.ToInt32(value2, 16);
				num2 = (num & 15);
				if (num2 >= 14)
				{
					num2 = 0;
				}
				this.comboBox39.SelectedIndex = num2;
				num2 = (num & 240);
				num2 >>= 4;
				if (num2 >= 14)
				{
					num2 = 0;
				}
				this.comboBox41.SelectedIndex = num2;
				num = Convert.ToInt32(value3, 16);
				num2 = (num & 15);
				if (num2 >= 3)
				{
					num2 = 0;
				}
				this.comboBox43.SelectedIndex = num2;
				num2 = (num & 4);
				num2 >>= 2;
				this.comboBox44.SelectedIndex = num2;
				int num3 = Convert.ToInt32(value4, 16);
				num2 = (num3 & 15);
				this.comboBox34.SelectedIndex = num2;
				int num4 = Convert.ToInt32(value5, 16);
				num2 = (num4 & 15);
				if (num2 > 4)
				{
					num2 = 4;
				}
				this.comboBox35.SelectedIndex = num2;
				num2 = (num4 & 240);
				num2 >>= 4;
				if (num2 > 4)
				{
					num2 = 4;
				}
				this.comboBox33.SelectedIndex = num2;
				num3 = Convert.ToInt32(value6, 16);
				num2 = (num3 & 1);
				if (num2 != 0)
				{
					this.checkBox8.Checked = true;
				}
				else
				{
					this.checkBox8.Checked = false;
				}
				num2 = (num3 & 6);
				num2 >>= 1;
				if (num2 > 3)
				{
					num2 = 0;
				}
				this.comboBox37.SelectedIndex = num2;
				num2 = (num3 & 32);
				num2 >>= 5;
				this.comboBox36.SelectedIndex = num2;
				int num5 = Convert.ToInt32(value7, 16);
				num2 = (num5 & 7);
				this.comboBox42.SelectedIndex = num2;
				int num6 = Convert.ToInt32(value8, 16);
				num2 = (num6 & 31);
				if (num2 > 20)
				{
					num2 = 20;
				}
				this.comboBox3.SelectedIndex = num2;
				num2 = (num6 & 224);
				num2 >>= 5;
				this.comboBox2.SelectedIndex = num2;
				num6 = Convert.ToInt32(value9, 16);
				num2 = (num6 & 1);
				this.comboBox24.SelectedIndex = num2;
				num2 = (num6 & 24);
				num2 >>= 3;
				if (num2 > 3)
				{
					num2 = 1;
				}
				this.comboBox19.SelectedIndex = num2;
				num2 = (num6 & 96);
				num2 >>= 5;
				this.comboBox4.SelectedIndex = num2;
				num2 = (num6 & 128);
				if (num2 != 0)
				{
					this.comboBox7.SelectedIndex = 1;
				}
				else
				{
					this.comboBox7.SelectedIndex = 0;
				}
				num6 = Convert.ToInt32(value10, 16);
				num2 = (num6 & 31);
				this.comboBox6.SelectedIndex = num2;
				num2 = (num6 & 224);
				num2 >>= 5;
				this.comboBox5.SelectedIndex = num2;
				num6 = Convert.ToInt32(value11, 16);
				num2 = (num6 & 1);
				if (num2 != 0)
				{
					this.checkBox4.Checked = true;
				}
				else
				{
					this.checkBox4.Checked = false;
				}
				num2 = (num6 & 2);
				if (num2 != 0)
				{
					this.checkBox3.Checked = true;
				}
				else
				{
					this.checkBox3.Checked = false;
				}
				num2 = (num6 & 12);
				num2 >>= 2;
				this.comboBox12.SelectedIndex = num2;
				num2 = (num6 & 16);
				num2 >>= 4;
				this.comboBox20.SelectedIndex = num2;
				num2 = (num6 & 32);
				num2 >>= 5;
				this.comboBox22.SelectedIndex = num2;
				num2 = (num6 & 192);
				num2 >>= 6;
				this.comboBox21.SelectedIndex = num2;
				num6 = Convert.ToInt32(value12, 16);
				num2 = (num6 & 7);
				this.comboBox8.SelectedIndex = num2;
				num2 = (num6 & 48);
				num2 >>= 4;
				this.comboBox1.SelectedIndex = num2;
				num2 = (num6 & 192);
				num2 >>= 6;
				this.comboBox10.SelectedIndex = num2;
				num6 = Convert.ToInt32(value13, 16);
				num2 = (num6 & 16);
				num2 >>= 4;
				if (!Class1.FactoryEn)
				{
					this.comboBox23.SelectedIndex = 0;
					this.GiLogData = num2;
				}
				else
				{
					this.comboBox23.SelectedIndex = num2;
				}
				num2 = (num6 & 64);
				if (num2 != 0)
				{
					this.checkBox1.Checked = true;
				}
				else
				{
					this.checkBox1.Checked = false;
				}
				num2 = (num6 & 128);
				if (num2 != 0)
				{
					this.checkBox2.Checked = true;
					this.label16.Visible = true;
					this.textBox2.Visible = true;
				}
				else
				{
					this.checkBox2.Checked = false;
					this.label16.Visible = false;
					this.textBox2.Visible = false;
				}
				num6 = Convert.ToInt32(value14, 16);
				num2 = (num6 & 15);
				this.comboBox9.SelectedIndex = num2;
				num2 = (num6 & 16);
				num2 >>= 4;
				this.comboBox13.SelectedIndex = num2;
				num2 = (num6 & 32);
				num2 >>= 5;
				this.comboBox25.SelectedIndex = num2;
				num2 = (num6 & 64);
				num2 >>= 6;
				this.comboBox31.SelectedIndex = num2;
				num2 = (num6 & 128);
				num2 >>= 7;
				this.comboBox32.SelectedIndex = num2;
				num6 = Convert.ToInt32(value15, 16);
				num2 = (num6 & 7);
				if (num2 >= 7)
				{
					num2 = 3;
				}
				if (Class1.GbBlueEn && !Class1.FactoryEn && !Class1.GbTestModEn && !Class1.GbOwnUsedEn)
				{
					if (num2 >= 4)
					{
						num2 = 3;
					}
				}
				this.comboBox27.SelectedIndex = num2;
				num2 = (num6 & 120);
				num2 >>= 3;
				if (num2 >= 10)
				{
					num2 = 3;
				}
				this.comboBox26.SelectedIndex = num2;
				num2 = (num6 & 128);
				num2 >>= 7;
				this.comboBox28.SelectedIndex = num2;
				num6 = Convert.ToInt32(value16, 16);
				num2 = (num6 & 3);
				this.comboBox29.SelectedIndex = num2;
				num2 = (num6 & 12);
				num2 >>= 2;
				this.comboBox30.SelectedIndex = num2;
			}
			catch
			{
			}
		}

		// Token: 0x06000403 RID: 1027 RVA: 0x00079400 File Offset: 0x00077600
		private void DisOpenRadioNamePro(string Datastr)
		{
			string coding = Datastr.Substring(0, 32);
			string coding2 = Datastr.Substring(32, 32);
			this.textBox1.Text = Class1.GBKTOHanzi_ChangePro(coding);
			this.textBox3.Text = Class1.GBKTOHanzi_ChangePro(coding2);
		}

		// Token: 0x06000404 RID: 1028 RVA: 0x00079448 File Offset: 0x00077648
		private void DisRadioNamePro(string Datastr)
		{
			string coding = Datastr.Substring(0, 32);
			this.textBox4.Text = Class1.GBKTOHanzi_ChangePro(coding);
		}

		// Token: 0x06000405 RID: 1029 RVA: 0x00079474 File Offset: 0x00077674
		private void LoadCurSetDataDisPro()
		{
			string text = "";
			string text2 = "";
			string text3;
			try
			{
				text3 = Class1.ReadFileDataPro(this.GiFileName1);
				string[] array = text3.Split(new char[]
				{
					'\r'
				});
				int num = Class1.ConSetBegAddr / Class1.ConOneRowDatCt;
				text3 = array[Class1.FielBegRow + num];
				text3 = Class2.AutoAdd_n_Pro(text3);
				num = Class1.OpenRadioNameAddr / Class1.ConOneRowDatCt;
				text = array[Class1.FielBegRow + num];
				text = Class2.AutoAdd_n_Pro(text);
				num = Class1.ConRadioNameBegAdd / Class1.ConOneRowDatCt;
				text2 = array[Class1.FielBegRow + num];
				text2 = Class2.AutoAdd_n_Pro(text2);
			}
			catch
			{
				text3 = "\n1160205459572D5556202039303030251F000809050500000000000000303030303030";
			}
			if (text3 == "")
			{
				text3 = "\n1160205459542D5556202039303030251F000809050500000000000000303030303030";
			}
			text3 = text3.Substring(7, 64);
			this.DisSetDataPro(text3);
			text = text.Substring(7, 64);
			this.DisOpenRadioNamePro(text);
			text2 = text2.Substring(7, 32);
			this.DisRadioNamePro(text2);
		}

		// Token: 0x06000406 RID: 1030 RVA: 0x00079580 File Offset: 0x00077780
		private void load_WinDisplayPro()
		{
			this.LoadCurSetDataDisPro();
		}

		// Token: 0x06000407 RID: 1031 RVA: 0x0007958C File Offset: 0x0007778C
		private void SetContrlAs_arrPro()
		{
			this.Label_Arr = new Label[50];
			this.Label_Arr[0] = this.label2;
			this.Label_Arr[1] = this.label8;
			this.Label_Arr[2] = this.label21;
			this.Label_Arr[3] = this.label10;
			this.Label_Arr[4] = this.label11;
			this.Label_Arr[5] = this.label7;
			this.Label_Arr[6] = this.label13;
			this.Label_Arr[7] = this.label3;
			this.Label_Arr[8] = this.label5;
			this.Label_Arr[9] = this.label9;
			this.Label_Arr[10] = this.label12;
			this.Label_Arr[11] = this.label24;
			this.Label_Arr[12] = this.label1;
			this.Label_Arr[13] = this.label15;
			this.Label_Arr[14] = this.label22;
			this.Label_Arr[15] = this.label16;
			this.Label_Arr[16] = this.label6;
			this.Label_Arr[17] = this.label23;
			this.Label_Arr[18] = this.label25;
			this.Label_Arr[19] = this.label26;
			this.Label_Arr[20] = this.label27;
			this.Label_Arr[21] = this.label31;
			this.Label_Arr[22] = this.label32;
			this.Label_Arr[23] = this.label17;
			this.Label_Arr[24] = this.label4;
			this.Label_Arr[25] = this.label30;
			this.Label_Arr[26] = this.label29;
			this.Label_Arr[27] = this.label28;
			this.Label_Arr[28] = this.label33;
			this.Label_Arr[29] = this.label34;
			this.Label_Arr[30] = this.label35;
			this.Label_Arr[31] = this.label37;
			this.Label_Arr[32] = this.label36;
			this.Label_Arr[33] = this.label38;
			this.Label_Arr[34] = this.label39;
			this.Label_Arr[35] = this.label40;
			this.Label_Arr[36] = this.label45;
			this.Label_Arr[37] = this.label46;
			this.Label_Arr[38] = this.label47;
			this.Label_Arr[39] = this.label48;
			this.ComboBoxl_Arr = new ComboBox[19];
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
			this.ComboBoxl_Arr[13] = this.comboBox23;
			this.ComboBoxl_Arr[14] = this.comboBox24;
			this.ComboBoxl_Arr[15] = this.comboBox9;
			this.ComboBoxl_Arr[16] = this.comboBox31;
			this.CheckBox_Arr = new CheckBox[6];
			this.CheckBox_Arr[0] = this.checkBox2;
			this.CheckBox_Arr[1] = this.checkBox4;
			this.CheckBox_Arr[2] = this.checkBox1;
			this.CheckBox_Arr[3] = this.checkBox3;
			this.Button_Arr = new Button[2];
			this.Button_Arr[0] = this.button1;
			this.Button_Arr[1] = this.button2;
		}

		// Token: 0x06000408 RID: 1032 RVA: 0x00079968 File Offset: 0x00077B68
		private void load_GroBox1_ButtonPro()
		{
			for (int i = 0; i <= 1; i++)
			{
				this.Button_Arr[i].Text = RadioSet.Button_EngCh[Class1.English_En, i];
			}
		}

		// Token: 0x06000409 RID: 1033 RVA: 0x000799AC File Offset: 0x00077BAC
		private void load_GroBox1_LabelPro()
		{
			for (int i = 0; i < RadioSet.lableArrName.GetLength(1) - 1; i++)
			{
				this.Label_Arr[i].Text = RadioSet.lableArrName[Class1.English_En, i];
				if (i >= 19)
				{
					this.Label_Arr[i].Text = RadioSet.lableArrName[Class1.English_En, i + 1];
				}
			}
		}

		// Token: 0x0600040A RID: 1034 RVA: 0x00079A20 File Offset: 0x00077C20
		private void load_Bluetooth_comboBoxPro()
		{
			this.groupBox4.Visible = Class1.GbBlueEn;
			this.comboBox27.Items.Clear();
			this.comboBox38.Items.Clear();
			this.comboBox39.Items.Clear();
			this.comboBox40.Items.Clear();
			this.comboBox41.Items.Clear();
			if (Class1.GbBlueEn && !Class1.FactoryEn && !Class1.GbTestModEn && !Class1.GbOwnUsedEn)
			{
				this.label28.Visible = false;
				this.comboBox26.Visible = false;
				公共控件操作.Load_CmbBoxNumberPro(this.comboBox27, 1, 1, 3);
				公共控件操作.load_CmbBoxNProEng_Ch1(this.comboBox38, Class1.KeyDefineBlueTooth_EngCh, Class1.KeyDefineBlueTooth_EngCh.GetLength(1) - 1);
				公共控件操作.load_CmbBoxNProEng_Ch1(this.comboBox39, Class1.KeyDefineBlueTooth_EngCh, Class1.KeyDefineBlueTooth_EngCh.GetLength(1) - 1);
				公共控件操作.load_CmbBoxNProEng_Ch1(this.comboBox40, Class1.KeyDefineBlueTooth_EngCh, Class1.KeyDefineBlueTooth_EngCh.GetLength(1) - 1);
				公共控件操作.load_CmbBoxNProEng_Ch1(this.comboBox41, Class1.KeyDefineBlueTooth_EngCh, Class1.KeyDefineBlueTooth_EngCh.GetLength(1) - 1);
			}
			else
			{
				公共控件操作.Load_CmbBoxNumberPro(this.comboBox27, 1, 1, 6);
				this.label28.Visible = true;
				this.comboBox26.Visible = true;
				公共控件操作.load_CmbBoxNProEng_Ch1(this.comboBox38, Class1.KeyDefine_EngCh, Class1.KeyDefine_EngCh.GetLength(1) - 1);
				公共控件操作.load_CmbBoxNProEng_Ch1(this.comboBox39, Class1.KeyDefine_EngCh, Class1.KeyDefine_EngCh.GetLength(1) - 1);
				公共控件操作.load_CmbBoxNProEng_Ch1(this.comboBox40, Class1.KeyDefine_EngCh, Class1.KeyDefine_EngCh.GetLength(1) - 1);
				公共控件操作.load_CmbBoxNProEng_Ch1(this.comboBox41, Class1.KeyDefine_EngCh, Class1.KeyDefine_EngCh.GetLength(1) - 1);
			}
		}

		// Token: 0x0600040B RID: 1035 RVA: 0x00079C04 File Offset: 0x00077E04
		private void load_GroBo1_CheckBoxPro()
		{
			for (int i = 0; i <= 3; i++)
			{
				this.CheckBox_Arr[i].Text = RadioSet.ChekcBox_EngCh[Class1.English_En, i];
			}
		}

		// Token: 0x0600040C RID: 1036 RVA: 0x00079C48 File Offset: 0x00077E48
		private void RadioSet_Load(object sender, EventArgs e)
		{
			base.Icon = new Icon(Class1.MainFilePath + "logo.ico");
			this.SetContrlAs_arrPro();
			this.load_GroBox1_ButtonPro();
			this.load_GroBox1_LabelPro();
			this.load_GroBox1_comboBoxPro();
			this.load_Bluetooth_comboBoxPro();
			this.load_GroBo1_CheckBoxPro();
			if (1 == Class1.English_En)
			{
				this.label25.Visible = false;
				this.comboBox22.Visible = false;
			}
			else
			{
				this.label25.Visible = true;
				this.comboBox22.Visible = true;
			}
			this.groupBox1.Text = RadioSet.Group_EngCh[Class1.English_En, 0];
			this.groupBox2.Text = RadioSet.Group_EngCh[Class1.English_En, 1];
			this.load_WinDisplayPro();
			this.label5.Visible = false;
			this.comboBox4.Visible = false;
			if (!Class1.FactoryEn)
			{
				this.label23.Enabled = false;
				this.comboBox20.Enabled = false;
			}
			this.label33.Visible = Class1.GbRadioVisable;
			this.comboBox31.Visible = Class1.GbRadioVisable;
			this.comboBox42.Visible = Class1.GbMicLevEn;
			this.label45.Visible = Class1.GbMicLevEn;
			this.groupBox5.Visible = Class1.GbKeyFunEn;
		}

		// Token: 0x0600040D RID: 1037 RVA: 0x00079DBC File Offset: 0x00077FBC
		private string GetSetDataStringPro()
		{
			string text = Class1.ReadFileDataPro(this.GiFileName1);
			string[] array = text.Split(new char[]
			{
				'\r'
			});
			int i = Class1.ConSetBegAddr / Class1.ConOneRowDatCt;
			text = array[Class1.FielBegRow + i];
			text = Class2.AutoAdd_n_Pro(text);
			text = text.Substring(7, 64);
			string[] array2 = new string[14];
			array2[0] = Class2.ChgStringToAcsPro(this.textBox1.Text, 12);
			int num = this.comboBox38.SelectedIndex;
			int num2 = this.comboBox40.SelectedIndex;
			int num3 = num;
			num2 <<= 4;
			num3 |= num2;
			string text2 = Class1.DataToHexStr((long)num3);
			num = this.comboBox39.SelectedIndex;
			num2 = this.comboBox41.SelectedIndex;
			num3 = num;
			num2 <<= 4;
			num3 |= num2;
			string text3 = Class1.DataToHexStr((long)num3);
			num = this.comboBox43.SelectedIndex;
			int num4 = this.comboBox44.SelectedIndex;
			num3 = num;
			num4 <<= 2;
			num3 |= num4;
			string text4 = Class1.DataToHexStr((long)num3);
			num3 = this.comboBox34.SelectedIndex;
			string text5 = Class1.DataToHexStr((long)num3);
			num = this.comboBox35.SelectedIndex;
			num2 = this.comboBox33.SelectedIndex;
			num3 = num;
			num2 <<= 4;
			num3 |= num2;
			string text6 = Class1.DataToHexStr((long)num3);
			num = 0;
			if (this.checkBox8.Checked)
			{
				num = 1;
			}
			num3 = num;
			int num5 = this.comboBox37.SelectedIndex;
			num5 <<= 1;
			num3 |= num5;
			num5 = this.comboBox36.SelectedIndex;
			num5 <<= 5;
			num3 |= num5;
			string text7 = Class1.DataToHexStr((long)num3);
			num3 = this.comboBox42.SelectedIndex;
			string text8 = Class1.DataToHexStr((long)num3);
			num = this.comboBox3.SelectedIndex;
			int num6 = this.comboBox2.SelectedIndex;
			num3 = num;
			num6 <<= 5;
			num3 |= num6;
			array2[1] = Class1.DataToHexStr((long)num3);
			num = this.comboBox24.SelectedIndex;
			int num7 = this.comboBox19.SelectedIndex;
			num6 = this.comboBox4.SelectedIndex;
			int num8 = this.comboBox7.SelectedIndex;
			num3 = num;
			num7 <<= 3;
			num3 |= num7;
			num6 <<= 5;
			num3 |= num6;
			num8 <<= 7;
			num3 |= num8;
			array2[2] = Class1.DataToHexStr((long)num3);
			num = this.comboBox6.SelectedIndex;
			num6 = this.comboBox5.SelectedIndex;
			num3 = num;
			num6 <<= 5;
			num3 |= num6;
			array2[3] = Class1.DataToHexStr((long)num3);
			num = 0;
			if (this.checkBox4.Checked)
			{
				num = 1;
			}
			num3 = num;
			num5 = 0;
			if (this.checkBox3.Checked)
			{
				num5 = 1;
			}
			num5 <<= 1;
			num3 |= num5;
			num4 = this.comboBox12.SelectedIndex;
			num4 <<= 2;
			num3 |= num4;
			num2 = this.comboBox20.SelectedIndex;
			num2 <<= 4;
			num3 |= num2;
			array2[4] = Class1.DataToHexStr((long)num3);
			num2 = this.comboBox20.SelectedIndex;
			num2 <<= 4;
			num3 |= num2;
			num6 = this.comboBox22.SelectedIndex;
			num6 <<= 5;
			num3 |= num6;
			int num9 = this.comboBox21.SelectedIndex;
			num9 <<= 6;
			num3 |= num9;
			array2[4] = Class1.DataToHexStr((long)num3);
			num = this.comboBox8.SelectedIndex;
			num2 = this.comboBox1.SelectedIndex;
			num9 = this.comboBox10.SelectedIndex;
			num3 = num;
			num2 <<= 4;
			num3 |= num2;
			num9 <<= 6;
			num3 |= num9;
			array2[5] = Class1.DataToHexStr((long)num3);
			array2[6] = "01";
			string value = text.Substring(36, 2);
			num = Convert.ToInt32(value, 16);
			num &= 47;
			if (!Class1.FactoryEn)
			{
				if (this.comboBox19.SelectedIndex == 2)
				{
					num2 = this.comboBox23.SelectedIndex;
				}
				else
				{
					num2 = this.GiLogData;
				}
			}
			else
			{
				num2 = this.comboBox23.SelectedIndex;
			}
			num9 = 0;
			if (this.checkBox1.Checked)
			{
				num9 = 1;
			}
			num8 = 0;
			if (this.checkBox2.Checked)
			{
				num8 = 1;
			}
			num3 = num;
			num2 <<= 4;
			num3 |= num2;
			num9 <<= 6;
			num3 |= num9;
			num8 <<= 7;
			num3 |= num8;
			array2[7] = Class1.DataToHexStr((long)num3);
			array2[8] = text.Substring(38, 2);
			num = this.comboBox9.SelectedIndex;
			num2 = this.comboBox13.SelectedIndex;
			num6 = this.comboBox25.SelectedIndex;
			num9 = this.comboBox31.SelectedIndex;
			num8 = this.comboBox32.SelectedIndex;
			num3 = num;
			num2 <<= 4;
			num3 |= num2;
			num6 <<= 5;
			num3 |= num6;
			num9 <<= 6;
			num3 |= num9;
			num8 <<= 7;
			num3 |= num8;
			array2[9] = Class1.DataToHexStr((long)num3);
			int selectedIndex = this.comboBox27.SelectedIndex;
			int num10 = this.comboBox26.SelectedIndex;
			int num11 = this.comboBox28.SelectedIndex;
			int num12 = selectedIndex;
			num10 <<= 3;
			num12 |= num10;
			num11 <<= 7;
			num12 |= num11;
			array2[10] = Class1.DataToHexStr((long)num12);
			int selectedIndex2 = this.comboBox29.SelectedIndex;
			int num13 = this.comboBox30.SelectedIndex;
			int num14 = selectedIndex2;
			num13 <<= 2;
			num14 |= num13;
			array2[11] = Class1.DataToHexStr((long)num14);
			array2[12] = text.Substring(46, 6);
			array2[13] = "303030303030";
			array2[0] = string.Concat(new string[]
			{
				text2,
				text3,
				text4,
				text.Substring(6, 8),
				text5,
				text6,
				text7,
				text8,
				text.Substring(22, 2)
			});
			for (i = 1; i <= 13; i++)
			{
				array2[0] = array2[0] + array2[i];
			}
			return Class1.Chga_z_ToA_Z(array2[0]);
		}

		// Token: 0x0600040E RID: 1038 RVA: 0x0007A450 File Offset: 0x00078650
		private void SavSetModDataPro(string CurrStr)
		{
			string text = Class1.ReadFileDataPro(this.GiFileName1);
			string[] array = text.Split(new char[]
			{
				'\r'
			});
			int num = Class1.ConSetBegAddr / Class1.ConOneRowDatCt;
			text = array[Class1.FielBegRow + num];
			text = Class2.AutoAdd_n_Pro(text);
			array[Class1.FielBegRow + num] = text.Substring(0, 7) + CurrStr;
			Class1.SaveFileDataPro(this.GiFileName1, array);
		}

		// Token: 0x0600040F RID: 1039 RVA: 0x0007A4C0 File Offset: 0x000786C0
		private string GetRadioNameDataStringPro()
		{
			string[] array = new string[14];
			array[0] = Class1.hanziTOGbk_ChangePro(this.textBox1.Text, 8);
			array[1] = Class1.hanziTOGbk_ChangePro(this.textBox3.Text, 8);
			array[0] = array[0] + array[1];
			return array[0];
		}

		// Token: 0x06000410 RID: 1040 RVA: 0x0007A514 File Offset: 0x00078714
		private void SavOpenNameDataPro(string CurrStr)
		{
			string text = Class1.ReadFileDataPro(this.GiFileName1);
			string[] array = text.Split(new char[]
			{
				'\r'
			});
			int num = Class1.OpenRadioNameAddr / Class1.ConOneRowDatCt;
			text = array[Class1.FielBegRow + num];
			text = Class2.AutoAdd_n_Pro(text);
			array[Class1.FielBegRow + num] = text.Substring(0, 7) + CurrStr;
			Class1.SaveFileDataPro(this.GiFileName1, array);
		}

		// Token: 0x06000411 RID: 1041 RVA: 0x0007A584 File Offset: 0x00078784
		private string GetRadioNameIDDataStringPro()
		{
			string[] array = new string[14];
			int num = 0;
			array[0] = Class1.hanziTOGbk_ChangePro(this.textBox4.Text, 8);
			for (int i = 16; i != 0; i--)
			{
				string text = array[0].Substring(2 * (i - 1), 2);
				if (!(text == "20"))
				{
					break;
				}
				num++;
			}
			if (num != 0)
			{
				string text = array[0].Substring(0, (16 - num) * 2);
				for (int i = 0; i < num; i++)
				{
					text += "FF";
				}
				array[0] = text;
			}
			return array[0];
		}

		// Token: 0x06000412 RID: 1042 RVA: 0x0007A63C File Offset: 0x0007883C
		private void SavOpenNameDataIDPro(string CurrStr)
		{
			string text = Class1.ReadFileDataPro(this.GiFileName1);
			string[] array = text.Split(new char[]
			{
				'\r'
			});
			int num = Class1.ConRadioNameBegAdd / Class1.ConOneRowDatCt;
			text = array[Class1.FielBegRow + num];
			text = Class2.AutoAdd_n_Pro(text);
			array[Class1.FielBegRow + num] = text.Substring(0, 7) + CurrStr + text.Substring(39, 32);
			Class1.SaveFileDataPro(this.GiFileName1, array);
		}

		// Token: 0x06000413 RID: 1043 RVA: 0x0007A6B8 File Offset: 0x000788B8
		private void button1_Click(object sender, EventArgs e)
		{
			string setDataStringPro = this.GetSetDataStringPro();
			this.SavSetModDataPro(setDataStringPro);
			string currStr = this.GetRadioNameDataStringPro();
			this.SavOpenNameDataPro(currStr);
			currStr = this.GetRadioNameIDDataStringPro();
			this.SavOpenNameDataIDPro(currStr);
			base.Close();
		}

		// Token: 0x06000414 RID: 1044 RVA: 0x0007A6FA File Offset: 0x000788FA
		private void button2_Click(object sender, EventArgs e)
		{
			base.Close();
		}

		// Token: 0x06000415 RID: 1045 RVA: 0x0007A704 File Offset: 0x00078904
		private void checkBox2_CheckedChanged(object sender, EventArgs e)
		{
			if (this.checkBox2.Checked)
			{
				this.textBox2.Visible = true;
				this.label16.Visible = true;
			}
			else
			{
				this.textBox2.Visible = false;
				this.label16.Visible = false;
			}
		}

		// Token: 0x06000416 RID: 1046 RVA: 0x0007A75E File Offset: 0x0007895E
		private void comboBox12_TabIndexChanged(object sender, EventArgs e)
		{
		}

		// Token: 0x06000417 RID: 1047 RVA: 0x0007A761 File Offset: 0x00078961
		private void comboBox7_SelectedIndexChanged(object sender, EventArgs e)
		{
		}

		// Token: 0x06000418 RID: 1048 RVA: 0x0007A764 File Offset: 0x00078964
		private void comboBox12_SelectedIndexChanged(object sender, EventArgs e)
		{
		}

		// Token: 0x06000419 RID: 1049 RVA: 0x0007A768 File Offset: 0x00078968
		private void textBox1_KeyPress(object sender, KeyPressEventArgs e)
		{
			this.textBox1.MaxLength = Class1.InputLengthSetPro(this.textBox1.Text, 8);
			if (e.KeyChar == '\r')
			{
			}
		}

		// Token: 0x0600041A RID: 1050 RVA: 0x0007A7A8 File Offset: 0x000789A8
		private void textBox2_KeyPress(object sender, KeyPressEventArgs e)
		{
			bool handled = Class1.KeyUseFul0_9ChkPro(e.KeyChar);
			e.KeyChar = Class1.ChgChar_a_z_ToA_Z(e.KeyChar);
			e.Handled = handled;
			if (e.KeyChar == '\r')
			{
			}
		}

		// Token: 0x0600041B RID: 1051 RVA: 0x0007A7F0 File Offset: 0x000789F0
		private void comboBox19_SelectedIndexChanged(object sender, EventArgs e)
		{
			switch (this.comboBox19.SelectedIndex)
			{
			case 0:
			case 1:
				this.ComboBoxl_Arr[13].Visible = false;
				this.Label_Arr[13].Visible = false;
				this.label22.Visible = false;
				this.textBox1.Visible = false;
				this.textBox3.Visible = false;
				break;
			case 2:
				this.Label_Arr[13].Text = RadioSet.lableArrName[Class1.English_En, 13];
				this.Label_Arr[13].Visible = true;
				this.label22.Visible = true;
				this.ComboBoxl_Arr[13].Visible = false;
				this.textBox1.Visible = true;
				this.textBox3.Visible = true;
				this.textBox1.Enabled = true;
				this.textBox3.Enabled = true;
				this.textBox1.Text = "";
				this.textBox3.Text = "";
				break;
			case 3:
				this.Label_Arr[13].Visible = false;
				this.label22.Visible = false;
				this.textBox1.Visible = false;
				this.textBox3.Visible = false;
				this.textBox1.Enabled = false;
				this.textBox3.Enabled = false;
				break;
			}
			if (this.comboBox19.SelectedIndex == 1)
			{
			}
		}

		// Token: 0x0600041C RID: 1052 RVA: 0x0007A987 File Offset: 0x00078B87
		private void textBox3_KeyPress(object sender, KeyPressEventArgs e)
		{
			this.textBox3.MaxLength = Class1.InputLengthSetPro(this.textBox3.Text, 7);
		}

		// Token: 0x0600041D RID: 1053 RVA: 0x0007A9A7 File Offset: 0x00078BA7
		private void textBox1_KeyPress_1(object sender, KeyPressEventArgs e)
		{
			this.textBox1.MaxLength = Class1.InputLengthSetPro(this.textBox1.Text, 7);
		}

		// Token: 0x0600041E RID: 1054 RVA: 0x0007A9C8 File Offset: 0x00078BC8
		private void comboBox10_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (this.comboBox10.SelectedIndex == 0)
			{
				this.label11.Enabled = true;
				this.comboBox11.Enabled = true;
			}
			else
			{
				this.label11.Enabled = false;
				this.comboBox11.Enabled = false;
			}
		}

		// Token: 0x0600041F RID: 1055 RVA: 0x0007AA28 File Offset: 0x00078C28
		private void RadioSet_KeyPress(object sender, KeyPressEventArgs e)
		{
			if (e.KeyChar == '\u0002')
			{
				string giFileNameTemp = Class1.MainFilePath + "setting.ini";
				string text = Class1.ReadFileDataPro(giFileNameTemp);
				string[] array = text.Split(new char[]
				{
					'\r'
				});
				if (!Class1.GbBlueEn)
				{
					Class1.GbBlueEn = true;
					array[22] = "BlueTooth=true";
				}
				else
				{
					Class1.GbBlueEn = false;
					array[22] = "BlueTooth=false";
				}
				Class1.SaveFileDataPro(Class1.MainFilePath + "setting.ini", array);
				base.Close();
			}
		}

		// Token: 0x06000420 RID: 1056 RVA: 0x0007AAC4 File Offset: 0x00078CC4
		private void comboBox38_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (this.comboBox38.SelectedIndex == 10)
			{
				this.comboBox39.SelectedIndex = 0;
			}
		}

		// Token: 0x06000421 RID: 1057 RVA: 0x0007AAF8 File Offset: 0x00078CF8
		private void comboBox40_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (this.comboBox40.SelectedIndex == 10)
			{
				this.comboBox41.SelectedIndex = 0;
			}
		}

		// Token: 0x06000422 RID: 1058 RVA: 0x0007AB2C File Offset: 0x00078D2C
		private void textBox4_KeyPress(object sender, KeyPressEventArgs e)
		{
			bool handled = Class1.AsciiKeyUseFulChkPro(e.KeyChar);
			e.KeyChar = Class1.ChgChar_a_z_ToA_Z(e.KeyChar);
			e.Handled = handled;
		}

		// Token: 0x06000423 RID: 1059 RVA: 0x0007AB60 File Offset: 0x00078D60
		// Note: this type is marked as 'beforefieldinit'.
		static RadioSet()
		{
			string[,] array = new string[2, 41];
            array[0, 0] = "Уровень шумоподавления";
            array[0, 1] = "     Устранение звуков в конце фразы";
            array[0, 2] = "Уровень громкости";
            array[0, 3] = " Метод сканирования";
            array[0, 4] = "Время восстановления после сканирования";
            array[0, 5] = "Ограничение времени запуска";
            array[0, 6] = "Режим отображения";
            array[0, 7] = "Содержимое дополнительного индикатора частоты";
            array[0, 8] = "    пилотная частота";
            array[0, 9] = "Режим подсветки";
            array[0, 10] = " Автоматическое выключение";
            array[0, 11] = "Тон промпта для запуска";
            array[0, 12] = "    Экран запуска";
            array[0, 13] = "     Экран запуска, строка 1";
            array[0, 14] = "     Экран запуска, строка 2";
            array[0, 15] = "Пароль при запуске";
            array[0, 16] = "Ключевые звуки";
            array[0, 17] = "   Выбор языка";
            array[0, 18] = "Коммутация питания";
            array[0, 19] = "             икона";
            array[0, 20] = "Выбор канала передачи";
            array[0, 21] = " Блокировка с помощью кнопочной панели";
            array[0, 22] = "Тип с запиранием на ключ";
            array[0, 23] = " Режим энергосбережения";
            array[0, 24] = "     Двойная защита";
            array[0, 25] = "Яркость подсветки";
            array[0, 26] = "Выключатель, срабатывающий от звука";
            array[0, 27] = "Уровень голосового управления";
            array[0, 28] = "Время задержки, активируемое голосом";
            array[0, 29] = "Радиомониторинг";
            array[0, 30] = "Переключатель голоса";
            array[0, 31] = " Время удержания";
            array[0, 32] = "Усиление для наушников";
            array[0, 33] = "Усиление микрофона";
            array[0, 34] = "   Встроенный динамик";
            array[0, 35] = "Запустить микрофон";
            array[0, 36] = "Bluetooth включен";
            array[0, 37] = " Усиление микрофона";
            array[0, 38] = "Получать подсветку";
            array[0, 39] = "Частота исключения хвостовых элементов";
            array[0, 40] = "  Имя устройства";
			array[1, 0] = " Sql Lev";
			array[1, 1] = "End_Tone_elim";
			array[1, 2] = "   Volume";
			array[1, 3] = "Scan Type";
			array[1, 4] = "  Resume Time";
			array[1, 5] = "     TOT";
			array[1, 6] = "Dis Mode";
			array[1, 7] = "   Sub Screen";
			array[1, 8] = "Repeater tone";
			array[1, 9] = "  LED Mode";
			array[1, 10] = "Power Off";
			array[1, 11] = "Tx Tone";
			array[1, 12] = "Intro Screen";
			array[1, 13] = "Intro Screen Line1";
			array[1, 14] = "Intro Screen Line2";
			array[1, 15] = "    Code";
			array[1, 16] = "   Beep";
			array[1, 17] = "Language Sel";
			array[1, 18] = "Left Dail";
			array[1, 19] = "              Logo";
			array[1, 20] = "Tx Ch Select";
			array[1, 21] = "Key Lock";
			array[1, 22] = "Key Mode";
			array[1, 23] = "Save Mode";
			array[1, 24] = "Dual Wait";
			array[1, 25] = "     Light";
			array[1, 26] = "  Vox Sw";
			array[1, 27] = " Vox Lev";
			array[1, 28] = "    Vox Delay";
			array[1, 29] = "Radio Moni";
			array[1, 30] = "SW Audio";
			array[1, 31] = "Hold Time";
			array[1, 32] = "Spk\tGain";
			array[1, 33] = "Mic Gain";
			array[1, 34] = "Speak Swith";
			array[1, 35] = "  Tx Mic";
			array[1, 36] = "Bluetooth";
			array[1, 37] = "Mic Gain";
			array[1, 38] = "  Rx.Light";
			array[1, 39] = "End_Tone_Fre";
			array[1, 40] = "Radio Name";
			RadioSet.lableArrName = array;
			array = new string[2, 4];
            array[0, 0] = "Включить пароль при запуске           ";
            array[0, 1] = "Настройка общесистемных функций запрещена.                      ";
            array[0, 2] = " Подавление «хвостовых» фрагментов без использования сигнальных сообщений                                 ";
            array[0, 3] = "Операции инициализации запрещены.   ";
			array[1, 0] = "Use Boot-Strap Password";
			array[1, 1] = "Inhibit To  Setup Backgroud Operations";
			array[1, 2] = "Eliminate Squelch Tail When No Ctc/Dcs Signaling";
			array[1, 3] = "inhibit intialize";
			RadioSet.ChekcBox_EngCh = array;
			array = new string[2, 2];
            array[0, 0] = " Конечно";
            array[0, 1] = " Отмена";
			array[1, 0] = "Enter";
			array[1, 1] = "Cancel";
			RadioSet.Button_EngCh = array;
			array = new string[2, 2];
            array[0, 0] = " Настройки основных функций";
            array[0, 1] = "Экран запуска";
			array[1, 0] = "Basic";
			array[1, 1] = "Intro Screen";
			RadioSet.Group_EngCh = array;
		}

		// Token: 0x0400076F RID: 1903
		public string GiFileName1 = "8890D_TempFile.icf";

		// Token: 0x04000770 RID: 1904
		public int GiLogData = 0;

		// Token: 0x04000771 RID: 1905
		private Label[] Label_Arr;

		// Token: 0x04000772 RID: 1906
		private ComboBox[] ComboBoxl_Arr;

		// Token: 0x04000773 RID: 1907
		private CheckBox[] CheckBox_Arr;

		// Token: 0x04000774 RID: 1908
		private Button[] Button_Arr;

		// Token: 0x04000775 RID: 1909
		public static string[,] lableArrName;

		// Token: 0x04000776 RID: 1910
		public static string[,] ChekcBox_EngCh;

		// Token: 0x04000777 RID: 1911
		public static string[,] Button_EngCh;

		// Token: 0x04000778 RID: 1912
		public static string[,] Group_EngCh;

		// Token: 0x04000779 RID: 1913
		private string[,] SqlLev_EngCh;

		// Token: 0x0400077A RID: 1914
		private string[,] EndTail_EngCh;

		// Token: 0x0400077B RID: 1915
		private string[,] OnOFF_EngCh;

		// Token: 0x0400077C RID: 1916
		private string[,] ScanKind_EngCh;

		// Token: 0x0400077D RID: 1917
		private string[,] ScanResumTm_EngCh;

		// Token: 0x0400077E RID: 1918
		private string[,] TotTime_EngCh;

		// Token: 0x0400077F RID: 1919
		private string[,] Voice_EngCh;

		// Token: 0x04000780 RID: 1920
		private string[,] PttKind_EngCh;

		// Token: 0x04000781 RID: 1921
		private string[,] VOXLev_EngCh;

		// Token: 0x04000782 RID: 1922
		private string[,] VOXDlyTm_EngCh;

		// Token: 0x04000783 RID: 1923
		private string[,] PowSave_EngCh;
	}
}
