using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace _8890DTest
{
	// Token: 0x02000018 RID: 24
	public partial class VFO_4末用 : Form
	{
		// Token: 0x06000332 RID: 818 RVA: 0x00059508 File Offset: 0x00057708
		public VFO_4末用()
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

		// Token: 0x06000333 RID: 819 RVA: 0x0005959C File Offset: 0x0005779C
		private void TextBoxResPro(TextBox Textbo, int length, string name)
		{
			Textbo.Text = name;
			Textbo.MaxLength = length;
			Textbo.TextAlign = HorizontalAlignment.Center;
			Textbo.Visible = true;
		}

		// Token: 0x06000334 RID: 820 RVA: 0x000595BF File Offset: 0x000577BF
		private void ComBoxResPro(ComboBox ComboBo, int Index)
		{
			ComboBo.SelectedIndex = Index;
			ComboBo.DropDownStyle = ComboBoxStyle.DropDownList;
			ComboBo.Visible = true;
		}

		// Token: 0x06000335 RID: 821 RVA: 0x000595DA File Offset: 0x000577DA
		private void load_GroBoxX_textBoxPro(TextBox[] TextBoxl_Arr_X)
		{
			this.TextBoxResPro(TextBoxl_Arr_X[0], 9, "430.00000");
			this.TextBoxResPro(TextBoxl_Arr_X[1], 9, "0.60000");
			TextBoxl_Arr_X[1].Enabled = false;
		}

		// Token: 0x06000336 RID: 822 RVA: 0x0005960C File Offset: 0x0005780C
		private void load_GroBoxX_LabelPro(Label[] Label_Arr_X)
		{
			for (int i = 0; i <= 12; i++)
			{
				Label_Arr_X[i].Text = VFO_4末用.lableArrName[Class1.English_En, i];
			}
		}

		// Token: 0x06000337 RID: 823 RVA: 0x0005964C File Offset: 0x0005784C
		private void load_CmbBoxNPro(ComboBox cmbHelp, string[] StrArr, int Number)
		{
			for (int i = 0; i <= Number; i++)
			{
				cmbHelp.Items.Add(StrArr[i]);
			}
			this.ComBoxResPro(cmbHelp, 0);
		}

		// Token: 0x06000338 RID: 824 RVA: 0x00059688 File Offset: 0x00057888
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

		// Token: 0x06000339 RID: 825 RVA: 0x000598E0 File Offset: 0x00057AE0
		private void load_GroBoX_CheckBoxPro(CheckBox[] CheckBox_Arr_X)
		{
			for (int i = 0; i <= 4; i++)
			{
				CheckBox_Arr_X[i].Text = VFO_4末用.ChekcBox_EngCh[Class1.English_En, i];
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

		// Token: 0x0600033A RID: 826 RVA: 0x00059960 File Offset: 0x00057B60
		private void load_GroBoX_ButtonPro(Button[] Button_Arr_X)
		{
			for (int i = 0; i <= 1; i++)
			{
				Button_Arr_X[i].Text = VFO_4末用.Button_EngCh[Class1.English_En, i];
			}
		}

		// Token: 0x0600033B RID: 827 RVA: 0x0005999C File Offset: 0x00057B9C
		private void load_GroupBox1Pro()
		{
			this.load_GroBoxX_textBoxPro(this.TextBoxl_Arr);
			this.load_GroBoxX_LabelPro(this.Label_Arr);
			this.load_GroBoxX_comboBoxPro(this.ComboBoxl_Arr);
			this.load_GroBoX_CheckBoxPro(this.CheckBox_Arr);
			this.load_GroBoX_ButtonPro(this.Button_Arr);
			this.tabPage1.Text = "A_150M";
			this.load_GroBoxX_textBoxPro(this.TextBoxl_Arr_P2);
			this.load_GroBoxX_LabelPro(this.Label_Arr_P2);
			this.load_GroBoxX_comboBoxPro(this.ComboBoxl_Arr_P2);
			this.load_GroBoX_CheckBoxPro(this.CheckBox_Arr_P2);
			this.load_GroBoX_ButtonPro(this.Button_Arr_P2);
			this.tabPage2.Text = "A_450M";
			this.load_GroBoxX_textBoxPro(this.TextBoxl_Arr_P3);
			this.load_GroBoxX_LabelPro(this.Label_Arr_P3);
			this.load_GroBoxX_comboBoxPro(this.ComboBoxl_Arr_P3);
			this.load_GroBoX_CheckBoxPro(this.CheckBox_Arr_P3);
			this.load_GroBoX_ButtonPro(this.Button_Arr_P3);
			this.tabPage3.Text = "B_150M";
			this.load_GroBoxX_textBoxPro(this.TextBoxl_Arr_P4);
			this.load_GroBoxX_LabelPro(this.Label_Arr_P4);
			this.load_GroBoxX_comboBoxPro(this.ComboBoxl_Arr_P4);
			this.load_GroBoX_CheckBoxPro(this.CheckBox_Arr_P4);
			this.load_GroBoX_ButtonPro(this.Button_Arr_P4);
			this.tabPage4.Text = "B_450M";
			this.load_GroBoxX_textBoxPro(this.TextBoxl_Arr_P5);
			this.load_GroBoxX_LabelPro(this.Label_Arr_P5);
			this.load_GroBoxX_comboBoxPro(this.ComboBoxl_Arr_P5);
			this.load_GroBoX_CheckBoxPro(this.CheckBox_Arr_P5);
			this.load_GroBoX_ButtonPro(this.Button_Arr_P5);
			this.tabPage9.Text = "A_245M";
			this.load_GroBoxX_textBoxPro(this.TextBoxl_Arr_P6);
			this.load_GroBoxX_LabelPro(this.Label_Arr_P6);
			this.load_GroBoxX_comboBoxPro(this.ComboBoxl_Arr_P6);
			this.load_GroBoX_CheckBoxPro(this.CheckBox_Arr_P6);
			this.load_GroBoX_ButtonPro(this.Button_Arr_P6);
			this.tabPage10.Text = "B_245M";
			if (Class1.FreBandData[0, 0] == 0)
			{
				this.GroupBox_Arr_P1[0].Enabled = false;
				this.GroupBox_Arr_P3[0].Enabled = false;
			}
			if (Class1.FreBandData[1, 0] == 0)
			{
				this.GroupBox_Arr_P5[0].Enabled = false;
				this.GroupBox_Arr_P6[0].Enabled = false;
			}
			if (Class1.FreBandData[2, 0] == 0)
			{
				this.GroupBox_Arr_P2[0].Enabled = false;
				this.GroupBox_Arr_P4[0].Enabled = false;
			}
		}

		// Token: 0x0600033C RID: 828 RVA: 0x00059C38 File Offset: 0x00057E38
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
			this.Button_Arr[0] = this.button1;
			this.Button_Arr[1] = this.button2;
			this.GroupBox_Arr_P1 = new GroupBox[1];
			this.GroupBox_Arr_P1[0] = this.groupBox1;
		}

		// Token: 0x0600033D RID: 829 RVA: 0x00059E84 File Offset: 0x00058084
		private void SetContrlAs_arr_P2Pro()
		{
			this.Label_Arr_P2 = new Label[23];
			this.Label_Arr_P2[0] = this.label21;
			this.Label_Arr_P2[1] = this.label22;
			this.Label_Arr_P2[2] = this.label23;
			this.Label_Arr_P2[3] = this.label203;
			this.Label_Arr_P2[4] = this.label24;
			this.Label_Arr_P2[5] = this.label19;
			this.Label_Arr_P2[6] = this.label25;
			this.Label_Arr_P2[7] = this.label26;
			this.Label_Arr_P2[8] = this.label27;
			this.Label_Arr_P2[9] = this.label12;
			this.Label_Arr_P2[10] = this.label18;
			this.Label_Arr_P2[11] = this.label15;
			this.Label_Arr_P2[12] = this.label16;
			this.ComboBoxl_Arr_P2 = new ComboBox[13];
			this.ComboBoxl_Arr_P2[0] = this.comboBox22;
			this.ComboBoxl_Arr_P2[1] = this.comboBox21;
			this.ComboBoxl_Arr_P2[2] = this.comboBox20;
			this.ComboBoxl_Arr_P2[3] = this.comboBox18;
			this.ComboBoxl_Arr_P2[4] = this.comboBox16;
			this.ComboBoxl_Arr_P2[5] = this.comboBox17;
			this.ComboBoxl_Arr_P2[6] = this.comboBox15;
			this.ComboBoxl_Arr_P2[7] = this.comboBox14;
			this.ComboBoxl_Arr_P2[8] = this.comboBox13;
			this.ComboBoxl_Arr_P2[9] = this.comboBox19;
			this.ComboBoxl_Arr_P2[10] = this.comboBox12;
			this.ComboBoxl_Arr_P2[11] = this.comboBox161;
			this.TextBoxl_Arr_P2 = new TextBox[3];
			this.TextBoxl_Arr_P2[0] = this.textBox4;
			this.TextBoxl_Arr_P2[1] = this.textBox3;
			this.CheckBox_Arr_P2 = new CheckBox[6];
			this.CheckBox_Arr_P2[0] = this.checkBox9;
			this.CheckBox_Arr_P2[1] = this.checkBox8;
			this.CheckBox_Arr_P2[2] = this.checkBox10;
			this.CheckBox_Arr_P2[3] = this.checkBox7;
			this.CheckBox_Arr_P2[4] = this.checkBox6;
			this.Button_Arr_P2 = new Button[2];
			this.Button_Arr_P2[0] = this.button4;
			this.Button_Arr_P2[1] = this.button3;
			this.GroupBox_Arr_P2 = new GroupBox[1];
			this.GroupBox_Arr_P2[0] = this.groupBox2;
		}

		// Token: 0x0600033E RID: 830 RVA: 0x0005A0D0 File Offset: 0x000582D0
		private void SetContrlAs_arr_P3Pro()
		{
			this.Label_Arr_P3 = new Label[23];
			this.Label_Arr_P3[0] = this.label35;
			this.Label_Arr_P3[1] = this.label36;
			this.Label_Arr_P3[2] = this.label37;
			this.Label_Arr_P3[3] = this.label198;
			this.Label_Arr_P3[4] = this.label38;
			this.Label_Arr_P3[5] = this.label33;
			this.Label_Arr_P3[6] = this.label39;
			this.Label_Arr_P3[7] = this.label40;
			this.Label_Arr_P3[8] = this.label41;
			this.Label_Arr_P3[9] = this.label31;
			this.Label_Arr_P3[10] = this.label32;
			this.Label_Arr_P3[11] = this.label29;
			this.Label_Arr_P3[12] = this.label30;
			this.ComboBoxl_Arr_P3 = new ComboBox[13];
			this.ComboBoxl_Arr_P3[0] = this.comboBox33;
			this.ComboBoxl_Arr_P3[1] = this.comboBox32;
			this.ComboBoxl_Arr_P3[2] = this.comboBox31;
			this.ComboBoxl_Arr_P3[3] = this.comboBox29;
			this.ComboBoxl_Arr_P3[4] = this.comboBox27;
			this.ComboBoxl_Arr_P3[5] = this.comboBox28;
			this.ComboBoxl_Arr_P3[6] = this.comboBox26;
			this.ComboBoxl_Arr_P3[7] = this.comboBox25;
			this.ComboBoxl_Arr_P3[8] = this.comboBox24;
			this.ComboBoxl_Arr_P3[9] = this.comboBox30;
			this.ComboBoxl_Arr_P3[10] = this.comboBox23;
			this.ComboBoxl_Arr_P3[11] = this.comboBox156;
			this.TextBoxl_Arr_P3 = new TextBox[3];
			this.TextBoxl_Arr_P3[0] = this.textBox6;
			this.TextBoxl_Arr_P3[1] = this.textBox5;
			this.CheckBox_Arr_P3 = new CheckBox[6];
			this.CheckBox_Arr_P3[0] = this.checkBox14;
			this.CheckBox_Arr_P3[1] = this.checkBox13;
			this.CheckBox_Arr_P3[2] = this.checkBox15;
			this.CheckBox_Arr_P3[3] = this.checkBox12;
			this.CheckBox_Arr_P3[4] = this.checkBox11;
			this.Button_Arr_P3 = new Button[2];
			this.Button_Arr_P3[0] = this.button6;
			this.Button_Arr_P3[1] = this.button5;
			this.GroupBox_Arr_P3 = new GroupBox[1];
			this.GroupBox_Arr_P3[0] = this.groupBox3;
		}

		// Token: 0x0600033F RID: 831 RVA: 0x0005A31C File Offset: 0x0005851C
		private void SetContrlAs_arr_P4Pro()
		{
			this.Label_Arr_P4 = new Label[23];
			this.Label_Arr_P4[0] = this.label49;
			this.Label_Arr_P4[1] = this.label50;
			this.Label_Arr_P4[2] = this.label51;
			this.Label_Arr_P4[3] = this.label202;
			this.Label_Arr_P4[4] = this.label52;
			this.Label_Arr_P4[5] = this.label47;
			this.Label_Arr_P4[6] = this.label53;
			this.Label_Arr_P4[7] = this.label54;
			this.Label_Arr_P4[8] = this.label55;
			this.Label_Arr_P4[9] = this.label45;
			this.Label_Arr_P4[10] = this.label46;
			this.Label_Arr_P4[11] = this.label43;
			this.Label_Arr_P4[12] = this.label44;
			this.ComboBoxl_Arr_P4 = new ComboBox[13];
			this.ComboBoxl_Arr_P4[0] = this.comboBox44;
			this.ComboBoxl_Arr_P4[1] = this.comboBox43;
			this.ComboBoxl_Arr_P4[2] = this.comboBox42;
			this.ComboBoxl_Arr_P4[3] = this.comboBox40;
			this.ComboBoxl_Arr_P4[4] = this.comboBox38;
			this.ComboBoxl_Arr_P4[5] = this.comboBox39;
			this.ComboBoxl_Arr_P4[6] = this.comboBox37;
			this.ComboBoxl_Arr_P4[7] = this.comboBox36;
			this.ComboBoxl_Arr_P4[8] = this.comboBox35;
			this.ComboBoxl_Arr_P4[9] = this.comboBox41;
			this.ComboBoxl_Arr_P4[10] = this.comboBox34;
			this.ComboBoxl_Arr_P4[11] = this.comboBox160;
			this.TextBoxl_Arr_P4 = new TextBox[3];
			this.TextBoxl_Arr_P4[0] = this.textBox8;
			this.TextBoxl_Arr_P4[1] = this.textBox7;
			this.CheckBox_Arr_P4 = new CheckBox[6];
			this.CheckBox_Arr_P4[0] = this.checkBox19;
			this.CheckBox_Arr_P4[1] = this.checkBox18;
			this.CheckBox_Arr_P4[2] = this.checkBox20;
			this.CheckBox_Arr_P4[3] = this.checkBox17;
			this.CheckBox_Arr_P4[4] = this.checkBox16;
			this.Button_Arr_P4 = new Button[4];
			this.Button_Arr_P4[0] = this.button8;
			this.Button_Arr_P4[1] = this.button7;
			this.Button_Arr_P4[2] = this.button10;
			this.Button_Arr_P4[3] = this.button9;
			this.GroupBox_Arr_P4 = new GroupBox[1];
			this.GroupBox_Arr_P4[0] = this.groupBox4;
		}

		// Token: 0x06000340 RID: 832 RVA: 0x0005A584 File Offset: 0x00058784
		private void SetContrlAs_arr_P5Pro()
		{
			this.Label_Arr_P5 = new Label[23];
			this.Label_Arr_P5[0] = this.label175;
			this.Label_Arr_P5[1] = this.label176;
			this.Label_Arr_P5[2] = this.label191;
			this.Label_Arr_P5[3] = this.label200;
			this.Label_Arr_P5[4] = this.label192;
			this.Label_Arr_P5[5] = this.label173;
			this.Label_Arr_P5[6] = this.label179;
			this.Label_Arr_P5[7] = this.label194;
			this.Label_Arr_P5[8] = this.label195;
			this.Label_Arr_P5[9] = this.label171;
			this.Label_Arr_P5[10] = this.label172;
			this.Label_Arr_P5[11] = this.label169;
			this.Label_Arr_P5[12] = this.label170;
			this.ComboBoxl_Arr_P5 = new ComboBox[13];
			this.ComboBoxl_Arr_P5[0] = this.comboBox143;
			this.ComboBoxl_Arr_P5[1] = this.comboBox142;
			this.ComboBoxl_Arr_P5[2] = this.comboBox141;
			this.ComboBoxl_Arr_P5[3] = this.comboBox139;
			this.ComboBoxl_Arr_P5[4] = this.comboBox137;
			this.ComboBoxl_Arr_P5[5] = this.comboBox138;
			this.ComboBoxl_Arr_P5[6] = this.comboBox136;
			this.ComboBoxl_Arr_P5[7] = this.comboBox135;
			this.ComboBoxl_Arr_P5[8] = this.comboBox134;
			this.ComboBoxl_Arr_P5[9] = this.comboBox140;
			this.ComboBoxl_Arr_P5[10] = this.comboBox133;
			this.ComboBoxl_Arr_P5[11] = this.comboBox159;
			this.TextBoxl_Arr_P5 = new TextBox[3];
			this.TextBoxl_Arr_P5[0] = this.textBox26;
			this.TextBoxl_Arr_P5[1] = this.textBox25;
			this.CheckBox_Arr_P5 = new CheckBox[6];
			this.CheckBox_Arr_P5[0] = this.checkBox64;
			this.CheckBox_Arr_P5[1] = this.checkBox63;
			this.CheckBox_Arr_P5[2] = this.checkBox65;
			this.CheckBox_Arr_P5[3] = this.checkBox62;
			this.CheckBox_Arr_P5[4] = this.checkBox61;
			this.Button_Arr_P5 = new Button[4];
			this.Button_Arr_P5[0] = this.button28;
			this.Button_Arr_P5[1] = this.button27;
			this.Button_Arr_P5[2] = this.button10;
			this.Button_Arr_P5[3] = this.button9;
			this.GroupBox_Arr_P5 = new GroupBox[1];
			this.GroupBox_Arr_P5[0] = this.groupBox13;
		}

		// Token: 0x06000341 RID: 833 RVA: 0x0005A7EC File Offset: 0x000589EC
		private void SetContrlAs_arr_P6Pro()
		{
			this.Label_Arr_P6 = new Label[23];
			this.Label_Arr_P6[0] = this.label189;
			this.Label_Arr_P6[1] = this.label190;
			this.Label_Arr_P6[2] = this.label191;
			this.Label_Arr_P6[3] = this.label201;
			this.Label_Arr_P6[4] = this.label192;
			this.Label_Arr_P6[5] = this.label187;
			this.Label_Arr_P6[6] = this.label193;
			this.Label_Arr_P6[7] = this.label194;
			this.Label_Arr_P6[8] = this.label195;
			this.Label_Arr_P6[9] = this.label185;
			this.Label_Arr_P6[10] = this.label186;
			this.Label_Arr_P6[11] = this.label183;
			this.Label_Arr_P6[12] = this.label184;
			this.ComboBoxl_Arr_P6 = new ComboBox[13];
			this.ComboBoxl_Arr_P6[0] = this.comboBox154;
			this.ComboBoxl_Arr_P6[1] = this.comboBox153;
			this.ComboBoxl_Arr_P6[2] = this.comboBox152;
			this.ComboBoxl_Arr_P6[3] = this.comboBox150;
			this.ComboBoxl_Arr_P6[4] = this.comboBox148;
			this.ComboBoxl_Arr_P6[5] = this.comboBox149;
			this.ComboBoxl_Arr_P6[6] = this.comboBox147;
			this.ComboBoxl_Arr_P6[7] = this.comboBox146;
			this.ComboBoxl_Arr_P6[8] = this.comboBox145;
			this.ComboBoxl_Arr_P6[9] = this.comboBox151;
			this.ComboBoxl_Arr_P6[10] = this.comboBox144;
			this.ComboBoxl_Arr_P6[11] = this.comboBox158;
			this.TextBoxl_Arr_P6 = new TextBox[3];
			this.TextBoxl_Arr_P6[0] = this.textBox28;
			this.TextBoxl_Arr_P6[1] = this.textBox27;
			this.CheckBox_Arr_P6 = new CheckBox[6];
			this.CheckBox_Arr_P6[0] = this.checkBox69;
			this.CheckBox_Arr_P6[1] = this.checkBox68;
			this.CheckBox_Arr_P6[2] = this.checkBox70;
			this.CheckBox_Arr_P6[3] = this.checkBox67;
			this.CheckBox_Arr_P6[4] = this.checkBox66;
			this.Button_Arr_P6 = new Button[4];
			this.Button_Arr_P6[0] = this.button30;
			this.Button_Arr_P6[1] = this.button29;
			this.Button_Arr_P6[2] = this.button10;
			this.Button_Arr_P6[3] = this.button9;
			this.GroupBox_Arr_P6 = new GroupBox[1];
			this.GroupBox_Arr_P6[0] = this.groupBox14;
		}

		// Token: 0x06000342 RID: 834 RVA: 0x0005AA51 File Offset: 0x00058C51
		private void SetContrlAs_arrPro()
		{
			this.SetContrlAs_arr_P1Pro();
			this.SetContrlAs_arr_P2Pro();
			this.SetContrlAs_arr_P3Pro();
			this.SetContrlAs_arr_P4Pro();
			this.SetContrlAs_arr_P5Pro();
			this.SetContrlAs_arr_P6Pro();
		}

		// Token: 0x06000343 RID: 835 RVA: 0x0005AA80 File Offset: 0x00058C80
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

		// Token: 0x06000344 RID: 836 RVA: 0x0005B114 File Offset: 0x00059314
		private void LoadCurChDataDisPro()
		{
			string datastr;
			string datastr2;
			string datastr3;
			string datastr4;
			string datastr5;
			string datastr6;
			try
			{
				string text = Class1.ReadFileDataPro(this.GiFileName1);
				string[] n = text.Split(new char[]
				{
					'\r'
				});
				datastr = Class2.GetOneChStringPro(n, 204);
				datastr2 = Class2.GetOneChStringPro(n, 205);
				datastr3 = Class2.GetOneChStringPro(n, 206);
				datastr4 = Class2.GetOneChStringPro(n, 207);
				datastr5 = Class2.GetOneChStringPro(n, 208);
				datastr6 = Class2.GetOneChStringPro(n, 209);
			}
			catch
			{
				datastr2 = "";
				datastr5 = "";
				datastr6 = "";
				datastr = "";
				datastr3 = "";
				datastr4 = "";
			}
			this.DisCurrCh_XPro(datastr, 204, this.ComboBoxl_Arr, this.TextBoxl_Arr, this.CheckBox_Arr);
			this.DisCurrCh_XPro(datastr3, 206, this.ComboBoxl_Arr_P2, this.TextBoxl_Arr_P2, this.CheckBox_Arr_P2);
			this.DisCurrCh_XPro(datastr4, 207, this.ComboBoxl_Arr_P3, this.TextBoxl_Arr_P3, this.CheckBox_Arr_P3);
			this.DisCurrCh_XPro(datastr6, 209, this.ComboBoxl_Arr_P4, this.TextBoxl_Arr_P4, this.CheckBox_Arr_P4);
			this.DisCurrCh_XPro(datastr2, 205, this.ComboBoxl_Arr_P5, this.TextBoxl_Arr_P5, this.CheckBox_Arr_P5);
			this.DisCurrCh_XPro(datastr5, 208, this.ComboBoxl_Arr_P6, this.TextBoxl_Arr_P6, this.CheckBox_Arr_P6);
		}

		// Token: 0x06000345 RID: 837 RVA: 0x0005B298 File Offset: 0x00059498
		private void load_WinDisplayPro()
		{
			this.LoadCurChDataDisPro();
		}

		// Token: 0x06000346 RID: 838 RVA: 0x0005B2A4 File Offset: 0x000594A4
		private void VFO_4_Load(object sender, EventArgs e)
		{
			base.Icon = new Icon(Class1.MainFilePath + "logo.ico");
			this.SetContrlAs_arrPro();
			this.load_GroupBox1Pro();
			this.Button_Arr_P4[2].Text = VFO_4末用.Button_EngCh[Class1.English_En, 0];
			this.Button_Arr_P4[3].Text = VFO_4末用.Button_EngCh[Class1.English_En, 1];
			this.load_WinDisplayPro();
		}

		// Token: 0x06000347 RID: 839 RVA: 0x0005B320 File Offset: 0x00059520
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

		// Token: 0x06000348 RID: 840 RVA: 0x0005B59D File Offset: 0x0005979D
		private void textBox1_KeyPress(object sender, KeyPressEventArgs e)
		{
			this.textBoxX_KeyPress(sender, e, this.TextBoxl_Arr, this.Button_Arr, 0);
		}

		// Token: 0x06000349 RID: 841 RVA: 0x0005B5B8 File Offset: 0x000597B8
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

		// Token: 0x0600034A RID: 842 RVA: 0x0005B715 File Offset: 0x00059915
		private void textBox1_Leave(object sender, EventArgs e)
		{
			this.textBoxX_Leave(sender, e, this.TextBoxl_Arr, 0);
		}

		// Token: 0x0600034B RID: 843 RVA: 0x0005B728 File Offset: 0x00059928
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

		// Token: 0x0600034C RID: 844 RVA: 0x0005B79C File Offset: 0x0005999C
		private void textBox1_Enter(object sender, EventArgs e)
		{
			this.textBoxX_Enter(sender, e, this.TextBoxl_Arr, 0);
		}

		// Token: 0x0600034D RID: 845 RVA: 0x0005B7B0 File Offset: 0x000599B0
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

		// Token: 0x0600034E RID: 846 RVA: 0x0005BCA0 File Offset: 0x00059EA0
		private void SaveCurrenChData()
		{
			string currStr = this.ChgChStringXPro(this.ComboBoxl_Arr, this.TextBoxl_Arr, this.CheckBox_Arr);
			Class1.SavOneChgDatPro(currStr, 204, this.GiFileName1);
		}

		// Token: 0x0600034F RID: 847 RVA: 0x0005BCD9 File Offset: 0x00059ED9
		private void button1_Click(object sender, EventArgs e)
		{
			this.SaveCurrenChData();
			base.Close();
		}

		// Token: 0x06000350 RID: 848 RVA: 0x0005BCEA File Offset: 0x00059EEA
		private void button2_Click(object sender, EventArgs e)
		{
			base.Close();
		}

		// Token: 0x06000351 RID: 849 RVA: 0x0005BCF4 File Offset: 0x00059EF4
		private void comboBox12_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (this.ComboBoxl_Arr_P2[10].SelectedIndex == 0)
			{
				this.TextBoxl_Arr_P2[1].Enabled = false;
			}
			else
			{
				this.TextBoxl_Arr_P2[1].Enabled = true;
			}
		}

		// Token: 0x06000352 RID: 850 RVA: 0x0005BD3C File Offset: 0x00059F3C
		private void comboBox11_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (this.ComboBoxl_Arr[10].SelectedIndex == 0)
			{
				this.TextBoxl_Arr[1].Enabled = false;
			}
			else
			{
				this.TextBoxl_Arr[1].Enabled = true;
			}
		}

		// Token: 0x06000353 RID: 851 RVA: 0x0005BD84 File Offset: 0x00059F84
		private void button4_Click(object sender, EventArgs e)
		{
			string currStr = this.ChgChStringXPro(this.ComboBoxl_Arr_P2, this.TextBoxl_Arr_P2, this.CheckBox_Arr_P2);
			Class1.SavOneChgDatPro(currStr, 206, this.GiFileName1);
			base.Close();
		}

		// Token: 0x06000354 RID: 852 RVA: 0x0005BDC4 File Offset: 0x00059FC4
		private void button3_Click(object sender, EventArgs e)
		{
			base.Close();
		}

		// Token: 0x06000355 RID: 853 RVA: 0x0005BDD0 File Offset: 0x00059FD0
		private void comboBoxX1_SelectedIndexChanged(ComboBox[] ComboBoxl_Arr_X)
		{
			if (ComboBoxl_Arr_X[4].SelectedIndex >= 1)
			{
				if (ComboBoxl_Arr_X[0].SelectedIndex >= 1)
				{
					ComboBoxl_Arr_X[5].SelectedIndex = 3;
				}
				else
				{
					ComboBoxl_Arr_X[5].SelectedIndex = 2;
				}
			}
			else
			{
				string text = ComboBoxl_Arr_X[5].Text;
				if (text == Class1.Spkind_EngCh[Class1.English_En, 1])
				{
					ComboBoxl_Arr_X[5].SelectedIndex = 0;
				}
				else if (text == Class1.Spkind_EngCh[Class1.English_En, 2] || text == Class1.Spkind_EngCh[Class1.English_En, 3])
				{
					ComboBoxl_Arr_X[5].SelectedIndex = 1;
				}
			}
		}

		// Token: 0x06000356 RID: 854 RVA: 0x0005BE94 File Offset: 0x0005A094
		private void comboBox6_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.comboBoxX1_SelectedIndexChanged(this.ComboBoxl_Arr);
		}

		// Token: 0x06000357 RID: 855 RVA: 0x0005BEA4 File Offset: 0x0005A0A4
		private void comboBoxX_SelectedIndexChanged(ComboBox[] ComboBoxl_Arr_X)
		{
			string text = ComboBoxl_Arr_X[5].Text;
			string text2 = ComboBoxl_Arr_X[0].Text;
			ComboBoxl_Arr_X[1].Text = ComboBoxl_Arr_X[0].Text;
			if (text2 == "OFF")
			{
				if (text == Class1.Spkind_EngCh[Class1.English_En, 1])
				{
					ComboBoxl_Arr_X[5].Text = Class1.Spkind_EngCh[Class1.English_En, 0];
				}
				else if (text == Class1.Spkind_EngCh[Class1.English_En, 2] || text == Class1.Spkind_EngCh[Class1.English_En, 3])
				{
					ComboBoxl_Arr_X[5].Text = Class1.Spkind_EngCh[Class1.English_En, 2];
				}
			}
			else if (text == Class1.Spkind_EngCh[Class1.English_En, 0])
			{
				ComboBoxl_Arr_X[5].Text = Class1.Spkind_EngCh[Class1.English_En, 1];
			}
		}

		// Token: 0x06000358 RID: 856 RVA: 0x0005BFBF File Offset: 0x0005A1BF
		private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.comboBoxX_SelectedIndexChanged(this.ComboBoxl_Arr);
		}

		// Token: 0x06000359 RID: 857 RVA: 0x0005BFD0 File Offset: 0x0005A1D0
		private void comboBoxX2_SelectedIndexChanged(ComboBox[] ComboBoxl_Arr_X)
		{
			if (ComboBoxl_Arr_X[0].Text == "OFF")
			{
				if (ComboBoxl_Arr_X[5].SelectedIndex == 1)
				{
					ComboBoxl_Arr_X[5].SelectedIndex = 0;
				}
				else if (ComboBoxl_Arr_X[5].SelectedIndex == 3 || ComboBoxl_Arr_X[5].SelectedIndex == 4)
				{
					ComboBoxl_Arr_X[5].SelectedIndex = 2;
				}
			}
			if (ComboBoxl_Arr_X[4].SelectedIndex == 0)
			{
				if (ComboBoxl_Arr_X[5].SelectedIndex == 2)
				{
					if (ComboBoxl_Arr_X[0].SelectedIndex <= 1)
					{
						ComboBoxl_Arr_X[5].SelectedIndex = 0;
					}
					else
					{
						ComboBoxl_Arr_X[5].SelectedIndex = 1;
					}
				}
				else if (ComboBoxl_Arr_X[5].SelectedIndex == 3 || ComboBoxl_Arr_X[5].SelectedIndex == 4)
				{
					if (ComboBoxl_Arr_X[0].Text == "OFF")
					{
						ComboBoxl_Arr_X[5].SelectedIndex = 0;
					}
					else
					{
						ComboBoxl_Arr_X[5].SelectedIndex = 1;
					}
				}
			}
		}

		// Token: 0x0600035A RID: 858 RVA: 0x0005C0E6 File Offset: 0x0005A2E6
		private void comboBox7_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.comboBoxX2_SelectedIndexChanged(this.ComboBoxl_Arr);
		}

		// Token: 0x0600035B RID: 859 RVA: 0x0005C0F6 File Offset: 0x0005A2F6
		private void comboBox22_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.comboBoxX_SelectedIndexChanged(this.ComboBoxl_Arr_P2);
		}

		// Token: 0x0600035C RID: 860 RVA: 0x0005C106 File Offset: 0x0005A306
		private void comboBox16_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.comboBoxX1_SelectedIndexChanged(this.ComboBoxl_Arr_P2);
		}

		// Token: 0x0600035D RID: 861 RVA: 0x0005C116 File Offset: 0x0005A316
		private void comboBox17_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.comboBoxX2_SelectedIndexChanged(this.ComboBoxl_Arr_P2);
		}

		// Token: 0x0600035E RID: 862 RVA: 0x0005C126 File Offset: 0x0005A326
		private void textBox2_TextChanged(object sender, EventArgs e)
		{
		}

		// Token: 0x0600035F RID: 863 RVA: 0x0005C129 File Offset: 0x0005A329
		private void textBox4_Enter(object sender, EventArgs e)
		{
			this.textBoxX_Enter(sender, e, this.TextBoxl_Arr_P2, 1);
		}

		// Token: 0x06000360 RID: 864 RVA: 0x0005C13C File Offset: 0x0005A33C
		private void textBox4_KeyPress(object sender, KeyPressEventArgs e)
		{
			this.textBoxX_KeyPress(sender, e, this.TextBoxl_Arr_P2, this.Button_Arr_P2, 1);
		}

		// Token: 0x06000361 RID: 865 RVA: 0x0005C155 File Offset: 0x0005A355
		private void textBox4_Leave(object sender, EventArgs e)
		{
			this.textBoxX_Leave(sender, e, this.TextBoxl_Arr_P2, 2);
		}

		// Token: 0x06000362 RID: 866 RVA: 0x0005C168 File Offset: 0x0005A368
		private void textBoxX1_Enter(object sender, EventArgs e, TextBox[] TextBoxl_Arr_X)
		{
			this.GiShiftFreTemp = TextBoxl_Arr_X[1].Text;
			if (this.GiShiftFreTemp == "")
			{
				this.GiShiftFreTemp = "0.60000";
			}
		}

		// Token: 0x06000363 RID: 867 RVA: 0x0005C1A8 File Offset: 0x0005A3A8
		private void textBoxX1_KeyPress(object sender, KeyPressEventArgs e, TextBox[] TextBoxl_Arr_X, Button[] Button_Arr_X, int FreBand)
		{
			int[] array = new int[3];
			int[] array2 = new int[3];
			int[] array3 = new int[3];
			int[] array4 = new int[3];
			bool handled = Class1.KeyUseFul0_9ChkPro(e.KeyChar);
			e.Handled = handled;
			if (e.KeyChar == '\r')
			{
				string text = TextBoxl_Arr_X[1].Text;
				text = Class2.DataUseFulFreShiftChk(text, FreBand);
				if (text == "BandOver")
				{
					if (FreBand == 0 || FreBand == 2)
					{
						MessageBox.Show(this.MessBoxName[Class1.English_En, 0] + "[0,40.0 MHZ]", Class1.RadioName);
					}
					else if (FreBand == 1 || FreBand == 3)
					{
						MessageBox.Show(this.MessBoxName[Class1.English_En, 0] + "[0,120.0 MHZ]", Class1.RadioName);
					}
					TextBoxl_Arr_X[1].Text = this.GiShiftFreTemp;
					TextBoxl_Arr_X[1].Focus();
				}
				else
				{
					Button_Arr_X[1].Focus();
				}
			}
		}

		// Token: 0x06000364 RID: 868 RVA: 0x0005C2D0 File Offset: 0x0005A4D0
		private void textBoxX1_Leave(object sender, EventArgs e, TextBox[] TextBoxl_Arr_X, int FreBand)
		{
			string text = TextBoxl_Arr_X[1].Text;
			int[] array = new int[3];
			int[] array2 = new int[3];
			int[] array3 = new int[3];
			int[] array4 = new int[3];
			text = Class2.DataUseFulFreShiftChk(text, FreBand);
			if (text == "BandOver")
			{
				if (FreBand == 0 || FreBand == 2)
				{
					MessageBox.Show(this.MessBoxName[Class1.English_En, 0] + "[0,40.00000MHZ]", Class1.RadioName);
				}
				else if (FreBand == 1 || FreBand == 3)
				{
					MessageBox.Show(this.MessBoxName[Class1.English_En, 0] + "[0,120.00000MHZ]", Class1.RadioName);
				}
				TextBoxl_Arr_X[1].Text = this.GiShiftFreTemp;
				TextBoxl_Arr_X[1].Focus();
			}
			else
			{
				text = text.Replace(",", ".");
				TextBoxl_Arr_X[1].Text = text;
				if (text == "")
				{
					text = this.GiShiftFreTemp;
					TextBoxl_Arr_X[1].Text = text;
				}
			}
		}

		// Token: 0x06000365 RID: 869 RVA: 0x0005C3FF File Offset: 0x0005A5FF
		private void textBox2_Enter(object sender, EventArgs e)
		{
			this.textBoxX1_Enter(sender, e, this.TextBoxl_Arr);
		}

		// Token: 0x06000366 RID: 870 RVA: 0x0005C411 File Offset: 0x0005A611
		private void textBox2_KeyPress(object sender, KeyPressEventArgs e)
		{
			this.textBoxX1_KeyPress(sender, e, this.TextBoxl_Arr, this.Button_Arr, 0);
		}

		// Token: 0x06000367 RID: 871 RVA: 0x0005C42A File Offset: 0x0005A62A
		private void textBox2_Leave(object sender, EventArgs e)
		{
			this.textBoxX1_Leave(sender, e, this.TextBoxl_Arr, 0);
		}

		// Token: 0x06000368 RID: 872 RVA: 0x0005C43D File Offset: 0x0005A63D
		private void textBox3_KeyPress(object sender, KeyPressEventArgs e)
		{
			this.textBoxX1_KeyPress(sender, e, this.TextBoxl_Arr_P2, this.Button_Arr_P2, 1);
		}

		// Token: 0x06000369 RID: 873 RVA: 0x0005C456 File Offset: 0x0005A656
		private void textBox3_Enter(object sender, EventArgs e)
		{
			this.textBoxX1_Enter(sender, e, this.TextBoxl_Arr_P2);
		}

		// Token: 0x0600036A RID: 874 RVA: 0x0005C468 File Offset: 0x0005A668
		private void textBox3_Leave(object sender, EventArgs e)
		{
			this.textBoxX1_Leave(sender, e, this.TextBoxl_Arr_P2, 1);
		}

		// Token: 0x0600036B RID: 875 RVA: 0x0005C47B File Offset: 0x0005A67B
		private void textBox6_Enter(object sender, EventArgs e)
		{
			this.textBoxX_Enter(sender, e, this.TextBoxl_Arr_P3, 2);
		}

		// Token: 0x0600036C RID: 876 RVA: 0x0005C48E File Offset: 0x0005A68E
		private void textBox6_KeyPress(object sender, KeyPressEventArgs e)
		{
			this.textBoxX_KeyPress(sender, e, this.TextBoxl_Arr_P3, this.Button_Arr_P3, 2);
		}

		// Token: 0x0600036D RID: 877 RVA: 0x0005C4A7 File Offset: 0x0005A6A7
		private void textBox6_Leave(object sender, EventArgs e)
		{
			this.textBoxX_Leave(sender, e, this.TextBoxl_Arr_P3, 0);
		}

		// Token: 0x0600036E RID: 878 RVA: 0x0005C4BA File Offset: 0x0005A6BA
		private void textBox5_KeyPress(object sender, KeyPressEventArgs e)
		{
			this.textBoxX1_KeyPress(sender, e, this.TextBoxl_Arr_P3, this.Button_Arr_P3, 2);
		}

		// Token: 0x0600036F RID: 879 RVA: 0x0005C4D3 File Offset: 0x0005A6D3
		private void textBox5_Enter(object sender, EventArgs e)
		{
			this.textBoxX1_Enter(sender, e, this.TextBoxl_Arr_P3);
		}

		// Token: 0x06000370 RID: 880 RVA: 0x0005C4E5 File Offset: 0x0005A6E5
		private void textBox5_Leave(object sender, EventArgs e)
		{
			this.textBoxX1_Leave(sender, e, this.TextBoxl_Arr_P3, 2);
		}

		// Token: 0x06000371 RID: 881 RVA: 0x0005C4F8 File Offset: 0x0005A6F8
		private void comboBox33_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.comboBoxX_SelectedIndexChanged(this.ComboBoxl_Arr_P3);
		}

		// Token: 0x06000372 RID: 882 RVA: 0x0005C508 File Offset: 0x0005A708
		private void comboBox27_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.comboBoxX1_SelectedIndexChanged(this.ComboBoxl_Arr_P3);
		}

		// Token: 0x06000373 RID: 883 RVA: 0x0005C518 File Offset: 0x0005A718
		private void comboBox28_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.comboBoxX2_SelectedIndexChanged(this.ComboBoxl_Arr_P3);
		}

		// Token: 0x06000374 RID: 884 RVA: 0x0005C528 File Offset: 0x0005A728
		private void button6_Click(object sender, EventArgs e)
		{
			string currStr = this.ChgChStringXPro(this.ComboBoxl_Arr_P3, this.TextBoxl_Arr_P3, this.CheckBox_Arr_P3);
			Class1.SavOneChgDatPro(currStr, 207, this.GiFileName1);
			base.Close();
		}

		// Token: 0x06000375 RID: 885 RVA: 0x0005C568 File Offset: 0x0005A768
		private void button5_Click(object sender, EventArgs e)
		{
			base.Close();
		}

		// Token: 0x06000376 RID: 886 RVA: 0x0005C572 File Offset: 0x0005A772
		private void textBox8_Enter(object sender, EventArgs e)
		{
			this.textBoxX_Enter(sender, e, this.TextBoxl_Arr_P4, 3);
		}

		// Token: 0x06000377 RID: 887 RVA: 0x0005C585 File Offset: 0x0005A785
		private void textBox8_KeyPress(object sender, KeyPressEventArgs e)
		{
			this.textBoxX_KeyPress(sender, e, this.TextBoxl_Arr_P4, this.Button_Arr_P4, 3);
		}

		// Token: 0x06000378 RID: 888 RVA: 0x0005C59E File Offset: 0x0005A79E
		private void textBox8_Leave(object sender, EventArgs e)
		{
			this.textBoxX_Leave(sender, e, this.TextBoxl_Arr_P4, 2);
		}

		// Token: 0x06000379 RID: 889 RVA: 0x0005C5B1 File Offset: 0x0005A7B1
		private void textBox7_Enter(object sender, EventArgs e)
		{
			this.textBoxX1_Enter(sender, e, this.TextBoxl_Arr_P4);
		}

		// Token: 0x0600037A RID: 890 RVA: 0x0005C5C3 File Offset: 0x0005A7C3
		private void textBox7_KeyPress(object sender, KeyPressEventArgs e)
		{
			this.textBoxX1_KeyPress(sender, e, this.TextBoxl_Arr_P4, this.Button_Arr_P4, 3);
		}

		// Token: 0x0600037B RID: 891 RVA: 0x0005C5DC File Offset: 0x0005A7DC
		private void textBox7_Leave(object sender, EventArgs e)
		{
			this.textBoxX1_Leave(sender, e, this.TextBoxl_Arr_P4, 3);
		}

		// Token: 0x0600037C RID: 892 RVA: 0x0005C5EF File Offset: 0x0005A7EF
		private void comboBox44_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.comboBoxX_SelectedIndexChanged(this.ComboBoxl_Arr_P4);
		}

		// Token: 0x0600037D RID: 893 RVA: 0x0005C5FF File Offset: 0x0005A7FF
		private void comboBox38_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.comboBoxX1_SelectedIndexChanged(this.ComboBoxl_Arr_P4);
		}

		// Token: 0x0600037E RID: 894 RVA: 0x0005C60F File Offset: 0x0005A80F
		private void comboBox39_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.comboBoxX2_SelectedIndexChanged(this.ComboBoxl_Arr_P4);
		}

		// Token: 0x0600037F RID: 895 RVA: 0x0005C620 File Offset: 0x0005A820
		private void button8_Click(object sender, EventArgs e)
		{
			string currStr = this.ChgChStringXPro(this.ComboBoxl_Arr_P4, this.TextBoxl_Arr_P4, this.CheckBox_Arr_P4);
			Class1.SavOneChgDatPro(currStr, 209, this.GiFileName1);
			base.Close();
		}

		// Token: 0x06000380 RID: 896 RVA: 0x0005C660 File Offset: 0x0005A860
		private void button7_Click(object sender, EventArgs e)
		{
			base.Close();
		}

		// Token: 0x06000381 RID: 897 RVA: 0x0005C66C File Offset: 0x0005A86C
		private void button10_Click(object sender, EventArgs e)
		{
			string currStr = this.ChgChStringXPro(this.ComboBoxl_Arr, this.TextBoxl_Arr, this.CheckBox_Arr);
			Class1.SavOneChgDatPro(currStr, 204, this.GiFileName1);
			currStr = this.ChgChStringXPro(this.ComboBoxl_Arr_P2, this.TextBoxl_Arr_P2, this.CheckBox_Arr_P2);
			Class1.SavOneChgDatPro(currStr, 206, this.GiFileName1);
			currStr = this.ChgChStringXPro(this.ComboBoxl_Arr_P3, this.TextBoxl_Arr_P3, this.CheckBox_Arr_P3);
			Class1.SavOneChgDatPro(currStr, 207, this.GiFileName1);
			currStr = this.ChgChStringXPro(this.ComboBoxl_Arr_P4, this.TextBoxl_Arr_P4, this.CheckBox_Arr_P4);
			Class1.SavOneChgDatPro(currStr, 209, this.GiFileName1);
			currStr = this.ChgChStringXPro(this.ComboBoxl_Arr_P5, this.TextBoxl_Arr_P5, this.CheckBox_Arr_P5);
			Class1.SavOneChgDatPro(currStr, 205, this.GiFileName1);
			currStr = this.ChgChStringXPro(this.ComboBoxl_Arr_P6, this.TextBoxl_Arr_P6, this.CheckBox_Arr_P6);
			Class1.SavOneChgDatPro(currStr, 208, this.GiFileName1);
			base.Close();
		}

		// Token: 0x06000382 RID: 898 RVA: 0x0005C789 File Offset: 0x0005A989
		private void button9_Click(object sender, EventArgs e)
		{
			base.Close();
		}

		// Token: 0x06000383 RID: 899 RVA: 0x0005C793 File Offset: 0x0005A993
		private void textBox4_TextChanged(object sender, EventArgs e)
		{
		}

		// Token: 0x06000384 RID: 900 RVA: 0x0005C798 File Offset: 0x0005A998
		private void button28_Click(object sender, EventArgs e)
		{
			string currStr = this.ChgChStringXPro(this.ComboBoxl_Arr_P5, this.TextBoxl_Arr_P5, this.CheckBox_Arr_P5);
			Class1.SavOneChgDatPro(currStr, 205, this.GiFileName1);
			base.Close();
		}

		// Token: 0x06000385 RID: 901 RVA: 0x0005C7D8 File Offset: 0x0005A9D8
		private void button30_Click(object sender, EventArgs e)
		{
			string currStr = this.ChgChStringXPro(this.ComboBoxl_Arr_P6, this.TextBoxl_Arr_P6, this.CheckBox_Arr_P6);
			Class1.SavOneChgDatPro(currStr, 208, this.GiFileName1);
			base.Close();
		}

		// Token: 0x06000386 RID: 902 RVA: 0x0005C818 File Offset: 0x0005AA18
		private void button29_Click(object sender, EventArgs e)
		{
			base.Close();
		}

		// Token: 0x06000387 RID: 903 RVA: 0x0005C822 File Offset: 0x0005AA22
		private void button27_Click(object sender, EventArgs e)
		{
			base.Close();
		}

		// Token: 0x0600038A RID: 906 RVA: 0x0006E11C File Offset: 0x0006C31C
		// Note: this type is marked as 'beforefieldinit'.
		static VFO_4末用()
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
			VFO_4末用.lableArrName = array;
			array = new string[2, 3];
			array[0, 0] = "信道信息";
			array[0, 1] = "模拟";
			array[0, 2] = "数字";
			array[1, 0] = "Chanel Inf";
			array[1, 1] = "Analog";
			array[1, 2] = "Digital";
			VFO_4末用.GroupBox_EngCh = array;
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
			VFO_4末用.ChekcBox_EngCh = array;
			array = new string[2, 2];
			array[0, 0] = "确定";
			array[0, 1] = "取消";
			array[1, 0] = "Enter";
			array[1, 1] = "Cancel";
			VFO_4末用.Button_EngCh = array;
		}

		// Token: 0x04000444 RID: 1092
		private Label[] Label_Arr;

		// Token: 0x04000445 RID: 1093
		private ComboBox[] ComboBoxl_Arr;

		// Token: 0x04000446 RID: 1094
		private TextBox[] TextBoxl_Arr;

		// Token: 0x04000447 RID: 1095
		private CheckBox[] CheckBox_Arr;

		// Token: 0x04000448 RID: 1096
		private Button[] Button_Arr;

		// Token: 0x04000449 RID: 1097
		private GroupBox[] GroupBox_Arr_P1;

		// Token: 0x0400044A RID: 1098
		private Label[] Label_Arr_P1;

		// Token: 0x0400044B RID: 1099
		private ComboBox[] ComboBoxl_Arr_P1;

		// Token: 0x0400044C RID: 1100
		private TextBox[] TextBoxl_Arr_P1;

		// Token: 0x0400044D RID: 1101
		private CheckBox[] CheckBox_Arr_P1;

		// Token: 0x0400044E RID: 1102
		private Button[] Button_Arr_P1;

		// Token: 0x0400044F RID: 1103
		private Label[] Label_Arr_P2;

		// Token: 0x04000450 RID: 1104
		private ComboBox[] ComboBoxl_Arr_P2;

		// Token: 0x04000451 RID: 1105
		private TextBox[] TextBoxl_Arr_P2;

		// Token: 0x04000452 RID: 1106
		private CheckBox[] CheckBox_Arr_P2;

		// Token: 0x04000453 RID: 1107
		private Button[] Button_Arr_P2;

		// Token: 0x04000454 RID: 1108
		private GroupBox[] GroupBox_Arr_P2;

		// Token: 0x04000455 RID: 1109
		private Label[] Label_Arr_P3;

		// Token: 0x04000456 RID: 1110
		private ComboBox[] ComboBoxl_Arr_P3;

		// Token: 0x04000457 RID: 1111
		private TextBox[] TextBoxl_Arr_P3;

		// Token: 0x04000458 RID: 1112
		private CheckBox[] CheckBox_Arr_P3;

		// Token: 0x04000459 RID: 1113
		private Button[] Button_Arr_P3;

		// Token: 0x0400045A RID: 1114
		private GroupBox[] GroupBox_Arr_P3;

		// Token: 0x0400045B RID: 1115
		private Label[] Label_Arr_P4;

		// Token: 0x0400045C RID: 1116
		private ComboBox[] ComboBoxl_Arr_P4;

		// Token: 0x0400045D RID: 1117
		private TextBox[] TextBoxl_Arr_P4;

		// Token: 0x0400045E RID: 1118
		private CheckBox[] CheckBox_Arr_P4;

		// Token: 0x0400045F RID: 1119
		private Button[] Button_Arr_P4;

		// Token: 0x04000460 RID: 1120
		private GroupBox[] GroupBox_Arr_P4;

		// Token: 0x04000461 RID: 1121
		private Label[] Label_Arr_P5;

		// Token: 0x04000462 RID: 1122
		private ComboBox[] ComboBoxl_Arr_P5;

		// Token: 0x04000463 RID: 1123
		private TextBox[] TextBoxl_Arr_P5;

		// Token: 0x04000464 RID: 1124
		private CheckBox[] CheckBox_Arr_P5;

		// Token: 0x04000465 RID: 1125
		private Button[] Button_Arr_P5;

		// Token: 0x04000466 RID: 1126
		private GroupBox[] GroupBox_Arr_P5;

		// Token: 0x04000467 RID: 1127
		private Label[] Label_Arr_P6;

		// Token: 0x04000468 RID: 1128
		private ComboBox[] ComboBoxl_Arr_P6;

		// Token: 0x04000469 RID: 1129
		private TextBox[] TextBoxl_Arr_P6;

		// Token: 0x0400046A RID: 1130
		private CheckBox[] CheckBox_Arr_P6;

		// Token: 0x0400046B RID: 1131
		private Button[] Button_Arr_P6;

		// Token: 0x0400046C RID: 1132
		private GroupBox[] GroupBox_Arr_P6;

		// Token: 0x0400046D RID: 1133
		public string GiFileName1 = "8890D_TempFile.icf";

		// Token: 0x0400046E RID: 1134
		private string GiRxFreTemp;

		// Token: 0x0400046F RID: 1135
		private string GiShiftFreTemp;

		// Token: 0x04000470 RID: 1136
		public static string[,] lableArrName;

		// Token: 0x04000471 RID: 1137
		public static string[,] GroupBox_EngCh;

		// Token: 0x04000472 RID: 1138
		public static string[,] ChekcBox_EngCh;

		// Token: 0x04000473 RID: 1139
		public static string[,] Button_EngCh;

		// Token: 0x04000474 RID: 1140
		private string[,] MessBoxName;
	}
}
