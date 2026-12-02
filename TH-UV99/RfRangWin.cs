using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace _8890DTest
{
	// Token: 0x02000002 RID: 2
	public partial class RfRangWin : Form
	{
		// Token: 0x06000003 RID: 3 RVA: 0x00002800 File Offset: 0x00000A00
		public RfRangWin()
		{
			string[,] array = new string[2, 2];
			array[0, 0] = "当前频率超出范围   [";
			array[0, 1] = "密码错误！请重新输入！";
			array[1, 0] = "Frequency Out Off Rang   [  ";
			array[1, 1] = "Code Error!Input Again!";
			this.MessBoxName = array;
			array = new string[2, 15];
			array[0, 0] = "136M-174M  400M-480M";
			array[0, 1] = "136M-174M  240M-260M";
			array[0, 2] = "136M-174M  200M-260M";
			array[0, 3] = "136M-174M  400M-630M";
			array[0, 4] = "136M-174M";
			array[0, 5] = "200M-260M";
			array[0, 6] = "245M-246M";
			array[0, 7] = "400M-520M";
			array[0, 8] = "台湾版\t缩频";
			array[0, 9] = "欧洲版\t缩频";
			array[0, 10] = "美国版\t缩频";
			array[0, 11] = "加拿大版\t缩频";
			array[0, 12] = "136M-174M  400M-470M";
			array[0, 13] = "136M-174M  300M-340M";
			array[0, 14] = "136M-174M  340M-400M";
			array[1, 0] = "136M-174M  400M-480M";
			array[1, 1] = "136M-174M  240M-260M";
			array[1, 2] = "136M-174M  200M-260M";
			array[1, 3] = "136M-174M  400M-630M";
			array[1, 4] = "136M-174M";
			array[1, 5] = "200M-260M";
			array[1, 6] = "245M-246M";
			array[1, 7] = "400M-520M";
			array[1, 8] = "Taiwan Ver";
			array[1, 9] = "Europe Ver";
			array[1, 10] = "USA\tVer";
			array[1, 11] = "Canada\tVer";
			array[1, 12] = "136M-174M  400M-470M";
			array[1, 13] = "136M-174M  300M-340M";
			array[1, 14] = "136M-174M  340M-400M";
			this.FreBandSelName = array;
			this.FirstLoad = 1;
			this.GiFileNameRang = "8890D_TempFile.icf";
			//base..ctor();
			this.InitializeComponent();
			base.StartPosition = FormStartPosition.CenterScreen;
		}

		// Token: 0x06000004 RID: 4 RVA: 0x00002A24 File Offset: 0x00000C24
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

		// Token: 0x06000005 RID: 5 RVA: 0x00002A80 File Offset: 0x00000C80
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
			DataGridViewTextBoxColumn acCode4 = new DataGridViewTextBoxColumn();
			this.DataGridViewColumnAddPro(dataGridViewTextBoxColumn, RfRangWin.DataGridName[Class1.English_En, 0]);
			dataGridViewTextBoxColumn.Width = 40;
			this.DataGridViewColumnAddPro(acCode, RfRangWin.DataGridName[Class1.English_En, 1]);
			this.DataGridViewColumnAddPro(acCode2, RfRangWin.DataGridName[Class1.English_En, 2]);
			this.DataGridViewColumnAddPro(acCode3, RfRangWin.DataGridName[Class1.English_En, 3]);
			this.DataGridViewColumnAddPro(acCode4, RfRangWin.DataGridName[Class1.English_En, 4]);
			this.dataGridView1.Rows.Add(2);
			this.dataGridView1.Rows[0].Cells[0].Value = "150M";
			this.dataGridView1.Rows[0].Cells[1].Value = "134.000";
			this.dataGridView1.Rows[0].Cells[2].Value = "174.000";
			this.dataGridView1.Rows[0].Cells[3].Value = "134.000";
			this.dataGridView1.Rows[0].Cells[4].Value = "174.000";
			this.dataGridView1.Rows[1].Cells[0].Value = "250M";
			this.dataGridView1.Rows[1].Cells[1].Value = "200.000";
			this.dataGridView1.Rows[1].Cells[2].Value = "260.000";
			this.dataGridView1.Rows[1].Cells[3].Value = "200.000";
			this.dataGridView1.Rows[1].Cells[4].Value = "260.000";
			this.dataGridView1.Rows[2].Cells[0].Value = "450M";
			this.dataGridView1.Rows[2].Cells[1].Value = "400.000";
			this.dataGridView1.Rows[2].Cells[2].Value = "525.000";
			this.dataGridView1.Rows[2].Cells[3].Value = "400.000";
			this.dataGridView1.Rows[2].Cells[4].Value = "525.000";
		}

		// Token: 0x06000006 RID: 6 RVA: 0x00002DE4 File Offset: 0x00000FE4
		private void DisdataGridViewPro(string Datastr, int i)
		{
			string text = Datastr.Substring(0, 8);
			text = Class2.StringChgPro(text, 4);
			string text2 = Datastr.Substring(8, 8);
			text2 = Class2.StringChgPro(text2, 4);
			string text3 = Datastr.Substring(16, 8);
			text3 = Class2.StringChgPro(text3, 4);
			string text4 = Datastr.Substring(24, 8);
			text4 = Class2.StringChgPro(text4, 4);
			try
			{
				int num = Convert.ToInt32(text, 16);
				num = Convert.ToInt32(text2, 16);
				num = Convert.ToInt32(text3, 16);
				num = Convert.ToInt32(text4, 16);
				if (text == "FFFFFFFF" || text == "00000000")
				{
					this.dataGridView1.Rows[i].Cells[1].Value = "";
					this.dataGridView1.Rows[i].Cells[2].Value = "";
					this.dataGridView1.Rows[i].Cells[3].Value = "";
					this.dataGridView1.Rows[i].Cells[4].Value = "";
				}
				else
				{
					text = Class2.StringChgFrePro(text, 5);
					this.dataGridView1.Rows[i].Cells[1].Value = text;
					if (text2 == "FFFFFFFF" || text2 == "00000000")
					{
						this.dataGridView1.Rows[i].Cells[2].Value = "";
					}
					else
					{
						text2 = Class2.StringChgFrePro(text2, 5);
						this.dataGridView1.Rows[i].Cells[2].Value = text2;
					}
					if (text3 == "FFFFFFFF" || text3 == "00000000")
					{
						this.dataGridView1.Rows[i].Cells[3].Value = "";
					}
					else
					{
						text3 = Class2.StringChgFrePro(text3, 5);
						this.dataGridView1.Rows[i].Cells[3].Value = text3;
					}
					if (text4 == "FFFFFFFF" || text4 == "00000000")
					{
						this.dataGridView1.Rows[i].Cells[4].Value = "";
					}
					else
					{
						text4 = Class2.StringChgFrePro(text4, 5);
						this.dataGridView1.Rows[i].Cells[4].Value = text4;
					}
				}
			}
			catch
			{
			}
		}

		// Token: 0x06000007 RID: 7 RVA: 0x000030F4 File Offset: 0x000012F4
		private void LoadToneFileDataDisPro()
		{
			int[,] array = new int[3, 3];
			string text = Class1.ReadFileDataPro(this.GiFileNameRang);
			string[] array2 = text.Split(new char[]
			{
				'\r'
			});
			int num = Class1.FreBandBegAddr / Class1.ConOneRowDatCt;
			num = Class1.FielBegRow + num;
			string text2 = array2[num];
			text2 = Class2.AutoAdd_n_Pro(text2);
			text2 = text2.Substring(Class1.ConUseChDatSta + 1, text2.Length - Class1.ConUseChDatSta - 1);
			string text3 = array2[num + 1];
			text3 = Class2.AutoAdd_n_Pro(text3);
			text3 = text3.Substring(Class1.ConUseChDatSta + 1, text3.Length - Class1.ConUseChDatSta - 1);
			text2 += text3;
			if (text2.Length >= 96)
			{
				text2 = text2.Substring(0, 96);
			}
			text3 = text2.Substring(0, 32);
			this.DisdataGridViewPro(text3, 0);
			text3 = text2.Substring(32, 32);
			this.DisdataGridViewPro(text3, 1);
			text3 = text2.Substring(64, 32);
			this.DisdataGridViewPro(text3, 2);
		}

		// Token: 0x06000008 RID: 8 RVA: 0x000031F6 File Offset: 0x000013F6
		private void SetContrlAs_arrPro()
		{
			this.Button_Arr = new Button[3];
			this.Button_Arr[0] = this.button1;
			this.Button_Arr[1] = this.button2;
			this.Button_Arr[2] = this.button3;
		}

		// Token: 0x06000009 RID: 9 RVA: 0x00003230 File Offset: 0x00001430
		private void load_GroBox1_ButtonPro()
		{
			for (int i = 0; i <= 2; i++)
			{
				this.Button_Arr[i].Text = RfRangWin.Button_EngCh[Class1.English_En, i];
			}
		}

		// Token: 0x0600000A RID: 10 RVA: 0x000032F0 File Offset: 0x000014F0
		private void comboBox1_SelectedIndexSetPro()
		{
			int[,] array = new int[,]
			{
				{
					136,
					240,
					400,
					400,
					200,
					245,
					144,
					144,
					420,
					430,
					430,
					430,
					400,
					300,
					340
				},
				{
					174,
					260,
					480,
					520,
					260,
					246,
					146,
					148,
					450,
					432,
					440,
					450,
					470,
					340,
					400
				}
			};
			for (int i = 0; i <= 14; i++)
			{
				array[0, i] *= 100000;
				array[1, i] *= 100000;
			}
			if (Class1.FreBandData[0, 0] != 0)
			{
				if (Class1.FreBandData[1, 0] != 0)
				{
					if (Class1.FreBandData[0, 0] >= array[0, 0] && Class1.FreBandData[0, 1] <= array[1, 0])
					{
						if (Class1.FreBandData[1, 0] >= array[0, 1] && Class1.FreBandData[1, 1] <= array[1, 1])
						{
							this.comboBox1.SelectedIndex = 1;
						}
						else if (Class1.FreBandData[1, 0] >= array[0, 4] && Class1.FreBandData[1, 1] <= array[1, 4])
						{
							this.comboBox1.SelectedIndex = 2;
						}
						else if (Class1.FreBandData[1, 0] >= array[0, 13] && Class1.FreBandData[1, 1] <= array[1, 13])
						{
							this.comboBox1.SelectedIndex = 13;
						}
						else if (Class1.FreBandData[1, 0] >= array[0, 14] && Class1.FreBandData[1, 1] <= array[1, 14])
						{
							this.comboBox1.SelectedIndex = 14;
						}
						else
						{
							this.comboBox1.SelectedIndex = 1;
						}
					}
				}
				else if (Class1.FreBandData[2, 0] != 0)
				{
					if (Class1.FreBandData[0, 0] >= array[0, 6] && Class1.FreBandData[0, 1] <= array[1, 6])
					{
						if (Class1.FreBandData[2, 0] >= array[0, 9] && Class1.FreBandData[2, 1] <= array[1, 9])
						{
							this.comboBox1.SelectedIndex = 8;
						}
						else if (Class1.FreBandData[2, 0] >= array[0, 10] && Class1.FreBandData[2, 1] <= array[1, 10])
						{
							this.comboBox1.SelectedIndex = 9;
						}
						else
						{
							this.comboBox1.SelectedIndex = 0;
						}
					}
					else if (Class1.FreBandData[0, 0] >= array[0, 7] && Class1.FreBandData[0, 1] <= array[1, 7])
					{
						if (Class1.FreBandData[2, 0] >= array[0, 9] && Class1.FreBandData[2, 1] <= array[1, 9])
						{
							this.comboBox1.SelectedIndex = 8;
						}
						else if (Class1.FreBandData[2, 0] >= array[0, 11] && Class1.FreBandData[2, 1] <= array[1, 11])
						{
							this.comboBox1.SelectedIndex = 11;
						}
						else if (Class1.FreBandData[2, 0] >= array[0, 8] && Class1.FreBandData[2, 1] <= array[1, 8])
						{
							this.comboBox1.SelectedIndex = 10;
						}
						else
						{
							this.comboBox1.SelectedIndex = 4;
						}
					}
					else if (Class1.FreBandData[0, 0] >= array[0, 0] && Class1.FreBandData[0, 1] <= array[1, 0])
					{
						if (Class1.FreBandData[2, 0] >= array[0, 3] && Class1.FreBandData[2, 1] <= array[1, 12])
						{
							this.comboBox1.SelectedIndex = 12;
						}
						else if (Class1.FreBandData[2, 0] >= array[0, 2] && Class1.FreBandData[2, 1] <= array[1, 2])
						{
							this.comboBox1.SelectedIndex = 0;
						}
						else if (Class1.FreBandData[2, 0] >= array[0, 3] && Class1.FreBandData[2, 1] <= array[1, 3])
						{
							this.comboBox1.SelectedIndex = 3;
						}
						else
						{
							this.comboBox1.SelectedIndex = 4;
						}
					}
				}
				else
				{
					this.comboBox1.SelectedIndex = 4;
				}
			}
			else if (Class1.FreBandData[1, 0] != 0)
			{
				if (Class1.FreBandData[1, 0] >= array[0, 5] && Class1.FreBandData[1, 1] < array[1, 5])
				{
					this.comboBox1.SelectedIndex = 6;
				}
				else
				{
					this.comboBox1.SelectedIndex = 5;
				}
			}
			else if (Class1.FreBandData[2, 0] != 0)
			{
				this.comboBox1.SelectedIndex = 7;
			}
		}

		// Token: 0x0600000B RID: 11 RVA: 0x0000389C File Offset: 0x00001A9C
		private void i_Load(object sender, EventArgs e)
		{
			this.FirstLoad = 1;
			base.Icon = new Icon(Class1.MainFilePath + "logo.ico");
			this.SetContrlAs_arrPro();
			if (!Class1.EditEn)
			{
				this.button2.Visible = false;
				this.button3.Visible = false;
				base.KeyPreview = true;
			}
			else
			{
				this.button2.Visible = true;
				this.button3.Visible = true;
				base.KeyPreview = false;
			}
			this.load_GroBox1_ButtonPro();
			this.label1.Text = RfRangWin.Other_EngCh[Class1.English_En, 0];
			this.Text = RfRangWin.Other_EngCh[Class1.English_En, 1];
			this.loadDataGridViewPro();
			公共控件操作.Load_CmbBoxNPro(this.comboBox1, RfRangWin.FreBandSel, RfRangWin.FreBandSel.Length - 1);
			公共控件操作.load_CmbBoxNProEng_Ch1(this.comboBox2, this.FreBandSelName, this.FreBandSelName.GetLength(1) - 1);
			this.LoadToneFileDataDisPro();
			this.comboBox1_SelectedIndexSetPro();
			if (!Class1.EditEn)
			{
				this.comboBox2.Visible = false;
				this.comboBox1.Visible = false;
			}
			this.FirstLoad = 0;
		}

		// Token: 0x0600000C RID: 12 RVA: 0x000039DC File Offset: 0x00001BDC
		private void button1_Click(object sender, EventArgs e)
		{
			if (this.textBox2.Text == "FF88" || this.textBox2.Text == "13636922224" || Class1.FactoryEn || Class1.GbOwnUsedEn)
			{
				this.label1.Visible = false;
				this.textBox2.Visible = false;
				this.button1.Visible = false;
				Class1.EditEn = true;
				this.button2.Visible = true;
				this.button3.Visible = true;
				this.comboBox1.Visible = true;
			}
			else
			{
				string text = this.MessBoxName[Class1.English_En, 1];
				MessageBox.Show(text, Class1.RadioName);
				this.textBox2.Text = "";
				Class1.EditEn = false;
				this.comboBox1.Visible = false;
			}
		}

		// Token: 0x0600000D RID: 13 RVA: 0x00003ACA File Offset: 0x00001CCA
		private void textBox2_KeyDown(object sender, KeyEventArgs e)
		{
		}

		// Token: 0x0600000E RID: 14 RVA: 0x00003AD0 File Offset: 0x00001CD0
		private void RfRangWin_KeyPress(object sender, KeyPressEventArgs e)
		{
			if (e.KeyChar == 'p')
			{
				this.label1.Visible = true;
				this.textBox2.Visible = true;
				this.button1.Visible = true;
				Class1.EditEn = false;
				this.textBox2.Focus();
				base.KeyPreview = false;
			}
		}

		// Token: 0x0600000F RID: 15 RVA: 0x00003B34 File Offset: 0x00001D34
		private void RfRangWin_DoubleClick(object sender, EventArgs e)
		{
		}

		// Token: 0x06000010 RID: 16 RVA: 0x00003B37 File Offset: 0x00001D37
		private void textBox2_KeyUp(object sender, KeyEventArgs e)
		{
		}

		// Token: 0x06000011 RID: 17 RVA: 0x00003B3C File Offset: 0x00001D3C
		private void textBox2_KeyDown_1(object sender, KeyEventArgs e)
		{
			if (e.KeyValue == 13)
			{
				this.button1_Click(sender, e);
				e.Handled = true;
			}
		}

		// Token: 0x06000012 RID: 18 RVA: 0x00003B70 File Offset: 0x00001D70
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

		// Token: 0x06000013 RID: 19 RVA: 0x00003BF0 File Offset: 0x00001DF0
		private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
		{
			if (Class1.EditEn)
			{
				int rowIndex = this.dataGridView1.CurrentCell.RowIndex;
				if (this.dataGridView1.CurrentCell.ColumnIndex >= 1 && this.dataGridView1.CurrentCell.ColumnIndex <= 4)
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
					this.textBox1.MaxLength = 9;
					this.textBox1.Visible = true;
					this.textBox1.Focus();
					this.textBox1.Text = this.GetCurrCellText();
				}
			}
		}

		// Token: 0x06000014 RID: 20 RVA: 0x00003D5C File Offset: 0x00001F5C
		private void textBox1_KeyPress(object sender, KeyPressEventArgs e)
		{
			bool handled = Class1.KeyUseFul0_9ChkPro(e.KeyChar);
			e.Handled = handled;
			if (e.KeyChar == '\r')
			{
				string text = this.textBox1.Text;
				int rowIndex = this.dataGridView1.CurrentCell.RowIndex;
				text = this.DataUseFulRfChk(text, rowIndex);
				if (text == "BandOver")
				{
					rowIndex = this.dataGridView1.CurrentCell.RowIndex;
					string text2 = string.Concat(new object[]
					{
						this.MessBoxName[Class1.English_En, 0],
						Class1.FreBand[0, rowIndex],
						".0MHZ-",
						Class1.FreBand[1, rowIndex],
						".0MHZ ]"
					});
					MessageBox.Show(text2, Class1.RadioName);
					this.textBox1.Text = this.dataGridView1.Rows[rowIndex].Cells[this.dataGridView1.CurrentCell.ColumnIndex].Value.ToString();
					this.textBox1.SelectionLength = this.textBox1.Text.Length;
					this.textBox1.Focus();
				}
				else
				{
					this.textBox1.Visible = false;
					this.dataGridView1.Focus();
				}
			}
		}

		// Token: 0x06000015 RID: 21 RVA: 0x00003EDC File Offset: 0x000020DC
		private string DataUseFulRfChk(string StrTemp, int i)
		{
			try
			{
				if (StrTemp == "")
				{
					return StrTemp;
				}
				StrTemp = Class2.DoubleDataChgPro(StrTemp);
				double num = Convert.ToDouble(StrTemp);
				if (num < (double)Class1.FreBand[0, i] || num > (double)Class1.FreBand[1, i])
				{
					StrTemp = "BandOver";
					return StrTemp;
				}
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
					StrTemp = num.ToString();
				}
				StrTemp = Class2.AutoAddFreBytePro(StrTemp);
			}
			catch
			{
				StrTemp = "";
			}
			return StrTemp;
		}

		// Token: 0x06000016 RID: 22 RVA: 0x0000402C File Offset: 0x0000222C
		private void textBox1_Leave(object sender, EventArgs e)
		{
			int rowIndex = this.dataGridView1.CurrentCell.RowIndex;
			if (rowIndex <= 2)
			{
				string text = this.textBox1.Text;
				text = this.DataUseFulRfChk(text, rowIndex);
				if (text == "BandOver")
				{
					rowIndex = this.dataGridView1.CurrentCell.RowIndex;
					string text2 = string.Concat(new object[]
					{
						this.MessBoxName[Class1.English_En, 0],
						Class1.FreBand[0, rowIndex],
						".0MHZ-",
						Class1.FreBand[1, rowIndex],
						".0MHZ]"
					});
					MessageBox.Show(text2, Class1.RadioName);
					this.textBox1.Text = this.dataGridView1.Rows[rowIndex].Cells[this.dataGridView1.CurrentCell.ColumnIndex].Value.ToString();
					this.textBox1.SelectionLength = this.textBox1.Text.Length;
					this.textBox1.Focus();
				}
				else
				{
					text = text.Replace(",", ".");
					string text3 = this.dataGridView1.Rows[rowIndex].Cells[this.dataGridView1.CurrentCell.ColumnIndex].Value.ToString();
					if (text == "")
					{
						if (this.dataGridView1.CurrentCell.ColumnIndex == 1 || this.dataGridView1.CurrentCell.ColumnIndex == 2)
						{
							for (int i = 1; i <= 4; i++)
							{
								this.dataGridView1.Rows[rowIndex].Cells[i].Value = "";
							}
						}
						else if (this.dataGridView1.CurrentCell.ColumnIndex == 3 || this.dataGridView1.CurrentCell.ColumnIndex == 4)
						{
							for (int i = 3; i <= 4; i++)
							{
								this.dataGridView1.Rows[rowIndex].Cells[i].Value = "";
							}
						}
					}
					else if (text3 == "")
					{
						if (this.dataGridView1.CurrentCell.ColumnIndex == 1)
						{
							text3 = Class1.FreBand[1, rowIndex].ToString();
							text3 = Class2.AutoAddFreBytePro(text3);
							this.dataGridView1.Rows[rowIndex].Cells[2].Value = text3;
							this.dataGridView1.Rows[rowIndex].Cells[4].Value = text3;
							text3 = Class1.FreBand[0, rowIndex].ToString();
							text3 = Class2.AutoAddFreBytePro(text3);
							this.dataGridView1.Rows[rowIndex].Cells[3].Value = text3;
						}
						else if (this.dataGridView1.CurrentCell.ColumnIndex == 3)
						{
							text3 = Class1.FreBand[1, rowIndex].ToString();
							text3 = Class2.AutoAddFreBytePro(text3);
							this.dataGridView1.Rows[rowIndex].Cells[4].Value = text3;
						}
					}
					this.dataGridView1.Rows[rowIndex].Cells[this.dataGridView1.CurrentCell.ColumnIndex].Value = text;
				}
			}
		}

		// Token: 0x06000017 RID: 23 RVA: 0x0000442C File Offset: 0x0000262C
		private string ChgChStringPro(int i)
		{
			string text = "FFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFF";
			string[] array = new string[4];
			for (int j = 1; j <= 4; j++)
			{
				array[j - 1] = this.dataGridView1.Rows[i].Cells[j].Value.ToString();
			}
			string result;
			if (array[0] == "")
			{
				result = text;
			}
			else
			{
				array[0] = Class2.ChgRxFreToDataPro(array[0]);
				if (array[1] == "")
				{
					array[1] = "FFFFFFFF";
				}
				else
				{
					array[1] = Class2.ChgRxFreToDataPro(array[1]);
				}
				if (array[2] == "")
				{
					array[2] = "FFFFFFFF";
				}
				else
				{
					array[2] = Class2.ChgRxFreToDataPro(array[2]);
				}
				if (array[3] == "")
				{
					array[3] = "FFFFFFFF";
				}
				else
				{
					array[3] = Class2.ChgRxFreToDataPro(array[3]);
				}
				array[0] = array[0] + array[1] + array[2] + array[3];
				text = Class1.Chga_z_ToA_Z(array[0]);
				result = text;
			}
			return result;
		}

		// Token: 0x06000018 RID: 24 RVA: 0x00004554 File Offset: 0x00002754
		private void SaveCurrenChData()
		{
			string str = this.ChgChStringPro(0);
			string str2 = this.ChgChStringPro(1);
			string str3 = this.ChgChStringPro(2);
			string text = Class1.ReadFileDataPro(this.GiFileNameRang);
			string[] array = text.Split(new char[]
			{
				'\r'
			});
			int num = Class1.FreBandBegAddr / Class1.ConOneRowDatCt;
			num = Class1.FielBegRow + num;
			array[num] = Class2.AutoAdd_n_Pro(array[num]);
			string text2 = array[num].Substring(0, 7) + str + str2;
			array[num] = text2;
			num++;
			text2 = array[num];
			text2 = Class2.AutoAdd_n_Pro(text2);
			text2 = text2.Substring(0, 7) + str3 + text2.Substring(text2.Length - 32, 32);
			array[num] = text2;
			Class1.SaveFileDataPro(this.GiFileNameRang, array);
		}

		// Token: 0x06000019 RID: 25 RVA: 0x0000462F File Offset: 0x0000282F
		private void button2_Click(object sender, EventArgs e)
		{
			this.SaveCurrenChData();
			base.Close();
		}

		// Token: 0x0600001A RID: 26 RVA: 0x00004640 File Offset: 0x00002840
		private void button3_Click(object sender, EventArgs e)
		{
			base.Close();
		}

		// Token: 0x0600001B RID: 27 RVA: 0x0000464C File Offset: 0x0000284C
		private void FrerangClearPro(int j)
		{
			string value = "";
			this.dataGridView1.Rows[j].Cells[1].Value = value;
			this.dataGridView1.Rows[j].Cells[2].Value = value;
			this.dataGridView1.Rows[j].Cells[3].Value = value;
			this.dataGridView1.Rows[j].Cells[4].Value = value;
		}

		// Token: 0x0600001C RID: 28 RVA: 0x000046EC File Offset: 0x000028EC
		private void FrerangSetPro(int i, int j)
		{
			string text = Class1.FreBand1[0, i].ToString();
			text = Class2.AutoAddFreBytePro(text);
			this.dataGridView1.Rows[j].Cells[1].Value = text;
			text = Class1.FreBand1[1, i].ToString();
			text = Class2.AutoAddFreBytePro(text);
			this.dataGridView1.Rows[j].Cells[2].Value = text;
			this.dataGridView1.Rows[j].Cells[4].Value = text;
			text = Class1.FreBand1[0, i].ToString();
			text = Class2.AutoAddFreBytePro(text);
			this.dataGridView1.Rows[j].Cells[3].Value = text;
		}

		// Token: 0x0600001D RID: 29 RVA: 0x000047D4 File Offset: 0x000029D4
		private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (this.FirstLoad != 1)
			{
				if (this.comboBox1.SelectedIndex != this.comboBox2.SelectedIndex)
				{
					this.comboBox2.SelectedIndex = this.comboBox1.SelectedIndex;
				}
				switch (this.comboBox1.SelectedIndex)
				{
				case 0:
					this.FrerangSetPro(0, 0);
					this.FrerangSetPro(2, 2);
					this.FrerangClearPro(1);
					break;
				case 1:
					this.FrerangSetPro(0, 0);
					this.FrerangSetPro(1, 1);
					this.FrerangClearPro(2);
					break;
				case 2:
					this.FrerangSetPro(0, 0);
					this.FrerangSetPro(4, 1);
					this.FrerangClearPro(2);
					break;
				case 3:
					this.FrerangSetPro(0, 0);
					this.FrerangSetPro(3, 2);
					this.FrerangClearPro(1);
					break;
				case 4:
					this.FrerangSetPro(0, 0);
					this.FrerangClearPro(1);
					this.FrerangClearPro(2);
					break;
				case 5:
					this.FrerangSetPro(4, 1);
					this.FrerangClearPro(0);
					this.FrerangClearPro(2);
					break;
				case 6:
					this.FrerangSetPro(5, 1);
					this.FrerangClearPro(0);
					this.FrerangClearPro(2);
					break;
				case 7:
					this.FrerangSetPro(3, 2);
					this.FrerangClearPro(0);
					this.FrerangClearPro(1);
					break;
				case 8:
					this.FrerangSetPro(6, 0);
					this.FrerangSetPro(9, 2);
					this.FrerangClearPro(1);
					break;
				case 9:
					this.FrerangSetPro(6, 0);
					this.FrerangSetPro(10, 2);
					this.FrerangClearPro(1);
					break;
				case 10:
					this.FrerangSetPro(7, 0);
					this.FrerangSetPro(8, 2);
					this.FrerangClearPro(1);
					break;
				case 11:
					this.FrerangSetPro(7, 0);
					this.FrerangSetPro(11, 2);
					this.FrerangClearPro(1);
					break;
				case 12:
					this.FrerangSetPro(0, 0);
					this.FrerangSetPro(12, 2);
					this.FrerangClearPro(1);
					break;
				case 13:
					this.FrerangSetPro(0, 0);
					this.FrerangSetPro(13, 1);
					this.FrerangClearPro(2);
					break;
				case 14:
					this.FrerangSetPro(0, 0);
					this.FrerangSetPro(14, 1);
					this.FrerangClearPro(2);
					break;
				}
			}
		}

		// Token: 0x0600001E RID: 30 RVA: 0x00004A54 File Offset: 0x00002C54
		private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (this.comboBox1.SelectedIndex != this.comboBox2.SelectedIndex)
			{
				this.comboBox1.SelectedIndex = this.comboBox2.SelectedIndex;
			}
		}

		// Token: 0x0600001F RID: 31 RVA: 0x00004A98 File Offset: 0x00002C98
		// Note: this type is marked as 'beforefieldinit'.
		static RfRangWin()
		{
			string[,] array = new string[2, 5];
			array[0, 0] = "频段";
			array[0, 1] = "接收下限";
			array[0, 2] = "接收上限";
			array[0, 3] = "发射下限";
			array[0, 4] = "发射上限";
			array[1, 0] = "Range ";
			array[1, 1] = "Rx Lower";
			array[1, 2] = " Rx Upper";
			array[1, 3] = "Tx Lower";
			array[1, 4] = "Tx Upper";
			RfRangWin.DataGridName = array;
			array = new string[2, 3];
			array[0, 0] = "确定";
			array[0, 1] = "确定";
			array[0, 2] = "取消";
			array[1, 0] = "Enter";
			array[1, 1] = "Enter";
			array[1, 2] = "Canel";
			RfRangWin.Button_EngCh = array;
			array = new string[2, 2];
			array[0, 0] = "请输入密码:";
			array[0, 1] = "频段范围";
			array[1, 0] = "Enter Code:";
			array[1, 1] = "Frequency Range";
			RfRangWin.Other_EngCh = array;
			RfRangWin.FreBandSel = new string[]
			{
				"136M-174M  400M-480M",
				"136M-174M  240M-260M",
				"136M-174M  200M-260M",
				"136M-174M  400M-630M",
				"136M-174M",
				"200M-260M",
				"245M-246M",
				"400M-520M",
				"144M-146M  430M-432M",
				"144M-146M  430M-440M",
				"144M-148M  420M-450M",
				"144M-148M  430M-450M",
				"136M-174M  400M-470M",
				"136M-174M  300M-340M",
				"136M-174M  340M-400M"
			};
		}

		// Token: 0x0400000C RID: 12
		public static string[,] DataGridName;

		// Token: 0x0400000D RID: 13
		public static string[,] Button_EngCh;

		// Token: 0x0400000E RID: 14
		public static string[,] Other_EngCh;

		// Token: 0x0400000F RID: 15
		private string[,] MessBoxName;

		// Token: 0x04000010 RID: 16
		private string[,] FreBandSelName;

		// Token: 0x04000011 RID: 17
		public static string[] FreBandSel;

		// Token: 0x04000012 RID: 18
		private Label[] Label_Arr;

		// Token: 0x04000013 RID: 19
		private ComboBox[] ComboBoxl_Arr;

		// Token: 0x04000014 RID: 20
		private TextBox[] TextBoxl_Arr;

		// Token: 0x04000015 RID: 21
		private CheckBox[] CheckBox_Arr;

		// Token: 0x04000016 RID: 22
		private GroupBox[] GroupBox_Arr;

		// Token: 0x04000017 RID: 23
		private Button[] Button_Arr;

		// Token: 0x04000018 RID: 24
		private int FirstLoad;

		// Token: 0x04000019 RID: 25
		public string GiFileNameRang;
	}
}
