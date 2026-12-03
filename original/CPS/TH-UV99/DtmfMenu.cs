using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace _8890DTest
{
	// Token: 0x02000004 RID: 4
	public partial class DtmfMenu : Form
	{
		// Token: 0x06000028 RID: 40 RVA: 0x000050C8 File Offset: 0x000032C8
		public DtmfMenu()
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

		// Token: 0x06000029 RID: 41 RVA: 0x0000515C File Offset: 0x0000335C
		private void DataGridViewColumnAddPro(DataGridViewTextBoxColumn acCode, string name)
		{
			acCode.HeaderText = name;
			acCode.Width = 60;
			acCode.Name = "item";
			acCode.DataPropertyName = "item";
			acCode.ReadOnly = true;
			acCode.SortMode = DataGridViewColumnSortMode.NotSortable;
			this.dataGridView1.Columns.Add(acCode);
		}

		// Token: 0x0600002A RID: 42 RVA: 0x000051B8 File Offset: 0x000033B8
		private void loadDataGridViewPro()
		{
			this.dataGridView1.RowHeadersVisible = false;
			this.dataGridView1.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
			this.dataGridView1.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
			this.dataGridView1.Dock = DockStyle.Fill;
			this.dataGridView1.AllowUserToResizeColumns = false;
			this.dataGridView1.AllowUserToResizeRows = false;
			DataGridViewTextBoxColumn acCode = new DataGridViewTextBoxColumn();
			DataGridViewTextBoxColumn dataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
			DataGridViewTextBoxColumn dataGridViewTextBoxColumn2 = new DataGridViewTextBoxColumn();
			this.DataGridViewColumnAddPro(acCode, DtmfMenu.DataGridName[Class1.English_En, 0]);
			this.DataGridViewColumnAddPro(dataGridViewTextBoxColumn, DtmfMenu.DataGridName[Class1.English_En, 1]);
			this.DataGridViewColumnAddPro(dataGridViewTextBoxColumn2, DtmfMenu.DataGridName[Class1.English_En, 2]);
			dataGridViewTextBoxColumn.Width = 70;
			dataGridViewTextBoxColumn2.Width = 250;
			this.dataGridView1.Rows.Add(15);
			for (int i = 0; i <= 15; i++)
			{
				this.dataGridView1.Rows[i].Cells[0].Value = i + 1;
				this.dataGridView1.Rows[i].Cells[1].Value = Class1.ConSigfTxKind_EngCh[Class1.English_En, 0];
				this.dataGridView1.Rows[i].Cells[2].Value = "";
			}
		}

		// Token: 0x0600002B RID: 43 RVA: 0x00005343 File Offset: 0x00003543
		private void TextBoxResPro(TextBox Textbo, int length, string name)
		{
			Textbo.Text = name;
			Textbo.MaxLength = length;
			Textbo.TextAlign = HorizontalAlignment.Center;
			Textbo.Visible = true;
		}

		// Token: 0x0600002C RID: 44 RVA: 0x00005366 File Offset: 0x00003566
		private void ComBoxResPro(ComboBox ComboBo, int Index)
		{
			ComboBo.SelectedIndex = Index;
			ComboBo.DropDownStyle = ComboBoxStyle.DropDownList;
			ComboBo.Visible = true;
		}

		// Token: 0x0600002D RID: 45 RVA: 0x00005384 File Offset: 0x00003584
		private void load_GroupBox1Pro()
		{
			公共控件操作.load_CmbBoxNProEng_Ch1(this.comboBox1, Class1.ConSigfTxKind_EngCh, Class1.ConSigfTxKind_EngCh.GetLength(1) - 1);
			this.comboBox1.Visible = false;
			this.TextBoxResPro(this.textBox1, 24, "");
			this.textBox1.Visible = false;
			this.loadDataGridViewPro();
		}

		// Token: 0x0600002E RID: 46 RVA: 0x000053E8 File Offset: 0x000035E8
		private void CmbAdd_ABCDEF_Pro(ComboBox cmbHelp)
		{
			cmbHelp.Items.Add("A");
			cmbHelp.Items.Add("B");
			cmbHelp.Items.Add("C");
			cmbHelp.Items.Add("D");
			cmbHelp.Items.Add("*");
			cmbHelp.Items.Add("#");
			this.ComBoxResPro(cmbHelp, 0);
		}

		// Token: 0x0600002F RID: 47 RVA: 0x00005468 File Offset: 0x00003668
		private void CmbAdd_50_500MS_Pro(ComboBox cmbHelp)
		{
			cmbHelp.Items.Add("50");
			cmbHelp.Items.Add("100");
			cmbHelp.Items.Add("200");
			cmbHelp.Items.Add("300");
			cmbHelp.Items.Add("500");
		}

		// Token: 0x06000030 RID: 48 RVA: 0x000054CC File Offset: 0x000036CC
		private void CmbAdd_0_1S_Pro(ComboBox cmbHelp)
		{
			for (int i = 0; i <= 10; i++)
			{
				cmbHelp.Items.Add(i * 100);
			}
		}

		// Token: 0x06000031 RID: 49 RVA: 0x00005504 File Offset: 0x00003704
		private void CmbAdd_0_25S_Pro(ComboBox cmbHelp)
		{
			for (int i = 0; i <= 25; i++)
			{
				cmbHelp.Items.Add(i);
			}
		}

		// Token: 0x06000032 RID: 50 RVA: 0x0000553A File Offset: 0x0000373A
		private void load_CmbSepaKPro()
		{
			公共控件操作.Load_CmbBoxNPro(this.CmbSepa, 公共控件操作.ConSpeChar, 5);
		}

		// Token: 0x06000033 RID: 51 RVA: 0x0000554F File Offset: 0x0000374F
		private void load_CmbGroupCodePro()
		{
			this.CmbGroupCode.Items.Add(DtmfMenu.CmbGroupCode_EngCh[Class1.English_En, 0]);
			公共控件操作.Load_CmbBoxNPro(this.CmbGroupCode, 公共控件操作.ConSpeChar, 5);
		}

		// Token: 0x06000034 RID: 52 RVA: 0x00005585 File Offset: 0x00003785
		private void load_CmbSendTmPro()
		{
			this.CmbAdd_50_500MS_Pro(this.CmbSendTm);
			this.ComBoxResPro(this.CmbSendTm, 1);
		}

		// Token: 0x06000035 RID: 53 RVA: 0x000055A3 File Offset: 0x000037A3
		private void load_CmbFirTmPro()
		{
			this.CmbAdd_0_1S_Pro(this.CmbFirTm);
			this.ComBoxResPro(this.CmbFirTm, 2);
		}

		// Token: 0x06000036 RID: 54 RVA: 0x000055C1 File Offset: 0x000037C1
		private void load_CmbResTmPro()
		{
			this.CmbAdd_0_25S_Pro(this.CmbResTm);
			this.ComBoxResPro(this.CmbResTm, 10);
		}

		// Token: 0x06000037 RID: 55 RVA: 0x000055E0 File Offset: 0x000037E0
		private void load_GroBox1_LabelPro()
		{
			for (int i = 0; i <= 12; i++)
			{
				this.Label_Arr[i].Text = DtmfMenu.lableArrName[Class1.English_En, i];
			}
		}

		// Token: 0x06000038 RID: 56 RVA: 0x00005624 File Offset: 0x00003824
		private void load_GroBox1_CheckBoxPro()
		{
			for (int i = 0; i <= 1; i++)
			{
				this.CheckBox_Arr[i].Text = DtmfMenu.ChekcBox_EngCh[Class1.English_En, i];
			}
		}

		// Token: 0x06000039 RID: 57 RVA: 0x00005668 File Offset: 0x00003868
		private void load_GroBox1_ButtonPro()
		{
			for (int i = 0; i <= 1; i++)
			{
				this.Button_Arr[i].Text = DtmfMenu.Button_EngCh[Class1.English_En, i];
			}
		}

		// Token: 0x0600003A RID: 58 RVA: 0x000056AC File Offset: 0x000038AC
		private void load_GroBox1_comboBoxPro()
		{
			公共控件操作.load_CmbBoxNProEng_Ch1(this.CmbAckK, Class1.ConAckKind_EngCh, Class1.ConAckKind_EngCh.GetLength(1) - 1);
			公共控件操作.load_CmbBoxNProEng_Ch1(this.CmbPttK, Class1.PttKind_EngCh, Class1.PttKind_EngCh.GetLength(1) - 1);
			this.load_CmbSepaKPro();
			this.load_CmbGroupCodePro();
			this.load_CmbSendTmPro();
			this.load_CmbFirTmPro();
			this.load_CmbResTmPro();
		}

		// Token: 0x0600003B RID: 59 RVA: 0x0000571C File Offset: 0x0000391C
		private void load_GroupBox2Pro()
		{
			this.load_GroBox1_LabelPro();
			this.load_GroBox1_CheckBoxPro();
			this.load_GroBox1_ButtonPro();
			this.load_GroBox1_comboBoxPro();
			公共控件操作.numericUpDownXRes(this.numericUpDown1, 17, 0, 1);
			this.TextBoxResPro(this.textBox4, 8, "12345");
			this.TextBoxResPro(this.textBox2, 24, "123456789012345678901234");
			this.textBox2.Enabled = false;
			this.TextBoxResPro(this.textBox3, 24, "123456789012345678901234");
			this.textBox3.Enabled = false;
			this.TextBoxResPro(this.textBox5, 15, "123456789012345");
			this.TextBoxResPro(this.textBox6, 15, "12345ACD89012345");
			this.checkBox1.Checked = true;
		}

		// Token: 0x0600003C RID: 60 RVA: 0x000057E0 File Offset: 0x000039E0
		private string GetOneDtmfChStringPro(string[] n, int i)
		{
			int num = Class1.ConDtmfChBegAddr / Class1.ConOneRowDatCt;
			num += Class1.ConOneDtmfChDatCt * i / Class1.ConOneRowDatCt;
			string text = n[Class1.FielBegRow + num];
			string text2 = text.Substring(Class1.ConUseChDatSta + 1, text.Length - Class1.ConUseChDatSta - 1);
			text = n[Class1.FielBegRow + num + 1];
			text2 += text.Substring(Class1.ConUseChDatSta + 1, text.Length - Class1.ConUseChDatSta - 1);
			num = Class1.ConOneDtmfChDatCt * i % Class1.ConOneRowDatCt;
			num <<= 1;
			return text2.Substring(num, 2 * Class1.ConOneDtmfChDatCt);
		}

		// Token: 0x0600003D RID: 61 RVA: 0x00005884 File Offset: 0x00003A84
		private void DisDtmfSetDataPro(string Datastr)
		{
			string value = Datastr.Substring(0, 2);
			string value2 = Datastr.Substring(2, 2);
			string value3 = Datastr.Substring(4, 2);
			string value4 = Datastr.Substring(8, 2);
			string text = Datastr.Substring(14, 4);
			string text2 = Datastr.Substring(18, 10);
			string text3 = Datastr.Substring(32, 26);
			string text4 = Datastr.Substring(64, 26);
			string text5 = Datastr.Substring(96, 16);
			string text6 = Datastr.Substring(112, 16);
			try
			{
				int num = Convert.ToInt32(value, 16);
				int num2 = num & 1;
				if (0 != num2)
				{
					this.checkBox2.Checked = true;
				}
				else
				{
					this.checkBox2.Checked = false;
				}
				num2 = (num & 14);
				num2 >>= 1;
				this.CmbSendTm.SelectedIndex = num2;
				num2 = (num & 112);
				num2 >>= 4;
				this.CmbSepa.SelectedIndex = num2;
				num2 = (num & 128);
				if (0 != num2)
				{
					this.checkBox1.Checked = true;
				}
				else
				{
					this.checkBox1.Checked = false;
				}
				num = Convert.ToInt32(value2, 16);
				num2 = (num & 7);
				this.CmbGroupCode.SelectedIndex = num2;
				num2 = (num & 24);
				num2 >>= 3;
				this.CmbAckK.SelectedIndex = num2;
				num2 = (num & 96);
				num2 >>= 5;
				this.CmbPttK.SelectedIndex = num2;
				num = Convert.ToInt32(value3, 16);
				num2 = (num & 15);
				this.CmbFirTm.SelectedIndex = num2;
				num = Convert.ToInt32(value4, 16);
				num2 = (num & 31);
				this.CmbResTm.SelectedIndex = num2;
				string text7 = text2.Substring(9, 1);
				num = Convert.ToInt32(text7, 16);
				this.textBox4.Text = text2.Substring(0, num);
				text7 = text3.Substring(24, 2);
				num = Convert.ToInt32(text7, 16);
				num &= 31;
				text7 = text3.Replace("E", "*");
				text7 = text7.Replace("F", "#");
				this.textBox2.Text = text7.Substring(0, num);
				text7 = text4.Substring(24, 2);
				num = Convert.ToInt32(text7, 16);
				num &= 31;
				text7 = text4.Replace("E", "*");
				text7 = text7.Replace("F", "#");
				this.textBox3.Text = text7.Substring(0, num);
				text7 = text5.Substring(15, 1);
				num = Convert.ToInt32(text7, 16);
				text7 = text5.Replace("E", "*");
				text7 = text7.Replace("F", "#");
				this.textBox5.Text = text7.Substring(0, num);
				text7 = text6.Substring(15, 1);
				num = Convert.ToInt32(text7, 16);
				text7 = text6.Replace("E", "*");
				text7 = text7.Replace("F", "#");
				this.textBox6.Text = text7.Substring(0, num);
			}
			catch
			{
				string text8 = this.MessBoxName[Class1.English_En, 2];
				MessageBox.Show(text8, Class1.RadioName);
			}
		}

		// Token: 0x0600003E RID: 62 RVA: 0x00005BFC File Offset: 0x00003DFC
		private void DisDtmfChDataPro(string[] DtmfCh)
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
					}
					else
					{
						string value = DtmfCh[i].Substring(24, 2);
						int num = Convert.ToInt32(value, 16);
						int num2 = num & 31;
						string text = DtmfCh[i].Substring(0, num2);
						text = Class1.Chg_EF_ToCharPro(text);
						this.dataGridView1.Rows[i].Cells[2].Value = text;
						if (num2 == 0)
						{
							this.dataGridView1.Rows[i].Cells[1].Value = "";
						}
						else
						{
							num &= 96;
							num >>= 5;
							if (0 == num)
							{
								this.dataGridView1.Rows[i].Cells[1].Value = Class1.ConSigfTxKind_EngCh[Class1.English_En, 0];
							}
							else if (1 == num)
							{
								this.dataGridView1.Rows[i].Cells[1].Value = Class1.ConSigfTxKind_EngCh[Class1.English_En, 1];
							}
						}
					}
				}
			}
			catch
			{
				string text2 = this.MessBoxName[Class1.English_En, 2];
				MessageBox.Show(text2, Class1.RadioName);
			}
		}

		// Token: 0x0600003F RID: 63 RVA: 0x00005E18 File Offset: 0x00004018
		private void LoadDtmfFileDataDisPro()
		{
			try
			{
				string text = Class1.ReadFileDataPro(this.GiFileName2);
				string[] array = text.Split(new char[]
				{
					'\r'
				});
				string[] array2 = new string[18];
				for (int i = 0; i <= 15; i++)
				{
					array2[i] = this.GetOneDtmfChStringPro(array, i);
				}
				int num = Class1.ConDtmfSetAddr / Class1.ConOneRowDatCt;
				string text2 = array[Class1.FielBegRow + num];
				text2 = Class2.AutoAdd_n_Pro(text2);
				text = text2.Substring(Class1.ConUseChDatSta + 1, text2.Length - Class1.ConUseChDatSta - 1);
				text2 = array[Class1.FielBegRow + num + 1];
				text2 = Class2.AutoAdd_n_Pro(text2);
				text += text2.Substring(Class1.ConUseChDatSta + 1, text2.Length - Class1.ConUseChDatSta - 1);
				num = Class1.ConDtmfSetAddr % Class1.ConOneRowDatCt;
				num <<= 1;
				text2 = text.Substring(num, 128);
				this.DisDtmfSetDataPro(text2);
				array2[16] = text2.Substring(14, 2);
				array2[17] = text2.Substring(16, 2);
				num = Class1.ConSetBegAddr / Class1.ConOneRowDatCt;
				text = array[Class1.FielBegRow + num];
				text = Class2.AutoAdd_n_Pro(text);
				text2 = text.Substring(45, 1);
				num = Convert.ToInt32(text2, 16);
				this.numericUpDown1.Value = num + 1;
				this.DisDtmfChDataPro(array2);
			}
			catch
			{
				string text3 = this.MessBoxName[Class1.English_En, 2];
				MessageBox.Show(text3, Class1.RadioName);
			}
		}

		// Token: 0x06000040 RID: 64 RVA: 0x00005FC0 File Offset: 0x000041C0
		private void SetContrlAs_arrPro()
		{
			this.Label_Arr = new Label[23];
			this.Label_Arr[0] = this.label1;
			this.Label_Arr[1] = this.label2;
			this.Label_Arr[2] = this.label4;
			this.Label_Arr[3] = this.label8;
			this.Label_Arr[4] = this.label3;
			this.Label_Arr[5] = this.label11;
			this.Label_Arr[6] = this.label13;
			this.Label_Arr[7] = this.label7;
			this.Label_Arr[8] = this.label9;
			this.Label_Arr[9] = this.label14;
			this.Label_Arr[10] = this.label15;
			this.Label_Arr[11] = this.label6;
			this.Label_Arr[12] = this.label16;
			this.ComboBoxl_Arr = new ComboBox[14];
			this.ComboBoxl_Arr[0] = this.CmbAckK;
			this.ComboBoxl_Arr[1] = this.CmbSepa;
			this.ComboBoxl_Arr[2] = this.CmbGroupCode;
			this.ComboBoxl_Arr[3] = this.CmbSendTm;
			this.ComboBoxl_Arr[4] = this.CmbFirTm;
			this.ComboBoxl_Arr[5] = this.CmbResTm;
			this.ComboBoxl_Arr[6] = this.CmbPttK;
			this.TextBoxl_Arr = new TextBox[3];
			this.TextBoxl_Arr[0] = this.textBox1;
			this.TextBoxl_Arr[1] = this.textBox2;
			this.TextBoxl_Arr[2] = this.textBox3;
			this.CheckBox_Arr = new CheckBox[6];
			this.CheckBox_Arr[0] = this.checkBox2;
			this.CheckBox_Arr[1] = this.checkBox1;
			this.GroupBox_Arr = new GroupBox[3];
			this.GroupBox_Arr[0] = this.groupBox1;
			this.GroupBox_Arr[1] = this.groupBox2;
			this.Button_Arr = new Button[2];
			this.Button_Arr[0] = this.button1;
			this.Button_Arr[1] = this.button2;
		}

		// Token: 0x06000041 RID: 65 RVA: 0x000061B4 File Offset: 0x000043B4
		private void DtmfMenu_Load(object sender, EventArgs e)
		{
			base.Icon = new Icon(Class1.MainFilePath + "logo.ico");
			this.SetContrlAs_arrPro();
			this.load_GroupBox1Pro();
			this.load_GroupBox2Pro();
			for (int i = 0; i <= 1; i++)
			{
				this.GroupBox_Arr[i].Text = DtmfMenu.GroupBox_EngCh[Class1.English_En, i];
			}
			this.LoadDtmfFileDataDisPro();
			this.CmbAckK.Visible = false;
			this.label2.Visible = false;
		}

		// Token: 0x06000042 RID: 66 RVA: 0x00006248 File Offset: 0x00004448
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

		// Token: 0x06000043 RID: 67 RVA: 0x000062C8 File Offset: 0x000044C8
		private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
		{
			if (1 == this.dataGridView1.CurrentCell.ColumnIndex)
			{
				this.textBox1.Visible = false;
				Rectangle cellDisplayRectangle = this.dataGridView1.GetCellDisplayRectangle(this.dataGridView1.CurrentCell.ColumnIndex, this.dataGridView1.CurrentCell.RowIndex, false);
				this.comboBox1.Left = cellDisplayRectangle.Left + 4;
				this.comboBox1.Top = cellDisplayRectangle.Top + 18;
				this.comboBox1.Width = cellDisplayRectangle.Width - 2;
				this.comboBox1.Height = cellDisplayRectangle.Height;
				this.comboBox1.Visible = true;
				this.comboBox1.Focus();
				string text = this.GetCurrCellText();
				this.comboBox1.SelectedIndex = 公共控件操作.GetCombo_XListPro_Eng_Ch(Class1.ConSigfTxKind_EngCh, text);
			}
			else if (2 == this.dataGridView1.CurrentCell.ColumnIndex)
			{
				int rowIndex = this.dataGridView1.SelectedCells[0].RowIndex;
				int columnIndex = this.dataGridView1.SelectedCells[0].ColumnIndex;
				string text = this.dataGridView1[1, rowIndex].Value.ToString();
				this.comboBox1.Visible = false;
				if (text == Class1.ConSigfTxKind_EngCh[Class1.English_En, 0])
				{
					Rectangle cellDisplayRectangle = this.dataGridView1.GetCellDisplayRectangle(this.dataGridView1.CurrentCell.ColumnIndex, this.dataGridView1.CurrentCell.RowIndex, false);
					this.textBox1.Left = cellDisplayRectangle.Left + 3;
					this.textBox1.Top = cellDisplayRectangle.Top + 17;
					this.textBox1.Width = cellDisplayRectangle.Width;
					this.textBox1.Height = cellDisplayRectangle.Height;
					this.textBox1.Visible = true;
					this.textBox1.Focus();
					text = this.GetCurrCellText();
					this.textBox1.Text = text;
				}
				else if (text == Class1.ConSigfTxKind_EngCh[Class1.English_En, 1])
				{
					string text2 = this.dataGridView1[2, rowIndex].Value.ToString();
					特叫类型 特叫类型 = new 特叫类型();
					特叫类型.GiCurrCh = rowIndex;
					特叫类型.MaxLength = 4;
					特叫类型.OwnId_String = this.textBox4.Text;
					特叫类型.Spilt_String = this.CmbSepa.Text;
					int num = Class1.LookStringPt(text2, this.CmbSepa.Text);
					if (text == Class1.ConSigfTxKind_EngCh[Class1.English_En, 1])
					{
						特叫类型.GiKind = 1;
						if (num == -1)
						{
							特叫类型.CallId_String = "";
						}
						else
						{
							特叫类型.CallId_String = text2.Substring(0, num);
						}
					}
					else if (text == Class1.ConSigfTxKind_EngCh[Class1.English_En, 2])
					{
						特叫类型.GiKind = 2;
						if (num == -1)
						{
							特叫类型.CallId_String = "";
						}
						else
						{
							特叫类型.CallId_String = text2.Substring(0, num);
							string charData = this.CmbSepa.Text + this.CmbSepa.Text;
							num = Class1.LookStringPt(text2, charData);
							if (num == -1)
							{
								特叫类型.Inf_String = "";
							}
							else
							{
								特叫类型.Inf_String = text2.Substring(num + 2, text2.Length - num - 2);
								特叫类型.Inf_String = 特叫类型.Inf_String.Replace("*", "E");
								特叫类型.Inf_String = 特叫类型.Inf_String.Replace("#", "F");
							}
						}
					}
					特叫类型.ShowDialog(this);
					特叫类型.Dispose();
					this.dataGridView1[2, rowIndex].Value = Class1.GiDailData;
				}
			}
			else
			{
				this.textBox1.Visible = false;
				this.comboBox1.Visible = false;
			}
		}

		// Token: 0x06000044 RID: 68 RVA: 0x00006730 File Offset: 0x00004930
		private void groupBox2_Enter(object sender, EventArgs e)
		{
		}

		// Token: 0x06000045 RID: 69 RVA: 0x00006733 File Offset: 0x00004933
		private void button2_Click(object sender, EventArgs e)
		{
			base.Close();
		}

		// Token: 0x06000046 RID: 70 RVA: 0x00006740 File Offset: 0x00004940
		private string GetDtmfChUseFulStringPro()
		{
			int[] array = new int[2];
			string text = "";
			for (int i = 0; i <= 15; i++)
			{
				if (this.dataGridView1.Rows[i].Cells[2].Value == null)
				{
					this.dataGridView1.Rows[i].Cells[2].Value = "";
				}
				if (this.dataGridView1.Rows[i].Cells[2].Value.ToString() == "")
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

		// Token: 0x06000047 RID: 71 RVA: 0x00006834 File Offset: 0x00004A34
		private string GetDtmfSetDataStringPro()
		{
			string[] array = new string[14];
			int num = Class2.ChgBoolToDatPro(this.checkBox2.Checked);
			int num2 = this.CmbSendTm.SelectedIndex;
			int num3 = this.CmbSepa.SelectedIndex;
			int num4 = Class2.ChgBoolToDatPro(this.checkBox1.Checked);
			int num5 = num;
			num2 <<= 1;
			num5 |= num2;
			num3 <<= 4;
			num5 |= num3;
			num4 <<= 7;
			num5 |= num4;
			array[0] = Class1.DataToHexStr((long)num5);
			num = this.CmbGroupCode.SelectedIndex;
			int num6 = this.CmbAckK.SelectedIndex;
			int num7 = this.CmbPttK.SelectedIndex;
			num5 = num;
			num6 <<= 3;
			num5 |= num6;
			num7 <<= 5;
			num5 |= num7;
			array[1] = Class1.DataToHexStr((long)num5);
			num = this.CmbFirTm.SelectedIndex;
			num5 = num;
			array[2] = Class1.DataToHexStr((long)num5);
			array[3] = "F0";
			num = this.CmbResTm.SelectedIndex;
			num5 = num;
			array[4] = Class1.DataToHexStr((long)num5);
			array[5] = "F0";
			array[6] = "05";
			array[7] = this.GetDtmfChUseFulStringPro();
			array[9] = Class2.ChgToDatPro(this.textBox4.Text, 8, 0);
			array[9] = array[9] + "2020";
			array[10] = Class2.ChgToDatPro(this.textBox2.Text, 24, 0);
			array[10] = array[10] + "202020";
			array[11] = Class2.ChgToDatPro(this.textBox3.Text, 24, 0);
			array[11] = array[11] + "202020";
			array[12] = Class2.ChgToDatPro(this.textBox5.Text, 15, 4);
			array[13] = Class2.ChgToDatPro(this.textBox6.Text, 15, 4);
			for (int i = 1; i <= 13; i++)
			{
				array[0] = array[0] + array[i];
			}
			string text = Class1.Chga_z_ToA_Z(array[0]);
			text += "20202020202020202020202020202020";
			return Class1.ChgCharTo_EF_Pro(text);
		}

		// Token: 0x06000048 RID: 72 RVA: 0x00006A44 File Offset: 0x00004C44
		private string GetDtmfChDataStringPro()
		{
			string[] array = new string[16];
			array[0] = "";
			string text;
			for (int i = 0; i <= 15; i++)
			{
				text = this.dataGridView1.Rows[i].Cells[2].Value.ToString();
				text = Class1.ChgCharTo_EF_Pro(text);
				array[i] = Class2.ChgToDatPro(text, 24, 0);
				text = array[i].Substring(24, 2);
				int num = Convert.ToInt32(text, 16);
				text = this.dataGridView1.Rows[i].Cells[1].Value.ToString();
				if (text == Class1.ConSigfTxKind_EngCh[Class1.English_En, 1])
				{
					num |= 32;
				}
				text = Class1.DataToHexStr((long)num);
				array[i] = array[i].Substring(0, 24) + text;
				if (i != 0)
				{
					array[0] = array[0] + array[i];
				}
			}
			text = Class1.Chga_z_ToA_Z(array[0]);
			return text + "20202020202020202020202020202020";
		}

		// Token: 0x06000049 RID: 73 RVA: 0x00006B6C File Offset: 0x00004D6C
		private string GetDtmfDataStringPro()
		{
			string dtmfSetDataStringPro = this.GetDtmfSetDataStringPro();
			string dtmfChDataStringPro = this.GetDtmfChDataStringPro();
			return dtmfChDataStringPro + dtmfSetDataStringPro;
		}

		// Token: 0x0600004A RID: 74 RVA: 0x00006B98 File Offset: 0x00004D98
		private void SavDtmfDataPro(string CurrStr)
		{
			string text = Class1.ReadFileDataPro(this.GiFileName2);
			string[] array = text.Split(new char[]
			{
				'\r'
			});
			int num = Class1.ConDtmfChBegAddr / Class1.ConOneRowDatCt;
			text = array[Class1.FielBegRow + num];
			num = Class1.FielBegRow + num;
			for (int i = 0; i < 9; i++)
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
			array[Class1.FielBegRow + num] = text2.Substring(0, 45) + text + text2.Substring(46, text2.Length - 46);
			Class1.SaveFileDataPro(this.GiFileName2, array);
		}

		// Token: 0x0600004B RID: 75 RVA: 0x00006CC0 File Offset: 0x00004EC0
		private void button1_Click(object sender, EventArgs e)
		{
			string dtmfDataStringPro = this.GetDtmfDataStringPro();
			this.SavDtmfDataPro(dtmfDataStringPro);
			base.Close();
		}

		// Token: 0x0600004C RID: 76 RVA: 0x00006CE4 File Offset: 0x00004EE4
		private void label1_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x0600004D RID: 77 RVA: 0x00006CE8 File Offset: 0x00004EE8
		private void comboBox1_Leave(object sender, EventArgs e)
		{
			string text = this.comboBox1.Text;
			int rowIndex = this.dataGridView1.CurrentCell.RowIndex;
			this.dataGridView1.Rows[rowIndex].Cells[1].Value = text;
			if (this.dataGridView1.Rows[rowIndex].Cells[2].Value.ToString() == "" && text == Class1.ConSigfTxKind_EngCh[Class1.English_En, 0])
			{
				this.dataGridView1.Rows[rowIndex].Cells[2].Value = "123456789";
			}
			else if (this.dataGridView1.Rows[rowIndex].Cells[2].Value.ToString() == "" && text == Class1.ConSigfTxKind_EngCh[Class1.English_En, 1])
			{
				this.dataGridView1.Rows[rowIndex].Cells[2].Value = "123" + this.CmbSepa.Text + this.textBox4.Text;
			}
		}

		// Token: 0x0600004E RID: 78 RVA: 0x00006E48 File Offset: 0x00005048
		private void textBox1_Leave(object sender, EventArgs e)
		{
			string text = this.textBox1.Text;
			int rowIndex = this.dataGridView1.CurrentCell.RowIndex;
			this.dataGridView1.Rows[rowIndex].Cells[2].Value = text;
			if (text == "")
			{
				this.dataGridView1.Rows[rowIndex].Cells[1].Value = "";
			}
			else if (this.dataGridView1.Rows[rowIndex].Cells[1].Value.ToString() == "")
			{
				this.dataGridView1.Rows[rowIndex].Cells[1].Value = Class1.ConSigfTxKind_EngCh[Class1.English_En, 0];
			}
		}

		// Token: 0x0600004F RID: 79 RVA: 0x00006F3C File Offset: 0x0000513C
		private void textBox1_KeyPress(object sender, KeyPressEventArgs e)
		{
			bool handled = Class1.DtmfKeyUseFulChkPro(e.KeyChar);
			e.Handled = handled;
			if (e.KeyChar >= 'a' && e.KeyChar <= 'z')
			{
				int num = (int)e.KeyChar;
				num -= 32;
				e.KeyChar = (char)num;
			}
			if (e.KeyChar == '\r')
			{
				this.textBox1.Visible = false;
			}
		}

		// Token: 0x06000050 RID: 80 RVA: 0x00006FB0 File Offset: 0x000051B0
		private void textBox4_KeyPress(object sender, KeyPressEventArgs e)
		{
			bool handled = Class1.KeyUseFul0_9ChkPro(e.KeyChar);
			e.Handled = handled;
			if (e.KeyChar == '\r')
			{
				this.button1.Focus();
			}
		}

		// Token: 0x06000051 RID: 81 RVA: 0x00006FF4 File Offset: 0x000051F4
		private void textBox2_KeyPress(object sender, KeyPressEventArgs e)
		{
			bool handled = Class1.DtmfKeyUseFulChkPro(e.KeyChar);
			e.Handled = handled;
			if (e.KeyChar >= 'a' && e.KeyChar <= 'z')
			{
				int num = (int)e.KeyChar;
				num -= 32;
				e.KeyChar = (char)num;
			}
			if (e.KeyChar == '\r')
			{
				this.button1.Focus();
			}
		}

		// Token: 0x06000052 RID: 82 RVA: 0x00007068 File Offset: 0x00005268
		private void textBox3_KeyPress(object sender, KeyPressEventArgs e)
		{
			bool handled = Class1.DtmfKeyUseFulChkPro(e.KeyChar);
			e.Handled = handled;
			if (e.KeyChar >= 'a' && e.KeyChar <= 'z')
			{
				int num = (int)e.KeyChar;
				num -= 32;
				e.KeyChar = (char)num;
			}
			if (e.KeyChar == '\r')
			{
				this.button1.Focus();
			}
		}

		// Token: 0x06000053 RID: 83 RVA: 0x000070DC File Offset: 0x000052DC
		private void textBox5_KeyPress(object sender, KeyPressEventArgs e)
		{
			bool handled = Class1.DtmfKeyUseFulChkPro(e.KeyChar);
			e.Handled = handled;
			if (e.KeyChar >= 'a' && e.KeyChar <= 'z')
			{
				int num = (int)e.KeyChar;
				num -= 32;
				e.KeyChar = (char)num;
			}
			if (e.KeyChar == '\r')
			{
				this.button1.Focus();
			}
		}

		// Token: 0x06000054 RID: 84 RVA: 0x00007150 File Offset: 0x00005350
		private void textBox6_KeyPress(object sender, KeyPressEventArgs e)
		{
			bool handled = Class1.DtmfKeyUseFulChkPro(e.KeyChar);
			e.Handled = handled;
			if (e.KeyChar >= 'a' && e.KeyChar <= 'z')
			{
				int num = (int)e.KeyChar;
				num -= 32;
				e.KeyChar = (char)num;
			}
			if (e.KeyChar == '\r')
			{
				this.button1.Focus();
			}
		}

		// Token: 0x06000055 RID: 85 RVA: 0x000071C3 File Offset: 0x000053C3
		private void label7_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x06000056 RID: 86 RVA: 0x000071C6 File Offset: 0x000053C6
		private void numericUpDown1_ValueChanged(object sender, EventArgs e)
		{
			公共控件操作.numericUpDown_ValueChanged(this.numericUpDown1);
		}

		// Token: 0x06000057 RID: 87 RVA: 0x000071D8 File Offset: 0x000053D8
		private void CmbPttK_SelectedIndexChanged(object sender, EventArgs e)
		{
			switch (this.CmbPttK.SelectedIndex)
			{
			case 0:
				this.textBox3.Enabled = false;
				this.textBox2.Enabled = false;
				break;
			case 1:
				this.textBox3.Enabled = false;
				this.textBox2.Enabled = true;
				break;
			case 2:
				this.textBox3.Enabled = true;
				this.textBox2.Enabled = false;
				break;
			case 3:
				this.textBox3.Enabled = true;
				this.textBox2.Enabled = true;
				break;
			}
		}

		// Token: 0x06000058 RID: 88 RVA: 0x00007280 File Offset: 0x00005480
		private void ComBoxAutoChgPro(ComboBox ComboBo, ComboBox ComboBo1)
		{
			if (ComboBo.Text == ComboBo1.Text)
			{
				if (ComboBo1.SelectedIndex <= 4)
				{
					ComboBo1.SelectedIndex++;
				}
				else
				{
					ComboBo1.SelectedIndex = 0;
				}
			}
		}

		// Token: 0x06000059 RID: 89 RVA: 0x000072CE File Offset: 0x000054CE
		private void CmbSepa_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.ComBoxAutoChgPro(this.CmbSepa, this.CmbGroupCode);
		}

		// Token: 0x0600005A RID: 90 RVA: 0x000072E4 File Offset: 0x000054E4
		private void CmbGroupCode_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.ComBoxAutoChgPro(this.CmbGroupCode, this.CmbSepa);
		}

		// Token: 0x0600005D RID: 93 RVA: 0x000089C4 File Offset: 0x00006BC4
		// Note: this type is marked as 'beforefieldinit'.
		static DtmfMenu()
		{
			string[,] array = new string[2, 3];
			array[0, 0] = "组别";
			array[0, 1] = "类型";
			array[0, 2] = "编码";
			array[1, 0] = "No. ";
			array[1, 1] = "  Type";
			array[1, 2] = "Code";
			DtmfMenu.DataGridName = array;
			array = new string[2, 13];
			array[0, 0] = "本机ID码";
			array[0, 1] = "      解码响应";
			array[0, 2] = "   分隔符";
			array[0, 3] = "   组呼码";
			array[0, 4] = "DTMF发送时间(MS)";
			array[0, 5] = "首位数码时间(MS)";
			array[0, 6] = "   自动复位时间(S)";
			array[0, 7] = " 选定信道";
			array[0, 8] = "PTT ID 类型";
			array[0, 9] = " PTT ID 开始";
			array[0, 10] = "PTT ID 结束";
			array[0, 11] = "   遥晕码";
			array[0, 12] = "   遥毙码";
			array[1, 0] = "  Own ID";
			array[1, 1] = "Decode Reponse";
			array[1, 2] = "Delimiter";
			array[1, 3] = "Group Code";
			array[1, 4] = "  Dtmf Speed(MS)";
			array[1, 5] = " First Digit(MS)";
			array[1, 6] = "Auto Reset Time(S)";
			array[1, 7] = "Select Ch";
			array[1, 8] = "PTT ID Type";
			array[1, 9] = "PTT ID Begin";
			array[1, 10] = " PTT ID End";
			array[1, 11] = "Stun Code";
			array[1, 12] = "Kill Code";
			DtmfMenu.lableArrName = array;
			array = new string[2, 2];
			array[0, 0] = "DTMF ANI";
			array[0, 1] = "侧音     ";
			array[1, 0] = "DTMF ANI";
			array[1, 1] = "Side Tone";
			DtmfMenu.ChekcBox_EngCh = array;
			array = new string[2, 2];
			array[0, 0] = "确定";
			array[0, 1] = "取消";
			array[1, 0] = "Enter";
			array[1, 1] = "Cancel";
			DtmfMenu.Button_EngCh = array;
			array = new string[2, 1];
			array[0, 0] = "无";
			array[1, 0] = "OFF";
			DtmfMenu.CmbGroupCode_EngCh = array;
			array = new string[2, 2];
			array[0, 0] = "Dtmf编码";
			array[0, 1] = "Dtmf 设置";
			array[1, 0] = "Dtmf Encode";
			array[1, 1] = "Dtmf Setting";
			DtmfMenu.GroupBox_EngCh = array;
		}

		// Token: 0x0400001F RID: 31
		public string GiFileName2 = "8890D_TempFile.icf";

		// Token: 0x04000020 RID: 32
		public static string[,] DataGridName;

		// Token: 0x04000021 RID: 33
		public static string[,] lableArrName;

		// Token: 0x04000022 RID: 34
		public static string[,] ChekcBox_EngCh;

		// Token: 0x04000023 RID: 35
		public static string[,] Button_EngCh;

		// Token: 0x04000024 RID: 36
		public static string[,] CmbGroupCode_EngCh;

		// Token: 0x04000025 RID: 37
		public static string[,] GroupBox_EngCh;

		// Token: 0x04000026 RID: 38
		private string[,] MessBoxName;

		// Token: 0x04000027 RID: 39
		private Label[] Label_Arr;

		// Token: 0x04000028 RID: 40
		private ComboBox[] ComboBoxl_Arr;

		// Token: 0x04000029 RID: 41
		private TextBox[] TextBoxl_Arr;

		// Token: 0x0400002A RID: 42
		private CheckBox[] CheckBox_Arr;

		// Token: 0x0400002B RID: 43
		private GroupBox[] GroupBox_Arr;

		// Token: 0x0400002C RID: 44
		private Button[] Button_Arr;
	}
}
