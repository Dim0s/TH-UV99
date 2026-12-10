using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace _8890DTest
{
	// Token: 0x0200001C RID: 28
	public partial class 公共控件操作 : Form
	{
		// Token: 0x060003D6 RID: 982 RVA: 0x000730C8 File Offset: 0x000712C8
		public 公共控件操作()
		{
			this.InitializeComponent();
		}

		// Token: 0x060003D7 RID: 983 RVA: 0x000730E1 File Offset: 0x000712E1
		public static void TextBoxResPro(TextBox Textbo, int length, string name)
		{
			Textbo.Text = name;
			Textbo.MaxLength = length;
			Textbo.TextAlign = HorizontalAlignment.Center;
			Textbo.Visible = true;
		}

		// Token: 0x060003D8 RID: 984 RVA: 0x00073104 File Offset: 0x00071304
		public static void ComBoxResPro(ComboBox ComboBo, int Index)
		{
			ComboBo.SelectedIndex = Index;
			ComboBo.DropDownStyle = ComboBoxStyle.DropDownList;
			ComboBo.Visible = true;
		}

		// Token: 0x060003D9 RID: 985 RVA: 0x00073120 File Offset: 0x00071320
		public static void Load_CmbBoxNumberPro(ComboBox cmbHelp, int NumberStep, int BegainNumber, int Number)
		{
			for (int i = 0; i <= Number; i++)
			{
				cmbHelp.Items.Add(BegainNumber.ToString());
				BegainNumber += NumberStep;
			}
			公共控件操作.ComBoxResPro(cmbHelp, 0);
		}

		// Token: 0x060003DA RID: 986 RVA: 0x00073164 File Offset: 0x00071364
		public static void Load_CmbBoxNPro(ComboBox cmbHelp, string[] StrArr, int Number)
		{
			for (int i = 0; i <= Number; i++)
			{
				cmbHelp.Items.Add(StrArr[i]);
			}
			公共控件操作.ComBoxResPro(cmbHelp, 0);
		}

		// Token: 0x060003DB RID: 987 RVA: 0x0007319C File Offset: 0x0007139C
		public static void load_CmbBoxNProEng_Ch1(ComboBox cmbHelp, string[,] StrArr, int Number)
		{
			for (int i = 0; i <= Number; i++)
			{
				cmbHelp.Items.Add(StrArr[Class1.English_En, i]);
			}
			公共控件操作.ComBoxResPro(cmbHelp, 0);
		}

		// Token: 0x060003DC RID: 988 RVA: 0x000731E0 File Offset: 0x000713E0
		public static void SetCombo_XListProEng_Ch(ComboBox comboBox_x, string[,] ArrTemp, string StringTemp, bool AddEn)
		{
			int num = 0;
			if (AddEn)
			{
				comboBox_x.Items.Clear();
			}
			for (int i = 0; i < ArrTemp.GetLength(1); i++)
			{
				if (AddEn)
				{
					comboBox_x.Items.Add(ArrTemp[Class1.English_En, i]);
				}
				if (ArrTemp[Class1.English_En, i] == StringTemp)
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

		// Token: 0x060003DD RID: 989 RVA: 0x00073278 File Offset: 0x00071478
		public static int GetCombo_XListPro_Eng_Ch(string[,] ArrTemp, string StringTemp)
		{
			byte b = 0;
			byte b2 = 0;
			while ((int)b2 < ArrTemp.GetLength(1))
			{
				if (ArrTemp[Class1.English_En, (int)b2] == StringTemp)
				{
					b = b2;
				}
				b2 += 1;
			}
			if ((int)b >= ArrTemp.Length)
			{
				b = 0;
			}
			return (int)b;
		}

		// Token: 0x060003DE RID: 990 RVA: 0x000732D0 File Offset: 0x000714D0
		public static void DataGridViewResPro(DataGridView GridViewName)
		{
			GridViewName.Dock = DockStyle.Fill;
			GridViewName.RowHeadersVisible = false;
			GridViewName.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
			GridViewName.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
			GridViewName.Dock = DockStyle.Fill;
			GridViewName.AllowUserToResizeColumns = false;
			GridViewName.AllowUserToResizeRows = false;
		}

		// Token: 0x060003DF RID: 991 RVA: 0x00073324 File Offset: 0x00071524
		public static void DataGridViewColumnAddPro(DataGridView GridViewName, DataGridViewTextBoxColumn acCode, string name)
		{
			acCode.HeaderText = name;
			acCode.Width = 100;
			acCode.Name = "item";
			acCode.DataPropertyName = "item";
			acCode.ReadOnly = true;
			acCode.SortMode = DataGridViewColumnSortMode.NotSortable;
			GridViewName.Columns.Add(acCode);
		}

		// Token: 0x060003E0 RID: 992 RVA: 0x00073378 File Offset: 0x00071578
		public static void numericUpDown_ValueChanged(NumericUpDown numericUpDownx)
		{
			if (numericUpDownx.Value == numericUpDownx.Maximum)
			{
				numericUpDownx.Value = numericUpDownx.Minimum + 1m;
			}
			else if (numericUpDownx.Value == numericUpDownx.Minimum)
			{
				numericUpDownx.Value = numericUpDownx.Maximum -1m;
			}
		}

		// Token: 0x060003E1 RID: 993 RVA: 0x000733DC File Offset: 0x000715DC
		public static void numericUpDownXRes(NumericUpDown numericUpDownx, int Maximum, int Minimum, int Value)
		{
			numericUpDownx.Maximum = Maximum;
			numericUpDownx.Minimum = Minimum;
			numericUpDownx.Value = Value;
		}

		// Token: 0x060003E2 RID: 994 RVA: 0x00073408 File Offset: 0x00071608
		public static int LookCombo_XAddPro(ComboBox comboBox_x, string[] ArrTemp, string StringTemp)
		{
			int num = ArrTemp.Length;
			for (int i = 0; i < ArrTemp.Length; i++)
			{
				if (ArrTemp[i] == StringTemp)
				{
					num = i;
					break;
				}
				double num2;
				try
				{
					StringTemp = Class2.DoubleDataChgPro(StringTemp);
					num2 = Convert.ToDouble(StringTemp);
				}
				catch
				{
					num2 = 0.0;
				}
				double num3;
				try
				{
					ArrTemp[i] = Class2.DoubleDataChgPro(ArrTemp[i]);
					num3 = Convert.ToDouble(ArrTemp[i]);
				}
				catch
				{
					num3 = 0.0;
				}
				if (num2 < num3)
				{
					num = i - 1;
					break;
				}
			}
			if (num >= ArrTemp.Length)
			{
				num = 0;
			}
			return num;
		}

		// Token: 0x060003E3 RID: 995 RVA: 0x000734DC File Offset: 0x000716DC
		public static void LookCombo_XAdd_QtTDqtPro(ComboBox comboBox_x, string StrTemp)
		{
			string a = StrTemp.Substring(StrTemp.Length - 1, 1);
			if (a == "N" || a == "n" || a == "I" || a == "i")
			{
				string stringTemp = StrTemp.Substring(0, StrTemp.Length - 1);
				int num = 公共控件操作.LookCombo_XAddPro(comboBox_x, Class1.DcsTone, stringTemp);
				if (a == "I" || a == "i")
				{
					comboBox_x.SelectedIndex = num + 155;
				}
				else
				{
					comboBox_x.SelectedIndex = num + 51;
				}
			}
			else
			{
				comboBox_x.SelectedIndex = 公共控件操作.LookCombo_XAddPro(comboBox_x, Class1.CtcTone, StrTemp);
			}
		}

		// Token: 0x060003E4 RID: 996 RVA: 0x000735A7 File Offset: 0x000717A7
		private void PubContrl_Load(object sender, EventArgs e)
		{
			base.Icon = new Icon(Class1.MainFilePath + "logo.ico");
		}

		// Token: 0x060003E5 RID: 997 RVA: 0x000735C8 File Offset: 0x000717C8
		public static int LookCombo_XAddProAll(string[] ArrTemp, string StringTemp)
		{
			int num = ArrTemp.Length;
			for (int i = 0; i < ArrTemp.Length; i++)
			{
				if (ArrTemp[i] == StringTemp)
				{
					num = i;
					break;
				}
			}
			if (num >= ArrTemp.Length)
			{
				num = 0;
			}
			return num;
		}

		// Token: 0x060003E6 RID: 998 RVA: 0x00073614 File Offset: 0x00071814
		public static void LookCombo_XAddPtPro(ComboBox comboBox_x, string[] ArrTemp, string StringTemp)
		{
			int num = ArrTemp.Length;
			for (int i = 0; i < ArrTemp.Length; i++)
			{
				if (ArrTemp[i] == StringTemp)
				{
					num = i;
					break;
				}
				double num2;
				try
				{
					StringTemp = Class2.DoubleDataChgPro(StringTemp);
					num2 = Convert.ToDouble(StringTemp);
				}
				catch
				{
					num2 = 0.0;
				}
				double num3;
				try
				{
					ArrTemp[i] = Class2.DoubleDataChgPro(ArrTemp[i]);
					num3 = Convert.ToDouble(ArrTemp[i]);
				}
				catch
				{
					num3 = 0.0;
				}
				if (num2 == num3)
				{
					num = i;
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

		// Token: 0x040006F2 RID: 1778
		public static string[] ConSpeChar = new string[]
		{
			"A",
			"B",
			"C",
			"D",
			"*",
			"#"
		};
	}
}
