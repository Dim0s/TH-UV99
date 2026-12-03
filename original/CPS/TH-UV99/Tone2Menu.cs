using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace _8890DTest
{
	// Token: 0x02000020 RID: 32
	public partial class Tone2Menu : Form
	{
		// Token: 0x06000426 RID: 1062 RVA: 0x0007C50C File Offset: 0x0007A70C
		public Tone2Menu()
		{
			string[,] array = new string[2, 2];
			array[0, 0] = "当前频率超出范围  [300HZ,3116HZ]！";
			array[0, 1] = "行数据非法！";
			array[1, 0] = "Frequency Out Off Rang  [300HZ,3116HZ]!";
			array[1, 1] = "Line Data Error!";
			this.MessBoxName = array;
			//base..ctor();
			this.InitializeComponent();
			base.StartPosition = FormStartPosition.CenterScreen;
		}

		// Token: 0x06000427 RID: 1063 RVA: 0x0007C614 File Offset: 0x0007A814
		private void DataGridViewColumnAddPro(DataGridViewTextBoxColumn acCode, string name)
		{
			acCode.HeaderText = name;
			acCode.Width = 100;
			acCode.Name = "item";
			acCode.DataPropertyName = "item";
			acCode.ReadOnly = true;
			acCode.SortMode = DataGridViewColumnSortMode.NotSortable;
			this.dataGridView1.Columns.Add(acCode);
		}

		// Token: 0x06000428 RID: 1064 RVA: 0x0007C670 File Offset: 0x0007A870
		private void loadDataGridViewPro()
		{
			this.dataGridView1.RowHeadersVisible = false;
			this.dataGridView1.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
			this.dataGridView1.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
			this.dataGridView1.Dock = DockStyle.Fill;
			this.dataGridView1.AllowUserToResizeColumns = false;
			this.dataGridView1.AllowUserToResizeRows = false;
			DataGridViewTextBoxColumn dataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
			DataGridViewTextBoxColumn acCode = new DataGridViewTextBoxColumn();
			DataGridViewTextBoxColumn acCode2 = new DataGridViewTextBoxColumn();
			DataGridViewTextBoxColumn acCode3 = new DataGridViewTextBoxColumn();
			this.DataGridViewColumnAddPro(dataGridViewTextBoxColumn, Tone2Menu.DataGridName[Class1.English_En, 0]);
			dataGridViewTextBoxColumn.Width = 40;
			this.DataGridViewColumnAddPro(acCode, Tone2Menu.DataGridName[Class1.English_En, 1]);
			this.DataGridViewColumnAddPro(acCode2, Tone2Menu.DataGridName[Class1.English_En, 2]);
			this.DataGridViewColumnAddPro(acCode3, Tone2Menu.DataGridName[Class1.English_En, 3]);
			this.dataGridView1.Rows.Add(15);
			for (int i = 0; i <= 15; i++)
			{
				this.dataGridView1.Rows[i].Cells[0].Value = i + 1;
				this.dataGridView1.Rows[i].Cells[1].Value = "";
				this.dataGridView1.Rows[i].Cells[2].Value = "";
				this.dataGridView1.Rows[i].Cells[3].Value = "";
				if (i == 0)
				{
					this.dataGridView1.Rows[i].Cells[1].Value = "666.0";
					this.dataGridView1.Rows[i].Cells[2].Value = "2222.0";
					this.dataGridView1.Rows[i].Cells[3].Value = "2T-01";
				}
			}
		}

		// Token: 0x06000429 RID: 1065 RVA: 0x0007C8BA File Offset: 0x0007AABA
		private void TextBoxResPro(TextBox Textbo, int length, string name)
		{
			Textbo.Text = name;
			Textbo.MaxLength = length;
			Textbo.TextAlign = HorizontalAlignment.Center;
			Textbo.Visible = true;
		}

		// Token: 0x0600042A RID: 1066 RVA: 0x0007C8DD File Offset: 0x0007AADD
		private void ComBoxResPro(ComboBox ComboBo, int Index)
		{
			ComboBo.SelectedIndex = Index;
			ComboBo.DropDownStyle = ComboBoxStyle.DropDownList;
			ComboBo.Visible = true;
		}

		// Token: 0x0600042B RID: 1067 RVA: 0x0007C8F8 File Offset: 0x0007AAF8
		private void load_GroupBox1Pro()
		{
			this.TextBoxResPro(this.textBox1, 6, "");
			this.textBox1.Visible = false;
			this.loadDataGridViewPro();
		}

		// Token: 0x0600042C RID: 1068 RVA: 0x0007C924 File Offset: 0x0007AB24
		private void CmbAdd_50_500MS_Pro(ComboBox cmbHelp)
		{
			for (int i = 5; i <= 100; i++)
			{
				string item = i + "00";
				cmbHelp.Items.Add(item);
			}
		}

		// Token: 0x0600042D RID: 1069 RVA: 0x0007C968 File Offset: 0x0007AB68
		private void CmbAdd_0_2000MS_Pro(ComboBox cmbHelp)
		{
			for (int i = 0; i <= 20; i++)
			{
				string item = i + "00";
				cmbHelp.Items.Add(item);
			}
		}

		// Token: 0x0600042E RID: 1070 RVA: 0x0007C9AC File Offset: 0x0007ABAC
		private void CmbAdd_0_25S_Pro(ComboBox cmbHelp)
		{
			for (int i = 0; i <= 25; i++)
			{
				cmbHelp.Items.Add(i);
			}
		}

		// Token: 0x0600042F RID: 1071 RVA: 0x0007C9E2 File Offset: 0x0007ABE2
		private void load_CmbSepaKPro()
		{
			this.CmbAdd_50_500MS_Pro(this.CmbSepa);
			this.ComBoxResPro(this.CmbSepa, 5);
		}

		// Token: 0x06000430 RID: 1072 RVA: 0x0007CA00 File Offset: 0x0007AC00
		private void load_CmbSendTmPro()
		{
			this.CmbAdd_50_500MS_Pro(this.CmbSendTm);
			this.ComBoxResPro(this.CmbSendTm, 0);
		}

		// Token: 0x06000431 RID: 1073 RVA: 0x0007CA1E File Offset: 0x0007AC1E
		private void load_CmbFirTmPro()
		{
			this.CmbAdd_50_500MS_Pro(this.CmbFirTm);
			this.ComBoxResPro(this.CmbFirTm, 0);
		}

		// Token: 0x06000432 RID: 1074 RVA: 0x0007CA3C File Offset: 0x0007AC3C
		private void load_CmbResTmPro()
		{
			this.CmbAdd_0_25S_Pro(this.CmbResTm);
			this.ComBoxResPro(this.CmbResTm, 10);
		}

		// Token: 0x06000433 RID: 1075 RVA: 0x0007CA5B File Offset: 0x0007AC5B
		private void load_CmbPttKPro()
		{
			公共控件操作.Load_CmbBoxNPro(this.CmbPttK, this.Con2ToneDecKind, 14);
		}

		// Token: 0x06000434 RID: 1076 RVA: 0x0007CA72 File Offset: 0x0007AC72
		private void load_CmbGroupCodePro()
		{
			this.CmbAdd_0_2000MS_Pro(this.CmbGroupCode);
			this.ComBoxResPro(this.CmbGroupCode, 10);
		}

		// Token: 0x06000435 RID: 1077 RVA: 0x0007CA94 File Offset: 0x0007AC94
		private void load_GroBox1_LabelPro()
		{
			for (int i = 0; i <= 11; i++)
			{
				this.Label_Arr[i].Text = Tone2Menu.lableArrName[Class1.English_En, i];
			}
		}

		// Token: 0x06000436 RID: 1078 RVA: 0x0007CAD8 File Offset: 0x0007ACD8
		private void load_GroBox1_CheckBoxPro()
		{
			for (int i = 0; i <= 0; i++)
			{
				this.CheckBox_Arr[i].Text = Tone2Menu.ChekcBox_EngCh[Class1.English_En, i];
			}
		}

		// Token: 0x06000437 RID: 1079 RVA: 0x0007CB1C File Offset: 0x0007AD1C
		private void load_GroBox1_ButtonPro()
		{
			for (int i = 0; i <= 1; i++)
			{
				this.Button_Arr[i].Text = Tone2Menu.Button_EngCh[Class1.English_En, i];
			}
		}

		// Token: 0x06000438 RID: 1080 RVA: 0x0007CB60 File Offset: 0x0007AD60
		private void load_GroBox1_comboBoxPro()
		{
			this.load_CmbPttKPro();
			公共控件操作.load_CmbBoxNProEng_Ch1(this.CmbAckK, Class1.ConAckKind_EngCh, Class1.ConAckKind_EngCh.GetLength(1) - 1);
			this.load_CmbSendTmPro();
			this.load_CmbFirTmPro();
			this.load_CmbSepaKPro();
			this.load_CmbGroupCodePro();
			this.load_CmbResTmPro();
		}

		// Token: 0x06000439 RID: 1081 RVA: 0x0007CBB8 File Offset: 0x0007ADB8
		private void load_GroupBox2Pro()
		{
			this.load_GroBox1_LabelPro();
			this.load_GroBox1_CheckBoxPro();
			this.load_GroBox1_ButtonPro();
			this.load_GroBox1_comboBoxPro();
			this.TextBoxResPro(this.textBox2, 6, "666.0");
			this.TextBoxResPro(this.textBox3, 6, "2222.0");
			this.TextBoxResPro(this.textBox5, 6, "626.5");
			this.textBox5.Enabled = false;
			this.TextBoxResPro(this.textBox6, 6, "2043.8");
			this.textBox6.Enabled = false;
			公共控件操作.numericUpDownXRes(this.numericUpDown1, 17, 0, 1);
		}

		// Token: 0x0600043A RID: 1082 RVA: 0x0007CC58 File Offset: 0x0007AE58
		private void Dis2ToneRxDataPro(string Datastr)
		{
			string strTemp = Datastr.Substring(0, 4);
			string strTemp2 = Datastr.Substring(4, 4);
			string strTemp3 = Datastr.Substring(8, 4);
			string strTemp4 = Datastr.Substring(12, 4);
			string value = Datastr.Substring(16, 2);
			string value2 = Datastr.Substring(18, 2);
			string value3 = Datastr.Substring(20, 2);
			string value4 = Datastr.Substring(22, 2);
			string value5 = Datastr.Substring(24, 2);
			string value6 = Datastr.Substring(26, 2);
			try
			{
				string text = Class2.StringChgFrePro(strTemp, 1);
				this.textBox2.Text = text;
				text = Class2.StringChgFrePro(strTemp2, 1);
				this.textBox3.Text = text;
				text = Class2.StringChgFrePro(strTemp3, 1);
				this.textBox5.Text = text;
				text = Class2.StringChgFrePro(strTemp4, 1);
				this.textBox6.Text = text;
				int num = Convert.ToInt32(value, 16);
				int num2 = num & 15;
				this.CmbPttK.SelectedIndex = num2;
				num2 = (num & 48);
				num2 >>= 4;
				this.CmbAckK.SelectedIndex = num2;
				num2 = (num & 64);
				if (0 != num2)
				{
					this.checkBox1.Checked = true;
				}
				else
				{
					this.checkBox1.Checked = false;
				}
				num = Convert.ToInt32(value2, 16);
				num2 = (num & 127);
				this.CmbSendTm.SelectedIndex = num2;
				num = Convert.ToInt32(value3, 16);
				num2 = (num & 127);
				this.CmbFirTm.SelectedIndex = num2;
				num = Convert.ToInt32(value4, 16);
				num2 = (num & 127);
				this.CmbSepa.SelectedIndex = num2;
				num = Convert.ToInt32(value5, 16);
				num2 = (num & 31);
				this.CmbGroupCode.SelectedIndex = num2;
				num = Convert.ToInt32(value6, 16);
				num2 = (num & 31);
				this.CmbResTm.SelectedIndex = num2;
			}
			catch
			{
				string text2 = this.MessBoxName[Class1.English_En, 1];
				MessageBox.Show(text2, Class1.RadioName);
			}
		}

		// Token: 0x0600043B RID: 1083 RVA: 0x0007CE78 File Offset: 0x0007B078
		private void Dis2ToneTxDataPro(string[] DtmfCh)
		{
			try
			{
				for (int i = 0; i <= 15; i++)
				{
					bool flag;
					if (i <= 7)
					{
						flag = Class2.UseFulChkPro(DtmfCh[16], i);
					}
					else
					{
						flag = Class2.UseFulChkPro(DtmfCh[17], i - 8);
					}
					if (!flag)
					{
						this.dataGridView1.Rows[i].Cells[1].Value = "";
						this.dataGridView1.Rows[i].Cells[2].Value = "";
						this.dataGridView1.Rows[i].Cells[3].Value = "";
					}
					else
					{
						string text = DtmfCh[i].Substring(0, 4);
						text = Class2.StringChgFrePro(text, 1);
						this.dataGridView1.Rows[i].Cells[1].Value = text;
						text = DtmfCh[i].Substring(4, 4);
						if (text == "2020")
						{
							text = "";
						}
						else
						{
							text = Class2.StringChgFrePro(text, 1);
						}
						this.dataGridView1.Rows[i].Cells[2].Value = text;
						if (this.dataGridView1.Rows[i].Cells[1].Value.ToString() == "" && this.dataGridView1.Rows[i].Cells[2].Value.ToString() == "")
						{
							this.dataGridView1.Rows[i].Cells[3].Value = "";
						}
						else
						{
							text = DtmfCh[i].Substring(21, 1);
							int num = Convert.ToInt32(text, 16);
							num <<= 1;
							text = DtmfCh[i].Substring(8, num);
							text = Class2.StringChNamePro(text);
							if (text == "            ")
							{
								text = "";
							}
							this.dataGridView1.Rows[i].Cells[3].Value = text;
						}
					}
				}
			}
			catch
			{
				string text2 = this.MessBoxName[Class1.English_En, 1];
				MessageBox.Show(text2, Class1.RadioName);
			}
		}

		// Token: 0x0600043C RID: 1084 RVA: 0x0007D120 File Offset: 0x0007B320
		private string GetOneToneChStringPro(string[] n, int i)
		{
			int num = Class1.Tone2BegAddr / Class1.ConOneRowDatCt;
			num += Class1.ConOneTone2ChDatCt * i / Class1.ConOneRowDatCt;
			string text = n[Class1.FielBegRow + num];
			string text2 = text.Substring(Class1.ConUseChDatSta + 1, text.Length - Class1.ConUseChDatSta - 1);
			text = n[Class1.FielBegRow + num + 1];
			text2 += text.Substring(Class1.ConUseChDatSta + 1, text.Length - Class1.ConUseChDatSta - 1);
			num = Class1.ConOneTone2ChDatCt * i % Class1.ConOneRowDatCt;
			num <<= 1;
			return text2.Substring(num, 2 * Class1.ConOneTone2ChDatCt);
		}

		// Token: 0x0600043D RID: 1085 RVA: 0x0007D1C4 File Offset: 0x0007B3C4
		private void LoadToneFileDataDisPro()
		{
			string text = Class1.ReadFileDataPro(this.GiFileName2);
			string[] array = text.Split(new char[]
			{
				'\r'
			});
			string[] array2 = new string[18];
			for (int i = 0; i <= 15; i++)
			{
				array2[i] = this.GetOneToneChStringPro(array, i);
			}
			int num = Class1.Tone2RxAddr / Class1.ConOneRowDatCt;
			string text2 = array[Class1.FielBegRow + num];
			text2 = Class2.AutoAdd_n_Pro(text2);
			text2 = text2.Substring(Class1.ConUseChDatSta + 1, text2.Length - Class1.ConUseChDatSta - 1);
			array2[16] = text2.Substring(28, 2);
			array2[17] = text2.Substring(30, 2);
			this.Dis2ToneRxDataPro(text2);
			num = Class1.ConSetBegAddr / Class1.ConOneRowDatCt;
			text = array[Class1.FielBegRow + num];
			text = Class2.AutoAdd_n_Pro(text);
			text2 = text.Substring(46, 1);
			num = Convert.ToInt32(text2, 16);
			this.numericUpDown1.Value = num + 1;
			this.Dis2ToneTxDataPro(array2);
		}

		// Token: 0x0600043E RID: 1086 RVA: 0x0007D2D4 File Offset: 0x0007B4D4
		private void SetContrlAs_arrPro()
		{
			this.Label_Arr = new Label[23];
			this.Label_Arr[0] = this.label9;
			this.Label_Arr[1] = this.label2;
			this.Label_Arr[2] = this.label14;
			this.Label_Arr[3] = this.label15;
			this.Label_Arr[4] = this.label6;
			this.Label_Arr[5] = this.label16;
			this.Label_Arr[6] = this.label3;
			this.Label_Arr[7] = this.label11;
			this.Label_Arr[8] = this.label1;
			this.Label_Arr[9] = this.label8;
			this.Label_Arr[10] = this.label13;
			this.Label_Arr[11] = this.label7;
			this.ComboBoxl_Arr = new ComboBox[14];
			this.ComboBoxl_Arr[0] = this.CmbPttK;
			this.ComboBoxl_Arr[1] = this.CmbAckK;
			this.ComboBoxl_Arr[2] = this.CmbSendTm;
			this.ComboBoxl_Arr[3] = this.CmbFirTm;
			this.ComboBoxl_Arr[4] = this.CmbSepa;
			this.ComboBoxl_Arr[5] = this.CmbGroupCode;
			this.ComboBoxl_Arr[6] = this.CmbResTm;
			this.TextBoxl_Arr = new TextBox[5];
			this.TextBoxl_Arr[0] = this.textBox1;
			this.TextBoxl_Arr[1] = this.textBox2;
			this.TextBoxl_Arr[2] = this.textBox3;
			this.TextBoxl_Arr[3] = this.textBox5;
			this.TextBoxl_Arr[4] = this.textBox6;
			this.CheckBox_Arr = new CheckBox[6];
			this.CheckBox_Arr[0] = this.checkBox1;
			this.GroupBox_Arr = new GroupBox[3];
			this.GroupBox_Arr[0] = this.groupBox1;
			this.GroupBox_Arr[1] = this.groupBox4;
			this.GroupBox_Arr[2] = this.groupBox3;
			this.Button_Arr = new Button[2];
			this.Button_Arr[0] = this.button1;
			this.Button_Arr[1] = this.button2;
		}

		// Token: 0x0600043F RID: 1087 RVA: 0x0007D4D4 File Offset: 0x0007B6D4
		private void Tone2Menu_Load(object sender, EventArgs e)
		{
			base.Icon = new Icon(Class1.MainFilePath + "logo.ico");
			this.SetContrlAs_arrPro();
			this.load_GroupBox1Pro();
			this.load_GroupBox2Pro();
			for (int i = 0; i <= 2; i++)
			{
				this.GroupBox_Arr[i].Text = Tone2Menu.GroupBox_EngCh[Class1.English_En, i];
			}
			this.LoadToneFileDataDisPro();
			this.CmbAckK.Visible = false;
			this.label2.Visible = false;
		}

		// Token: 0x06000440 RID: 1088 RVA: 0x0007D568 File Offset: 0x0007B768
		private string GetDtmfChUseFulStringPro()
		{
			string text = "";
			for (int i = 0; i <= 15; i++)
			{
				if (this.dataGridView1.Rows[i].Cells[1].Value == null)
				{
					this.dataGridView1.Rows[i].Cells[1].Value = "";
				}
				if (this.dataGridView1.Rows[i].Cells[2].Value == null)
				{
					this.dataGridView1.Rows[i].Cells[2].Value = "";
				}
				if (this.dataGridView1.Rows[i].Cells[1].Value.ToString() == "" && this.dataGridView1.Rows[i].Cells[2].Value.ToString() == "")
				{
					text += "0";
				}
				else
				{
					text += "1";
				}
			}
			return Class2.GetChUseFulStringPro(16, text);
		}

		// Token: 0x06000441 RID: 1089 RVA: 0x0007D6D0 File Offset: 0x0007B8D0
		private string Get2ToneRxDataStringPro()
		{
			string[] array = new string[11];
			string text = this.textBox2.Text;
			array[0] = Class2.ChgToneToDataPro(text);
			text = this.textBox3.Text;
			array[1] = Class2.ChgToneToDataPro(text);
			text = this.textBox5.Text;
			array[2] = Class2.ChgToneToDataPro(text);
			text = this.textBox6.Text;
			array[3] = Class2.ChgToneToDataPro(text);
			int selectedIndex = this.CmbPttK.SelectedIndex;
			int num = this.CmbAckK.SelectedIndex;
			int num2 = Class2.ChgBoolToDatPro(this.checkBox1.Checked);
			int num3 = selectedIndex;
			num <<= 4;
			num3 |= num;
			num2 <<= 6;
			num3 |= num2;
			array[4] = Class1.DataToHexStr((long)num3);
			num3 = this.CmbSendTm.SelectedIndex;
			array[5] = Class1.DataToHexStr((long)num3);
			num3 = this.CmbFirTm.SelectedIndex;
			array[6] = Class1.DataToHexStr((long)num3);
			num3 = this.CmbSepa.SelectedIndex;
			array[7] = Class1.DataToHexStr((long)num3);
			num3 = this.CmbGroupCode.SelectedIndex;
			array[8] = Class1.DataToHexStr((long)num3);
			num3 = this.CmbResTm.SelectedIndex;
			array[9] = Class1.DataToHexStr((long)num3);
			array[10] = this.GetDtmfChUseFulStringPro();
			for (int i = 1; i <= 10; i++)
			{
				array[0] = array[0] + array[i];
			}
			text = Class1.Chga_z_ToA_Z(array[0]);
			return text + "20202020202020202020202020202020";
		}

		// Token: 0x06000442 RID: 1090 RVA: 0x0007D848 File Offset: 0x0007BA48
		private string Get2ToneChDataStringPro()
		{
			string[] array = new string[16];
			array[0] = "";
			string text;
			for (int i = 0; i <= 15; i++)
			{
				if (this.dataGridView1.Rows[i].Cells[1].Value == null)
				{
					this.dataGridView1.Rows[i].Cells[1].Value = "";
				}
				if (this.dataGridView1.Rows[i].Cells[2].Value == null)
				{
					this.dataGridView1.Rows[i].Cells[2].Value = "";
				}
				if (this.dataGridView1.Rows[i].Cells[3].Value == null)
				{
					this.dataGridView1.Rows[i].Cells[3].Value = "";
				}
				text = this.dataGridView1.Rows[i].Cells[1].Value.ToString();
				text = Class2.ChgToneToDataPro(text);
				string text2 = this.dataGridView1.Rows[i].Cells[2].Value.ToString();
				text += Class2.ChgToneToDataPro(text2);
				text2 = this.dataGridView1.Rows[i].Cells[3].Value.ToString();
				int length = text2.Length;
				text2 = Class2.ChgStringToAcsPro(text2, 6);
				array[i] = text + text2 + Class1.DataToHexStr((long)length);
				if (i != 0)
				{
					array[0] = array[0] + array[i];
				}
			}
			text = Class1.Chga_z_ToA_Z(array[0]);
			return text + "20202020202020202020202020202020";
		}

		// Token: 0x06000443 RID: 1091 RVA: 0x0007DA74 File Offset: 0x0007BC74
		private string GetToneDataStringPro()
		{
			string str = this.Get2ToneRxDataStringPro();
			string str2 = this.Get2ToneChDataStringPro();
			return str2 + str;
		}

		// Token: 0x06000444 RID: 1092 RVA: 0x0007DAA0 File Offset: 0x0007BCA0
		private void SavToneDataPro(string CurrStr)
		{
			string text = Class1.ReadFileDataPro(this.GiFileName2);
			string[] array = text.Split(new char[]
			{
				'\r'
			});
			int num = Class1.Tone2BegAddr / Class1.ConOneRowDatCt;
			text = array[Class1.FielBegRow + num];
			text = Class2.AutoAdd_n_Pro(text);
			num = Class1.FielBegRow + num;
			for (int i = 0; i < 7; i++)
			{
				array[num + i] = Class2.AutoAdd_n_Pro(array[num + i]);
				array[num + i] = array[num + i].Substring(0, 7) + CurrStr.Substring(64 * i, 64);
			}
			num = Class1.ConSetBegAddr / Class1.ConOneRowDatCt;
			text = array[Class1.FielBegRow + num];
			text = Class2.AutoAdd_n_Pro(text);
			int value = (int)(--this.numericUpDown1.Value);
			text = Convert.ToString(value, 16);
			text = Class1.Chga_z_ToA_Z(text);
			string text2 = array[Class1.FielBegRow + num];
			text2 = Class2.AutoAdd_n_Pro(text2);
			array[Class1.FielBegRow + num] = text2.Substring(0, 46) + text + text2.Substring(47, text2.Length - 47);
			Class1.SaveFileDataPro(this.GiFileName2, array);
		}

		// Token: 0x06000445 RID: 1093 RVA: 0x0007DBD0 File Offset: 0x0007BDD0
		private void button1_Click(object sender, EventArgs e)
		{
			string toneDataStringPro = this.GetToneDataStringPro();
			this.SavToneDataPro(toneDataStringPro);
			base.Close();
		}

		// Token: 0x06000446 RID: 1094 RVA: 0x0007DBF4 File Offset: 0x0007BDF4
		private void button2_Click(object sender, EventArgs e)
		{
			base.Close();
		}

		// Token: 0x06000447 RID: 1095 RVA: 0x0007DBFE File Offset: 0x0007BDFE
		private void label11_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x06000448 RID: 1096 RVA: 0x0007DC01 File Offset: 0x0007BE01
		private void groupBox1_Enter(object sender, EventArgs e)
		{
		}

		// Token: 0x06000449 RID: 1097 RVA: 0x0007DC04 File Offset: 0x0007BE04
		private string GetCurrCellText()
		{
			string result = "";
			try
			{
				int rowIndex = this.dataGridView1.SelectedCells[0].RowIndex;
				int columnIndex = this.dataGridView1.SelectedCells[0].ColumnIndex;
				result = this.dataGridView1[columnIndex, rowIndex].Value.ToString();
			}
			catch
			{
				result = "";
			}
			return result;
		}

		// Token: 0x0600044A RID: 1098 RVA: 0x0007DC84 File Offset: 0x0007BE84
		private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
		{
			int rowIndex = this.dataGridView1.CurrentCell.RowIndex;
			if (1 == this.dataGridView1.CurrentCell.ColumnIndex || 2 == this.dataGridView1.CurrentCell.ColumnIndex || 3 == this.dataGridView1.CurrentCell.ColumnIndex)
			{
				if (this.dataGridView1.CurrentCell.ColumnIndex != 1)
				{
					if (this.dataGridView1.Rows[rowIndex].Cells[1].Value.ToString() == "")
					{
						return;
					}
				}
				Rectangle cellDisplayRectangle = this.dataGridView1.GetCellDisplayRectangle(this.dataGridView1.CurrentCell.ColumnIndex, this.dataGridView1.CurrentCell.RowIndex, false);
				this.textBox1.Left = cellDisplayRectangle.Left + 3;
				this.textBox1.Top = cellDisplayRectangle.Top + 17;
				this.textBox1.Width = cellDisplayRectangle.Width;
				this.textBox1.Height = cellDisplayRectangle.Height;
				this.textBox1.MaxLength = 6;
				this.textBox1.Visible = true;
				this.textBox1.Focus();
				this.textBox1.Text = this.GetCurrCellText();
			}
			else
			{
				this.textBox1.Visible = false;
			}
		}

		// Token: 0x0600044B RID: 1099 RVA: 0x0007DE08 File Offset: 0x0007C008
		private void textBox1_KeyPress(object sender, KeyPressEventArgs e)
		{
			if (this.dataGridView1.CurrentCell.ColumnIndex == 2 || this.dataGridView1.CurrentCell.ColumnIndex == 1)
			{
				bool handled = Class1.KeyUseFul0_9ChkPro(e.KeyChar);
				e.Handled = handled;
				if (e.KeyChar == '\r')
				{
					string text = this.textBox1.Text;
					text = Class2.DataUseFulToneChk(text);
					if (text == "BandOver")
					{
						int rowIndex = this.dataGridView1.CurrentCell.RowIndex;
						string text2 = this.MessBoxName[Class1.English_En, 0];
						MessageBox.Show(text2, Class1.RadioName);
						this.textBox1.Text = this.dataGridView1.Rows[rowIndex].Cells[this.dataGridView1.CurrentCell.ColumnIndex].Value.ToString();
						this.textBox1.SelectionLength = this.textBox1.Text.Length;
						this.textBox1.Focus();
					}
					else
					{
						this.textBox1.Visible = false;
						int num = this.dataGridView1.SelectedCells[0].ColumnIndex;
						num++;
						this.dataGridView1.CurrentCell = this.dataGridView1.CurrentRow.Cells[num];
					}
				}
			}
			else if (this.dataGridView1.CurrentCell.ColumnIndex == 3)
			{
				bool handled = Class1.AsciiKeyUseFulChkPro(e.KeyChar);
				e.KeyChar = Class1.ChgChar_a_z_ToA_Z(e.KeyChar);
				e.Handled = handled;
				if (e.KeyChar == '\r')
				{
					this.textBox1.Visible = false;
					this.dataGridView1.Focus();
				}
			}
		}

		// Token: 0x0600044C RID: 1100 RVA: 0x0007E008 File Offset: 0x0007C208
		private void textBox1_Leave(object sender, EventArgs e)
		{
			string text = this.textBox1.Text;
			int rowIndex = this.dataGridView1.CurrentCell.RowIndex;
			if (this.dataGridView1.CurrentCell.ColumnIndex == 2 || this.dataGridView1.CurrentCell.ColumnIndex == 1)
			{
				text = Class2.DataUseFulToneChk(text);
				if (text == "BandOver")
				{
					rowIndex = this.dataGridView1.CurrentCell.RowIndex;
					string text2 = this.MessBoxName[Class1.English_En, 0];
					MessageBox.Show(text2, Class1.RadioName);
					this.textBox1.Text = this.dataGridView1.Rows[rowIndex].Cells[this.dataGridView1.CurrentCell.ColumnIndex].Value.ToString();
					this.textBox1.SelectionLength = this.textBox1.Text.Length;
					this.textBox1.Focus();
				}
				else
				{
					this.textBox1.Visible = false;
					if (this.dataGridView1.CurrentCell.ColumnIndex == 1)
					{
						if (this.dataGridView1.Rows[rowIndex].Cells[1].Value.ToString() == "")
						{
							this.dataGridView1.Rows[rowIndex].Cells[this.dataGridView1.CurrentCell.ColumnIndex].Value = text;
							if (text != "")
							{
								this.dataGridView1.Rows[rowIndex].Cells[3].Value = "2T-" + Class1.DataTo10Str((long)(rowIndex + 1));
							}
							else
							{
								this.dataGridView1.Rows[rowIndex].Cells[2].Value = "";
								this.dataGridView1.Rows[rowIndex].Cells[3].Value = "";
							}
						}
					}
					text = text.Replace(",", ".");
					this.dataGridView1.Rows[rowIndex].Cells[this.dataGridView1.CurrentCell.ColumnIndex].Value = text;
					if (this.dataGridView1.Rows[rowIndex].Cells[1].Value.ToString() == "")
					{
						this.dataGridView1.Rows[rowIndex].Cells[2].Value = "";
						this.dataGridView1.Rows[rowIndex].Cells[3].Value = "";
					}
					this.dataGridView1.Focus();
				}
			}
			else if (this.dataGridView1.CurrentCell.ColumnIndex == 3)
			{
				this.textBox1.Visible = false;
				if (this.dataGridView1.Rows[rowIndex].Cells[1].Value.ToString() != "")
				{
					this.dataGridView1.Rows[rowIndex].Cells[this.dataGridView1.CurrentCell.ColumnIndex].Value = text;
				}
			}
		}

		// Token: 0x0600044D RID: 1101 RVA: 0x0007E3CC File Offset: 0x0007C5CC
		private void CmbPttK_SelectedIndexChanged(object sender, EventArgs e)
		{
			switch (this.CmbPttK.SelectedIndex)
			{
			case 0:
				this.textBox2.Enabled = true;
				this.textBox3.Enabled = true;
				this.textBox5.Enabled = false;
				this.textBox6.Enabled = false;
				break;
			case 1:
				this.textBox2.Enabled = true;
				this.textBox3.Enabled = false;
				this.textBox5.Enabled = true;
				this.textBox6.Enabled = false;
				break;
			case 2:
				this.textBox2.Enabled = true;
				this.textBox3.Enabled = false;
				this.textBox5.Enabled = false;
				this.textBox6.Enabled = true;
				break;
			case 3:
				this.textBox2.Enabled = true;
				this.textBox3.Enabled = true;
				this.textBox5.Enabled = false;
				this.textBox6.Enabled = false;
				break;
			case 4:
				this.textBox2.Enabled = false;
				this.textBox3.Enabled = true;
				this.textBox5.Enabled = true;
				this.textBox6.Enabled = false;
				break;
			case 5:
				this.textBox2.Enabled = false;
				this.textBox3.Enabled = true;
				this.textBox5.Enabled = false;
				this.textBox6.Enabled = true;
				break;
			case 6:
				this.textBox2.Enabled = true;
				this.textBox3.Enabled = false;
				this.textBox5.Enabled = true;
				this.textBox6.Enabled = false;
				break;
			case 7:
				this.textBox2.Enabled = false;
				this.textBox3.Enabled = true;
				this.textBox5.Enabled = true;
				this.textBox6.Enabled = false;
				break;
			case 8:
				this.textBox2.Enabled = false;
				this.textBox3.Enabled = false;
				this.textBox5.Enabled = true;
				this.textBox6.Enabled = true;
				break;
			case 9:
				this.textBox2.Enabled = true;
				this.textBox3.Enabled = false;
				this.textBox5.Enabled = false;
				this.textBox6.Enabled = true;
				break;
			case 10:
				this.textBox2.Enabled = false;
				this.textBox3.Enabled = true;
				this.textBox5.Enabled = false;
				this.textBox6.Enabled = true;
				break;
			case 11:
				this.textBox2.Enabled = false;
				this.textBox3.Enabled = false;
				this.textBox5.Enabled = true;
				this.textBox6.Enabled = true;
				break;
			case 12:
				this.textBox2.Enabled = true;
				this.textBox3.Enabled = false;
				this.textBox5.Enabled = false;
				this.textBox6.Enabled = false;
				break;
			case 13:
				this.textBox2.Enabled = false;
				this.textBox3.Enabled = true;
				this.textBox5.Enabled = false;
				this.textBox6.Enabled = false;
				break;
			case 14:
				this.textBox2.Enabled = false;
				this.textBox3.Enabled = false;
				this.textBox5.Enabled = true;
				this.textBox6.Enabled = false;
				break;
			}
		}

		// Token: 0x0600044E RID: 1102 RVA: 0x0007E78A File Offset: 0x0007C98A
		private void numericUpDown1_ValueChanged(object sender, EventArgs e)
		{
			公共控件操作.numericUpDown_ValueChanged(this.numericUpDown1);
		}

		// Token: 0x0600044F RID: 1103 RVA: 0x0007E79C File Offset: 0x0007C99C
		private void textBox_X_Leave(TextBox TextBox_X)
		{
			string text = TextBox_X.Text;
			text = Class2.DataUseFulToneChk(text);
			if (text == "BandOver")
			{
				string text2 = this.MessBoxName[Class1.English_En, 0];
				MessageBox.Show(text2, Class1.RadioName);
				TextBox_X.Text = "";
				TextBox_X.Focus();
			}
			else
			{
				string text3 = TextBox_X.Text;
				if (text3.Length >= 3)
				{
					text3.Insert(text3.Length - 1, ".");
					text = text.Replace(",", ".");
					TextBox_X.Text = text;
				}
			}
		}

		// Token: 0x06000450 RID: 1104 RVA: 0x0007E844 File Offset: 0x0007CA44
		private void textBox2_Leave(object sender, EventArgs e)
		{
			this.textBox_X_Leave(this.textBox2);
		}

		// Token: 0x06000451 RID: 1105 RVA: 0x0007E854 File Offset: 0x0007CA54
		private void textBox3_Leave(object sender, EventArgs e)
		{
			this.textBox_X_Leave(this.textBox3);
		}

		// Token: 0x06000452 RID: 1106 RVA: 0x0007E864 File Offset: 0x0007CA64
		private void textBox5_Leave(object sender, EventArgs e)
		{
			this.textBox_X_Leave(this.textBox5);
		}

		// Token: 0x06000453 RID: 1107 RVA: 0x0007E874 File Offset: 0x0007CA74
		private void textBox6_Leave(object sender, EventArgs e)
		{
			this.textBox_X_Leave(this.textBox6);
		}

		// Token: 0x06000454 RID: 1108 RVA: 0x0007E884 File Offset: 0x0007CA84
		// Note: this type is marked as 'beforefieldinit'.
		static Tone2Menu()
		{
			string[,] array = new string[2, 4];
			array[0, 0] = "组别";
			array[0, 1] = "第一音频";
			array[0, 2] = "第二音频";
			array[0, 3] = "名称";
			array[1, 0] = "No. ";
			array[1, 1] = "First Tone";
			array[1, 2] = "Second Tone";
			array[1, 3] = "Name";
			Tone2Menu.DataGridName = array;
			array = new string[2, 12];
			array[0, 0] = "     解码格式";
			array[0, 1] = "      解码响应";
			array[0, 2] = "A 音频率(HZ)";
			array[0, 3] = "B 音频率(HZ)";
			array[0, 4] = "C 音频率(HZ)";
			array[0, 5] = "D 音频率(HZ)";
			array[0, 6] = "第一音频持续时间(MS)";
			array[0, 7] = "第二音频持续时间(MS)";
			array[0, 8] = "长音频持续时间(MS)";
			array[0, 9] = "     间隔时间(MS)";
			array[0, 10] = "     自动复位时间(S)";
			array[0, 11] = " 选定信道";
			array[1, 0] = "Decode Format";
			array[1, 1] = "Decode Reponse";
			array[1, 2] = "  A Tone(HZ)";
			array[1, 3] = "  B Tone(HZ)";
			array[1, 4] = "  C Tone(HZ)";
			array[1, 5] = "  D Tone(HZ)";
			array[1, 6] = " First Tone Time(MS)";
			array[1, 7] = "Second Tone Time(MS)";
			array[1, 8] = "Long Tone Time(MS)";
			array[1, 9] = "Interval Time(MS)";
			array[1, 10] = "  Auto Reset Time(S)";
			array[1, 11] = "Select Ch";
			Tone2Menu.lableArrName = array;
			array = new string[2, 1];
			array[0, 0] = "侧音     ";
			array[1, 0] = "Side Tone";
			Tone2Menu.ChekcBox_EngCh = array;
			array = new string[2, 2];
			array[0, 0] = "确定";
			array[0, 1] = "取消";
			array[1, 0] = "Enter";
			array[1, 1] = "Cancel";
			Tone2Menu.Button_EngCh = array;
			array = new string[2, 3];
			array[0, 0] = "2 音 编码";
			array[0, 1] = "2 音 解码";
			array[0, 2] = "设置";
			array[1, 0] = "2 Tone Encode";
			array[1, 1] = "2 Tone Decode";
			array[1, 2] = "Setting";
			Tone2Menu.GroupBox_EngCh = array;
		}

		// Token: 0x040007A6 RID: 1958
		public string GiFileName2 = "8890D_TempFile.icf";

		// Token: 0x040007A7 RID: 1959
		private string[] Con2ToneDecKind = new string[]
		{
			"A-B",
			"A-C",
			"A-D",
			"B-A",
			"B-C",
			"B-D",
			"C-A",
			"C-B",
			"C-D",
			"D-A",
			"D-B",
			"D-C",
			"Long A",
			"Long B",
			"Long C"
		};

		// Token: 0x040007A8 RID: 1960
		public static string[,] DataGridName;

		// Token: 0x040007A9 RID: 1961
		public static string[,] lableArrName;

		// Token: 0x040007AA RID: 1962
		public static string[,] ChekcBox_EngCh;

		// Token: 0x040007AB RID: 1963
		public static string[,] Button_EngCh;

		// Token: 0x040007AC RID: 1964
		public static string[,] GroupBox_EngCh;

		// Token: 0x040007AD RID: 1965
		private string[,] MessBoxName;

		// Token: 0x040007AE RID: 1966
		private Label[] Label_Arr;

		// Token: 0x040007AF RID: 1967
		private ComboBox[] ComboBoxl_Arr;

		// Token: 0x040007B0 RID: 1968
		private TextBox[] TextBoxl_Arr;

		// Token: 0x040007B1 RID: 1969
		private CheckBox[] CheckBox_Arr;

		// Token: 0x040007B2 RID: 1970
		private GroupBox[] GroupBox_Arr;

		// Token: 0x040007B3 RID: 1971
		private Button[] Button_Arr;
	}
}
