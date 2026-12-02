using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace _8890DTest
{
	// Token: 0x02000017 RID: 23
	public partial class Ton5Menu1 : Form
	{
		// Token: 0x060002EF RID: 751 RVA: 0x00051AE8 File Offset: 0x0004FCE8
		public Ton5Menu1()
		{
			string[,] array = new string[2, 2];
			array[0, 0] = "当前频率超出范围  [300HZ,3116HZ]！";
			array[0, 1] = "行数据非法！";
			array[1, 0] = "Frequency Out Off Rang  [300HZ,3116HZ]!";
			array[1, 1] = "Line Data Error!";
			this.MessBoxName = array;
			this.components = null;
			//base..ctor();
			this.InitializeComponent();
			base.StartPosition = FormStartPosition.CenterScreen;
		}

		// Token: 0x060002F0 RID: 752 RVA: 0x00051CB4 File Offset: 0x0004FEB4
		private void DataGridViewColumnAddPro(DataGridView GridViewName, DataGridViewTextBoxColumn acCode, string name)
		{
			acCode.HeaderText = name;
			acCode.Width = 100;
			acCode.Name = "item";
			acCode.DataPropertyName = "item";
			acCode.ReadOnly = true;
			acCode.SortMode = DataGridViewColumnSortMode.NotSortable;
			GridViewName.Columns.Add(acCode);
		}

		// Token: 0x060002F1 RID: 753 RVA: 0x00051D08 File Offset: 0x0004FF08
		private void loadDataGridViewPro()
		{
			this.dataGridView1.RowHeadersVisible = false;
			this.dataGridView1.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
			this.dataGridView1.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
			this.dataGridView1.Dock = DockStyle.Fill;
			this.dataGridView1.AllowUserToResizeColumns = false;
			this.dataGridView1.AllowUserToResizeRows = false;
			DataGridViewTextBoxColumn dataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
			DataGridViewTextBoxColumn dataGridViewTextBoxColumn2 = new DataGridViewTextBoxColumn();
			DataGridViewTextBoxColumn acCode = new DataGridViewTextBoxColumn();
			DataGridViewTextBoxColumn dataGridViewTextBoxColumn3 = new DataGridViewTextBoxColumn();
			DataGridViewTextBoxColumn acCode2 = new DataGridViewTextBoxColumn();
			this.DataGridViewColumnAddPro(this.dataGridView1, dataGridViewTextBoxColumn, Ton5Menu1.DataGridName[Class1.English_En, 0]);
			dataGridViewTextBoxColumn.Width = 60;
			this.DataGridViewColumnAddPro(this.dataGridView1, dataGridViewTextBoxColumn2, Ton5Menu1.DataGridName[Class1.English_En, 1]);
			dataGridViewTextBoxColumn2.Width = 60;
			this.DataGridViewColumnAddPro(this.dataGridView1, acCode, Ton5Menu1.DataGridName[Class1.English_En, 2]);
			this.DataGridViewColumnAddPro(this.dataGridView1, dataGridViewTextBoxColumn3, Ton5Menu1.DataGridName[Class1.English_En, 3]);
			dataGridViewTextBoxColumn3.Width = 150;
			this.DataGridViewColumnAddPro(this.dataGridView1, acCode2, Ton5Menu1.DataGridName[Class1.English_En, 4]);
			this.dataGridView1.Rows.Add(15);
			for (int i = 0; i <= 15; i++)
			{
				this.dataGridView1.Rows[i].Cells[0].Value = i + 1;
				this.dataGridView1.Rows[i].Cells[1].Value = Class1.ConSigfTxKind_EngCh[Class1.English_En, 0];
				this.dataGridView1.Rows[i].Cells[2].Value = "";
				this.dataGridView1.Rows[i].Cells[3].Value = "";
				this.dataGridView1.Rows[i].Cells[4].Value = "";
			}
		}

		// Token: 0x060002F2 RID: 754 RVA: 0x00051F50 File Offset: 0x00050150
		private void GetComBoxTextToDataGridViewPro(ComboBox ComboBo, DataGridView dataGridViewAll, int Index)
		{
			string text = ComboBo.Text;
			int rowIndex = dataGridViewAll.CurrentCell.RowIndex;
			dataGridViewAll.Rows[rowIndex].Cells[Index].Value = text;
		}

		// Token: 0x060002F3 RID: 755 RVA: 0x00051F8F File Offset: 0x0005018F
		private void TextBoxResPro(TextBox Textbo, int length, string name)
		{
			Textbo.Text = name;
			Textbo.MaxLength = length;
			Textbo.TextAlign = HorizontalAlignment.Center;
			Textbo.Visible = true;
		}

		// Token: 0x060002F4 RID: 756 RVA: 0x00051FB2 File Offset: 0x000501B2
		private void ComBoxResPro(ComboBox ComboBo, int Index)
		{
			ComboBo.SelectedIndex = Index;
			ComboBo.DropDownStyle = ComboBoxStyle.DropDownList;
			ComboBo.Visible = true;
		}

		// Token: 0x060002F5 RID: 757 RVA: 0x00051FD0 File Offset: 0x000501D0
		private void load_GroupBox1Pro()
		{
			this.comboBox1.DropDownStyle = ComboBoxStyle.DropDownList;
			公共控件操作.load_CmbBoxNProEng_Ch1(this.comboBox1, Class1.ConSigfTxKind_EngCh, Class1.ConSigfTxKind_EngCh.GetLength(1) - 1);
			this.comboBox1.Visible = false;
			this.TextBoxResPro(this.textBox1, 16, "");
			this.textBox1.Visible = false;
			this.loadDataGridViewPro();
		}

		// Token: 0x060002F6 RID: 758 RVA: 0x00052040 File Offset: 0x00050240
		private void loadDataGridView2Pro()
		{
			this.dataGridView2.RowHeadersVisible = false;
			this.dataGridView2.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
			this.dataGridView2.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
			this.dataGridView2.Dock = DockStyle.Fill;
			this.dataGridView2.AllowUserToResizeColumns = false;
			this.dataGridView2.AllowUserToResizeRows = false;
			DataGridViewTextBoxColumn dataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
			DataGridViewTextBoxColumn dataGridViewTextBoxColumn2 = new DataGridViewTextBoxColumn();
			DataGridViewTextBoxColumn dataGridViewTextBoxColumn3 = new DataGridViewTextBoxColumn();
			DataGridViewTextBoxColumn dataGridViewTextBoxColumn4 = new DataGridViewTextBoxColumn();
			DataGridViewTextBoxColumn dataGridViewTextBoxColumn5 = new DataGridViewTextBoxColumn();
			this.DataGridViewColumnAddPro(this.dataGridView2, dataGridViewTextBoxColumn, Ton5Menu1.DataGridName1[Class1.English_En, 0]);
			dataGridViewTextBoxColumn.Width = 60;
			this.DataGridViewColumnAddPro(this.dataGridView2, dataGridViewTextBoxColumn2, Ton5Menu1.DataGridName1[Class1.English_En, 1]);
			dataGridViewTextBoxColumn2.Width = 60;
			this.DataGridViewColumnAddPro(this.dataGridView2, dataGridViewTextBoxColumn3, Ton5Menu1.DataGridName1[Class1.English_En, 2]);
			dataGridViewTextBoxColumn3.Width = 100;
			this.DataGridViewColumnAddPro(this.dataGridView2, dataGridViewTextBoxColumn4, Ton5Menu1.DataGridName1[Class1.English_En, 3]);
			dataGridViewTextBoxColumn4.Width = 90;
			this.DataGridViewColumnAddPro(this.dataGridView2, dataGridViewTextBoxColumn5, Ton5Menu1.DataGridName1[Class1.English_En, 4]);
			dataGridViewTextBoxColumn5.Width = 90;
			this.dataGridView2.Rows.Add(7);
			for (int i = 0; i <= 7; i++)
			{
				this.dataGridView2.Rows[i].Cells[0].Value = i + 1;
				this.dataGridView2.Rows[i].Cells[1].Value = Ton5Menu1.Tone5DecodeK_EngCh[Class1.English_En, 0];
				this.dataGridView2.Rows[i].Cells[2].Value = Class1.ConAckKind_EngCh[Class1.English_En, 1];
				this.dataGridView2.Rows[i].Cells[3].Value = "";
				this.dataGridView2.Rows[i].Cells[4].Value = "";
			}
		}

		// Token: 0x060002F7 RID: 759 RVA: 0x000522A4 File Offset: 0x000504A4
		private void DisTone5FrePro(int Kind)
		{
			TextBox[] array = new TextBox[]
			{
				this.textBox6,
				this.textBox7,
				this.textBox8,
				this.textBox9,
				this.textBox10,
				this.textBox11,
				this.textBox12,
				this.textBox13,
				this.textBox14,
				this.textBox15,
				this.textBox16,
				this.textBox17,
				this.textBox18,
				this.textBox19,
				this.textBox20,
				this.textBox21
			};
			string text = "";
			公共控件操作.numericUpDownXRes(this.numericUpDown2, 256, 69, 70);
			if (Kind == 3 || Kind == 6 || Kind == 8 || Kind == 10)
			{
				公共控件操作.numericUpDownXRes(this.numericUpDown2, 256, 69, 100);
			}
			else if (Kind == 9 || Kind == 12)
			{
			}
			for (int i = 0; i <= 15; i++)
			{
				switch (Kind)
				{
				case 0:
					text = this.ZVEI1[i].ToString();
					break;
				case 1:
					text = this.PZVEI[i].ToString();
					break;
				case 2:
					text = this.ZVEI2[i].ToString();
					break;
				case 3:
					text = this.ZVEI3[i].ToString();
					break;
				case 4:
					text = this.DZVEI[i].ToString();
					break;
				case 5:
					text = this.PDZVEI[i].ToString();
					break;
				case 6:
					text = this.CCIR12[i].ToString();
					break;
				case 7:
					text = this.PCCIR[i].ToString();
					break;
				case 8:
					text = this.PCCIR[i].ToString();
					break;
				case 9:
					text = this.EEA[i].ToString();
					break;
				case 10:
					text = this.EuroSg[i].ToString();
					break;
				case 11:
					text = this.Natel[i].ToString();
					break;
				case 12:
					text = this.Modat[i].ToString();
					break;
				case 13:
					text = this.CCITT[i].ToString();
					break;
				case 14:
					text = this.EIA[i].ToString();
					break;
				}
				array[i].Enabled = false;
				if (text == "10" || text == "1")
				{
					array[i].Text = "";
				}
				else
				{
					int num = Class1.StrAddress(text, ".");
					if (num == -1)
					{
						text += ".0";
					}
					array[i].Text = text;
				}
			}
		}

		// Token: 0x060002F8 RID: 760 RVA: 0x000525E8 File Offset: 0x000507E8
		private void load_GroupBox2Pro()
		{
			公共控件操作.load_CmbBoxNProEng_Ch1(this.comboBox2, Ton5Menu1.Tone5DecodeK_EngCh, Ton5Menu1.Tone5DecodeK_EngCh.GetLength(1) - 1);
			公共控件操作.load_CmbBoxNProEng_Ch1(this.comboBox3, Class1.ConAckKind_EngCh, Class1.ConAckKind_EngCh.GetLength(1) - 1);
			this.comboBox2.Visible = false;
			this.comboBox3.Visible = false;
			this.TextBoxResPro(this.textBox2, 8, "");
			this.textBox2.Visible = false;
			this.loadDataGridView2Pro();
		}

		// Token: 0x060002F9 RID: 761 RVA: 0x00052674 File Offset: 0x00050874
		private void load_GroBox3_LabelPro()
		{
			for (int i = 0; i <= 12; i++)
			{
				this.Label_Arr[i].Text = Ton5Menu1.lableArrName[Class1.English_En, i];
			}
			this.label3.Visible = false;
			this.label6.Visible = false;
		}

		// Token: 0x060002FA RID: 762 RVA: 0x000526D0 File Offset: 0x000508D0
		private void load_GroBox3_textBoxPro()
		{
			this.TextBoxResPro(this.textBox4, 8, "12345678");
			this.TextBoxResPro(this.textBox3, 8, "12345678");
			this.textBox3.Enabled = false;
			this.TextBoxResPro(this.textBox5, 8, "87654321");
			this.textBox5.Enabled = false;
		}

		// Token: 0x060002FB RID: 763 RVA: 0x00052734 File Offset: 0x00050934
		private void CmbAdd_0_1S_Pro(ComboBox cmbHelp)
		{
			for (int i = 0; i <= 10; i++)
			{
				cmbHelp.Items.Add(i * 100);
			}
			this.ComBoxResPro(cmbHelp, 2);
		}

		// Token: 0x060002FC RID: 764 RVA: 0x00052774 File Offset: 0x00050974
		private void CmbAdd_0_25S_Pro(ComboBox cmbHelp)
		{
			for (int i = 0; i <= 25; i++)
			{
				cmbHelp.Items.Add(i);
			}
			this.ComBoxResPro(cmbHelp, 10);
		}

		// Token: 0x060002FD RID: 765 RVA: 0x000527B4 File Offset: 0x000509B4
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

		// Token: 0x060002FE RID: 766 RVA: 0x00052834 File Offset: 0x00050A34
		private void CmbAdd_40_100_Pro(ComboBox cmbHelp)
		{
			for (int i = 4; i <= 10; i++)
			{
				cmbHelp.Items.Add(i * 10);
			}
			this.ComBoxResPro(cmbHelp, 3);
		}

		// Token: 0x060002FF RID: 767 RVA: 0x00052874 File Offset: 0x00050A74
		private void CmbAdd_CurrStand_Pro(ComboBox cmbHelp)
		{
			cmbHelp.Items.Add("ZVEI1");
			cmbHelp.Items.Add("PZVEI");
			cmbHelp.Items.Add("ZVEI2");
			cmbHelp.Items.Add("ZVEI3");
			cmbHelp.Items.Add("DZVEI");
			cmbHelp.Items.Add("PDZVEI");
			cmbHelp.Items.Add("CCIR1");
			cmbHelp.Items.Add("CCIR2");
			cmbHelp.Items.Add("PCCIR");
			cmbHelp.Items.Add("EEA");
			cmbHelp.Items.Add("Euro Signal");
			cmbHelp.Items.Add("Natel");
			cmbHelp.Items.Add("Modat");
			cmbHelp.Items.Add("CCITT");
			this.ComBoxResPro(cmbHelp, 0);
		}

		// Token: 0x06000300 RID: 768 RVA: 0x0005297C File Offset: 0x00050B7C
		private void load_GroBox3_comboBoxPro()
		{
			公共控件操作.load_CmbBoxNProEng_Ch1(this.CmbAckK, Class1.ConAckKind_EngCh, Class1.ConAckKind_EngCh.GetLength(1) - 1);
			公共控件操作.load_CmbBoxNProEng_Ch1(this.CmbPttK, Class1.PttKind_EngCh, Class1.PttKind_EngCh.GetLength(1) - 1);
			this.CmbAdd_0_1S_Pro(this.CmbFirTm);
			this.CmbAdd_0_1S_Pro(this.comboBox4);
			this.CmbAdd_0_25S_Pro(this.CmbResTm);
			this.CmbAdd_CurrStand_Pro(this.comboBox6);
			this.CmbAdd_ABCDEF_Pro(this.comboBox5);
			this.comboBox5.SelectedIndex = 4;
			this.CmbAdd_ABCDEF_Pro(this.CmbSepa);
			this.CmbSepa.SelectedIndex = 5;
			this.CmbAdd_ABCDEF_Pro(this.CmbGroupCode);
			this.CmbAdd_40_100_Pro(this.comboBox7);
			this.CmbAdd_0_1S_Pro(this.CmbSendTm);
			this.CmbSendTm.SelectedIndex = 2;
			this.CmbAdd_0_1S_Pro(this.comboBox4);
			this.comboBox4.Visible = false;
			this.CmbSendTm.Visible = false;
			this.comboBox7.Visible = false;
			this.DisTone5FrePro(0);
		}

		// Token: 0x06000301 RID: 769 RVA: 0x00052A9E File Offset: 0x00050C9E
		private void load_GroBox3_numericUpDown()
		{
			公共控件操作.numericUpDownXRes(this.numericUpDown1, 17, 0, 1);
			公共控件操作.numericUpDownXRes(this.numericUpDown2, 256, 69, 70);
		}

		// Token: 0x06000302 RID: 770 RVA: 0x00052AC8 File Offset: 0x00050CC8
		private void load_GroBox3_CheckBoxPro()
		{
			for (int i = 0; i <= 0; i++)
			{
				this.CheckBox_Arr[i].Text = Ton5Menu1.ChekcBox_EngCh[Class1.English_En, i];
			}
		}

		// Token: 0x06000303 RID: 771 RVA: 0x00052B0C File Offset: 0x00050D0C
		private void load_GroBox3_ButtonPro()
		{
			for (int i = 0; i <= 1; i++)
			{
				this.Button_Arr[i].Text = Ton5Menu1.Button_EngCh[Class1.English_En, i];
			}
		}

		// Token: 0x06000304 RID: 772 RVA: 0x00052B4D File Offset: 0x00050D4D
		private void load_GroupBox3Pro()
		{
			this.load_GroBox3_numericUpDown();
			this.load_GroBox3_CheckBoxPro();
			this.load_GroBox3_LabelPro();
			this.load_GroBox3_textBoxPro();
			this.load_GroBox3_comboBoxPro();
			this.load_GroBox3_ButtonPro();
			this.checkBox1.Checked = true;
		}

		// Token: 0x06000305 RID: 773 RVA: 0x00052B87 File Offset: 0x00050D87
		private void groupBox4_Enter(object sender, EventArgs e)
		{
		}

		// Token: 0x06000306 RID: 774 RVA: 0x00052B8A File Offset: 0x00050D8A
		private void groupBox2_Enter(object sender, EventArgs e)
		{
		}

		// Token: 0x06000307 RID: 775 RVA: 0x00052B8D File Offset: 0x00050D8D
		private void groupBox1_Enter(object sender, EventArgs e)
		{
		}

		// Token: 0x06000308 RID: 776 RVA: 0x00052B90 File Offset: 0x00050D90
		private string GetCurrCellText(DataGridView dataGridViewAll)
		{
			string result = "";
			try
			{
				int rowIndex = dataGridViewAll.SelectedCells[0].RowIndex;
				int columnIndex = dataGridViewAll.SelectedCells[0].ColumnIndex;
				result = dataGridViewAll[columnIndex, rowIndex].Value.ToString();
			}
			catch
			{
				result = "";
			}
			return result;
		}

		// Token: 0x06000309 RID: 777 RVA: 0x00052C00 File Offset: 0x00050E00
		private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
		{
			int rowIndex = this.dataGridView1.CurrentCell.RowIndex;
			string a = this.dataGridView1.Rows[rowIndex].Cells[1].Value.ToString();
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
				this.comboBox1.SelectedIndex = 公共控件操作.GetCombo_XListPro_Eng_Ch(Class1.ConSigfTxKind_EngCh, this.GetCurrCellText(this.dataGridView1));
			}
			else if (2 == this.dataGridView1.CurrentCell.ColumnIndex)
			{
				this.comboBox1.Visible = false;
				if (a == Class1.ConSigfTxKind_EngCh[Class1.English_En, 0])
				{
					Rectangle cellDisplayRectangle = this.dataGridView1.GetCellDisplayRectangle(this.dataGridView1.CurrentCell.ColumnIndex, this.dataGridView1.CurrentCell.RowIndex, false);
					this.textBox1.Left = cellDisplayRectangle.Left + 3;
					this.textBox1.Top = cellDisplayRectangle.Top + 17;
					this.textBox1.Width = cellDisplayRectangle.Width;
					this.textBox1.Height = cellDisplayRectangle.Height;
					this.textBox1.MaxLength = 8;
					this.textBox1.Visible = true;
					this.textBox1.Focus();
					this.textBox1.Text = this.GetCurrCellText(this.dataGridView1);
				}
				else if (a == Class1.ConSigfTxKind_EngCh[Class1.English_En, 1])
				{
					string callId_String = this.dataGridView1.Rows[rowIndex].Cells[2].Value.ToString();
					特叫类型 特叫类型 = new 特叫类型();
					特叫类型.GiCurrCh = rowIndex;
					特叫类型.OwnId_String = "";
					特叫类型.Spilt_String = "";
					if (a == Class1.ConSigfTxKind_EngCh[Class1.English_En, 1])
					{
						特叫类型.GiKind = 1;
						特叫类型.CallId_String = callId_String;
					}
					特叫类型.ShowDialog(this);
					特叫类型.Dispose();
					if (a == Class1.ConSigfTxKind_EngCh[Class1.English_En, 1])
					{
						this.dataGridView1[2, rowIndex].Value = Class1.GiCallId;
					}
				}
			}
			else if (4 == this.dataGridView1.CurrentCell.ColumnIndex)
			{
				rowIndex = this.dataGridView1.CurrentCell.RowIndex;
				this.comboBox1.Visible = false;
				if (!(this.dataGridView1.Rows[rowIndex].Cells[2].Value.ToString() == ""))
				{
					Rectangle cellDisplayRectangle = this.dataGridView1.GetCellDisplayRectangle(this.dataGridView1.CurrentCell.ColumnIndex, this.dataGridView1.CurrentCell.RowIndex, false);
					this.textBox1.Left = cellDisplayRectangle.Left + 3;
					this.textBox1.Top = cellDisplayRectangle.Top + 17;
					this.textBox1.Width = cellDisplayRectangle.Width;
					this.textBox1.Height = cellDisplayRectangle.Height;
					this.textBox1.MaxLength = 6;
					this.textBox1.Visible = true;
					this.textBox1.Focus();
					this.textBox1.Text = this.GetCurrCellText(this.dataGridView1);
				}
			}
			else
			{
				this.textBox1.Visible = false;
				this.comboBox1.Visible = false;
			}
		}

		// Token: 0x0600030A RID: 778 RVA: 0x000530A4 File Offset: 0x000512A4
		private void dataGridView2_CellClick(object sender, DataGridViewCellEventArgs e)
		{
			int rowIndex = this.dataGridView2.CurrentCell.RowIndex;
			if (1 == this.dataGridView2.CurrentCell.ColumnIndex)
			{
				this.comboBox3.Visible = false;
				this.textBox2.Visible = false;
				Rectangle cellDisplayRectangle = this.dataGridView2.GetCellDisplayRectangle(this.dataGridView2.CurrentCell.ColumnIndex, this.dataGridView2.CurrentCell.RowIndex, false);
				this.comboBox2.Left = cellDisplayRectangle.Left + 4;
				this.comboBox2.Top = cellDisplayRectangle.Top + 18;
				this.comboBox2.Width = cellDisplayRectangle.Width - 2;
				this.comboBox2.Height = cellDisplayRectangle.Height;
				this.comboBox2.Visible = true;
				this.comboBox2.SelectedIndex = 公共控件操作.GetCombo_XListPro_Eng_Ch(Ton5Menu1.Tone5DecodeK_EngCh, this.GetCurrCellText(this.dataGridView2));
				this.comboBox2.Focus();
			}
			else if (2 == this.dataGridView2.CurrentCell.ColumnIndex)
			{
				this.comboBox2.Visible = false;
				this.textBox2.Visible = false;
				if (!(this.dataGridView2.Rows[rowIndex].Cells[3].Value.ToString() == ""))
				{
					Rectangle cellDisplayRectangle = this.dataGridView2.GetCellDisplayRectangle(this.dataGridView2.CurrentCell.ColumnIndex, this.dataGridView2.CurrentCell.RowIndex, false);
					this.comboBox3.Left = cellDisplayRectangle.Left + 4;
					this.comboBox3.Top = cellDisplayRectangle.Top + 18;
					this.comboBox3.Width = cellDisplayRectangle.Width - 2;
					this.comboBox3.Height = cellDisplayRectangle.Height;
					this.comboBox3.Visible = true;
					this.comboBox3.SelectedIndex = 公共控件操作.GetCombo_XListPro_Eng_Ch(Class1.ConAckKind_EngCh, this.GetCurrCellText(this.dataGridView2));
					this.comboBox3.Focus();
				}
			}
			else if (3 == this.dataGridView2.CurrentCell.ColumnIndex)
			{
				this.comboBox3.Visible = false;
				this.comboBox2.Visible = false;
				Rectangle cellDisplayRectangle = this.dataGridView2.GetCellDisplayRectangle(this.dataGridView2.CurrentCell.ColumnIndex, this.dataGridView2.CurrentCell.RowIndex, false);
				this.textBox2.Left = cellDisplayRectangle.Left + 3;
				this.textBox2.Top = cellDisplayRectangle.Top + 17;
				this.textBox2.Width = cellDisplayRectangle.Width;
				this.textBox2.Height = cellDisplayRectangle.Height;
				this.textBox2.MaxLength = 12;
				this.textBox2.Visible = true;
				this.textBox2.Focus();
				this.textBox2.Text = this.GetCurrCellText(this.dataGridView2);
			}
			else if (4 == this.dataGridView2.CurrentCell.ColumnIndex)
			{
				this.comboBox3.Visible = false;
				this.comboBox2.Visible = false;
				this.comboBox1.Visible = false;
				if (!(this.dataGridView2.Rows[rowIndex].Cells[3].Value.ToString() == ""))
				{
					Rectangle cellDisplayRectangle = this.dataGridView2.GetCellDisplayRectangle(this.dataGridView2.CurrentCell.ColumnIndex, this.dataGridView2.CurrentCell.RowIndex, false);
					this.textBox2.Left = cellDisplayRectangle.Left + 3;
					this.textBox2.Top = cellDisplayRectangle.Top + 17;
					this.textBox2.Width = cellDisplayRectangle.Width;
					this.textBox2.Height = cellDisplayRectangle.Height;
					this.textBox2.MaxLength = 6;
					this.textBox2.Visible = true;
					this.textBox2.Focus();
					this.textBox2.Text = this.GetCurrCellText(this.dataGridView2);
				}
			}
			else
			{
				this.textBox2.Visible = false;
				this.comboBox2.Visible = false;
				this.comboBox3.Visible = false;
			}
		}

		// Token: 0x0600030B RID: 779 RVA: 0x00053558 File Offset: 0x00051758
		private string GetTxOneToneChStringPro(string[] n, int i)
		{
			int num = Class1.Tone5TxBegAddr / Class1.ConOneRowDatCt;
			num += Class1.ConOneTxTone5ChDatCt * i / Class1.ConOneRowDatCt;
			string text = n[Class1.FielBegRow + num];
			string text2 = text.Substring(Class1.ConUseChDatSta + 1, text.Length - Class1.ConUseChDatSta - 1);
			text = n[Class1.FielBegRow + num + 1];
			text2 += text.Substring(Class1.ConUseChDatSta + 1, text.Length - Class1.ConUseChDatSta - 1);
			num = Class1.ConOneTxTone5ChDatCt * i % Class1.ConOneRowDatCt;
			num <<= 1;
			return text2.Substring(num, 2 * Class1.ConOneTxTone5ChDatCt);
		}

		// Token: 0x0600030C RID: 780 RVA: 0x000535FC File Offset: 0x000517FC
		private string GetRxOneToneChStringPro(string[] n, int i)
		{
			int num = Class1.Tone5RxBegAddr / Class1.ConOneRowDatCt;
			num += Class1.ConOneRxTone5ChDatCt * i / Class1.ConOneRowDatCt;
			string text = n[Class1.FielBegRow + num];
			string text2 = text.Substring(Class1.ConUseChDatSta + 1, text.Length - Class1.ConUseChDatSta - 1);
			text = n[Class1.FielBegRow + num + 1];
			text2 += text.Substring(Class1.ConUseChDatSta + 1, text.Length - Class1.ConUseChDatSta - 1);
			num = Class1.ConOneRxTone5ChDatCt * i % Class1.ConOneRowDatCt;
			num <<= 1;
			return text2.Substring(num, 2 * Class1.ConOneRxTone5ChDatCt);
		}

		// Token: 0x0600030D RID: 781 RVA: 0x000536A0 File Offset: 0x000518A0
		private void Dis5ToneTxDataPro(string[] DtmfCh)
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
						this.dataGridView1.Rows[i].Cells[4].Value = "";
					}
					else
					{
						string text = DtmfCh[i].Substring(8, 2);
						int num = Convert.ToInt32(text, 16);
						num &= 31;
						this.dataGridView1.Rows[i].Cells[2].Value = DtmfCh[i].Substring(0, num);
						if (this.dataGridView1.Rows[i].Cells[2].Value.ToString() == "")
						{
							this.dataGridView1.Rows[i].Cells[1].Value = "";
							this.dataGridView1.Rows[i].Cells[3].Value = "";
							this.dataGridView1.Rows[i].Cells[4].Value = "";
						}
						int num2 = num & 96;
						text = DtmfCh[i].Substring(42, 2);
						num = Convert.ToInt32(text, 16);
						num2 = (num & 96);
						num2 >>= 5;
						if (num2 > 2)
						{
							num2 = 0;
						}
						this.dataGridView1.Rows[i].Cells[1].Value = Class1.ConSigfTxKind_EngCh[Class1.English_En, num2];
						num &= 31;
						num <<= 1;
						text = DtmfCh[i].Substring(10, num);
						if (text == "            ")
						{
							text = "";
						}
						this.dataGridView1.Rows[i].Cells[3].Value = text;
						text = DtmfCh[i].Substring(56, 2);
						num = Convert.ToInt32(text, 16);
						num &= 15;
						num <<= 1;
						text = DtmfCh[i].Substring(44, num);
						text = Class2.StringChNamePro(text);
						if (text == "            ")
						{
							text = "";
						}
						this.dataGridView1.Rows[i].Cells[4].Value = text;
					}
				}
			}
			catch
			{
			}
		}

		// Token: 0x0600030E RID: 782 RVA: 0x000539FC File Offset: 0x00051BFC
		private void Dis5ToneRxDataPro(string[] DtmfCh)
		{
			try
			{
				for (int i = 0; i <= 7; i++)
				{
					if (!Class2.UseFulChkPro(DtmfCh[8], i))
					{
						this.dataGridView2.Rows[i].Cells[1].Value = "";
						this.dataGridView2.Rows[i].Cells[2].Value = "";
						this.dataGridView2.Rows[i].Cells[3].Value = "";
					}
					else
					{
						string text = DtmfCh[i].Substring(0, 2);
						int num = Convert.ToInt32(text, 16);
						int num2 = num & 7;
						this.dataGridView2.Rows[i].Cells[1].Value = Ton5Menu1.Tone5DecodeK_EngCh[Class1.English_En, num2];
						num2 = (num & 24);
						num2 >>= 3;
						this.dataGridView2.Rows[i].Cells[2].Value = Class1.ConAckKind_EngCh[Class1.English_En, num2];
						text = DtmfCh[i].Substring(14, 2);
						num = Convert.ToInt32(text, 16);
						num &= 15;
						this.dataGridView2.Rows[i].Cells[3].Value = DtmfCh[i].Substring(2, num);
						if (this.dataGridView2.Rows[i].Cells[3].Value.ToString() == "")
						{
							this.dataGridView2.Rows[i].Cells[1].Value = "";
							this.dataGridView2.Rows[i].Cells[2].Value = "";
							this.dataGridView2.Rows[i].Cells[4].Value = "";
						}
						else
						{
							text = DtmfCh[i].Substring(28, 2);
							num = Convert.ToInt32(text, 16);
							num &= 15;
							num <<= 1;
							text = DtmfCh[i].Substring(16, num);
							text = Class2.StringChNamePro(text);
							if (text == "            ")
							{
								text = "";
							}
							this.dataGridView2.Rows[i].Cells[4].Value = text;
						}
					}
				}
			}
			catch
			{
			}
		}

		// Token: 0x0600030F RID: 783 RVA: 0x00053CE0 File Offset: 0x00051EE0
		private void Dis5ToneSetDataPro(string Datastr)
		{
			string text = Datastr.Substring(0, 10);
			string value = Datastr.Substring(10, 2);
			string value2 = Datastr.Substring(12, 2);
			string value3 = Datastr.Substring(14, 2);
			string value4 = Datastr.Substring(16, 2);
			string value5 = Datastr.Substring(18, 2);
			string value6 = Datastr.Substring(20, 2);
			string value7 = Datastr.Substring(22, 2);
			string text2 = Datastr.Substring(24, 10);
			string text3 = Datastr.Substring(34, 10);
			string value8 = Datastr.Substring(50, 2);
			try
			{
				string value9 = text.Substring(9, 1);
				int num = Convert.ToInt32(value9, 16);
				this.textBox4.Text = text.Substring(0, num);
				num = Convert.ToInt32(value, 16);
				int num2 = num & 31;
				this.CmbSendTm.SelectedIndex = num2;
				num = Convert.ToInt32(value2, 16);
				num2 = (num & 31);
				this.CmbResTm.SelectedIndex = num2;
				num = Convert.ToInt32(value3, 16);
				num2 = (num & 15);
				this.CmbFirTm.SelectedIndex = num2;
				num = Convert.ToInt32(value4, 16);
				num2 = (num & 15);
				this.comboBox4.SelectedIndex = num2;
				num = Convert.ToInt32(value5, 16);
				num2 = (num & 7);
				this.CmbGroupCode.SelectedIndex = num2;
				num2 = (num & 56);
				num2 >>= 3;
				this.comboBox5.SelectedIndex = num2;
				num2 = (num & 192);
				num2 >>= 6;
				this.CmbAckK.SelectedIndex = num2;
				num = Convert.ToInt32(value6, 16);
				num2 = (num & 15);
				this.comboBox6.SelectedIndex = num2;
				this.DisTone5FrePro(num2);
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
				num = Convert.ToInt32(value7, 16);
				num2 = (num & 7);
				this.comboBox7.SelectedIndex = num2;
				num2 = (num & 24);
				num2 >>= 3;
				this.CmbPttK.SelectedIndex = num2;
				value9 = text2.Substring(8, 2);
				num = Convert.ToInt32(value9, 16);
				num &= 15;
				this.textBox3.Text = text2.Substring(0, num);
				value9 = text3.Substring(8, 2);
				num = Convert.ToInt32(value9, 16);
				num &= 15;
				this.textBox5.Text = text3.Substring(0, num);
				num = Convert.ToInt32(value8, 16);
				this.numericUpDown2.Value = num;
			}
			catch
			{
			}
		}

		// Token: 0x06000310 RID: 784 RVA: 0x00053FC0 File Offset: 0x000521C0
		private void LoadToneFileDataDisPro()
		{
			try
			{
				string text = Class1.ReadFileDataPro(this.GiFileName2);
				string[] array = text.Split(new char[]
				{
					'\r'
				});
				int num = Class1.Tone5SetAddr / Class1.ConOneRowDatCt;
				string text2 = array[Class1.FielBegRow + num];
				text2 = Class2.AutoAdd_n_Pro(text2);
				text2 = text2.Substring(Class1.ConUseChDatSta + 1, text2.Length - Class1.ConUseChDatSta - 1);
				string[] array2 = new string[18];
				for (int i = 0; i <= 15; i++)
				{
					array2[i] = this.GetTxOneToneChStringPro(array, i);
				}
				array2[16] = text2.Substring(44, 2);
				array2[17] = text2.Substring(46, 2);
				string[] array3 = new string[9];
				for (int i = 0; i <= 7; i++)
				{
					array3[i] = this.GetRxOneToneChStringPro(array, i);
				}
				array3[8] = text2.Substring(48, 2);
				this.Dis5ToneTxDataPro(array2);
				this.Dis5ToneRxDataPro(array3);
				this.Dis5ToneSetDataPro(text2);
				num = Class1.ConSetBegAddr / Class1.ConOneRowDatCt;
				text = array[Class1.FielBegRow + num];
				text = Class2.AutoAdd_n_Pro(text);
				text2 = text.Substring(44, 1);
				num = Convert.ToInt32(text2, 16);
				this.numericUpDown1.Value = num + 1;
			}
			catch
			{
				string text3 = this.MessBoxName[Class1.English_En, 1];
				MessageBox.Show(text3, Class1.RadioName);
			}
		}

		// Token: 0x06000311 RID: 785 RVA: 0x0005415C File Offset: 0x0005235C
		private void SetContrlAs_arrPro()
		{
			this.Label_Arr = new Label[23];
			this.Label_Arr[0] = this.label1;
			this.Label_Arr[1] = this.label2;
			this.Label_Arr[2] = this.label4;
			this.Label_Arr[3] = this.label8;
			this.Label_Arr[4] = this.label7;
			this.Label_Arr[5] = this.label11;
			this.Label_Arr[6] = this.label13;
			this.Label_Arr[7] = this.label32;
			this.Label_Arr[8] = this.label9;
			this.Label_Arr[9] = this.label14;
			this.Label_Arr[10] = this.label15;
			this.Label_Arr[11] = this.label10;
			this.Label_Arr[12] = this.label12;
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
			this.CheckBox_Arr[0] = this.checkBox1;
			this.GroupBox_Arr = new GroupBox[4];
			this.GroupBox_Arr[0] = this.groupBox1;
			this.GroupBox_Arr[1] = this.groupBox2;
			this.GroupBox_Arr[2] = this.groupBox3;
			this.GroupBox_Arr[3] = this.groupBox6;
			this.Button_Arr = new Button[2];
			this.Button_Arr[0] = this.button1;
			this.Button_Arr[1] = this.button2;
		}

		// Token: 0x06000312 RID: 786 RVA: 0x0005435C File Offset: 0x0005255C
		private void Ton5Menu1_Load(object sender, EventArgs e)
		{
			base.Icon = new Icon(Class1.MainFilePath + "logo.ico");
			this.SetContrlAs_arrPro();
			this.tabPage1.Text = Ton5Menu1.tabContro_EngCh[Class1.English_En, 0];
			this.tabPage2.Text = Ton5Menu1.tabContro_EngCh[Class1.English_En, 1];
			for (int i = 0; i <= 3; i++)
			{
				this.GroupBox_Arr[i].Text = Ton5Menu1.GroupBox_EngCh[Class1.English_En, i];
			}
			this.load_GroupBox1Pro();
			this.load_GroupBox2Pro();
			this.load_GroupBox3Pro();
			this.LoadToneFileDataDisPro();
			this.dataGridView1.Columns[3].Visible = false;
			this.dataGridView2.Columns[2].Visible = false;
			this.CmbAckK.Visible = false;
			this.label2.Visible = false;
		}

		// Token: 0x06000313 RID: 787 RVA: 0x00054460 File Offset: 0x00052660
		private string Get5ToneTxChUseFulStringPro(DataGridView datGridView, int chnum)
		{
			string text = "";
			for (int i = 0; i < chnum; i++)
			{
				if (datGridView.Rows[i].Cells[2].Value == null)
				{
					datGridView.Rows[i].Cells[2].Value = "";
				}
				if (datGridView.Rows[i].Cells[2].Value.ToString() == "")
				{
					text += "0";
				}
				else
				{
					text += "1";
				}
			}
			return Class2.GetChUseFulStringPro(chnum, text);
		}

		// Token: 0x06000314 RID: 788 RVA: 0x00054530 File Offset: 0x00052730
		private string Get5ToneRxChUseFulStringPro(DataGridView datGridView, int chnum)
		{
			string text = "";
			for (int i = 0; i < chnum; i++)
			{
				if (datGridView.Rows[i].Cells[3].Value == null)
				{
					datGridView.Rows[i].Cells[3].Value = "";
				}
				if (datGridView.Rows[i].Cells[3].Value.ToString() == "")
				{
					text += "0";
				}
				else
				{
					text += "1";
				}
			}
			return Class2.GetChUseFulStringPro(chnum, text);
		}

		// Token: 0x06000315 RID: 789 RVA: 0x00054600 File Offset: 0x00052800
		private string Get5ToneSetDataStringPro()
		{
			string[] array = new string[14];
			array[0] = Class2.ChgToDatPro(this.textBox4.Text, 8, 0);
			int num = 0;
			array[1] = Class1.DataToHexStr((long)num);
			num = this.CmbResTm.SelectedIndex;
			array[2] = Class1.DataToHexStr((long)num);
			num = this.CmbFirTm.SelectedIndex;
			array[3] = Class1.DataToHexStr((long)num);
			num = 0;
			array[4] = Class1.DataToHexStr((long)num);
			num = this.CmbGroupCode.SelectedIndex;
			int num2 = this.comboBox5.SelectedIndex;
			int num3 = this.CmbAckK.SelectedIndex;
			int num4 = num;
			num2 <<= 3;
			num4 |= num2;
			num3 <<= 6;
			num4 |= num3;
			array[5] = Class1.DataToHexStr((long)num4);
			num = this.comboBox6.SelectedIndex;
			int num5 = this.CmbSepa.SelectedIndex;
			int num6 = Class2.ChgBoolToDatPro(this.checkBox1.Checked);
			num4 = num;
			num5 <<= 4;
			num4 |= num5;
			num6 <<= 7;
			num4 |= num6;
			array[6] = Class1.DataToHexStr((long)num4);
			num = 0;
			num2 = this.CmbPttK.SelectedIndex;
			num4 = num;
			num2 <<= 3;
			num4 |= num2;
			array[7] = Class1.DataToHexStr((long)num4);
			array[8] = Class2.ChgToDatPro(this.textBox3.Text, 8, 0);
			array[9] = Class2.ChgToDatPro(this.textBox5.Text, 8, 0);
			array[10] = this.Get5ToneTxChUseFulStringPro(this.dataGridView1, 16);
			array[11] = this.Get5ToneRxChUseFulStringPro(this.dataGridView2, 8);
			num = (int)this.numericUpDown2.Value;
			array[12] = Class1.DataToHexStr((long)num);
			for (int i = 1; i <= 12; i++)
			{
				array[0] = array[0] + array[i];
			}
			array[0] = array[0] + "202020202020";
			string strTemp = Class1.Chga_z_ToA_Z(array[0]);
			return Class1.ChgCharTo_EF_Pro(strTemp);
		}

		// Token: 0x06000316 RID: 790 RVA: 0x000547E0 File Offset: 0x000529E0
		private string Get5ToneTxDataStringPro()
		{
			string[] array = new string[16];
			string[] array2 = new string[16];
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
				if (this.dataGridView1.Rows[i].Cells[4].Value == null)
				{
					this.dataGridView1.Rows[i].Cells[4].Value = "";
				}
				text = this.dataGridView1.Rows[i].Cells[2].Value.ToString();
				array2[0] = Class2.ChgToDatPro(text, 8, 0);
				text = this.dataGridView1.Rows[i].Cells[3].Value.ToString();
				int num = text.Length;
				num >>= 1;
				text = Class1.StrAutoAdd0X20Pro(text, 32);
				string stringTemp = this.dataGridView1.Rows[i].Cells[1].Value.ToString();
				int num2 = 公共控件操作.GetCombo_XListPro_Eng_Ch(Class1.ConSigfTxKind_EngCh, stringTemp);
				num2 <<= 5;
				num |= num2;
				array2[1] = text + Class1.DataToHexStr((long)num);
				text = this.dataGridView1.Rows[i].Cells[4].Value.ToString();
				num = text.Length;
				text = Class2.ChgStringToAcsPro(text, 6);
				array2[2] = text + Class1.DataToHexStr((long)num);
				array[i] = "";
				for (int j = 0; j <= 2; j++)
				{
					array[i] += array2[j];
				}
				array[i] += "202020";
				if (i != 0)
				{
					array[0] = array[0] + array[i];
				}
			}
			text = Class1.Chga_z_ToA_Z(array[0]);
			return Class1.ChgCharTo_EF_Pro(text);
		}

		// Token: 0x06000317 RID: 791 RVA: 0x00054AFC File Offset: 0x00052CFC
		private string Get5ToneRxDataStringPro()
		{
			string[] array = new string[16];
			string[] array2 = new string[16];
			string text;
			for (int i = 0; i <= 7; i++)
			{
				if (this.dataGridView2.Rows[i].Cells[1].Value == null)
				{
					this.dataGridView2.Rows[i].Cells[1].Value = "";
				}
				if (this.dataGridView2.Rows[i].Cells[2].Value == null)
				{
					this.dataGridView2.Rows[i].Cells[2].Value = "";
				}
				if (this.dataGridView2.Rows[i].Cells[3].Value == null)
				{
					this.dataGridView2.Rows[i].Cells[3].Value = "";
				}
				if (this.dataGridView2.Rows[i].Cells[4].Value == null)
				{
					this.dataGridView2.Rows[i].Cells[4].Value = "";
				}
				string stringTemp = this.dataGridView2.Rows[i].Cells[1].Value.ToString();
				int combo_XListPro_Eng_Ch = 公共控件操作.GetCombo_XListPro_Eng_Ch(Ton5Menu1.Tone5DecodeK_EngCh, stringTemp);
				stringTemp = this.dataGridView2.Rows[i].Cells[2].Value.ToString();
				int num = 公共控件操作.GetCombo_XListPro_Eng_Ch(Class1.ConAckKind_EngCh, stringTemp);
				num <<= 3;
				int num2 = combo_XListPro_Eng_Ch;
				num2 |= num;
				array2[0] = Class1.DataToHexStr((long)num2);
				text = this.dataGridView2.Rows[i].Cells[3].Value.ToString();
				array2[1] = Class2.ChgToDatPro(text, 12, 0);
				text = this.dataGridView2.Rows[i].Cells[4].Value.ToString();
				num2 = text.Length;
				text = Class2.ChgStringToAcsPro(text, 6);
				array2[2] = text + Class1.DataToHexStr((long)num2);
				array[i] = "";
				for (int j = 0; j <= 2; j++)
				{
					array[i] += array2[j];
				}
				array[i] += "20";
				if (i != 0)
				{
					array[0] = array[0] + array[i];
				}
			}
			text = Class1.Chga_z_ToA_Z(array[0]);
			return Class1.ChgCharTo_EF_Pro(text);
		}

		// Token: 0x06000318 RID: 792 RVA: 0x00054E0C File Offset: 0x0005300C
		private void Sav5ToneDataPro(string CurrStr)
		{
			string text = Class1.ReadFileDataPro(this.GiFileName2);
			string[] array = text.Split(new char[]
			{
				'\r'
			});
			int num = Class1.Tone5TxBegAddr / Class1.ConOneRowDatCt;
			text = array[Class1.FielBegRow + num];
			num = Class1.FielBegRow + num;
			for (int i = 0; i < 21; i++)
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
			array[Class1.FielBegRow + num] = text2.Substring(0, 44) + text + text2.Substring(45, text2.Length - 45);
			Class1.SaveFileDataPro(this.GiFileName2, array);
		}

		// Token: 0x06000319 RID: 793 RVA: 0x00054F34 File Offset: 0x00053134
		private void button3_Click(object sender, EventArgs e)
		{
			string[] array = new string[]
			{
				this.Get5ToneTxDataStringPro(),
				this.Get5ToneSetDataStringPro(),
				this.Get5ToneRxDataStringPro()
			};
			this.Sav5ToneDataPro(array[0] + array[1] + array[2]);
			base.Close();
		}

		// Token: 0x0600031A RID: 794 RVA: 0x00054F80 File Offset: 0x00053180
		private void button4_Click(object sender, EventArgs e)
		{
			base.Close();
		}

		// Token: 0x0600031B RID: 795 RVA: 0x00054F8A File Offset: 0x0005318A
		private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
		{
		}

		// Token: 0x0600031C RID: 796 RVA: 0x00054F8D File Offset: 0x0005318D
		private void comboBox6_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.DisTone5FrePro(this.comboBox6.SelectedIndex);
		}

		// Token: 0x0600031D RID: 797 RVA: 0x00054FA4 File Offset: 0x000531A4
		private void CmbPttK_SelectedIndexChanged(object sender, EventArgs e)
		{
			switch (this.CmbPttK.SelectedIndex)
			{
			case 0:
				this.textBox3.Enabled = false;
				this.textBox5.Enabled = false;
				break;
			case 1:
				this.textBox5.Enabled = false;
				this.textBox3.Enabled = true;
				break;
			case 2:
				this.textBox5.Enabled = true;
				this.textBox3.Enabled = false;
				break;
			case 3:
				this.textBox3.Enabled = true;
				this.textBox5.Enabled = true;
				break;
			}
		}

		// Token: 0x0600031E RID: 798 RVA: 0x0005504C File Offset: 0x0005324C
		private void ComBoxAutoChgPro(ComboBox ComboBo, ComboBox ComboBo1, ComboBox ComboBo2)
		{
			if (ComboBo.SelectedIndex == ComboBo1.SelectedIndex)
			{
				if (ComboBo1.SelectedIndex <= 4)
				{
					ComboBo1.SelectedIndex++;
				}
				else
				{
					ComboBo1.SelectedIndex = 0;
				}
				if (ComboBo2.SelectedIndex == ComboBo1.SelectedIndex)
				{
					do
					{
						if (ComboBo2.SelectedIndex <= 4)
						{
							ComboBo2.SelectedIndex++;
						}
						else
						{
							ComboBo2.SelectedIndex = 0;
						}
					}
					while (ComboBo.SelectedIndex == ComboBo2.SelectedIndex);
				}
			}
			else if (ComboBo.SelectedIndex == ComboBo2.SelectedIndex)
			{
				if (ComboBo2.SelectedIndex <= 4)
				{
					ComboBo2.SelectedIndex++;
				}
				else
				{
					ComboBo2.SelectedIndex = 0;
				}
				if (ComboBo2.SelectedIndex == ComboBo1.SelectedIndex)
				{
					do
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
					while (ComboBo.SelectedIndex == ComboBo1.SelectedIndex);
				}
			}
		}

		// Token: 0x0600031F RID: 799 RVA: 0x0005517B File Offset: 0x0005337B
		private void CmbGroupCode_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.ComBoxAutoChgPro(this.CmbGroupCode, this.comboBox5, this.CmbSepa);
		}

		// Token: 0x06000320 RID: 800 RVA: 0x00055197 File Offset: 0x00053397
		private void comboBox5_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.ComBoxAutoChgPro(this.comboBox5, this.CmbGroupCode, this.CmbSepa);
		}

		// Token: 0x06000321 RID: 801 RVA: 0x000551B3 File Offset: 0x000533B3
		private void CmbSepa_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.ComBoxAutoChgPro(this.CmbSepa, this.CmbGroupCode, this.comboBox5);
		}

		// Token: 0x06000322 RID: 802 RVA: 0x000551D0 File Offset: 0x000533D0
		private void comboBox1_Leave(object sender, EventArgs e)
		{
			int rowIndex = this.dataGridView1.CurrentCell.RowIndex;
			this.GetComBoxTextToDataGridViewPro(this.comboBox1, this.dataGridView1, 1);
			if (this.dataGridView1.Rows[rowIndex].Cells[2].Value.ToString() == "")
			{
				this.dataGridView1.Rows[rowIndex].Cells[2].Value = "12345";
				if (this.dataGridView1.Rows[rowIndex].Cells[3].Value.ToString() == "")
				{
					this.dataGridView1.Rows[rowIndex].Cells[3].Value = "313233343536";
				}
				if (this.dataGridView1.Rows[rowIndex].Cells[4].Value.ToString() == "")
				{
					this.dataGridView1.Rows[rowIndex].Cells[4].Value = "5T-" + Class1.DataTo10Str((long)(rowIndex + 1));
				}
			}
		}

		// Token: 0x06000323 RID: 803 RVA: 0x00055330 File Offset: 0x00053530
		private void textBox1_KeyPress(object sender, KeyPressEventArgs e)
		{
			if (this.dataGridView1.CurrentCell.ColumnIndex == 2)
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
					int num2 = this.dataGridView1.SelectedCells[0].ColumnIndex;
					num2++;
					this.dataGridView1.CurrentCell = this.dataGridView1.CurrentRow.Cells[num2];
					this.dataGridView1.Focus();
				}
			}
			else if (this.dataGridView1.CurrentCell.ColumnIndex == 3 || this.dataGridView1.CurrentCell.ColumnIndex == 4)
			{
				bool handled = Class1.AsciiKeyUseFulChkPro(e.KeyChar);
				e.KeyChar = Class1.ChgChar_a_z_ToA_Z(e.KeyChar);
				e.Handled = handled;
				if (e.KeyChar == '\r')
				{
					this.textBox1.Visible = false;
					if (this.dataGridView1.CurrentCell.ColumnIndex == 3)
					{
						int num2 = this.dataGridView1.SelectedCells[0].ColumnIndex;
						num2++;
						this.dataGridView1.CurrentCell = this.dataGridView1.CurrentRow.Cells[num2];
					}
					this.dataGridView1.Focus();
				}
			}
		}

		// Token: 0x06000324 RID: 804 RVA: 0x000554F4 File Offset: 0x000536F4
		private void textBox1_Leave(object sender, EventArgs e)
		{
			string text = this.textBox1.Text;
			int rowIndex = this.dataGridView1.CurrentCell.RowIndex;
			if (this.dataGridView1.CurrentCell.ColumnIndex == 2 || this.dataGridView1.CurrentCell.ColumnIndex == 3 || this.dataGridView1.CurrentCell.ColumnIndex == 4)
			{
				this.textBox1.Visible = false;
				if (this.dataGridView1.CurrentCell.ColumnIndex == 2)
				{
					this.dataGridView1.Rows[rowIndex].Cells[this.dataGridView1.CurrentCell.ColumnIndex].Value = text;
					if (this.dataGridView1.Rows[rowIndex].Cells[1].Value.ToString() == "")
					{
						this.dataGridView1.Rows[rowIndex].Cells[1].Value = Class1.ConSigfTxKind_EngCh[Class1.English_En, 0];
					}
					if (this.dataGridView1.Rows[rowIndex].Cells[4].Value.ToString() == "")
					{
						this.dataGridView1.Rows[rowIndex].Cells[4].Value = "5T-" + Class1.DataTo10Str((long)(rowIndex + 1));
					}
				}
				if (this.dataGridView1.Rows[rowIndex].Cells[2].Value.ToString() == "")
				{
					this.dataGridView1.Rows[rowIndex].Cells[1].Value = "";
					this.dataGridView1.Rows[rowIndex].Cells[3].Value = "";
					this.dataGridView1.Rows[rowIndex].Cells[4].Value = "";
				}
				else
				{
					this.dataGridView1.Rows[rowIndex].Cells[this.dataGridView1.CurrentCell.ColumnIndex].Value = text;
				}
			}
		}

		// Token: 0x06000325 RID: 805 RVA: 0x0005577C File Offset: 0x0005397C
		private void comboBox3_Leave(object sender, EventArgs e)
		{
			int rowIndex = this.dataGridView2.CurrentCell.RowIndex;
			if (!(this.dataGridView2.Rows[rowIndex].Cells[3].Value.ToString() == ""))
			{
				this.GetComBoxTextToDataGridViewPro(this.comboBox3, this.dataGridView2, 2);
			}
		}

		// Token: 0x06000326 RID: 806 RVA: 0x000557E8 File Offset: 0x000539E8
		private void comboBox2_Leave(object sender, EventArgs e)
		{
			int rowIndex = this.dataGridView2.CurrentCell.RowIndex;
			this.GetComBoxTextToDataGridViewPro(this.comboBox2, this.dataGridView2, 1);
			try
			{
				if (this.dataGridView2.Rows[rowIndex].Cells[3].Value.ToString() == "")
				{
					this.dataGridView2.Rows[rowIndex].Cells[2].Value = Class1.ConAckKind_EngCh[Class1.English_En, 1];
					this.dataGridView2.Rows[rowIndex].Cells[3].Value = "123456789";
					if (this.dataGridView2.Rows[rowIndex].Cells[4].Value.ToString() == "")
					{
						this.dataGridView2.Rows[rowIndex].Cells[4].Value = "5T-" + Class1.DataTo10Str((long)(rowIndex + 1));
					}
				}
			}
			catch
			{
				this.dataGridView2.Rows[rowIndex].Cells[2].Value = Class1.ConAckKind_EngCh[Class1.English_En, 1];
				this.dataGridView2.Rows[rowIndex].Cells[3].Value = "123456789";
				this.dataGridView2.Rows[rowIndex].Cells[4].Value = "5T-" + Class1.DataTo10Str((long)(rowIndex + 1));
			}
		}

		// Token: 0x06000327 RID: 807 RVA: 0x000559D4 File Offset: 0x00053BD4
		private void textBox2_KeyPress(object sender, KeyPressEventArgs e)
		{
			if (this.dataGridView2.CurrentCell.ColumnIndex == 3)
			{
				bool handled = Class1.DtmfKeyUseFulChkPro(e.KeyChar);
				e.Handled = handled;
				if (e.KeyChar >= 'a' && e.KeyChar <= 'z')
				{
					int num = (int)e.KeyChar;
					num -= 32;
					e.KeyChar = (char)num;
				}
				switch (this.comboBox6.SelectedIndex)
				{
				case 3:
					if ((e.KeyChar >= 'B' && e.KeyChar <= 'D') || e.KeyChar == 'F')
					{
						e.Handled = true;
					}
					break;
				case 5:
				case 7:
				case 8:
				case 13:
					if (e.KeyChar == 'F')
					{
						e.Handled = true;
					}
					break;
				case 10:
				case 12:
					if ((e.KeyChar >= 'A' && e.KeyChar <= 'D') || e.KeyChar == 'F')
					{
						e.Handled = true;
					}
					break;
				}
				if (e.KeyChar == '\r')
				{
					this.textBox2.Visible = false;
					int num2 = this.dataGridView1.SelectedCells[0].ColumnIndex;
					num2++;
					this.dataGridView1.CurrentCell = this.dataGridView1.CurrentRow.Cells[num2];
					this.dataGridView1.Focus();
				}
			}
			else if (this.dataGridView2.CurrentCell.ColumnIndex == 4)
			{
				bool handled = Class1.AsciiKeyUseFulChkPro(e.KeyChar);
				e.KeyChar = Class1.ChgChar_a_z_ToA_Z(e.KeyChar);
				e.Handled = handled;
				if (e.KeyChar == '\r')
				{
					this.textBox2.Visible = false;
					if (this.dataGridView2.CurrentCell.ColumnIndex == 3)
					{
						int num2 = this.dataGridView2.SelectedCells[0].ColumnIndex;
						num2++;
						this.dataGridView2.CurrentCell = this.dataGridView2.CurrentRow.Cells[num2];
					}
					this.dataGridView2.Focus();
				}
			}
		}

		// Token: 0x06000328 RID: 808 RVA: 0x00055C48 File Offset: 0x00053E48
		private void textBox2_Leave(object sender, EventArgs e)
		{
			string text = this.textBox2.Text;
			int rowIndex = this.dataGridView2.CurrentCell.RowIndex;
			if (this.dataGridView2.CurrentCell.ColumnIndex == 3)
			{
				if (text == "")
				{
					this.dataGridView2.Rows[rowIndex].Cells[1].Value = "";
					this.dataGridView2.Rows[rowIndex].Cells[2].Value = "";
					this.dataGridView2.Rows[rowIndex].Cells[4].Value = "";
				}
				else if (this.dataGridView2.Rows[rowIndex].Cells[3].Value.ToString() == "")
				{
					this.dataGridView2.Rows[rowIndex].Cells[1].Value = Ton5Menu1.Tone5DecodeK_EngCh[Class1.English_En, 1];
					this.dataGridView2.Rows[rowIndex].Cells[2].Value = Class1.ConAckKind_EngCh[Class1.English_En, 1];
					this.dataGridView2.Rows[rowIndex].Cells[4].Value = "5T-" + Class1.DataTo10Str((long)(rowIndex + 1));
				}
			}
			if (this.dataGridView2.CurrentCell.ColumnIndex == 3 || this.dataGridView2.CurrentCell.ColumnIndex == 4)
			{
				this.textBox2.Visible = false;
				this.dataGridView2.Rows[rowIndex].Cells[this.dataGridView2.CurrentCell.ColumnIndex].Value = text;
				if (this.dataGridView2.CurrentCell.ColumnIndex == 3 && text == "")
				{
					this.dataGridView2.Rows[rowIndex].Cells[1].Value = "";
					this.dataGridView2.Rows[rowIndex].Cells[2].Value = "";
					this.dataGridView2.Rows[rowIndex].Cells[4].Value = "";
				}
			}
		}

		// Token: 0x06000329 RID: 809 RVA: 0x00055F0A File Offset: 0x0005410A
		private void numericUpDown2_ValueChanged(object sender, EventArgs e)
		{
			公共控件操作.numericUpDown_ValueChanged(this.numericUpDown2);
		}

		// Token: 0x0600032A RID: 810 RVA: 0x00055F19 File Offset: 0x00054119
		private void numericUpDown1_ValueChanged(object sender, EventArgs e)
		{
			公共控件操作.numericUpDown_ValueChanged(this.numericUpDown1);
		}

		// Token: 0x0600032B RID: 811 RVA: 0x00055F28 File Offset: 0x00054128
		private void textBox4_KeyPress(object sender, KeyPressEventArgs e)
		{
			bool handled = Class1.KeyUseFul0_9ChkPro(e.KeyChar);
			e.Handled = handled;
			if (e.KeyChar == '\r')
			{
				this.button1.Focus();
			}
		}

		// Token: 0x0600032C RID: 812 RVA: 0x00055F6C File Offset: 0x0005416C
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
		}

		// Token: 0x0600032D RID: 813 RVA: 0x00055FC0 File Offset: 0x000541C0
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
		}

		// Token: 0x0600032E RID: 814 RVA: 0x00056014 File Offset: 0x00054214
		private void textBox3_TextChanged(object sender, EventArgs e)
		{
		}

		// Token: 0x06000331 RID: 817 RVA: 0x000590D8 File Offset: 0x000572D8
		// Note: this type is marked as 'beforefieldinit'.
		static Ton5Menu1()
		{
			string[,] array = new string[2, 2];
			array[0, 0] = "5 音编码";
			array[0, 1] = "5 音解码";
			array[1, 0] = "5Tone Encode";
			array[1, 1] = "5Tone Decode";
			Ton5Menu1.tabContro_EngCh = array;
			array = new string[2, 5];
			array[0, 0] = "组别";
			array[0, 1] = "类型";
			array[0, 2] = "呼叫 ID";
			array[0, 3] = "数传信息";
			array[0, 4] = "信道名称";
			array[1, 0] = "No. ";
			array[1, 1] = "Type";
			array[1, 2] = "Call ID";
			array[1, 3] = "Message";
			array[1, 4] = "Ch Name";
			Ton5Menu1.DataGridName = array;
			array = new string[2, 5];
			array[0, 0] = "组别";
			array[0, 1] = "功能选项";
			array[0, 2] = "解码响应";
			array[0, 3] = "编码";
			array[0, 4] = "信道名称";
			array[1, 0] = "No. ";
			array[1, 1] = "Function";
			array[1, 2] = "Decode Reponse";
			array[1, 3] = "Code";
			array[1, 4] = "Ch Name";
			Ton5Menu1.DataGridName1 = array;
			array = new string[2, 13];
			array[0, 0] = "本机ID码";
			array[0, 1] = "      解码响应";
			array[0, 2] = "   分隔符";
			array[0, 3] = "   组呼码";
			array[0, 4] = "  重复音";
			array[0, 5] = "首位数码时间(MS)";
			array[0, 6] = "   自动复位时间(S)";
			array[0, 7] = " 选定信道";
			array[0, 8] = "PTT ID 类型";
			array[0, 9] = " PTT ID 开始";
			array[0, 10] = "PTT ID 结束";
			array[0, 11] = "当前标准";
			array[0, 12] = "发码音长(MS)";
			array[1, 0] = "  Own ID";
			array[1, 1] = "Decode Reponse";
			array[1, 2] = "Delimiter";
			array[1, 3] = "Group Code";
			array[1, 4] = "Repeater";
			array[1, 5] = " First Digit(MS)";
			array[1, 6] = "Auto Reset Time(S)";
			array[1, 7] = "Select Ch";
			array[1, 8] = "PTT ID Type";
			array[1, 9] = "PTT ID Begin";
			array[1, 10] = " PTT ID End";
			array[1, 11] = "Standard";
			array[1, 12] = "    Time(MS)";
			Ton5Menu1.lableArrName = array;
			array = new string[2, 1];
			array[0, 0] = "侧音     ";
			array[1, 0] = "Side Tone";
			Ton5Menu1.ChekcBox_EngCh = array;
			array = new string[2, 2];
			array[0, 0] = "确定";
			array[0, 1] = "取消";
			array[1, 0] = "Enter";
			array[1, 1] = "Cancel";
			Ton5Menu1.Button_EngCh = array;
			array = new string[2, 4];
			array[0, 0] = "5 音编码";
			array[0, 1] = "5 音解码";
			array[0, 2] = "5 设置";
			array[0, 3] = "标准频率表(HZ)";
			array[1, 0] = "5Tone Encode";
			array[1, 1] = "5Tone Decode";
			array[1, 2] = "5 Setting";
			array[1, 3] = "Standard Fre(HZ)";
			Ton5Menu1.GroupBox_EngCh = array;
			array = new string[2, 4];
			array[0, 0] = "选呼";
			array[0, 1] = "遥晕";
			array[0, 2] = "遥毙";
			array[0, 3] = "唤醒";
			array[1, 0] = "Select";
			array[1, 1] = "Stun";
			array[1, 2] = "Kill";
			array[1, 3] = "Wake";
			Ton5Menu1.Tone5DecodeK_EngCh = array;
		}

		// Token: 0x040003D2 RID: 978
		private float[] ZVEI1 = new float[]
		{
			2400f,
			1060f,
			1160f,
			1270f,
			1400f,
			1530f,
			1670f,
			1830f,
			2000f,
			2200f,
			2800f,
			810f,
			970f,
			885f,
			2600f,
			680f
		};

		// Token: 0x040003D3 RID: 979
		private float[] PZVEI = new float[]
		{
			2400f,
			1060f,
			1160f,
			1270f,
			1400f,
			1530f,
			1670f,
			1830f,
			2000f,
			2200f,
			970f,
			810f,
			2800f,
			885f,
			2600f,
			680f
		};

		// Token: 0x040003D4 RID: 980
		private float[] ZVEI2 = new float[]
		{
			2400f,
			1060f,
			1160f,
			1270f,
			1400f,
			1530f,
			1670f,
			1830f,
			2000f,
			2200f,
			885f,
			810f,
			740f,
			680f,
			970f,
			2600f
		};

		// Token: 0x040003D5 RID: 981
		private float[] ZVEI3 = new float[]
		{
			2200f,
			970f,
			1060f,
			1160f,
			1270f,
			1400f,
			1530f,
			1670f,
			1830f,
			2000f,
			885f,
			10f,
			10f,
			10f,
			2400f,
			10f
		};

		// Token: 0x040003D6 RID: 982
		private float[] DZVEI = new float[]
		{
			2200f,
			970f,
			1060f,
			1160f,
			1270f,
			1400f,
			1530f,
			1670f,
			1830f,
			2000f,
			825f,
			740f,
			2600f,
			885f,
			2400f,
			680f
		};

		// Token: 0x040003D7 RID: 983
		private float[] PDZVEI = new float[]
		{
			2200f,
			970f,
			1060f,
			1160f,
			1270f,
			1400f,
			1530f,
			1670f,
			1830f,
			2000f,
			825f,
			886f,
			2600f,
			856f,
			2400f,
			10f
		};

		// Token: 0x040003D8 RID: 984
		private float[] CCIR12 = new float[]
		{
			1981f,
			1124f,
			1197f,
			1275f,
			1358f,
			1446f,
			1540f,
			1640f,
			1747f,
			1860f,
			2400f,
			930f,
			2247f,
			991f,
			2110f,
			1055f
		};

		// Token: 0x040003D9 RID: 985
		private float[] PCCIR = new float[]
		{
			1981f,
			1124f,
			1197f,
			1275f,
			1358f,
			1446f,
			1540f,
			1640f,
			1747f,
			1860f,
			1050f,
			930f,
			2400f,
			991f,
			2110f,
			10f
		};

		// Token: 0x040003DA RID: 986
		private float[] EEA = new float[]
		{
			1981f,
			1124f,
			1197f,
			1275f,
			1358f,
			1446f,
			1540f,
			1640f,
			1747f,
			1860f,
			1055f,
			930f,
			2400f,
			991f,
			2110f,
			2247f
		};

		// Token: 0x040003DB RID: 987
		private float[] EuroSg = new float[]
		{
			979.8f,
			903.1f,
			832.5f,
			767.4f,
			707.4f,
			652f,
			601f,
			554f,
			510.7f,
			470.8f,
			10f,
			10f,
			10f,
			10f,
			1062.9f,
			10f
		};

		// Token: 0x040003DC RID: 988
		private float[] Natel = new float[]
		{
			1633f,
			631f,
			697f,
			770f,
			852f,
			941f,
			1040f,
			1209f,
			1336f,
			1477f,
			1995f,
			571f,
			2205f,
			2437f,
			1805f,
			2694f
		};

		// Token: 0x040003DD RID: 989
		private float[] Modat = new float[]
		{
			637.5f,
			787.5f,
			937.5f,
			1087.5f,
			1237.5f,
			1387.5f,
			1537.5f,
			1687.5f,
			1837.5f,
			1987.5f,
			10f,
			10f,
			10f,
			10f,
			487.5f,
			10f
		};

		// Token: 0x040003DE RID: 990
		private float[] CCITT = new float[]
		{
			400f,
			697f,
			770f,
			852f,
			941f,
			1209f,
			1335f,
			1447f,
			1633f,
			1800f,
			1900f,
			2000f,
			2100f,
			2200f,
			2300f,
			1f
		};

		// Token: 0x040003DF RID: 991
		private float[] EIA = new float[]
		{
			600f,
			741f,
			882f,
			1023f,
			1164f,
			1305f,
			1446f,
			1587f,
			1728f,
			1869f,
			2151f,
			2433f,
			2010f,
			2292f,
			459f,
			1091f
		};

		// Token: 0x040003E0 RID: 992
		public string GiFileName2 = "8890D_TempFile.icf";

		// Token: 0x040003E1 RID: 993
		public static string[,] tabContro_EngCh;

		// Token: 0x040003E2 RID: 994
		public static string[,] DataGridName;

		// Token: 0x040003E3 RID: 995
		public static string[,] DataGridName1;

		// Token: 0x040003E4 RID: 996
		public static string[,] lableArrName;

		// Token: 0x040003E5 RID: 997
		public static string[,] ChekcBox_EngCh;

		// Token: 0x040003E6 RID: 998
		public static string[,] Button_EngCh;

		// Token: 0x040003E7 RID: 999
		public static string[,] GroupBox_EngCh;

		// Token: 0x040003E8 RID: 1000
		public static string[,] Tone5DecodeK_EngCh;

		// Token: 0x040003E9 RID: 1001
		private string[,] MessBoxName;

		// Token: 0x040003EA RID: 1002
		private Label[] Label_Arr;

		// Token: 0x040003EB RID: 1003
		private ComboBox[] ComboBoxl_Arr;

		// Token: 0x040003EC RID: 1004
		private TextBox[] TextBoxl_Arr;

		// Token: 0x040003ED RID: 1005
		private CheckBox[] CheckBox_Arr;

		// Token: 0x040003EE RID: 1006
		private GroupBox[] GroupBox_Arr;

		// Token: 0x040003EF RID: 1007
		private Button[] Button_Arr;
	}
}
