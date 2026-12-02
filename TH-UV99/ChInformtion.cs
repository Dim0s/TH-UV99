using System;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace _8890DTest
{
	// Token: 0x02000026 RID: 38
	public partial class ChInformtion : Form
	{
		// Token: 0x0600059D RID: 1437 RVA: 0x00096A5C File Offset: 0x00094C5C
		public ChInformtion()
		{
			string[,] array = new string[2, 4];
			array[0, 0] = "当前频率超出范围，请重新输入！[";
			array[0, 1] = "第";
			array[0, 2] = "行数据非法！";
			array[0, 3] = "请先读频!";
			array[1, 0] = "Frequency Out Off Rang  [";
			array[1, 1] = "No:";
			array[1, 2] = "Line Data Error!";
			array[1, 3] = "Read First!";
			this.MessBoxName = array;
			//base..ctor();
			this.InitializeComponent();
		}

		// Token: 0x0600059E RID: 1438 RVA: 0x00096B4C File Offset: 0x00094D4C
		public void SaveAllDataToTempFile1(string FileNameTemp)
		{
			this.GiCurFileName = FileNameTemp;
			string text = Class1.ReadFileDataPro(FileNameTemp);
			string[] array = text.Split(new char[]
			{
				'\r'
			});
			text = Class1.ReadFileDataPro(this.GiFilePath + "ConTempFile.icf");
			string[] array2 = text.Split(new char[]
			{
				'\r'
			});
			int num = array2.GetLength(0) - 1;
			int num2;
			for (num2 = array.GetLength(0) - 1; num2 != 0; num2--)
			{
				text = array[num2];
				if (text.Length != 0 && text != "\n" && text != "n")
				{
					break;
				}
			}
			if (num > num2)
			{
				for (int i = 0; i < num2; i++)
				{
					array2[i] = array[i];
				}
			}
			Class1.SaveFileDataPro(this.GiFilePath + "ConTempFile.icf", array2);
			this.GiFileName = this.GiFilePath + "ConTempFile.icf";
		}

		// Token: 0x0600059F RID: 1439 RVA: 0x00096C64 File Offset: 0x00094E64
		public void SaveAllDataToTempFile(string FileNameTemp)
		{
			this.GiCurFileName = FileNameTemp;
			string text = Class1.ReadFileDataPro(FileNameTemp);
			string[] strData = text.Split(new char[]
			{
				'\r'
			});
			Class1.SaveFileDataPro(this.GiFilePath + "ConTempFile.icf", strData);
			this.GiFileName = this.GiFilePath + "ConTempFile.icf";
		}

		// Token: 0x060005A0 RID: 1440 RVA: 0x00096CC4 File Offset: 0x00094EC4
		public void SaveDataFile(string FileNameTemp)
		{
			string text = Class1.ReadFileDataPro(this.GiFilePath + "ConTempFile.icf");
			string[] strData = text.Split(new char[]
			{
				'\r'
			});
			Class1.SaveFileDataPro(FileNameTemp, strData);
		}

		// Token: 0x060005A1 RID: 1441 RVA: 0x00096D04 File Offset: 0x00094F04
		private void DataGridViewColumnAddPro(DataGridViewTextBoxColumn acCode, string name)
		{
			acCode.HeaderText = name;
			acCode.Width = 65;
			acCode.Name = "item";
			acCode.DataPropertyName = "item";
			acCode.ReadOnly = true;
			acCode.SortMode = DataGridViewColumnSortMode.NotSortable;
			this.dataGridView1.Columns.Add(acCode);
		}

		// Token: 0x060005A2 RID: 1442 RVA: 0x00096D60 File Offset: 0x00094F60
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
			DataGridViewTextBoxColumn dataGridViewTextBoxColumn3 = new DataGridViewTextBoxColumn();
			DataGridViewTextBoxColumn acCode = new DataGridViewTextBoxColumn();
			DataGridViewTextBoxColumn acCode2 = new DataGridViewTextBoxColumn();
			DataGridViewTextBoxColumn acCode3 = new DataGridViewTextBoxColumn();
			DataGridViewTextBoxColumn dataGridViewTextBoxColumn4 = new DataGridViewTextBoxColumn();
			DataGridViewTextBoxColumn acCode4 = new DataGridViewTextBoxColumn();
			DataGridViewTextBoxColumn acCode5 = new DataGridViewTextBoxColumn();
			DataGridViewTextBoxColumn acCode6 = new DataGridViewTextBoxColumn();
			DataGridViewTextBoxColumn dataGridViewTextBoxColumn5 = new DataGridViewTextBoxColumn();
			DataGridViewTextBoxColumn dataGridViewTextBoxColumn6 = new DataGridViewTextBoxColumn();
			DataGridViewTextBoxColumn acCode7 = new DataGridViewTextBoxColumn();
			this.DataGridViewColumnAddPro(dataGridViewTextBoxColumn, ChInformtion.DataGridName[Class1.English_En, 0]);
			dataGridViewTextBoxColumn.Width = 40;
			this.DataGridViewColumnAddPro(dataGridViewTextBoxColumn2, ChInformtion.DataGridName[Class1.English_En, 1]);
			dataGridViewTextBoxColumn2.Width = 80;
			this.DataGridViewColumnAddPro(dataGridViewTextBoxColumn3, ChInformtion.DataGridName[Class1.English_En, 2]);
			dataGridViewTextBoxColumn3.Width = 80;
			this.DataGridViewColumnAddPro(dataGridViewTextBoxColumn6, ChInformtion.DataGridName[Class1.English_En, 3]);
			dataGridViewTextBoxColumn6.Width = 80;
			this.DataGridViewColumnAddPro(acCode, ChInformtion.DataGridName[Class1.English_En, 4]);
			this.DataGridViewColumnAddPro(acCode2, ChInformtion.DataGridName[Class1.English_En, 5]);
			this.DataGridViewColumnAddPro(acCode3, ChInformtion.DataGridName[Class1.English_En, 6]);
			this.DataGridViewColumnAddPro(dataGridViewTextBoxColumn4, ChInformtion.DataGridName[Class1.English_En, 7]);
			dataGridViewTextBoxColumn4.Width = 80;
			this.DataGridViewColumnAddPro(acCode4, ChInformtion.DataGridName[Class1.English_En, 8]);
			this.DataGridViewColumnAddPro(acCode5, ChInformtion.DataGridName[Class1.English_En, 9]);
			this.DataGridViewColumnAddPro(acCode6, ChInformtion.DataGridName[Class1.English_En, 10]);
			this.DataGridViewColumnAddPro(dataGridViewTextBoxColumn5, ChInformtion.DataGridName[Class1.English_En, 11]);
			dataGridViewTextBoxColumn5.Width = 110;
			this.DataGridViewColumnAddPro(acCode7, ChInformtion.DataGridName[Class1.English_En, 12]);
			this.dataGridView1.Rows.Add(199);
			for (int i = 0; i <= 35; i++)
			{
			}
		}

		// Token: 0x060005A3 RID: 1443 RVA: 0x00096FD0 File Offset: 0x000951D0
		private void loadtreeViewPro()
		{
			TreeNode treeNode = new TreeNode(Class1.RadioName);
			this.treeView1.Nodes.Add(treeNode);
			TreeNode node = new TreeNode(ChInformtion.TreedName[Class1.English_En, 0]);
			TreeNode node2 = new TreeNode(ChInformtion.TreedName[Class1.English_En, 1]);
			TreeNode node3 = new TreeNode(ChInformtion.TreedName[Class1.English_En, 2]);
			TreeNode node4 = new TreeNode(ChInformtion.TreedName[Class1.English_En, 3]);
			TreeNode node5 = new TreeNode(ChInformtion.TreedName[Class1.English_En, 4]);
			TreeNode node6 = new TreeNode(ChInformtion.TreedName[Class1.English_En, 5]);
			TreeNode node7 = new TreeNode(ChInformtion.TreedName[Class1.English_En, 6]);
			TreeNode node8 = new TreeNode(ChInformtion.TreedName[Class1.English_En, 7]);
			treeNode.Nodes.Add(node);
			treeNode.Nodes.Add(node2);
			treeNode.Nodes.Add(node3);
			treeNode.Nodes.Add(node4);
			treeNode.Nodes.Add(node5);
			treeNode.Nodes.Add(node6);
			treeNode.Nodes.Add(node7);
			if (Class1.GbRadioVisable)
			{
				treeNode.Nodes.Add(node8);
			}
			this.treeView1.ExpandAll();
			this.treeView1.SelectedNode = this.treeView1.Nodes[0].Nodes[0];
		}

		// Token: 0x060005A4 RID: 1444 RVA: 0x0009715F File Offset: 0x0009535F
		private void loadtreeViewPro1()
		{
		}

		// Token: 0x060005A5 RID: 1445 RVA: 0x00097164 File Offset: 0x00095364
		private void loadDefaulFilePro()
		{
			Class1.GetFreDefFilePro("DefaulFile.icf");
			using (FileStream fileStream = File.Create("ConTempFile.icf"))
			{
				string s = "COM1\r\n#Comment=" + Class1.CompanyName + "  2013\r\n#MapRev=1\r\n000010000050000c0000000c00000100000000\r";
				byte[] bytes = new UTF8Encoding(true).GetBytes(s);
				fileStream.Write(bytes, 0, bytes.Length);
			}
			this.SaveAllDataToTempFile("DefaulFile.icf");
		}

		// Token: 0x060005A6 RID: 1446 RVA: 0x000971E8 File Offset: 0x000953E8
		public void DisdataGridViewPro(string Datastr, int i)
		{
			if (Datastr == "")
			{
				for (int j = 0; j <= 11; j++)
				{
					this.dataGridView1.Rows[i].Cells[j].Value = "";
					this.dataGridView1.Rows[i].Cells[12].Value = ">>>";
				}
			}
			else
			{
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
				string text5 = Datastr.Substring(30, 12);
				try
				{
					int num = Convert.ToInt32(text, 16);
					num = Convert.ToInt32(text2, 16);
					int num2 = Convert.ToInt32(text3, 16);
					int num3 = Convert.ToInt32(text4, 16);
					text = Class2.StringChgFrePro(text, 5);
					text = Class2.AutoRetFreBytePro(text, 0);
					this.dataGridView1.Rows[i].Cells[1].Value = text;
					if (text2 == "FFFFFFFF")
					{
						text2 = "";
					}
					else
					{
						text2 = Class2.StringChgFrePro(text2, 5);
					}
					text2 = Class2.AutoRetFreBytePro(text2, 2);
					this.dataGridView1.Rows[i].Cells[2].Value = text2;
					string text6 = Datastr.Substring(30, 32);
					text6 = Class1.GBKTOHanzi_ChangePro(text6);
					if (text6 == "                ")
					{
						text6 = "";
					}
					this.dataGridView1.Rows[i].Cells[11].Value = text6;
					int num4 = num3 & 49152;
					if ((num4 & 16384) != 0)
					{
						text3 = Class2.Rx_TxChgToSubDataPro(text3, 1);
					}
					else
					{
						text3 = Class2.Rx_TxChgToSubDataPro(text3, 0);
					}
					this.dataGridView1.Rows[i].Cells[3].Value = text3;
					if ((num4 & 32768) != 0)
					{
						text4 = Class2.Rx_TxChgToSubDataPro(text4, 1);
					}
					else
					{
						text4 = Class2.Rx_TxChgToSubDataPro(text4, 0);
					}
					this.dataGridView1.Rows[i].Cells[4].Value = text4;
					num4 = (num2 & 61440);
					num4 >>= 12;
					if (num4 >= 9)
					{
						num4 = 0;
					}
					this.dataGridView1.Rows[i].Cells[5].Value = Class1.ScrChSet_EngCh[Class1.English_En, num4];
					int num5 = Convert.ToInt32(value, 16);
					num4 = (num5 & 12);
					num4 >>= 2;
					this.dataGridView1.Rows[i].Cells[7].Value = Class1.BusyKind_EngCh[Class1.English_En, num4];
					num4 = (num5 & 48);
					num4 >>= 4;
					this.dataGridView1.Rows[i].Cells[9].Value = Class1.WideNar_EngCh[Class1.English_En, num4];
					num4 = (num5 & 192);
					num4 >>= 6;
					this.dataGridView1.Rows[i].Cells[6].Value = Class1.TxPower_EngCh[Class1.English_En, num4];
					int num6 = Convert.ToInt32(value2, 16);
					num4 = (num6 & 24);
					num4 >>= 3;
					this.dataGridView1.Rows[i].Cells[10].Value = Class1.OptSig_EngCh[Class1.English_En, num4];
					int num7 = Convert.ToInt32(value3, 16);
					num4 = (num7 & 15);
					this.dataGridView1.Rows[i].Cells[8].Value = Class1.ConStep[num4];
					this.dataGridView1.Rows[i].Cells[12].Value = ">>>";
				}
				catch
				{
					i++;
					string text7 = this.MessBoxName[Class1.English_En, 1] + i + this.MessBoxName[Class1.English_En, 2];
					MessageBox.Show(text7, Class1.RadioName);
				}
			}
		}

		// Token: 0x060005A7 RID: 1447 RVA: 0x000976CC File Offset: 0x000958CC
		public void LoadFileDataDisPro()
		{
			byte[] array = new byte[4];
			string text = Class1.ReadFileDataPro(this.GiFileName);
			string[] array2 = text.Split(new char[]
			{
				'\r'
			});
			Class2.GetRfRangPro(this.GiFileName);
			this.ContrlVisibleDisPro();
			int i = this.dataGridView1.CurrentCell.RowIndex;
			i = this.dataGridView1.FirstDisplayedScrollingRowIndex;
			int num = i + 20;
			if (num > 199)
			{
				num = 199;
			}
			while (i <= num)
			{
				try
				{
					string text2 = array2[Class1.FielBegRow + Class1.ChinfBegAddr / Class1.ConOneRowDatCt];
					text2 = Class2.AutoAdd_n_Pro(text2);
					int num2 = Class2.StringChUsefulPro(text2, i);
					if (num2 == 0)
					{
						text = "";
					}
					else
					{
						text = Class2.GetOneChStringPro(array2, i);
						text += Class2.GetOneChStringAddNamePro(array2, i);
						text = text.Substring(0, text.Length - 12) + "202020202020";
					}
				}
				catch
				{
					text = "";
				}
				this.DisdataGridViewPro(text, i);
				i++;
			}
			i = this.dataGridView1.FirstDisplayedScrollingRowIndex;
			int num3 = i;
			while (i <= num3 + 20)
			{
				if (i > 199)
				{
					break;
				}
				if (i > 199)
				{
					int num2 = i - 199;
					if (0 == num2 % 2)
					{
						num2 /= 2;
						this.dataGridView1.Rows[i].Cells[0].Value = "U" + num2;
					}
					else
					{
						num2 = num2 / 2 + 1;
						this.dataGridView1.Rows[i].Cells[0].Value = "L" + num2;
					}
				}
				else
				{
					this.dataGridView1.Rows[i].Cells[0].Value = i + 1;
				}
				i++;
			}
		}

		// Token: 0x060005A8 RID: 1448 RVA: 0x00097930 File Offset: 0x00095B30
		private void TextBoxResPro(TextBox Textbo, int length, string name)
		{
			Textbo.Text = name;
			Textbo.MaxLength = length;
			Textbo.TextAlign = HorizontalAlignment.Center;
			Textbo.Visible = true;
		}

		// Token: 0x060005A9 RID: 1449 RVA: 0x00097953 File Offset: 0x00095B53
		private void ComBoxResPro(ComboBox ComboBo, int Index)
		{
			ComboBo.SelectedIndex = Index;
			ComboBo.DropDownStyle = ComboBoxStyle.DropDownList;
			ComboBo.Visible = false;
		}

		// Token: 0x060005AA RID: 1450 RVA: 0x00097970 File Offset: 0x00095B70
		private void load_CmbBoxNPro(ComboBox cmbHelp, string[] StrArr, int Number)
		{
			for (int i = 0; i <= Number; i++)
			{
				cmbHelp.Items.Add(StrArr[i]);
			}
			this.ComBoxResPro(cmbHelp, 0);
		}

		// Token: 0x060005AB RID: 1451 RVA: 0x000979AC File Offset: 0x00095BAC
		private void loadOtherContrlPro()
		{
			string[] array = new string[104];
			this.textBox1.Visible = false;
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
			this.load_CmbBoxNPro(this.comboBox2, Class1.DcsTone, 103);
			this.comboBox2.DropDownStyle = ComboBoxStyle.DropDown;
			this.comboBox2.MaxLength = 3;
			公共控件操作.load_CmbBoxNProEng_Ch1(this.comboBox3, Class1.Spkind_EngCh, Class1.Spkind_EngCh.GetLength(1) - 1);
		}

		// Token: 0x060005AC RID: 1452 RVA: 0x00097ABC File Offset: 0x00095CBC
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

		// Token: 0x060005AD RID: 1453 RVA: 0x00097B3C File Offset: 0x00095D3C
		public void ContrlVisibleDisPro()
		{
			if (this.textBox1.Visible)
			{
				this.textBox1.Visible = false;
			}
			if (this.comboBox1.Visible)
			{
				this.comboBox1.Visible = false;
			}
			if (this.comboBox2.Visible)
			{
				this.comboBox2.Visible = false;
			}
			if (this.comboBox3.Visible)
			{
				this.comboBox3.Visible = false;
			}
		}

		// Token: 0x060005AE RID: 1454 RVA: 0x00097BC8 File Offset: 0x00095DC8
		private void FreEditPro(char KeyDat, bool TempBit)
		{
			this.ContrlVisibleDisPro();
			Rectangle cellDisplayRectangle = this.dataGridView1.GetCellDisplayRectangle(this.dataGridView1.CurrentCell.ColumnIndex, this.dataGridView1.CurrentCell.RowIndex, false);
			this.textBox1.Left = cellDisplayRectangle.Left + 3;
			this.textBox1.Top = cellDisplayRectangle.Top + 17;
			this.textBox1.Width = cellDisplayRectangle.Width;
			this.textBox1.Height = cellDisplayRectangle.Height;
			this.textBox1.TextAlign = HorizontalAlignment.Center;
			this.textBox1.Visible = true;
			this.textBox1.Focus();
			string name;
			if (TempBit)
			{
				if (KeyDat >= '0' && KeyDat <= '9')
				{
					name = KeyDat.ToString();
				}
				else
				{
					name = this.GetCurrCellText();
					this.textBox1.SelectionLength = this.textBox1.Text.Length;
				}
			}
			else
			{
				name = this.GetCurrCellText();
				this.textBox1.SelectionLength = this.textBox1.Text.Length;
			}
			this.TextBoxResPro(this.textBox1, 9, name);
			if (this.textBox1.Text.Length == 1)
			{
				this.textBox1.SelectionStart = this.textBox1.Text.Length;
			}
		}

		// Token: 0x060005AF RID: 1455 RVA: 0x00097D3C File Offset: 0x00095F3C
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

		// Token: 0x060005B0 RID: 1456 RVA: 0x00097DBC File Offset: 0x00095FBC
		private void DisComBoTextToDataGridPro(ComboBox comboBox_x)
		{
			string text = comboBox_x.Text;
			int rowIndex = this.dataGridView1.CurrentCell.RowIndex;
			this.dataGridView1.Rows[rowIndex].Cells[this.dataGridView1.CurrentCell.ColumnIndex].Value = text;
		}

		// Token: 0x060005B1 RID: 1457 RVA: 0x00097E14 File Offset: 0x00096014
		private void LoadContrRetPro(char KeyData, bool TempBit)
		{
			int index = this.dataGridView1.CurrentRow.Index;
			string text;
			if (this.dataGridView1[1, index].Value == null)
			{
				text = "";
			}
			else
			{
				text = this.dataGridView1[1, index].Value.ToString();
			}
			if (this.dataGridView1.CurrentCell.ColumnIndex == 0 || this.dataGridView1.CurrentCell.ColumnIndex == 12)
			{
				this.ContrlVisibleDisPro();
				ChinfDetail chinfDetail = new ChinfDetail();
				chinfDetail.GiCurrentCh = this.dataGridView1.CurrentCell.RowIndex;
				chinfDetail.GiFileName1 = this.GiFileName;
				chinfDetail.ShowDialog(this);
				chinfDetail.Dispose();
				this.LoadFileDataDisPro();
			}
			else
			{
				if (text == "")
				{
					this.dataGridView1.CurrentCell = this.dataGridView1.CurrentRow.Cells[1];
				}
				if (this.dataGridView1.CurrentCell.ColumnIndex == 2 || this.dataGridView1.CurrentCell.ColumnIndex == 1)
				{
					this.FreEditPro(KeyData, TempBit);
				}
				else if (3 == this.dataGridView1.CurrentCell.ColumnIndex || 4 == this.dataGridView1.CurrentCell.ColumnIndex)
				{
					this.ContrlVisibleDisPro();
					Rectangle cellDisplayRectangle = this.dataGridView1.GetCellDisplayRectangle(this.dataGridView1.CurrentCell.ColumnIndex, this.dataGridView1.CurrentCell.RowIndex, false);
					this.comboBox1.Left = cellDisplayRectangle.Left + 4;
					this.comboBox1.Top = cellDisplayRectangle.Top + 18;
					this.comboBox1.Width = cellDisplayRectangle.Width - 2;
					this.comboBox1.Height = cellDisplayRectangle.Height;
					this.comboBox1.Visible = true;
					this.comboBox1.Focus();
					text = this.GetCurrCellText();
					公共控件操作.LookCombo_XAdd_QtTDqtPro(this.comboBox1, text);
					this.comboBox1.Text = text;
					if (KeyData >= '0' && KeyData <= '9')
					{
						text = KeyData.ToString();
						this.comboBox1.Text = text;
						this.comboBox1.SelectionStart = this.comboBox1.Text.Length;
					}
					this.GbFirstchg = false;
				}
				else if (this.dataGridView1.CurrentCell.ColumnIndex >= 5 && this.dataGridView1.CurrentCell.ColumnIndex <= 10)
				{
					this.ContrlVisibleDisPro();
					Rectangle cellDisplayRectangle = this.dataGridView1.GetCellDisplayRectangle(this.dataGridView1.CurrentCell.ColumnIndex, this.dataGridView1.CurrentCell.RowIndex, false);
					this.comboBox3.Left = cellDisplayRectangle.Left + 4;
					this.comboBox3.Top = cellDisplayRectangle.Top + 18;
					this.comboBox3.Width = cellDisplayRectangle.Width - 2;
					this.comboBox3.Height = cellDisplayRectangle.Height;
					this.comboBox3.Visible = true;
					this.comboBox3.Focus();
					text = this.GetCurrCellText();
					if (5 == this.dataGridView1.CurrentCell.ColumnIndex)
					{
						公共控件操作.SetCombo_XListProEng_Ch(this.comboBox3, Class1.ScrChSet_EngCh, text, true);
					}
					else if (6 == this.dataGridView1.CurrentCell.ColumnIndex)
					{
						公共控件操作.SetCombo_XListProEng_Ch(this.comboBox3, Class1.TxPower_EngCh, text, true);
					}
					else if (7 == this.dataGridView1.CurrentCell.ColumnIndex)
					{
						公共控件操作.SetCombo_XListProEng_Ch(this.comboBox3, Class1.BusyKind_EngCh, text, true);
					}
					else if (8 == this.dataGridView1.CurrentCell.ColumnIndex)
					{
						this.SetCombo_XListPro(this.comboBox3, Class1.ConStep, text, true);
					}
					else if (9 == this.dataGridView1.CurrentCell.ColumnIndex)
					{
						公共控件操作.SetCombo_XListProEng_Ch(this.comboBox3, Class1.WideNar_EngCh, text, true);
					}
					else if (10 == this.dataGridView1.CurrentCell.ColumnIndex)
					{
						公共控件操作.SetCombo_XListProEng_Ch(this.comboBox3, Class1.OptSig_EngCh, text, true);
					}
				}
				else if (this.dataGridView1.CurrentCell.ColumnIndex == 11)
				{
					this.FreEditPro(KeyData, TempBit);
					this.textBox1.MaxLength = 8;
				}
			}
		}

		// Token: 0x060005B2 RID: 1458 RVA: 0x000982F4 File Offset: 0x000964F4
		private int GetCombo_XListPro(string[] ArrTemp, string StringTemp)
		{
			byte b = 0;
			byte b2 = 0;
			while ((int)b2 < ArrTemp.Length)
			{
				if (ArrTemp[(int)b2] == StringTemp)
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

		// Token: 0x060005B3 RID: 1459 RVA: 0x0009833C File Offset: 0x0009653C
		private string ChgChStringPro()
		{
			string text = "";
			string text2 = Class1.ReadFileDataPro(this.GiFileName);
			string[] n = text2.Split(new char[]
			{
				'\r'
			});
			int rowIndex = this.dataGridView1.CurrentCell.RowIndex;
			text2 = Class2.GetOneChStringPro(n, rowIndex);
			string[] array = new string[12];
			for (int i = 1; i <= 11; i++)
			{
				if (this.dataGridView1.Rows[rowIndex].Cells[i].Value == null)
				{
					array[i - 1] = "";
				}
				else
				{
					array[i - 1] = this.dataGridView1.Rows[rowIndex].Cells[i].Value.ToString();
				}
			}
			string result;
			if (array[0] == "")
			{
				result = text;
			}
			else
			{
				array[0] = Class2.ChgRxFreToDataPro(array[0]);
				array[1] = Class2.ChgRxFreToDataPro(array[1]);
				array[10] = Class1.hanziTOGbk_ChangePro(array[10], 8);
				int num = 公共控件操作.GetCombo_XListPro_Eng_Ch(Class1.BusyKind_EngCh, array[6]);
				int num2 = 公共控件操作.GetCombo_XListPro_Eng_Ch(Class1.WideNar_EngCh, array[8]);
				int num3 = 公共控件操作.GetCombo_XListPro_Eng_Ch(Class1.TxPower_EngCh, array[5]);
				int num4 = 公共控件操作.GetCombo_XListPro_Eng_Ch(Class1.OptSig_EngCh, array[9]);
				int combo_XListPro = this.GetCombo_XListPro(Class1.ConStep, array[7]);
				string text3 = text2.Substring(18, 2);
				int num5 = Convert.ToInt32(text3, 16);
				int num6 = 公共控件操作.GetCombo_XListPro_Eng_Ch(Class1.ScrChSet_EngCh, array[4]);
				num6 <<= 4;
				num5 &= 15;
				num5 |= num6;
				text3 = Class1.DataToHexStr((long)num5);
				string text4 = text2.Substring(22, 2);
				int num7 = Convert.ToInt32(text4, 16);
				num7 &= 48;
				int num8 = 0;
				int num9 = 0;
				string a = array[2].Substring(array[2].Length - 1, 1);
				if (a == "I" || a == "i")
				{
					num8 = 1;
				}
				a = array[3].Substring(array[3].Length - 1, 1);
				if (a == "I" || a == "i")
				{
					num9 = 1;
				}
				num8 <<= 6;
				num7 |= num8;
				num9 <<= 7;
				num7 |= num9;
				text4 = Class1.DataToHexStr((long)num7);
				array[2] = Class2.ChgSubToDataPro(array[2]);
				array[3] = Class2.ChgSubToDataPro(array[3]);
				string text5 = text2.Substring(24, 2);
				int num10 = Convert.ToInt32(text5, 16);
				num10 &= 3;
				num <<= 2;
				num10 |= num;
				num2 <<= 4;
				num10 |= num2;
				num3 <<= 6;
				num10 |= num3;
				text5 = Class1.DataToHexStr((long)num10);
				string text6 = text2.Substring(26, 2);
				int num11 = Convert.ToInt32(text6, 16);
				int num12 = 0;
				if (array[10] != "20202020202020202020202020202020")
				{
					num12 = 1;
				}
				num11 &= 251;
				num12 <<= 2;
				num11 |= num12;
				num11 &= 231;
				num4 <<= 3;
				num11 |= num4;
				text6 = Class1.DataToHexStr((long)num11);
				string text7 = text2.Substring(28, 2);
				int num13 = Convert.ToInt32(text7, 16);
				num13 &= 240;
				num13 |= combo_XListPro;
				text7 = Class1.DataToHexStr((long)num13);
				array[0] = string.Concat(new string[]
				{
					array[0],
					array[1],
					array[2].Substring(0, 2),
					text3.Substring(0, 1),
					array[2].Substring(3, 1),
					array[3].Substring(0, 2),
					text4.Substring(0, 1),
					array[3].Substring(3, 1),
					text5,
					text6,
					text7,
					array[10]
				});
				text = Class1.Chga_z_ToA_Z(array[0]);
				result = text;
			}
			return result;
		}

		// Token: 0x060005B4 RID: 1460 RVA: 0x00098774 File Offset: 0x00096974
		private void SaveCurrenChData()
		{
			string currStr = this.ChgChStringPro();
			Class1.SavOneChgDatPro(currStr, this.dataGridView1.CurrentCell.RowIndex, this.GiFileName);
			Class1.SavOneChgSkipSttPro(0, this.dataGridView1.CurrentCell.RowIndex, this.GiFileName);
		}

		// Token: 0x060005B5 RID: 1461 RVA: 0x000987C4 File Offset: 0x000969C4
		private void SetGridHeadNamePro()
		{
			for (int i = 0; i <= 11; i++)
			{
				this.dataGridView1.Columns[i].HeaderCell.Value = ChInformtion.DataGridName[Class1.English_En, i];
			}
		}

		// Token: 0x060005B6 RID: 1462 RVA: 0x00098812 File Offset: 0x00096A12
		private void ReloadTreePro()
		{
			this.treeView1.Nodes.Clear();
			this.loadtreeViewPro();
		}

		// Token: 0x060005B7 RID: 1463 RVA: 0x0009882D File Offset: 0x00096A2D
		public void LanguageChgSetPro()
		{
			this.ReloadTreePro();
			this.SetGridHeadNamePro();
			this.LoadFileDataDisPro();
		}

		// Token: 0x060005B8 RID: 1464 RVA: 0x00098848 File Offset: 0x00096A48
		private void ChInformtion_Load(object sender, EventArgs e)
		{
			this.loadtreeViewPro();
			this.loadDataGridViewPro();
			this.loadOtherContrlPro();
			this.loadDefaulFilePro();
			this.dataGridView1.FirstDisplayedScrollingRowIndex = 0;
			this.textBox1.Text = "";
			this.LoadFileDataDisPro();
		}

		// Token: 0x060005B9 RID: 1465 RVA: 0x00098897 File Offset: 0x00096A97
		private void treeView1_AfterSelect(object sender, TreeViewEventArgs e)
		{
		}

		// Token: 0x060005BA RID: 1466 RVA: 0x0009889C File Offset: 0x00096A9C
		private void treeView1_Click(object sender, EventArgs e)
		{
			this.ContrlVisibleDisPro();
			if (this.treeView1.SelectedNode.Level == 1)
			{
				if (Class1.GbOwnUsedEn || Class1.FactoryEn || Class1.ReadForWrite_En == 1)
				{
					switch (this.treeView1.SelectedNode.Index)
					{
					case 0:
					{
						ChinfDetail chinfDetail = new ChinfDetail();
						chinfDetail.GiCurrentCh = this.dataGridView1.CurrentCell.RowIndex;
						chinfDetail.GiFileName1 = this.GiFileName;
						chinfDetail.ShowDialog(this);
						chinfDetail.Dispose();
						this.LoadFileDataDisPro();
						break;
					}
					case 1:
						if (Class1.GbOwnUsedEn || Class1.FactoryEn || (Class1.ReadForWrite_En == 1 && Class1.Vfo_En == 1))
						{
							VFO_CH vfo_CH = new VFO_CH();
							vfo_CH.GiFileName1 = this.GiFileName;
							vfo_CH.ShowDialog(this);
							vfo_CH.Dispose();
						}
						break;
					case 2:
					{
						RadioSet radioSet = new RadioSet();
						radioSet.GiFileName1 = this.GiFileName;
						radioSet.ShowDialog(this);
						radioSet.Dispose();
						break;
					}
					case 3:
					{
						DtmfMenu dtmfMenu = new DtmfMenu();
						dtmfMenu.GiFileName2 = this.GiFileName;
						dtmfMenu.ShowDialog(this);
						dtmfMenu.Dispose();
						break;
					}
					case 4:
					{
						Tone2Menu tone2Menu = new Tone2Menu();
						tone2Menu.GiFileName2 = this.GiFileName;
						tone2Menu.ShowDialog(this);
						tone2Menu.Dispose();
						break;
					}
					case 5:
					{
						Ton5Menu1 ton5Menu = new Ton5Menu1();
						ton5Menu.GiFileName2 = this.GiFileName;
						ton5Menu.ShowDialog(this);
						ton5Menu.Dispose();
						break;
					}
					case 6:
					{
						RfRangWin rfRangWin = new RfRangWin();
						rfRangWin.GiFileNameRang = this.GiFileName;
						rfRangWin.ShowDialog(this);
						rfRangWin.Dispose();
						Class2.GetRfRangPro(this.GiFileName);
						break;
					}
					case 7:
					{
						RadioSYS radioSYS = new RadioSYS();
						radioSYS.GiFileName = this.GiFileName;
						radioSYS.ShowDialog(this);
						radioSYS.Dispose();
						break;
					}
					}
				}
				else
				{
					string text = this.MessBoxName[Class1.English_En, 3];
					MessageBox.Show(text, Class1.RadioName);
				}
			}
		}

		// Token: 0x060005BB RID: 1467 RVA: 0x00098AF4 File Offset: 0x00096CF4
		private void treeView1_MouseClick(object sender, MouseEventArgs e)
		{
		}

		// Token: 0x060005BC RID: 1468 RVA: 0x00098AF7 File Offset: 0x00096CF7
		private void treeView1_NodeMouseClick(object sender, TreeNodeMouseClickEventArgs e)
		{
		}

		// Token: 0x060005BD RID: 1469 RVA: 0x00098AFC File Offset: 0x00096CFC
		private void treeView1_MouseDown(object sender, MouseEventArgs e)
		{
			if (sender is TreeView)
			{
				this.treeView1.SelectedNode = this.treeView1.GetNodeAt(e.X, e.Y);
			}
		}

		// Token: 0x060005BE RID: 1470 RVA: 0x00098B3C File Offset: 0x00096D3C
		private void dataGridView1_Scroll(object sender, ScrollEventArgs e)
		{
			this.LoadFileDataDisPro();
		}

		// Token: 0x060005BF RID: 1471 RVA: 0x00098B48 File Offset: 0x00096D48
		private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
		{
			if (Class1.GbOwnUsedEn || Class1.FactoryEn || Class1.ReadForWrite_En == 1)
			{
				this.GbFirstchg = true;
				this.LoadContrRetPro('\r', false);
			}
			else
			{
				string text = this.MessBoxName[Class1.English_En, 3];
				MessageBox.Show(text, Class1.RadioName);
			}
		}

		// Token: 0x060005C0 RID: 1472 RVA: 0x00098BAB File Offset: 0x00096DAB
		private void dataGridView1_KeyPress(object sender, KeyPressEventArgs e)
		{
			this.LoadContrRetPro(e.KeyChar, true);
		}

		// Token: 0x060005C1 RID: 1473 RVA: 0x00098BBC File Offset: 0x00096DBC
		private void dataGridView1_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyValue == 13)
			{
				e.Handled = true;
			}
		}

		// Token: 0x060005C2 RID: 1474 RVA: 0x00098BE4 File Offset: 0x00096DE4
		private void comboBox1_KeyPress(object sender, KeyPressEventArgs e)
		{
			bool handled = Class1.KeyUseFulQt_DqtChkPro(e.KeyChar);
			e.Handled = handled;
			if (e.KeyChar == '\r')
			{
				this.comboBox1.Visible = false;
				int num = this.dataGridView1.SelectedCells[0].ColumnIndex;
				num++;
				this.dataGridView1.CurrentCell = this.dataGridView1.CurrentRow.Cells[num];
				this.dataGridView1.Focus();
			}
		}

		// Token: 0x060005C3 RID: 1475 RVA: 0x00098C70 File Offset: 0x00096E70
		private void comboBox2_KeyPress(object sender, KeyPressEventArgs e)
		{
			bool handled = Class1.KeyUseFul0_9ChkPro(e.KeyChar);
			e.Handled = handled;
			if (e.KeyChar == '.')
			{
				e.Handled = true;
			}
			if (e.KeyChar == '\r')
			{
				this.comboBox2.Visible = false;
				int num = this.dataGridView1.SelectedCells[0].ColumnIndex;
				num++;
				this.dataGridView1.CurrentCell = this.dataGridView1.CurrentRow.Cells[num];
				this.dataGridView1.Focus();
			}
		}

		// Token: 0x060005C4 RID: 1476 RVA: 0x00098D14 File Offset: 0x00096F14
		private void comboBox3_KeyPress(object sender, KeyPressEventArgs e)
		{
			if (e.KeyChar == '\r')
			{
				this.comboBox3.Visible = false;
				int num = this.dataGridView1.SelectedCells[0].ColumnIndex;
				num++;
				this.dataGridView1.CurrentCell = this.dataGridView1.CurrentRow.Cells[num];
				this.dataGridView1.Focus();
			}
		}

		// Token: 0x060005C5 RID: 1477 RVA: 0x00098D8C File Offset: 0x00096F8C
		private void comboBox1_Leave(object sender, EventArgs e)
		{
			try
			{
				try
				{
					string text = this.comboBox1.Text;
					text = Class2.DoubleDataChgPro(text);
					double num = Convert.ToDouble(text);
					if (num < 50.0 || num > 260.0)
					{
						this.comboBox1.SelectedIndex = 0;
					}
					else
					{
						num *= 10.0;
						string text2 = ((int)num).ToString();
						this.comboBox1.Text = text2.Insert(text2.Length - 1, ".");
					}
				}
				catch
				{
					string text3 = this.comboBox1.Text;
					text3 = text3.Substring(text3.Length - 1, 1);
					if (this.comboBox1.Text.Length == 4)
					{
						if (text3 == "N" || text3 == "n" || text3 == "I" || text3 == "i")
						{
							text3 = this.comboBox1.Text.Substring(0, this.comboBox1.Text.Length - 1);
							try
							{
								text3 = Class1.ConvertString(text3, 8, 10);
							}
							catch
							{
								text3 = "512";
							}
							double num = (double)Convert.ToInt16(text3, 10);
							if (num > 511.0)
							{
								this.comboBox1.SelectedIndex = 0;
							}
						}
						else
						{
							this.comboBox1.SelectedIndex = 0;
						}
					}
					else
					{
						this.comboBox1.SelectedIndex = 0;
					}
				}
			}
			catch
			{
				this.comboBox1.Text = "100.0";
			}
			int columnIndex = this.dataGridView1.SelectedCells[0].ColumnIndex;
			if (columnIndex == 3)
			{
				this.dataGridView1.CurrentRow.Cells[4].Value = this.comboBox1.Text;
			}
			this.DisComBoTextToDataGridPro(this.comboBox1);
			this.SaveCurrenChData();
		}

		// Token: 0x060005C6 RID: 1478 RVA: 0x0009900C File Offset: 0x0009720C
		private void comboBox2_Leave(object sender, EventArgs e)
		{
			try
			{
				string text = this.comboBox2.Text;
				if (text.Length != 3)
				{
					this.comboBox2.Text = "023";
				}
				else
				{
					text = Class1.ConvertString(text, 8, 10);
				}
				int num = (int)Convert.ToInt16(text, 10);
				if (num > 511)
				{
					this.comboBox2.Text = "023";
				}
			}
			catch
			{
				this.comboBox2.Text = "023";
			}
			this.DisComBoTextToDataGridPro(this.comboBox2);
			this.SaveCurrenChData();
		}

		// Token: 0x060005C7 RID: 1479 RVA: 0x000990B8 File Offset: 0x000972B8
		private void comboBox3_Leave(object sender, EventArgs e)
		{
			this.DisComBoTextToDataGridPro(this.comboBox3);
			this.SaveCurrenChData();
		}

		// Token: 0x060005C8 RID: 1480 RVA: 0x000990D0 File Offset: 0x000972D0
		private void textBox1_KeyPress(object sender, KeyPressEventArgs e)
		{
			string text = "";
			int[] array = new int[3];
			int[] array2 = new int[3];
			int[] array3 = new int[3];
			int[] array4 = new int[3];
			if (this.dataGridView1.CurrentCell.ColumnIndex == 2 || this.dataGridView1.CurrentCell.ColumnIndex == 1)
			{
				bool handled = Class1.KeyUseFul0_9ChkPro(e.KeyChar);
				e.Handled = handled;
				if (e.KeyChar == '\r')
				{
					string text2 = this.textBox1.Text;
					int num = this.dataGridView1.CurrentCell.ColumnIndex;
					if (1 == num)
					{
						text2 = Class2.DataUseFulFreChk(text2, 0);
					}
					else
					{
						text2 = Class2.DataUseFulFreChk(text2, 2);
					}
					if (text2 == "BandOver")
					{
						if (1 == num)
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
						}
						else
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
						}
						num = this.dataGridView1.CurrentCell.RowIndex;
						string text3;
						try
						{
							text3 = this.dataGridView1.Rows[num].Cells[this.dataGridView1.CurrentCell.ColumnIndex].Value.ToString();
						}
						catch
						{
							text3 = "";
						}
						text3 = text3.Replace(",", ".");
						this.textBox1.Text = text3;
						this.textBox1.SelectionLength = this.textBox1.Text.Length;
						this.textBox1.Focus();
					}
					else
					{
						this.textBox1.Visible = false;
						if (this.textBox1.Text != "")
						{
							int num2 = this.dataGridView1.SelectedCells[0].ColumnIndex;
							num2++;
							this.dataGridView1.CurrentCell = this.dataGridView1.CurrentRow.Cells[num2];
						}
						this.dataGridView1.Focus();
					}
				}
			}
			else if (this.dataGridView1.CurrentCell.ColumnIndex == 11)
			{
				this.textBox1.MaxLength = Class1.InputLengthSetPro(this.textBox1.Text, 5);
				if (e.KeyChar == '\r')
				{
					this.textBox1.Visible = false;
					this.dataGridView1.Focus();
				}
			}
		}

		// Token: 0x060005C9 RID: 1481 RVA: 0x000997D0 File Offset: 0x000979D0
		private void textBox1_Leave(object sender, EventArgs e)
		{
			int[] array = new int[3];
			int[] array2 = new int[3];
			int[] array3 = new int[3];
			int[] array4 = new int[3];
			int index = 0;
			int num = 0;
			string text = this.textBox1.Text;
			string strTemp = "";
			int columnIndex = this.dataGridView1.CurrentCell.ColumnIndex;
			if (this.dataGridView1.CurrentCell.ColumnIndex == 2 || this.dataGridView1.CurrentCell.ColumnIndex == 1)
			{
				strTemp = text;
				if (1 == columnIndex)
				{
					num = Class2.DataUseFulFreChk02(text);
					text = Class2.DataUseFulFreChk(text, 0);
				}
				else
				{
					text = Class2.DataUseFulFreChk(text, 2);
				}
				index = this.dataGridView1.CurrentCell.RowIndex;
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
					string text2 = "";
					if (1 == columnIndex)
					{
						if (array[0] != 0 && array2[0] != 0)
						{
							text2 = string.Concat(new object[]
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
							text2 = string.Concat(new object[]
							{
								text2,
								"||",
								array[1],
								"M,",
								array2[1],
								"M]"
							});
						}
						if (array[2] != 0 && array2[2] != 0)
						{
							text2 = string.Concat(new object[]
							{
								text2,
								"||",
								array[2],
								"M,",
								array2[2],
								"M]"
							});
						}
						MessageBox.Show(text2, Class1.RadioName);
					}
					else
					{
						if (array3[0] != 0 && array4[0] != 0)
						{
							text2 = string.Concat(new object[]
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
							text2 = string.Concat(new object[]
							{
								text2,
								"||",
								array3[1],
								"M,",
								array4[1],
								"M]"
							});
						}
						if (array3[2] != 0 && array4[2] != 0)
						{
							text2 = string.Concat(new object[]
							{
								text2,
								"||",
								array3[2],
								"M,",
								array4[2],
								"M]"
							});
						}
						MessageBox.Show(text2, Class1.RadioName);
					}
					try
					{
						text = this.dataGridView1.Rows[index].Cells[this.dataGridView1.CurrentCell.ColumnIndex].Value.ToString();
					}
					catch
					{
						text = "";
					}
					text = text.Replace(",", ".");
					this.textBox1.Text = text;
					this.textBox1.Focus();
				}
				else
				{
					string text3;
					try
					{
						text3 = this.dataGridView1.Rows[index].Cells[this.dataGridView1.CurrentCell.ColumnIndex].Value.ToString();
					}
					catch
					{
						text3 = "";
					}
					if (text == "")
					{
						if (this.dataGridView1.CurrentCell.ColumnIndex == 1)
						{
							for (int i = 1; i <= 12; i++)
							{
								this.dataGridView1.Rows[index].Cells[i].Value = "";
							}
							this.dataGridView1.Rows[index].Cells[12].Value = ">>>";
						}
					}
					else
					{
						text = text.Replace(",", ".");
						if (text3 == "" && this.dataGridView1.CurrentCell.ColumnIndex == 1)
						{
							text3 = text;
							string text4 = Class2.DataUseFulFreChk(strTemp, 2);
							if (text4 == "BandOver")
							{
								text4 = (Class1.FreBandData[num, 2] / 100000).ToString();
								text3 = Class2.DataUseFulFreChk(text4, 2);
							}
							this.dataGridView1.Rows[index].Cells[2].Value = text3;
							this.dataGridView1.Rows[index].Cells[3].Value = Class1.CtcTone[0];
							this.dataGridView1.Rows[index].Cells[4].Value = Class1.CtcTone[0];
							this.dataGridView1.Rows[index].Cells[5].Value = Class1.ScrChSet_EngCh[Class1.English_En, 0];
							this.dataGridView1.Rows[index].Cells[6].Value = Class1.TxPower_EngCh[Class1.English_En, 0];
							this.dataGridView1.Rows[index].Cells[7].Value = Class1.BusyKind_EngCh[Class1.English_En, 0];
							this.dataGridView1.Rows[index].Cells[8].Value = Class1.ConStep[4];
							this.dataGridView1.Rows[index].Cells[9].Value = Class1.WideNar_EngCh[Class1.English_En, 0];
							this.dataGridView1.Rows[index].Cells[10].Value = Class1.OptSig_EngCh[Class1.English_En, 0];
							this.dataGridView1.Rows[index].Cells[11].Value = "";
							this.dataGridView1.Rows[index].Cells[12].Value = ">>>";
						}
					}
					this.dataGridView1.Rows[index].Cells[this.dataGridView1.CurrentCell.ColumnIndex].Value = text;
				}
				this.SaveCurrenChData();
			}
			else if (this.dataGridView1.CurrentCell.ColumnIndex == 11)
			{
				index = this.dataGridView1.CurrentCell.RowIndex;
				this.dataGridView1.Rows[index].Cells[this.dataGridView1.CurrentCell.ColumnIndex].Value = this.textBox1.Text;
				this.SaveCurrenChData();
			}
		}

		// Token: 0x060005CA RID: 1482 RVA: 0x0009A108 File Offset: 0x00098308
		private void textBox1_TextChanged(object sender, EventArgs e)
		{
		}

		// Token: 0x060005CB RID: 1483 RVA: 0x0009A10B File Offset: 0x0009830B
		private void comboBox1_Click(object sender, EventArgs e)
		{
			公共控件操作.LookCombo_XAdd_QtTDqtPro(this.comboBox1, this.comboBox1.Text);
			this.GbFirstchg = false;
		}

		// Token: 0x060005CC RID: 1484 RVA: 0x0009A12C File Offset: 0x0009832C
		private void comboBox2_Click(object sender, EventArgs e)
		{
			公共控件操作.LookCombo_XAdd_QtTDqtPro(this.comboBox1, this.comboBox1.Text);
		}

		// Token: 0x060005CD RID: 1485 RVA: 0x0009A146 File Offset: 0x00098346
		private void ChInformtion_FormClosing(object sender, FormClosingEventArgs e)
		{
			e.Cancel = true;
			base.Hide();
		}

		// Token: 0x060005CE RID: 1486 RVA: 0x0009A15C File Offset: 0x0009835C
		private void comboBox3_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (this.dataGridView1.CurrentCell.ColumnIndex != 5)
			{
				if (this.dataGridView1.CurrentCell.ColumnIndex == 10)
				{
				}
			}
		}

		// Token: 0x060005CF RID: 1487 RVA: 0x0009A1B4 File Offset: 0x000983B4
		private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (this.GbFirstchg)
			{
				this.GbFirstchg = false;
			}
			else
			{
				string a = "OFF";
				if (this.dataGridView1.CurrentCell.ColumnIndex == 3)
				{
					int rowIndex = this.dataGridView1.CurrentCell.RowIndex;
					if (this.dataGridView1.Rows[rowIndex].Cells[5].Value != null)
					{
						a = this.dataGridView1.Rows[rowIndex].Cells[5].Value.ToString();
					}
					string text = this.comboBox1.Text;
					if (text == Class1.CtcTone[0])
					{
						if (a == Class1.Spkind_EngCh[Class1.English_En, 1])
						{
							this.dataGridView1.Rows[rowIndex].Cells[5].Value = Class1.Spkind_EngCh[Class1.English_En, 0];
						}
						else if (a == Class1.Spkind_EngCh[Class1.English_En, 3] || a == Class1.Spkind_EngCh[Class1.English_En, 4])
						{
							this.dataGridView1.Rows[rowIndex].Cells[5].Value = Class1.Spkind_EngCh[Class1.English_En, 2];
						}
					}
					else if (a == Class1.Spkind_EngCh[Class1.English_En, 0])
					{
						this.dataGridView1.Rows[rowIndex].Cells[5].Value = Class1.Spkind_EngCh[Class1.English_En, 1];
					}
				}
			}
		}

		// Token: 0x060005D0 RID: 1488 RVA: 0x0009A39D File Offset: 0x0009859D
		private void groupBox3_Enter(object sender, EventArgs e)
		{
		}

		// Token: 0x060005D1 RID: 1489 RVA: 0x0009A3A0 File Offset: 0x000985A0
		// Note: this type is marked as 'beforefieldinit'.
		static ChInformtion()
		{
			string[,] array = new string[2, 13];
			array[0, 0] = "信道";
			array[0, 1] = "接收频率";
			array[0, 2] = "发射频率";
			array[0, 3] = "接收亚音";
			array[0, 4] = "发射亚音";
			array[0, 5] = "扰    频";
			array[0, 6] = " 功率";
			array[0, 7] = "遇忙禁发 ";
			array[0, 8] = "步进";
			array[0, 9] = " 带宽";
			array[0, 10] = "可选信令";
			array[0, 11] = "信道名称";
			array[0, 12] = "更多选项";
			array[1, 0] = "No. ";
			array[1, 1] = "  Rx Fre";
			array[1, 2] = "  Tx Fre";
			array[1, 3] = "  Decode";
			array[1, 4] = "  Encode";
			array[1, 5] = "Scramble";
			array[1, 6] = "Power";
			array[1, 7] = "   B_Lock";
			array[1, 8] = "Step";
			array[1, 9] = "Wide";
			array[1, 10] = " Signal";
			array[1, 11] = " Ch Name";
			array[1, 12] = "More";
			ChInformtion.DataGridName = array;
			array = new string[2, 8];
			array[0, 0] = "信道信息";
			array[0, 1] = "频率信道";
			array[0, 2] = "整机设定";
			array[0, 3] = "DTMF";
			array[0, 4] = "2 音";
			array[0, 5] = "5 音";
			array[0, 6] = "频段范围      ";
			array[0, 7] = "收音机 ";
			array[1, 0] = "Channel  ";
			array[1, 1] = "VFo\u3000Ch ";
			array[1, 2] = "Basic \u3000";
			array[1, 3] = "DTMF";
			array[1, 4] = "2Tone";
			array[1, 5] = "5Tone";
			array[1, 6] = "Frequency Rang";
			array[1, 7] = "Radio ";
			ChInformtion.TreedName = array;
		}

		// Token: 0x040009B9 RID: 2489
		public string GiFileName = "8890D_TempFile.icf";

		// Token: 0x040009BA RID: 2490
		public string GiCurFileName = "8890D_TempFile.icf";

		// Token: 0x040009BB RID: 2491
		public string GiFilePath;

		// Token: 0x040009BC RID: 2492
		public bool GbFirstchg = true;

		// Token: 0x040009BD RID: 2493
		private ChinfDetail ChWin = new ChinfDetail();

		// Token: 0x040009BE RID: 2494
		private RadioSet SetWin = new RadioSet();

		// Token: 0x040009BF RID: 2495
		private DtmfMenu DtmfWin = new DtmfMenu();

		// Token: 0x040009C0 RID: 2496
		private Tone2Menu Tone2Win = new Tone2Menu();

		// Token: 0x040009C1 RID: 2497
		private Ton5Menu1 Tone5Win = new Ton5Menu1();

		// Token: 0x040009C2 RID: 2498
		public static string[,] DataGridName;

		// Token: 0x040009C3 RID: 2499
		public static string[,] TreedName;

		// Token: 0x040009C4 RID: 2500
		private string[,] MessBoxName;
	}
}
