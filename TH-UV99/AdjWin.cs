using System;
using System.ComponentModel;
using System.Drawing;
using System.IO.Ports;
using System.Threading;
using System.Timers;
using System.Windows.Forms;

namespace _8890DTest
{
	// Token: 0x02000023 RID: 35
	public partial class AdjWin : Form
	{
		// Token: 0x0600046A RID: 1130 RVA: 0x0007F3C4 File Offset: 0x0007D5C4
		public AdjWin()
		{
			string[,] array = new string[2, 20];
			array[0, 0] = "当前串口";
			array[0, 1] = "：被占用,请选择其它串口！";
			array[0, 2] = "逻辑出错步聚:";
			array[0, 3] = "通信失败";
			array[0, 4] = "通信超时，请检查串口选择是否正确!";
			array[0, 5] = "非0XFD结束符！";
			array[0, 6] = "非握手应答指应";
			array[0, 7] = "非波特率应答指令";
			array[0, 8] = "读写频密码不正确！";
			array[0, 9] = "非读写频应答指令！";
			array[0, 10] = "非读频应答指令！";
			array[0, 11] = "非写频应答指令！";
			array[0, 12] = "通信成功!";
			array[0, 13] = "非通讯结束应答指令";
			array[0, 14] = "数据非法异常！";
			array[0, 15] = "通信超时";
			array[0, 16] = "非法异常";
			array[0, 17] = "当前无可用端口";
			array[0, 18] = "默认文件禁止替换:";
			array[0, 19] = "SendComDatPro事件指令:";
			array[1, 0] = "Comport";
			array[1, 1] = "：Occupancy!";
			array[1, 2] = "Logic code Error:";
			array[1, 3] = "Connect Error";
			array[1, 4] = "Connect TimeOut,Please Check Comport!";
			array[1, 5] = "Connect Error";
			array[1, 6] = "Connect Error";
			array[1, 7] = "Connect Error";
			array[1, 8] = "Code Error！";
			array[1, 9] = "Connect Error！";
			array[1, 10] = "Connect Error！";
			array[1, 11] = "Connect Error！";
			array[1, 12] = "Succeed!";
			array[1, 13] = "Connect Error";
			array[1, 14] = "Connect Error！";
			array[1, 15] = "Connect Error";
			array[1, 16] = "Connect Error";
			array[1, 17] = "No Comm";
			array[1, 18] = "Defalt File\t!";
			array[1, 19] = "SendComDatPro Even:";
			this.MessBoxName = array;
			this.RadioType = new string[]
			{
				"134M-174M",
				"400M-512M",
				"100M-520M"
			};
			this.ConTestTableAdd_CHG = new int[]
			{
				12288,
				12288,
				13504,
				13600,
				12288,
				12288,
				14096,
				14432,
				14448
			};
			this.SubFreTabStr = new string[]
			{
				"9E02",
				"9303",
				"7504",
				"8807",
				"ED09",
				"1300"
			};
			this.ConGrid1 = 410;
			this.ConGrid2 = 13;
			this.ConGrid3 = 42;
			this.ConGrid4 = 10;
			this.ConGrid5 = 10;
			this.ConGrid6 = 1;
			this.ConGrid7 = 13;
			this.ConGrid8 = 4;
			this.ConGrid9 = 1;
			this.ConDatastr = 100.0;
			this.ConDataMax = 900.0;
			this.ConOneTmReadCt = 32;
			this.ConOneTmWriteCt = 32;
			this.ConTetBegAdd = 12288;
			this.ConAllTetBegAdd = 6400;
			this.ConMaxStopAdd1 = 6432;
			this.ConMaxStopAdd = 14448;
			this.ConTestBand1Tm = 4;
			this.ConTestBand2Tm = 5;
			this.ConTestBand3Tm = 9;
			this.ConTestReadDataTm = 68;
			this.ConTestWriteDataTm = 68;
			this.ConTalTm = 23;
			this.GiBegCol = 0;
			this.GiSetCol = 0;
			this.GiSetRow = 0;
			this.RxCT = 0;
			this.GiFilePathName = "TestModDef.icf";
			this.GbWRCurreDataEn = false;
			this.OnlyOneLine = false;
			this.ComFail = false;
			this.GbTestMod = false;
			this.GbAtLineMod = false;
			this.GbItemAjdEn = false;
			this.Gb1750PttEn = true;
			this.GbAutoReadEn = false;
			this.GiTestWriteDataTm = 3;
			this.CurrentCom = 1;
			this.SendByte = 0;
			this.RxBuffer = new byte[200];
			this.CommuCt = 0;
			this.CommuItem = 0;
			this.ConItemNum = 0;
			this.ConEntTestCom = "FEFEEEEFF026980000000000FD";
			this.ConExitTestCom = "FEFEEEEFF126980000000000FD";
			this.ConWriTestCom = "FEFEEEEFF226980000000000FD";
			this.ConExtWriModCom = "FEFEEEEFF726980000000000FD";
			this.ConEntItemCom = "FEFEEEEFFA2698";
			this.ConExitItemCom = "FEFEEEEFF326980000093039FD";
			this.ConPttpressCom = "FEFEEEEFF4269800";
			this.ConPttupCom = "FEFEEEEFF5269800";
			this.ConTxReadCom = "57FFFF03";
			this.ConTxWriteCom = "57FF00";
			this.ConFreCom = "57402101";
			this.ConPowerCom = "57402201";
			this.ConTuneCom = "57412001";
			this.ConMicGainCom = "57201001";
			this.ConModGainCom = "57201301";
			this.ConMicDataCom = "57201101";
			this.ConModDataCom = "57201401";
			this.ConLimitCom = "57201201";
			this.ConCtcFrelistCom = "57200102";
			this.ConDcsFrelistCom = "57200202";
			this.ConCtcSubCom = "57201501";
			this.ConDcsSubCom = "57201601";
			this.ConMevDevCom = "57201902";
			this.Con1750DevCom = "57201801";
			this.ConDtmfDevCom = "57201701";
			this.ConDtmflistCom = "57200301";
			this.ConDiscGainCom = "57301001";
			this.ConAudioGainCom = "57301201";
			this.ConDiscDataCom = "57301101";
			this.ConMAudioataCom = "57201301";
			this.ConSetW_NCom = "57420F01";
			this.ConReadSQlCom = "57422100";
			this.ConReadRssiCom = "57422200";
			this.ConReadBatCom = "57422300";
			this.ConTxCom = "5740FE01";
			this.ConRxCom = "5741FD01";
			this.ConSetFredCom = "57400004";
			this.ConAckCom = "52004100";
			this.ConReadDatAckCom = "5200FF";
			this.components = null;
			//base..ctor();
			this.InitializeComponent();
		}

		// Token: 0x0600046B RID: 1131 RVA: 0x0007FA28 File Offset: 0x0007DC28
		private void DataGridViewColumnAddPro(DataGridView dataGridViewAll, DataGridViewTextBoxColumn acCode, string name)
		{
			acCode.HeaderText = name;
			acCode.Width = 65;
			acCode.Name = "item";
			acCode.DataPropertyName = "item";
			acCode.ReadOnly = true;
			acCode.SortMode = DataGridViewColumnSortMode.NotSortable;
			dataGridViewAll.Columns.Add(acCode);
		}

		// Token: 0x0600046C RID: 1132 RVA: 0x0007FA7C File Offset: 0x0007DC7C
		private void loadDataGridViewAllPro(DataGridView dataGridViewAll, int Colmax, int Rowmax, int TableKind)
		{
			string value = "155.02500";
			double num = this.ConDataMax;
			double num2 = this.ConDatastr;
			DataGridViewTextBoxColumn[] array = new DataGridViewTextBoxColumn[10];
			int selectedIndex = this.comboBox2.SelectedIndex;
			dataGridViewAll.RowHeadersVisible = false;
			dataGridViewAll.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
			dataGridViewAll.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
			dataGridViewAll.Dock = DockStyle.Fill;
			dataGridViewAll.AllowUserToResizeColumns = false;
			dataGridViewAll.AllowUserToResizeRows = false;
			for (int i = 0; i < Colmax; i++)
			{
				DataGridViewTextBoxColumn dataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
				if (TableKind == 0)
				{
					this.DataGridViewColumnAddPro(dataGridViewAll, dataGridViewTextBoxColumn, AdjWin.DataGridPowName[Class1.English_En, i]);
				}
				else if (TableKind == 1)
				{
					this.DataGridViewColumnAddPro(dataGridViewAll, dataGridViewTextBoxColumn, AdjWin.DataGridTuneName[Class1.English_En, i]);
				}
				else if (TableKind == 2)
				{
					this.DataGridViewColumnAddPro(dataGridViewAll, dataGridViewTextBoxColumn, AdjWin.DataGridTxDevName[Class1.English_En, i]);
				}
				else if (TableKind == 3)
				{
					this.DataGridViewColumnAddPro(dataGridViewAll, dataGridViewTextBoxColumn, AdjWin.DataGridSubDevName[Class1.English_En, i]);
				}
				else if (TableKind == 4)
				{
					this.DataGridViewColumnAddPro(dataGridViewAll, dataGridViewTextBoxColumn, AdjWin.DataGridToneDevName[Class1.English_En, i]);
				}
				else if (TableKind == 5)
				{
					this.DataGridViewColumnAddPro(dataGridViewAll, dataGridViewTextBoxColumn, AdjWin.DataGridRxTestName[Class1.English_En, i]);
				}
				else if (TableKind == 6)
				{
					this.DataGridViewColumnAddPro(dataGridViewAll, dataGridViewTextBoxColumn, AdjWin.DataGridSqlName[Class1.English_En, i]);
				}
				else if (TableKind == 7)
				{
					this.DataGridViewColumnAddPro(dataGridViewAll, dataGridViewTextBoxColumn, AdjWin.DataGridRSSIName[Class1.English_En, i]);
				}
				else if (TableKind == 8)
				{
					this.DataGridViewColumnAddPro(dataGridViewAll, dataGridViewTextBoxColumn, AdjWin.DataGridFreAdjName[Class1.English_En, i]);
				}
				dataGridViewTextBoxColumn.Width = 84;
			}
			if (Rowmax > 1)
			{
				dataGridViewAll.Rows.Add(Rowmax - 1);
			}
			if (selectedIndex == 0)
			{
				value = "155.02500";
				num = 174.0;
				num2 = 134.0;
			}
			else if (selectedIndex == 1)
			{
				value = "440.02500";
				num = 512.0;
				num2 = 400.0;
			}
			else if (selectedIndex == 2)
			{
				value = "155.02500";
				num = this.ConDataMax;
				num2 = this.ConDatastr;
			}
			for (int i = 0; i < Rowmax; i++)
			{
				if (TableKind == 0)
				{
					string text = (num2 + (double)(2 * i)).ToString();
					text = this.ChgRxFreToDataPro(text);
					dataGridViewAll.Rows[i].Cells[0].Value = text;
				}
				else if (TableKind == 1)
				{
					string text = (num2 + (double)(10 * i)).ToString();
					text = this.ChgRxFreToDataPro(text);
					dataGridViewAll.Rows[i].Cells[0].Value = text;
				}
				else if (TableKind == 2)
				{
					string text = (num2 + (double)(10 * i)).ToString();
					text = this.ChgRxFreToDataPro(text);
					dataGridViewAll.Rows[i].Cells[0].Value = text;
				}
				else if (TableKind == 3)
				{
					string text = (num2 + (double)(10 * i)).ToString();
					text = this.ChgRxFreToDataPro(text);
					dataGridViewAll.Rows[i].Cells[0].Value = text;
				}
				else if (TableKind == 4)
				{
					string text = (num2 + (double)(10 * i)).ToString();
					text = this.ChgRxFreToDataPro(text);
					dataGridViewAll.Rows[i].Cells[0].Value = text;
				}
				else if (TableKind == 5)
				{
					dataGridViewAll.Rows[i].Cells[0].Value = value;
				}
				else if (TableKind == 6)
				{
					double num3 = num2 + (double)(10 * i);
					if (num3 > num)
					{
						num3 = num;
					}
					string text = num3.ToString();
					text = this.ChgRxFreToDataPro(text);
					dataGridViewAll.Rows[i].Cells[0].Value = text;
				}
				else if (TableKind == 7)
				{
					dataGridViewAll.Rows[i].Cells[0].Value = this.StrRssiFre[i];
				}
				else if (TableKind == 8)
				{
					dataGridViewAll.Rows[i].Cells[0].Value = value;
				}
			}
		}

		// Token: 0x0600046D RID: 1133 RVA: 0x00080004 File Offset: 0x0007E204
		private void SetButtonNamePro(int TableKind)
		{
			if (0 == TableKind)
			{
				this.button1.Text = AdjWin.DataGridButtonName[Class1.English_En, 2];
				this.button2.Text = AdjWin.DataGridButtonName[Class1.English_En, 1];
				this.button3.Text = AdjWin.DataGridButtonName[Class1.English_En, 0];
			}
			else if (1 == TableKind)
			{
				this.button6.Text = AdjWin.DataGridButtonName[Class1.English_En, 3];
				this.button5.Text = AdjWin.DataGridButtonName[Class1.English_En, 4];
				this.button4.Text = AdjWin.DataGridButtonName[Class1.English_En, 2];
			}
			else if (2 == TableKind)
			{
				this.button9.Text = AdjWin.DataGridButtonName[Class1.English_En, 0];
				this.button8.Text = AdjWin.DataGridButtonName[Class1.English_En, 1];
				this.button7.Text = AdjWin.DataGridButtonName[Class1.English_En, 2];
			}
			else if (3 == TableKind)
			{
				this.button12.Text = AdjWin.DataGridButtonName[Class1.English_En, 0];
				this.button11.Text = AdjWin.DataGridButtonName[Class1.English_En, 1];
				this.button10.Text = AdjWin.DataGridButtonName[Class1.English_En, 2];
			}
			else if (4 == TableKind)
			{
				this.button16.Text = AdjWin.DataGridButtonName[Class1.English_En, 5];
				this.button15.Text = AdjWin.DataGridButtonName[Class1.English_En, 6];
				this.button14.Text = AdjWin.DataGridButtonName[Class1.English_En, 1];
				this.button13.Text = AdjWin.DataGridButtonName[Class1.English_En, 2];
			}
			else if (5 == TableKind)
			{
				this.button19.Text = AdjWin.DataGridButtonName[Class1.English_En, 3];
				this.button18.Text = AdjWin.DataGridButtonName[Class1.English_En, 4];
				this.button17.Text = AdjWin.DataGridButtonName[Class1.English_En, 2];
			}
			else if (6 == TableKind)
			{
				this.button21.Text = AdjWin.DataGridButtonName[Class1.English_En, 7];
				this.button20.Text = AdjWin.DataGridButtonName[Class1.English_En, 2];
			}
			else if (7 == TableKind)
			{
				this.button23.Text = AdjWin.DataGridButtonName[Class1.English_En, 7];
				this.button22.Text = AdjWin.DataGridButtonName[Class1.English_En, 2];
			}
			else if (8 == TableKind)
			{
				this.button26.Text = AdjWin.DataGridButtonName[Class1.English_En, 0];
				this.button25.Text = AdjWin.DataGridButtonName[Class1.English_En, 1];
				this.button24.Text = AdjWin.DataGridButtonName[Class1.English_En, 2];
			}
		}

		// Token: 0x0600046E RID: 1134 RVA: 0x00080384 File Offset: 0x0007E584
		private void LookCurComNo()
		{
			string text = Class1.ReadFileDataPro(this.GiFilePathName);
			this.WriteDataBuf = text.Split(new char[]
			{
				'\r'
			});
			try
			{
				int i;
				for (i = 0; i < this.comboBox1.Items.Count; i++)
				{
					if (this.WriteDataBuf[0] == this.comboBox1.Items[i].ToString())
					{
						break;
					}
				}
				if (i >= this.comboBox1.Items.Count)
				{
					this.comboBox1.SelectedIndex = 0;
				}
				else
				{
					this.comboBox1.SelectedIndex = i;
				}
			}
			catch
			{
				string text2 = this.MessBoxName[Class1.English_En, 17];
				MessageBox.Show(text2, Class1.RadioName);
			}
		}

		// Token: 0x0600046F RID: 1135 RVA: 0x00080478 File Offset: 0x0007E678
		private void GetCurComNo()
		{
			string text = this.comboBox1.Text;
			if (text != "")
			{
				text = text.Substring(3, text.Length - 3);
				this.CurrentCom = Convert.ToInt32(text, 10);
			}
			else
			{
				string text2 = this.MessBoxName[Class1.English_En, 17];
				MessageBox.Show(text2, Class1.RadioName);
			}
		}

		// Token: 0x06000470 RID: 1136 RVA: 0x000804E8 File Offset: 0x0007E6E8
		private void SavCurComPro()
		{
			string text = Class1.ReadFileDataPro(this.GiFilePathName);
			this.WriteDataBuf = text.Split(new char[]
			{
				'\r'
			});
			this.WriteDataBuf[0] = this.comboBox1.Text;
			Class1.SaveFileDataPro(this.GiFilePathName, this.WriteDataBuf);
		}

		// Token: 0x06000471 RID: 1137 RVA: 0x00080540 File Offset: 0x0007E740
		public void SaveDataFile(string FileNameTemp)
		{
			string text = Class1.ReadFileDataPro(this.GiFilePathName);
			string[] strData = text.Split(new char[]
			{
				'\r'
			});
			Class1.SaveFileDataPro(FileNameTemp, strData);
		}

		// Token: 0x06000472 RID: 1138 RVA: 0x00080576 File Offset: 0x0007E776
		private void SaveDialogFilePro()
		{
		}

		// Token: 0x06000473 RID: 1139 RVA: 0x0008057C File Offset: 0x0007E77C
		private void button27_Click(object sender, EventArgs e)
		{
			if (this.GbTestMod)
			{
				if (new SaveFileDialog
				{
					RestoreDirectory = true,
					Filter = "（*.test）|*.test|（*.*）|*.*",
					FileName = "TestData"
				}.ShowDialog(this) == DialogResult.OK)
				{
				}
			}
			else
			{
				this.comboBox1.Items.Clear();
				for (int i = 1; i <= 64; i++)
				{
					try
					{
						string item = "COM" + i;
						this.serialPort1.PortName = "COM" + i;
						this.serialPort1.Open();
						this.serialPort1.Close();
						this.comboBox1.Items.Add(item);
					}
					catch
					{
					}
				}
				this.LookCurComNo();
				this.comboBox1.DropDownStyle = ComboBoxStyle.DropDownList;
				this.comboBox1.Visible = true;
			}
		}

		// Token: 0x06000474 RID: 1140 RVA: 0x00080694 File Offset: 0x0007E894
		private string ChgRxFreToDataPro(string StrTemp)
		{
			string result;
			if (StrTemp == "")
			{
				StrTemp = "FFFFFFFF";
				result = StrTemp;
			}
			else
			{
				StrTemp = Class2.DoubleDataChgPro(StrTemp);
				double num = Convert.ToDouble(StrTemp);
				num *= 100000.0;
				int num2 = (int)num;
				num %= 1.0;
				if (num >= 0.5)
				{
					num2++;
				}
				StrTemp = num2.ToString();
				if (StrTemp.Length < 8)
				{
					num2 = 8 - StrTemp.Length;
					for (int i = 0; i < num2; i++)
					{
						StrTemp = "0" + StrTemp;
					}
				}
				StrTemp = StrTemp.Insert(3, ".");
				result = StrTemp;
			}
			return result;
		}

		// Token: 0x06000475 RID: 1141 RVA: 0x00080760 File Offset: 0x0007E960
		private void SetContrlAs_arrPro()
		{
			this.Label_Arr = new Label[23];
			this.Label_Arr[0] = this.label1;
			this.Label_Arr[1] = this.label2;
			this.Label_Arr[2] = this.label3;
			this.Label_Arr[3] = this.label4;
			this.Label_Arr[4] = this.label5;
			this.ComboBoxl_Arr = new ComboBox[13];
			this.ComboBoxl_Arr[0] = this.comboBox8;
			this.ComboBoxl_Arr[1] = this.comboBox4;
			this.ComboBoxl_Arr[2] = this.comboBox5;
			this.ComboBoxl_Arr[3] = this.comboBox6;
			this.TextBoxl_Arr = new TextBox[20];
			this.TextBoxl_Arr[0] = this.textBox1;
			this.TextBoxl_Arr[1] = this.textBox4;
			this.TextBoxl_Arr[2] = this.textBox6;
			this.TextBoxl_Arr[3] = this.textBox7;
			this.TextBoxl_Arr[4] = this.textBox8;
			this.TextBoxl_Arr[5] = this.textBox9;
			this.TextBoxl_Arr[6] = this.textBox10;
			this.TextBoxl_Arr[7] = this.textBox11;
			this.TextBoxl_Arr[8] = this.textBox5;
			this.TextBoxl_Arr[9] = this.textBox2;
			this.TextBoxl_Arr[10] = this.textBox3;
			this.CheckBox_Arr = new CheckBox[6];
			this.GroupBox_Arr = new GroupBox[3];
			this.Button_Arr = new Button[30];
			this.Button_Arr[0] = this.button3;
			this.Button_Arr[1] = this.button2;
			this.Button_Arr[2] = this.button1;
			this.Button_Arr[3] = this.button6;
			this.Button_Arr[4] = this.button5;
			this.Button_Arr[5] = this.button4;
			this.Button_Arr[6] = this.button9;
			this.Button_Arr[7] = this.button8;
			this.Button_Arr[8] = this.button7;
			this.Button_Arr[9] = this.button12;
			this.Button_Arr[10] = this.button11;
			this.Button_Arr[11] = this.button10;
			this.Button_Arr[12] = this.button16;
			this.Button_Arr[13] = this.button15;
			this.Button_Arr[14] = this.button14;
			this.Button_Arr[15] = this.button13;
			this.Button_Arr[16] = this.button19;
			this.Button_Arr[17] = this.button18;
			this.Button_Arr[18] = this.button17;
			this.Button_Arr[19] = this.button21;
			this.Button_Arr[20] = this.button20;
			this.Button_Arr[21] = this.button23;
			this.Button_Arr[22] = this.button22;
			this.Button_Arr[23] = this.button26;
			this.Button_Arr[24] = this.button25;
			this.Button_Arr[25] = this.button24;
			this.numericUpDow_Arr = new NumericUpDown[20];
			this.numericUpDow_Arr[0] = this.numericUpDown17;
			this.numericUpDow_Arr[1] = this.numericUpDown3;
			this.numericUpDow_Arr[2] = this.numericUpDown4;
			this.numericUpDow_Arr[3] = this.numericUpDown5;
			this.numericUpDow_Arr[4] = this.numericUpDown6;
			this.numericUpDow_Arr[5] = this.numericUpDown7;
			this.numericUpDow_Arr[6] = this.numericUpDown8;
			this.numericUpDow_Arr[7] = this.numericUpDown9;
			this.numericUpDow_Arr[8] = this.numericUpDown10;
			this.numericUpDow_Arr[9] = this.numericUpDown1;
			this.numericUpDow_Arr[10] = this.numericUpDown2;
			this.numericUpDow_Arr[11] = this.numericUpDown18;
			this.DataGridView_Arr = new DataGridView[20];
			this.DataGridView_Arr[0] = this.dataGridView1;
			this.DataGridView_Arr[1] = this.dataGridView2;
			this.DataGridView_Arr[2] = this.dataGridView3;
			this.DataGridView_Arr[3] = this.dataGridView4;
			this.DataGridView_Arr[4] = this.dataGridView5;
			this.DataGridView_Arr[5] = this.dataGridView6;
			this.DataGridView_Arr[6] = this.dataGridView7;
			this.DataGridView_Arr[7] = this.dataGridView8;
			this.DataGridView_Arr[8] = this.dataGridView9;
			this.DataGridView_Arr[9] = this.dataGridView9;
		}

		// Token: 0x06000476 RID: 1142 RVA: 0x00080BA4 File Offset: 0x0007EDA4
		private void ContrlVisibleDisPro()
		{
			for (int i = 0; i <= 8; i++)
			{
				this.TextBoxl_Arr[i].Visible = false;
			}
			for (int i = 0; i <= 11; i++)
			{
				this.numericUpDow_Arr[i].Visible = false;
			}
			for (int i = 0; i <= 3; i++)
			{
				this.ComboBoxl_Arr[i].Visible = false;
			}
		}

		// Token: 0x06000477 RID: 1143 RVA: 0x00080C20 File Offset: 0x0007EE20
		private void DisDatatoGridViewXX(DataGridView dataGridViewAll, int dataGridViewNo, int Maxline, string StrTemp)
		{
			if (0 == dataGridViewNo)
			{
				for (int i = 0; i < Maxline; i++)
				{
					for (int j = 1; j < 4; j++)
					{
						string text = StrTemp.Substring(2 * (j - 1) + i * 6, 2);
						text = Class1.StrAutoAdd0Pro(text, 2);
						text = Class1.Chga_z_ToA_Z(text);
						this.dataGridView1.Rows[i].Cells[j].Value = text;
					}
				}
			}
			else if (2 == dataGridViewNo)
			{
				StrTemp = StrTemp.Substring(AdjWin.ConTableLength[4] * 2, (this.ConGrid3 + 1) * 2);
				for (int i = 0; i < Maxline; i++)
				{
					string text = StrTemp.Substring(i * 2, 2);
					text = Class1.StrAutoAdd0Pro(text, 2);
					text = Class1.Chga_z_ToA_Z(text);
					this.dataGridView3.Rows[i].Cells[1].Value = text;
				}
			}
			else if (3 == dataGridViewNo)
			{
				StrTemp = StrTemp.Substring((AdjWin.ConTableLength[4] + AdjWin.ConTableLength[5]) * 2, (this.ConGrid4 + 1) * 12);
				for (int i = 0; i < Maxline; i++)
				{
					for (int j = 1; j < 7; j++)
					{
						string text = StrTemp.Substring(2 * (j - 1) + i * 12, 2);
						text = Class1.StrAutoAdd0Pro(text, 2);
						text = Class1.Chga_z_ToA_Z(text);
						this.dataGridView4.Rows[i].Cells[j].Value = text;
					}
				}
			}
			else if (6 == dataGridViewNo)
			{
				StrTemp = StrTemp.Substring((AdjWin.ConTableLength[4] + AdjWin.ConTableLength[5] + AdjWin.ConTableLength[6]) * 2, (this.ConGrid7 + 1) * 8);
				for (int i = 0; i < Maxline; i++)
				{
					for (int j = 1; j < 5; j++)
					{
						string text = StrTemp.Substring(2 * (j - 1) + i * 8, 2);
						text = Class1.StrAutoAdd0Pro(text, 2);
						text = Class1.Chga_z_ToA_Z(text);
						this.dataGridView7.Rows[i].Cells[j].Value = text;
					}
				}
			}
			else if (7 == dataGridViewNo)
			{
				StrTemp = StrTemp.Substring((AdjWin.ConTableLength[4] + AdjWin.ConTableLength[5] + AdjWin.ConTableLength[6] + AdjWin.ConTableLength[0]) * 2, (this.ConGrid8 + 1) * 4);
				for (int i = 0; i < Maxline; i++)
				{
					for (int j = 1; j < 3; j++)
					{
						string text = StrTemp.Substring(2 * (j - 1) + i * 4, 2);
						text = Class1.StrAutoAdd0Pro(text, 2);
						text = Class1.Chga_z_ToA_Z(text);
						this.dataGridView8.Rows[i].Cells[j].Value = text;
					}
				}
			}
			else if (8 == dataGridViewNo)
			{
				StrTemp = StrTemp.Substring((AdjWin.ConTableLength[4] + AdjWin.ConTableLength[5] + AdjWin.ConTableLength[6] + AdjWin.ConTableLength[0] + AdjWin.ConTableLength[1]) * 2, 2);
				for (int i = 0; i < Maxline; i++)
				{
					string text = StrTemp.Substring(0, 2);
					text = Class1.StrAutoAdd0Pro(text, 2);
					text = Class1.Chga_z_ToA_Z(text);
					this.dataGridView9.Rows[i].Cells[1].Value = text;
				}
			}
		}

		// Token: 0x06000478 RID: 1144 RVA: 0x00080FD8 File Offset: 0x0007F1D8
		private void GridViewUpdataPro(string TempStr)
		{
			this.DisDatatoGridViewXX(this.dataGridView1, 0, this.ConGrid1, TempStr);
			this.DisDatatoGridViewXX(this.dataGridView3, 2, this.ConGrid3, TempStr);
			this.DisDatatoGridViewXX(this.dataGridView4, 3, this.ConGrid4, TempStr);
			this.DisDatatoGridViewXX(this.dataGridView7, 6, this.ConGrid7, TempStr);
			this.DisDatatoGridViewXX(this.dataGridView8, 7, this.ConGrid8, TempStr);
			this.DisDatatoGridViewXX(this.dataGridView9, 8, this.ConGrid9, TempStr);
		}

		// Token: 0x06000479 RID: 1145 RVA: 0x00081064 File Offset: 0x0007F264
		private void DisDatatoGridViewXX()
		{
			try
			{
				this.SetDisDataPro(0, 0);
				string value = this.GiCurrDataBuf.Substring(2, 2);
				int num = Convert.ToInt32(value, 16);
				num &= 127;
				this.numericUpDown18.Value = num;
				value = this.GiCurrDataBuf.Substring(4, 2);
				num = Convert.ToInt32(value, 16);
				if (num == 160)
				{
					num = 0;
				}
				else if (num == 224)
				{
					num = 1;
				}
				else
				{
					num = 1;
				}
				this.comboBox1.SelectedIndex = num;
				value = this.GiCurrDataBuf.Substring(6, 2);
				num = Convert.ToInt32(value, 16);
				num &= 1;
				this.comboBox7.SelectedIndex = num;
				value = this.GiCurrDataBuf.Substring(8, 2);
				num = Convert.ToInt32(value, 16);
				if (num >= 128)
				{
					num = 52;
				}
				this.numericUpDown36.Value = num;
				value = this.GiCurrDataBuf.Substring(10, 2);
				num = Convert.ToInt32(value, 16);
				if (num >= 128)
				{
					num = 52;
				}
				this.numericUpDown35.Value = num;
				value = this.GiCurrDataBuf.Substring(12, 2);
				num = Convert.ToInt32(value, 16);
				if (num >= 63)
				{
					num = 55;
				}
				this.numericUpDown26.Value = num;
				value = this.GiCurrDataBuf.Substring(14, 2);
				num = Convert.ToInt32(value, 16);
				if (num >= 63)
				{
					num = 48;
				}
				this.numericUpDown27.Value = num;
				value = this.GiCurrDataBuf.Substring(16, 2);
				num = Convert.ToInt32(value, 16);
				if (num >= 63)
				{
					num = 8;
				}
				this.numericUpDown28.Value = num;
				value = this.GiCurrDataBuf.Substring(18, 2);
				num = Convert.ToInt32(value, 16);
				if (num >= 63)
				{
					num = 42;
				}
				this.numericUpDown29.Value = num;
				value = this.GiCurrDataBuf.Substring(20, 2);
				num = Convert.ToInt32(value, 16);
				if (num >= 63)
				{
					num = 12;
				}
				this.numericUpDown23.Value = num;
				value = this.GiCurrDataBuf.Substring(22, 2);
				num = Convert.ToInt32(value, 16);
				if (num >= 63)
				{
					num = 31;
				}
				this.numericUpDown24.Value = num;
				value = this.GiCurrDataBuf.Substring(24, 2);
				num = Convert.ToInt32(value, 16);
				if (num >= 63)
				{
					num = 3;
				}
				this.numericUpDown25.Value = num;
				value = this.GiCurrDataBuf.Substring(26, 2);
				num = Convert.ToInt32(value, 16);
				int num2 = num & 15;
				if (num2 >= 3)
				{
					this.comboBox3.SelectedIndex = 3;
				}
				else
				{
					this.comboBox3.SelectedIndex = num2;
				}
				int num3 = num & 16;
				if (num3 == 0)
				{
					this.checkBox2.Checked = true;
				}
				else
				{
					this.checkBox2.Checked = false;
				}
				int num4 = num & 32;
				if (num4 == 0)
				{
					this.checkBox3.Checked = true;
				}
				else
				{
					this.checkBox3.Checked = false;
				}
				num4 = (num & 64);
				if (num4 == 0)
				{
					this.checkBox1.Checked = true;
				}
				else
				{
					this.checkBox1.Checked = false;
				}
				num4 = (num & 128);
				if (num4 == 0)
				{
					this.checkBox4.Checked = true;
				}
				else
				{
					this.checkBox4.Checked = false;
				}
				value = this.GiCurrDataBuf.Substring(28, 2);
				num = Convert.ToInt32(value, 16);
				if (num >= 128)
				{
					num = 64;
				}
				this.numericUpDown30.Value = num;
				value = this.GiCurrDataBuf.Substring(30, 2);
				num = Convert.ToInt32(value, 16);
				if (num >= 128)
				{
					num = 96;
				}
				this.numericUpDown31.Value = num;
				value = this.GiCurrDataBuf.Substring(32, 2);
				num = Convert.ToInt32(value, 16);
				if (num >= 128)
				{
					num = 77;
				}
				this.numericUpDown32.Value = num;
				value = this.GiCurrDataBuf.Substring(34, 2);
				num = Convert.ToInt32(value, 16);
				if (num >= 128)
				{
					num = 57;
				}
				this.numericUpDown33.Value = num;
				value = this.GiCurrDataBuf.Substring(36, 2);
				num = Convert.ToInt32(value, 16);
				this.numericUpDown34.Value = num;
				value = this.GiCurrDataBuf.Substring(38, 2);
				num = Convert.ToInt32(value, 16);
				if (num >= 128)
				{
					num = 57;
				}
				this.numericUpDown36.Value = num;
				value = this.GiCurrDataBuf.Substring(40, 2);
				num = Convert.ToInt32(value, 16);
				this.numericUpDown35.Value = num;
			}
			catch
			{
				MessageBox.Show("读出的数据异常", Class1.RadioName);
			}
		}

		// Token: 0x0600047A RID: 1146 RVA: 0x000815D4 File Offset: 0x0007F7D4
		public void LoadFileDataDis_AllAdjPro()
		{
			string text = "";
			try
			{
				string text2 = Class1.ReadFileDataPro(this.GiFilePathName);
				this.WriteDataBuf = text2.Split(new char[]
				{
					'\r'
				});
				for (int i = 0; i < 2; i++)
				{
					string text3 = this.WriteDataBuf[i + 3];
					text3 = Class2.AutoAdd_n_Pro(text3);
					string a = text3.Substring(0, 1);
					if (a == "\n" || a == "n")
					{
						text += text3.Substring(7, text3.Length - 7);
					}
					else
					{
						text += text3.Substring(6, text3.Length - 6);
					}
				}
				string text4 = text;
				this.GiDefDataBuf = text4;
				this.GiCurrDataBuf = text4;
				this.DisDatatoGridViewXX();
			}
			catch
			{
			}
		}

		// Token: 0x0600047B RID: 1147 RVA: 0x000816DC File Offset: 0x0007F8DC
		private void LoadFileDataDisPro()
		{
			this.GiFilePathName = Class1.MainFilePath + "TestModDef.icf";
			string text = Class1.ReadFileDataPro(this.GiFilePathName);
			string text2 = "";
			this.WriteDataBuf = text.Split(new char[]
			{
				'\r'
			});
			for (int i = 0; i < this.ConTestWriteDataTm; i++)
			{
				string text3 = this.WriteDataBuf[i + 3];
				string a = text3.Substring(0, 1);
				if (a == "\n" || a == "n")
				{
					text2 += text3.Substring(7, text3.Length - 7);
				}
				else
				{
					text2 += text3.Substring(6, text3.Length - 6);
				}
			}
			this.GridViewUpdataPro(text2);
			Class1.GetAllTestDefFilePro(this.GiFilePathName);
			this.LoadFileDataDis_AllAdjPro();
		}

		// Token: 0x0600047C RID: 1148 RVA: 0x000817D8 File Offset: 0x0007F9D8
		private void loadAllAjdSetPro()
		{
			this.comboBox7.SelectedIndex = 1;
			this.comboBox9.SelectedIndex = 1;
			this.comboBox9.Enabled = false;
			this.button28.Enabled = true;
		}

		// Token: 0x0600047D RID: 1149 RVA: 0x00081810 File Offset: 0x0007FA10
		private void ChgBandPro()
		{
			int selectedIndex = this.comboBox2.SelectedIndex;
			Class2.GetRfRangPro1(selectedIndex);
			if (selectedIndex == 0)
			{
				this.ConGrid1 = 21;
				this.ConGrid2 = 5;
				this.ConGrid3 = 5;
				this.ConGrid4 = 5;
				this.ConGrid5 = 5;
				this.ConGrid6 = 1;
				this.ConGrid7 = 5;
				this.ConGrid8 = 1;
				this.ConGrid9 = 1;
			}
			else if (selectedIndex == 1)
			{
				this.ConGrid1 = 46;
				this.ConGrid2 = 13;
				this.ConGrid3 = 10;
				this.ConGrid4 = 10;
				this.ConGrid5 = 10;
				this.ConGrid6 = 1;
				this.ConGrid7 = 13;
				this.ConGrid8 = 1;
				this.ConGrid9 = 1;
			}
			else if (selectedIndex == 2)
			{
				this.ConGrid1 = 401;
				this.ConGrid2 = 81;
				this.ConGrid3 = 81;
				this.ConGrid4 = 81;
				this.ConGrid5 = 81;
				this.ConGrid6 = 1;
				this.ConGrid7 = 81;
				this.ConGrid8 = 8;
				this.ConGrid9 = 1;
			}
			this.dataGridView1.Rows.Clear();
			this.dataGridView2.Rows.Clear();
			this.dataGridView3.Rows.Clear();
			this.dataGridView4.Rows.Clear();
			this.dataGridView5.Rows.Clear();
			this.dataGridView6.Rows.Clear();
			this.dataGridView7.Rows.Clear();
			this.dataGridView8.Rows.Clear();
			this.dataGridView9.Rows.Clear();
			this.loadDataGridViewAllPro(this.dataGridView1, 4, this.ConGrid1, 0);
			this.loadDataGridViewAllPro(this.dataGridView2, 2, this.ConGrid2, 1);
			this.loadDataGridViewAllPro(this.dataGridView3, 2, this.ConGrid3, 2);
			this.loadDataGridViewAllPro(this.dataGridView4, 7, this.ConGrid4, 3);
			this.loadDataGridViewAllPro(this.dataGridView5, 3, this.ConGrid5, 4);
			this.loadDataGridViewAllPro(this.dataGridView6, 5, this.ConGrid6, 5);
			this.loadDataGridViewAllPro(this.dataGridView7, 5, this.ConGrid7, 6);
			this.loadDataGridViewAllPro(this.dataGridView8, 3, this.ConGrid8, 7);
			this.loadDataGridViewAllPro(this.dataGridView9, 2, this.ConGrid9, 8);
			this.loadAllAjdSetPro();
		}

		// Token: 0x0600047E RID: 1150 RVA: 0x00081A8C File Offset: 0x0007FC8C
		private void AdjWin_Load(object sender, EventArgs e)
		{
			this.GbAdjEn = true;
			this.GiFilePath = AppDomain.CurrentDomain.BaseDirectory;
			Class1.MainFilePath = this.GiFilePath;
			this.SetContrlAs_arrPro();
			公共控件操作.Load_CmbBoxNPro(this.comboBox2, this.RadioType, 2);
			this.comboBox2.SelectedIndex = 2;
			this.comboBox3.SelectedIndex = 3;
			for (int i = 0; i <= 8; i++)
			{
				this.SetButtonNamePro(i);
			}
			this.button27.Text = AdjWin.DataGridButtonName[Class1.English_En, 8];
			base.Icon = new Icon(Class1.MainFilePath + "logo.ico");
			Class1.GetTestDefFilePro(this.GiFilePathName);
			this.button27_Click(sender, e);
			this.GetCurComNo();
			this.TimerResPro();
			this.UpdataViewPro();
			this.CurrtabControl = 0;
			this.GbAdjEn = false;
			this.tabPage2.Parent = null;
			this.tabPage5.Parent = null;
			this.tabPage6.Parent = null;
		}

		// Token: 0x0600047F RID: 1151 RVA: 0x00081BA1 File Offset: 0x0007FDA1
		private void CtrLResAllPro(object sender, EventArgs e)
		{
		}

		// Token: 0x06000480 RID: 1152 RVA: 0x00081BA4 File Offset: 0x0007FDA4
		private void ComuDis(object sender, EventArgs e)
		{
			string comTempStr = this.ComTempStr;
			this.listBox1.Items.Add(comTempStr);
			this.listBox1.SelectedIndex = this.listBox1.Items.Count - 1;
		}

		// Token: 0x06000481 RID: 1153 RVA: 0x00081BEC File Offset: 0x0007FDEC
		private void TimerResPro()
		{
			AdjWin.aTimer1 = new System.Timers.Timer(10000.0);
			AdjWin.aTimer1.Elapsed += this.OnTimedEvent;
			AdjWin.aTimer1.Enabled = false;
			AdjWin.aTimer2 = new System.Timers.Timer(1000.0);
			AdjWin.aTimer2.Elapsed += this.OnTimedEvent2;
			AdjWin.aTimer2.Enabled = false;
		}

		// Token: 0x06000482 RID: 1154 RVA: 0x00081C66 File Offset: 0x0007FE66
		private void TimeRestartPro()
		{
			AdjWin.aTimer1.Enabled = false;
			AdjWin.aTimer1.Interval = 1000.0;
			AdjWin.aTimer1.Enabled = true;
		}

		// Token: 0x06000483 RID: 1155 RVA: 0x00081C98 File Offset: 0x0007FE98
		private void OnTimedEvent(object source, ElapsedEventArgs e)
		{
			byte[] array = new byte[200];
			this.GbResSendTm++;
			if (this.GbResSendTm < 5)
			{
				if (this.serialPort1.IsOpen)
				{
					this.serialPort1.DiscardInBuffer();
					this.SendComDatPro1(this.CurrCommandStr, this.CurrSendByteCt, this.CurrAckByteCt);
				}
			}
			else
			{
				this.GbAdjEn = false;
				if (!this.GbAtLineMod)
				{
					this.serialPort1.Close();
				}
				else
				{
					this.GbAtLineMod = false;
				}
				AdjWin.aTimer1.Enabled = false;
				base.Invoke(new EventHandler(this.CtrLResAllPro));
				string text = this.MessBoxName[Class1.English_En, 4];
				MessageBox.Show(text, Class1.RadioName);
			}
		}

		// Token: 0x06000484 RID: 1156 RVA: 0x00081D71 File Offset: 0x0007FF71
		private void Time2RestartPro()
		{
			AdjWin.aTimer2.Enabled = false;
			AdjWin.aTimer2.Interval = 1000.0;
			AdjWin.aTimer2.Enabled = true;
		}

		// Token: 0x06000485 RID: 1157 RVA: 0x00081DA0 File Offset: 0x0007FFA0
		private void OnTimedEvent2(object source, ElapsedEventArgs e)
		{
			string tempStr = this.ConReadSQlCom;
			AdjWin.aTimer2.Enabled = false;
			if (this.ConItemNum == 6)
			{
				tempStr = this.ConReadSQlCom;
			}
			else if (this.ConItemNum == 7)
			{
				tempStr = this.ConReadRssiCom;
			}
			this.SendComDatPro(tempStr, 4, 6);
		}

		// Token: 0x06000486 RID: 1158 RVA: 0x00081DFB File Offset: 0x0007FFFB
		private void tabPage1_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x06000487 RID: 1159 RVA: 0x00081E00 File Offset: 0x00080000
		private void SendComDatPro1(string TempStr, byte SendByteCt, byte AckByteCt)
		{
			byte[] array = new byte[(int)SendByteCt];
			try
			{
				this.ComTempStr = "TX: " + TempStr;
				for (int i = 0; i < (int)SendByteCt; i++)
				{
					string value = TempStr.Substring(2 * i, 2);
					array[i] = Convert.ToByte(value, 16);
				}
				this.SendByte = 0;
				if (Class1.GbOnlyOneLine)
				{
					this.SendByte = (int)SendByteCt;
				}
				this.serialPort1.Write(array, 0, (int)SendByteCt);
				this.serialPort1.ReceivedBytesThreshold = (int)AckByteCt + this.SendByte;
				this.TimeRestartPro();
				base.Invoke(new EventHandler(this.ComuDis));
			}
			catch
			{
				MessageBox.Show("SendComDatPro事件指令:" + this.CommuItem, Class1.RadioName);
			}
		}

		// Token: 0x06000488 RID: 1160 RVA: 0x00081EE0 File Offset: 0x000800E0
		private void SendComDatPro(string TempStr, byte SendByteCt, byte AckByteCt)
		{
			this.GbResSendTm = 0;
			this.CurrCommandStr = TempStr;
			this.CurrSendByteCt = SendByteCt;
			this.CurrAckByteCt = AckByteCt;
			this.SendComDatPro1(TempStr, SendByteCt, AckByteCt);
		}

		// Token: 0x06000489 RID: 1161 RVA: 0x00081F0C File Offset: 0x0008010C
		private byte OpenWkorkComPro()
		{
			byte result;
			try
			{
				this.serialPort1.BaudRate = 57600;
				this.serialPort1.PortName = "COM" + this.CurrentCom;
				this.serialPort1.Open();
				result = 1;
			}
			catch
			{
				string arg = this.MessBoxName[Class1.English_En, 0];
				string arg2 = this.MessBoxName[Class1.English_En, 1];
				MessageBox.Show(arg + this.CurrentCom + arg2, "RadioName");
				result = 0;
			}
			return result;
		}

		// Token: 0x0600048A RID: 1162 RVA: 0x00081FB8 File Offset: 0x000801B8
		private byte GetDataTxRxBytePro(int TxRxCt)
		{
			int num = 4 + TxRxCt;
			return (byte)num;
		}

		// Token: 0x0600048B RID: 1163 RVA: 0x00081FD4 File Offset: 0x000801D4
		private void SendReadDatAddComPro()
		{
			if ((int)this.CommuCt < this.ConTestReadDataTm || this.IicAddress < this.ConMaxStopAdd)
			{
				string str = Class1.StrHexAutoAdd0Pro((long)this.IicAddress, 4) + Class1.StrHexAutoAdd0Pro((long)this.ConOneTmReadCt, 2);
				string tempStr = this.ConTxReadCom + str;
				byte dataTxRxBytePro = this.GetDataTxRxBytePro(this.ConOneTmReadCt);
				this.SendComDatPro(tempStr, 7, dataTxRxBytePro);
				if (this.IicAddress == this.ConAllTetBegAdd)
				{
					this.IicAddress = this.ConTetBegAdd;
				}
				else
				{
					this.IicAddress += this.ConOneTmReadCt;
				}
			}
		}

		// Token: 0x0600048C RID: 1164 RVA: 0x00082084 File Offset: 0x00080284
		private void 读频ToolStripMenuItem_Click(object sender, EventArgs e)
		{
			try
			{
				this.numericUpDown2.Visible = false;
				this.numericUpDown3.Visible = false;
				byte b = this.OpenWkorkComPro();
				if (b != 0)
				{
					this.CommuItem = 0;
					this.CommuItem = 0;
					this.CommuCt = 0;
					this.GiCurrDataBuf = "";
					this.IicAddress = this.ConTetBegAdd;
					this.listBox1.Items.Clear();
					this.listBox1.Items.Add("/**********************读测试模式*************************/");
					this.CommuCt = 0;
					this.IicAddress = this.ConTetBegAdd;
					this.SendReadDatAddComPro();
				}
			}
			catch
			{
				MessageBox.Show("button1_Click事件异常", Class1.RadioName);
			}
		}

		// Token: 0x0600048D RID: 1165 RVA: 0x00082160 File Offset: 0x00080360
		private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.GetCurComNo();
			this.SavCurComPro();
		}

		// Token: 0x0600048E RID: 1166 RVA: 0x00082171 File Offset: 0x00080371
		private void button28_Click(object sender, EventArgs e)
		{
			this.写频ToolStripMenuItem_Click(sender, e);
		}

		// Token: 0x0600048F RID: 1167 RVA: 0x0008217D File Offset: 0x0008037D
		private void SetCommuFailPro()
		{
			this.ComFail = true;
			base.Invoke(new EventHandler(this.CtrLResAllPro));
		}

		// Token: 0x06000490 RID: 1168 RVA: 0x0008219C File Offset: 0x0008039C
		private void SendWriteDatAddComPro1(int Temp, int BegLine)
		{
			if ((int)this.CommuCt < Temp)
			{
				string text = this.WriteDataBuf[(int)(this.CommuCt + 3) + BegLine];
				string text2;
				if (this.GbWRCurreDataEn)
				{
					int num = (int)this.CommuCt + BegLine - 1;
					int num2 = Class1.ConOneRowDatCt * 2;
					text2 = this.GiCurrDataBuf.Substring(num * num2, num2);
				}
				else if (text.Substring(0, 1) == "\n" || text.Substring(0, 1) == "n")
				{
					text2 = text.Substring(7, text.Length - 7);
				}
				else
				{
					text2 = text.Substring(6, text.Length - 6);
				}
				this.GiDefDataBuf += text2;
				byte sendByteCt = 38;
				if ((int)this.CommuCt == Temp - 1)
				{
					text2 = text2.Substring(0, 32);
					text = Class1.StrHexAutoAdd0Pro(18L, 2) + Class1.StrHexAutoAdd0Pro((long)this.IicAddress, 4);
					sendByteCt = 22;
				}
				else
				{
					text = Class1.StrHexAutoAdd0Pro((long)(this.ConOneTmWriteCt + 2), 2) + Class1.StrHexAutoAdd0Pro((long)this.IicAddress, 4);
				}
				text2 = this.ConTxWriteCom + text + text2;
				this.SendComDatPro(text2, sendByteCt, 4);
				this.IicAddress += this.ConOneTmWriteCt;
			}
		}

		// Token: 0x06000491 RID: 1169 RVA: 0x0008230B File Offset: 0x0008050B
		private void SendWriteDatAddComPro()
		{
			this.SendWriteDatAddComPro1(this.ConTestWriteDataTm, 0);
		}

		// Token: 0x06000492 RID: 1170 RVA: 0x0008231C File Offset: 0x0008051C
		private void WriteaAdd_ADD()
		{
			switch (this.ConItemNum)
			{
			case 0:
				this.IicAddress += 4;
				break;
			case 1:
				this.IicAddress += 2;
				break;
			case 2:
				this.IicAddress += 8;
				break;
			case 3:
				this.IicAddress += 16;
				break;
			case 4:
				this.IicAddress += 16;
				break;
			case 5:
				this.IicAddress += 6;
				break;
			case 6:
				this.IicAddress += 8;
				break;
			case 7:
				this.IicAddress += 4;
				break;
			case 8:
				this.IicAddress++;
				break;
			}
		}

		// Token: 0x06000493 RID: 1171 RVA: 0x00082400 File Offset: 0x00080600
		private void SetDisDataPro(int i, int ArrPt)
		{
			try
			{
				string value = this.GiCurrDataBuf.Substring(i * 2, 2);
				int value2 = Convert.ToInt32(value, 16);
				this.numericUpDow_Arr[ArrPt].Value = value2;
			}
			catch
			{
				MessageBox.Show("读出的数据异常", Class1.RadioName);
			}
		}

		// Token: 0x06000494 RID: 1172 RVA: 0x00082468 File Offset: 0x00080668
		private void AllAjdEnablePro()
		{
			this.numericUpDow_Arr[10].Enabled = true;
			this.numericUpDow_Arr[11].Enabled = true;
			this.comboBox7.Enabled = true;
			this.comboBox9.Enabled = true;
			this.button28.Enabled = true;
			this.button29.Enabled = true;
			this.GbAdjEn = false;
		}

		// Token: 0x06000495 RID: 1173 RVA: 0x000824D4 File Offset: 0x000806D4
		private void DisDatatoAllAdj()
		{
			try
			{
				this.SetDisDataPro(0, 0);
				string value = this.GiCurrDataBuf.Substring(2, 2);
				int num = Convert.ToInt32(value, 16);
				num &= 127;
				this.numericUpDown18.Value = num;
				value = this.GiCurrDataBuf.Substring(6, 2);
				num = Convert.ToInt32(value, 16);
				num &= 1;
				this.comboBox7.SelectedIndex = num;
				value = this.GiCurrDataBuf.Substring(8, 2);
				num = Convert.ToInt32(value, 16);
				if (num >= 128)
				{
					num = 52;
				}
				this.numericUpDown21.Value = num;
				value = this.GiCurrDataBuf.Substring(10, 2);
				num = Convert.ToInt32(value, 16);
				if (num >= 128)
				{
					num = 52;
				}
				this.numericUpDown22.Value = num;
				value = this.GiCurrDataBuf.Substring(20, 2);
				num = Convert.ToInt32(value, 16);
				if (num >= 63)
				{
					num = 12;
				}
				this.numericUpDown23.Value = num;
				value = this.GiCurrDataBuf.Substring(22, 2);
				num = Convert.ToInt32(value, 16);
				if (num >= 63)
				{
					num = 31;
				}
				this.numericUpDown24.Value = num;
				value = this.GiCurrDataBuf.Substring(26, 2);
				num = Convert.ToInt32(value, 16);
				int num2 = num & 15;
				if (num2 >= 3)
				{
					this.comboBox3.SelectedIndex = 3;
				}
				else
				{
					this.comboBox3.SelectedIndex = num2;
				}
				int num3 = num & 16;
				if (num3 == 0)
				{
					this.checkBox2.Checked = true;
				}
				else
				{
					this.checkBox2.Checked = false;
				}
				int num4 = num & 64;
				if (num4 == 0)
				{
					this.checkBox1.Checked = true;
				}
				else
				{
					this.checkBox1.Checked = false;
				}
				num4 = (num & 128);
				if (num4 == 0)
				{
					this.checkBox4.Checked = true;
				}
				else
				{
					this.checkBox4.Checked = false;
				}
				value = this.GiCurrDataBuf.Substring(28, 2);
				num = Convert.ToInt32(value, 16);
				if (num >= 128)
				{
					num = 64;
				}
				this.numericUpDown30.Value = num;
				value = this.GiCurrDataBuf.Substring(30, 2);
				num = Convert.ToInt32(value, 16);
				if (num >= 128)
				{
					num = 96;
				}
				this.numericUpDown31.Value = num;
				value = this.GiCurrDataBuf.Substring(32, 2);
				num = Convert.ToInt32(value, 16);
				if (num >= 128)
				{
					num = 77;
				}
				this.numericUpDown32.Value = num;
				value = this.GiCurrDataBuf.Substring(34, 2);
				num = Convert.ToInt32(value, 16);
				if (num >= 128)
				{
					num = 57;
				}
				this.numericUpDown33.Value = num;
				value = this.GiCurrDataBuf.Substring(36, 2);
				num = Convert.ToInt32(value, 16);
				this.numericUpDown34.Value = num;
				value = this.GiCurrDataBuf.Substring(38, 2);
				num = Convert.ToInt32(value, 16);
				if (num >= 128)
				{
					num = 57;
				}
				this.numericUpDown36.Value = num;
				value = this.GiCurrDataBuf.Substring(40, 2);
				num = Convert.ToInt32(value, 16);
				this.numericUpDown35.Value = num;
			}
			catch
			{
				MessageBox.Show("读出的数据异常", Class1.RadioName);
			}
		}

		// Token: 0x06000496 RID: 1174 RVA: 0x000828B0 File Offset: 0x00080AB0
		private void DisplayText(object sender, EventArgs e)
		{
			string text = "";
			this.ComFail = false;
			try
			{
				this.TimeRestartPro();
				for (int i = 0; i < this.serialPort1.ReceivedBytesThreshold; i++)
				{
					string text2 = Class1.DataToHexStr((long)((ulong)this.RxBuffer[i]));
					text += text2;
				}
				text = Class1.Chga_z_ToA_Z(text);
				this.ComTempStr = "RX: " + text;
				base.Invoke(new EventHandler(this.ComuDis));
				text = text.Substring(2 * this.SendByte, text.Length - 2 * this.SendByte);
				switch (this.CommuItem)
				{
				case 0:
				{
					string text2 = text.Substring(0, 6);
					if (text2 == this.ConReadDatAckCom)
					{
						text2 = text.Substring(8, text.Length - 8);
						this.GiCurrDataBuf += text2;
						this.CommuCt += 1;
						if ((int)this.CommuCt >= this.ConTestReadDataTm || (this.IicAddress >= this.ConMaxStopAdd && !this.GbOtherAdj) || (this.IicAddress >= this.ConMaxStopAdd1 && this.GbOtherAdj))
						{
							this.GbTestMod = true;
							if ((int)this.CommuCt >= this.ConTestReadDataTm)
							{
								this.GridViewUpdataPro(this.GiCurrDataBuf);
							}
							else
							{
								this.GbOtherAdj = false;
								this.DisDatatoAllAdj();
								this.button29.Enabled = true;
							}
							AdjWin.aTimer1.Enabled = false;
							this.GbAtLineMod = false;
							this.dataGridView1.Focus();
							this.GbAdjEn = false;
							MessageBox.Show("读频结束", Class1.RadioName);
						}
					}
					else
					{
						this.SetCommuFailPro();
						if (this.ComFail)
						{
							MessageBox.Show("DisplayText通信失败" + this.CommuItem + this.CommuCt, Class1.RadioName);
						}
					}
					break;
				}
				case 1:
				{
					string text2 = text.Substring(0, 8);
					if (text2 == this.ConAckCom)
					{
						this.CommuCt += 1;
						if ((int)this.CommuCt >= this.ConTestWriteDataTm || (this.IicAddress >= this.ConMaxStopAdd && !this.GbOtherAdj) || (this.IicAddress >= this.ConMaxStopAdd1 && this.GbOtherAdj))
						{
							this.GbOtherAdj = false;
							AdjWin.aTimer1.Enabled = false;
							this.GbAtLineMod = false;
							this.dataGridView1.Focus();
						}
					}
					else
					{
						this.SetCommuFailPro();
						if (this.ComFail)
						{
							MessageBox.Show("DisplayText通信失败" + this.CommuItem + this.CommuCt, Class1.RadioName);
						}
					}
					break;
				}
				case 2:
				{
					string text2 = text.Substring(0, 8);
					if (text2 == this.ConAckCom)
					{
						this.numericUpDown2.Enabled = true;
						this.numericUpDown3.Enabled = true;
						this.numericUpDown4.Enabled = true;
						this.numericUpDown5.Enabled = true;
						this.numericUpDown6.Enabled = true;
						this.numericUpDown10.Enabled = true;
						this.CommuCt += 1;
						if ((int)this.CommuCt >= this.ConTalTm)
						{
							AdjWin.aTimer1.Enabled = false;
							if (this.ConItemNum == 7 || this.ConItemNum == 6)
							{
								this.Time2RestartPro();
							}
							else
							{
								this.GbAtLineMod = false;
							}
						}
					}
					else if ((this.ConItemNum == 7 && (int)this.CommuCt >= this.ConTalTm) || (this.ConItemNum == 6 && (int)this.CommuCt >= this.ConTalTm))
					{
						AdjWin.aTimer1.Enabled = false;
						if (text.Length >= 12)
						{
							text2 = text.Substring(10, 2);
							if (this.ConItemNum == 6)
							{
								this.dataGridView7[this.GiSetCol, this.GiSetRow].Value = text2;
							}
							else
							{
								this.dataGridView8[this.GiSetCol, this.GiSetRow].Value = text2;
							}
							this.Time2RestartPro();
						}
					}
					else
					{
						this.GbTxmodEn = false;
						this.GbRxmodEn = false;
						this.SetCommuFailPro();
						if (this.ComFail)
						{
							MessageBox.Show("DisplayText通信失败" + this.CommuItem + this.CommuCt, Class1.RadioName);
						}
					}
					break;
				}
				case 3:
				{
					string text2 = text.Substring(0, 8);
					if (text2 == this.ConAckCom)
					{
						this.CommuCt += 1;
						if ((int)this.CommuCt >= this.ConTalTm)
						{
							AdjWin.aTimer1.Enabled = false;
							this.GbAtLineMod = false;
						}
						else
						{
							this.IicAddress += this.ConOneTmWriteCt;
						}
					}
					else
					{
						this.GbTxmodEn = false;
						this.GbRxmodEn = false;
						this.SetCommuFailPro();
						if (this.ComFail)
						{
							MessageBox.Show("DisplayText通信失败" + this.CommuItem + this.CommuCt, Class1.RadioName);
						}
					}
					break;
				}
				case 4:
				{
					string text2 = text.Substring(0, 8);
					if (this.ConItemNum == 9)
					{
						AdjWin.aTimer1.Enabled = false;
						if (text.Length >= 12)
						{
							text2 = text.Substring(8, 2) + text.Substring(10, 2);
							text2 = text2.Substring(0, 4);
							int num = Convert.ToInt32(text2, 16);
							num >>= 4;
							this.numericUpDown17.Value = num;
							AdjWin.aTimer1.Enabled = false;
							this.GbAtLineMod = false;
							this.dataGridView1.Focus();
							this.GbAdjEn = false;
						}
					}
					else
					{
						this.GbTxmodEn = false;
						this.GbRxmodEn = false;
						this.SetCommuFailPro();
						if (this.ComFail)
						{
							MessageBox.Show("DisplayText通信失败" + this.CommuItem + this.CommuCt, Class1.RadioName);
						}
					}
					break;
				}
				}
			}
			catch
			{
				this.SetCommuFailPro();
				if (this.ComFail)
				{
					MessageBox.Show("DisplayText 异常" + this.CommuItem + this.CommuCt, Class1.RadioName);
				}
			}
		}

		// Token: 0x06000497 RID: 1175 RVA: 0x00082FF8 File Offset: 0x000811F8
		private void SendAdjDatComPro(DataGridView dataGridVi, byte TableData)
		{
			byte ackByteCt = 1;
			byte sendByteCt = 1;
			string text = this.ConFreCom;
			string text2 = "00";
			int num = 1;
			int rowIndex = dataGridVi.SelectedCells[0].RowIndex;
			int num2 = dataGridVi.SelectedCells[0].ColumnIndex;
			if (TableData == 1)
			{
				num2 = this.GiBegCol;
			}
			switch (this.ConItemNum)
			{
			case 0:
				if (1 == TableData)
				{
					if (num2 == 0)
					{
						num2 = 1;
					}
					text2 = this.dataGridView1[num2, rowIndex].Value.ToString();
				}
				else
				{
					text2 = this.numericUpDown2.Value.ToString();
					text2 = Class1.StrHexAutoAdd0Pro((long)Convert.ToInt32(text2, 10), 2);
				}
				text = this.ConPowerCom + text2;
				sendByteCt = 5;
				ackByteCt = 4;
				break;
			case 1:
				if (1 == TableData)
				{
					if (num2 == 0)
					{
						num2 = 1;
					}
					text2 = this.dataGridView2[num2, rowIndex].Value.ToString();
				}
				else
				{
					text2 = this.numericUpDown3.Value.ToString();
					text2 = Class1.StrHexAutoAdd0Pro((long)Convert.ToInt32(text2, 10), 4);
				}
				text = this.ConTuneCom + text2;
				sendByteCt = 6;
				ackByteCt = 4;
				break;
			case 2:
				if (1 == TableData)
				{
					if (num2 == 0)
					{
						num2 = 1;
					}
					text2 = this.dataGridView3[num2, rowIndex].Value.ToString();
				}
				else
				{
					text2 = this.numericUpDown4.Value.ToString();
					text2 = Class1.StrHexAutoAdd0Pro((long)Convert.ToInt32(text2, 10), 2);
				}
				text = this.ConModDataCom + text2;
				sendByteCt = 5;
				ackByteCt = 4;
				break;
			case 3:
				if (1 == TableData)
				{
					if (this.CommuCt == 1)
					{
						if (this.GiBegCol <= 5)
						{
							text = this.ConCtcFrelistCom;
						}
						else if (this.GiBegCol == 6)
						{
							text = this.ConDcsFrelistCom;
						}
						if (this.GiBegCol >= 1 && this.GiBegCol <= 6)
						{
							text2 = this.SubFreTabStr[this.GiBegCol - 1];
						}
						text += text2;
						sendByteCt = 6;
					}
					else if (this.CommuCt == 2)
					{
						text2 = this.dataGridView4[num2, rowIndex].Value.ToString();
						if (num2 == 6)
						{
							text = this.ConDcsSubCom + text2;
						}
						else
						{
							text = this.ConCtcSubCom + text2;
						}
						sendByteCt = 5;
					}
					else
					{
						text2 = this.dataGridView4[7, rowIndex].Value.ToString();
						text = this.ConMevDevCom + text2;
						sendByteCt = 5;
					}
				}
				else
				{
					text2 = this.numericUpDown5.Value.ToString();
					text2 = Class1.StrHexAutoAdd0Pro((long)Convert.ToInt32(text2, 10), 2);
					sendByteCt = 5;
					if (num2 == 6)
					{
						text = this.ConDcsSubCom;
					}
					else if (num2 == 7)
					{
						text = this.ConMevDevCom;
					}
					else
					{
						text = this.ConCtcSubCom;
					}
					text += text2;
				}
				ackByteCt = 4;
				break;
			case 4:
				if (1 == TableData)
				{
					if (num2 == 0)
					{
					}
					if (this.CommuCt == 1)
					{
						if (this.Gb1750PttEn)
						{
							text2 = this.dataGridView5[2, rowIndex].Value.ToString();
							text = this.Con1750DevCom + text2;
						}
						else
						{
							text2 = this.dataGridView5[1, rowIndex].Value.ToString();
							text = this.ConDtmfDevCom + text2;
						}
					}
					else
					{
						text2 = this.numericUpDown1.Value.ToString();
						text2 = Class1.StrHexAutoAdd0Pro((long)Convert.ToInt32(text2, 10), 2);
						text = this.ConDtmflistCom + text2;
					}
				}
				else
				{
					text2 = this.numericUpDown6.Value.ToString();
					text2 = Class1.StrHexAutoAdd0Pro((long)Convert.ToInt32(text2, 10), 2);
					if (this.Gb1750PttEn)
					{
						text = this.Con1750DevCom + text2;
					}
					else
					{
						text = this.ConDtmfDevCom + text2;
					}
				}
				sendByteCt = 5;
				ackByteCt = 4;
				break;
			case 5:
				if (1 == TableData)
				{
					text2 = this.dataGridView6[num2, rowIndex].Value.ToString();
					if (num2 <= 2)
					{
						if (num2 == 1)
						{
							num = 公共控件操作.LookCombo_XAddProAll(Class1.Disc_MicTab, text2);
						}
						else if (num2 == 2)
						{
							num = 公共控件操作.LookCombo_XAddProAll(Class1.Audio_ModTab, text2);
						}
						text2 = Class1.DataToHexStr((long)num);
						sendByteCt = 5;
					}
					else
					{
						sendByteCt = 6;
					}
				}
				else if (num2 == 1)
				{
					text2 = this.comboBox4.SelectedIndex.ToString();
					text2 = Class1.StrHexAutoAdd0Pro((long)Convert.ToInt32(text2, 10), 2);
					sendByteCt = 5;
				}
				else if (num2 == 2)
				{
					text2 = this.comboBox6.SelectedIndex.ToString();
					text2 = Class1.StrHexAutoAdd0Pro((long)Convert.ToInt32(text2, 10), 2);
					sendByteCt = 5;
				}
				else
				{
					text2 = this.numericUpDown7.Value.ToString();
					text2 = Class1.StrHexAutoAdd0Pro((long)Convert.ToInt32(text2, 10), 4);
					sendByteCt = 6;
				}
				if (num2 == 1)
				{
					text = this.ConDiscGainCom;
				}
				else if (num2 == 2)
				{
					text = this.ConAudioGainCom;
				}
				else if (num2 == 3)
				{
					text = this.ConDiscDataCom;
				}
				else if (num2 == 4)
				{
					text = this.ConMAudioataCom;
				}
				text += text2;
				ackByteCt = 4;
				this.GiBegCol++;
				break;
			case 6:
				if (1 == TableData)
				{
					if (num2 == 0)
					{
						num2 = 1;
					}
					if (num2 == 1 || num2 == 2)
					{
						text2 = "00";
					}
					else
					{
						text2 = "02";
					}
				}
				text = this.ConSetW_NCom + text2;
				sendByteCt = 5;
				ackByteCt = 4;
				break;
			case 7:
				if (1 == TableData)
				{
					if (num2 == 0)
					{
						num2 = 1;
					}
					text2 = this.dataGridView2[num2, rowIndex].Value.ToString();
				}
				else
				{
					text2 = this.numericUpDown3.Value.ToString();
					text2 = Class1.StrHexAutoAdd0Pro((long)Convert.ToInt32(text2, 10), 4);
				}
				text = this.ConTuneCom + text2;
				sendByteCt = 6;
				ackByteCt = 4;
				break;
			case 8:
				if (1 == TableData)
				{
					text2 = this.dataGridView9[1, 0].Value.ToString();
				}
				else
				{
					text2 = this.numericUpDown10.Value.ToString();
					text2 = Class1.StrHexAutoAdd0Pro((long)Convert.ToInt32(text2, 10), 2);
				}
				text = this.ConFreCom + text2;
				sendByteCt = 5;
				ackByteCt = 4;
				break;
			}
			text = Class1.Chga_z_ToA_Z(text);
			this.SendComDatPro(text, sendByteCt, ackByteCt);
		}

		// Token: 0x06000498 RID: 1176 RVA: 0x00083794 File Offset: 0x00081994
		private void SendTXComPro(string TXOnOFFStr)
		{
			byte ackByteCt = 1;
			byte sendByteCt = 1;
			string tempStr = this.ConFreCom;
			switch (this.ConItemNum)
			{
			case 0:
			case 2:
			case 3:
			case 4:
				tempStr = this.ConTxCom + TXOnOFFStr;
				sendByteCt = 5;
				ackByteCt = 4;
				break;
			case 1:
			case 5:
			case 6:
			case 7:
				tempStr = this.ConRxCom + TXOnOFFStr;
				sendByteCt = 5;
				ackByteCt = 4;
				break;
			case 8:
				tempStr = this.ConTxCom + TXOnOFFStr;
				sendByteCt = 5;
				ackByteCt = 4;
				break;
			}
			this.SendComDatPro(tempStr, sendByteCt, ackByteCt);
		}

		// Token: 0x06000499 RID: 1177 RVA: 0x00083828 File Offset: 0x00081A28
		private void serialPort1_DataReceived(object sender, SerialDataReceivedEventArgs e)
		{
			byte[] array = new byte[4098];
			AdjWin.aTimer1.Interval = 5000.0;
			this.RxCT = this.serialPort1.Read(this.RxBuffer, 0, this.serialPort1.ReceivedBytesThreshold);
			if (this.RxCT < this.serialPort1.ReceivedBytesThreshold)
			{
				int num;
				do
				{
					AdjWin.aTimer1.Interval = 3000.0;
					num = this.serialPort1.Read(array, 0, this.serialPort1.ReceivedBytesThreshold);
					Thread.Sleep(15);
					if (num < 0)
					{
						break;
					}
					this.TimeRestartPro();
					AdjWin.aTimer1.Interval = 3000.0;
					for (int i = 0; i < num; i++)
					{
						this.RxBuffer[this.RxCT + i] = array[i];
					}
					this.RxCT += num;
				}
				while (this.RxCT < this.serialPort1.ReceivedBytesThreshold);
				num++;
			}
			this.GbAtLineMod = true;
			base.Invoke(new EventHandler(this.DisplayText));
			if (this.ComFail)
			{
				this.serialPort1.Close();
			}
			else if (!this.GbAtLineMod)
			{
				this.GbItemAjdEn = false;
				this.serialPort1.Close();
			}
			else
			{
				this.GbAtLineMod = false;
				switch (this.CommuItem)
				{
				case 0:
					this.SendReadDatAddComPro();
					break;
				case 1:
					this.SendWriteDatAddComPro();
					break;
				case 2:
					if (this.CommuCt == 1)
					{
						switch (this.ConItemNum)
						{
						case 0:
							this.SendAdjDatComPro(this.dataGridView1, 1);
							break;
						case 1:
							this.SendAdjDatComPro(this.dataGridView2, 1);
							break;
						case 2:
							this.SendAdjDatComPro(this.dataGridView3, 1);
							break;
						case 3:
							this.SendAdjDatComPro(this.dataGridView4, 1);
							break;
						case 4:
							this.SendAdjDatComPro(this.dataGridView5, 1);
							break;
						case 5:
							this.SendAdjDatComPro(this.dataGridView6, 1);
							break;
						case 6:
							this.SendAdjDatComPro(this.dataGridView7, 1);
							break;
						case 7:
							this.SendTXComPro("00");
							break;
						case 8:
							this.SendAdjDatComPro(this.dataGridView9, 1);
							break;
						}
					}
					else if ((int)this.CommuCt == this.ConTalTm - 1)
					{
						this.SendTXComPro("00");
					}
					else if ((int)this.CommuCt < this.ConTalTm - 1)
					{
						switch (this.ConItemNum)
						{
						case 2:
							this.SendAdjDatComPro(this.dataGridView3, 1);
							break;
						case 3:
							this.SendAdjDatComPro(this.dataGridView4, 1);
							break;
						case 4:
							this.SendAdjDatComPro(this.dataGridView5, 1);
							break;
						case 5:
							this.SendAdjDatComPro(this.dataGridView6, 1);
							break;
						case 6:
							this.SendAdjDatComPro(this.dataGridView7, 1);
							break;
						case 7:
							this.SendAdjDatComPro(this.dataGridView8, 1);
							break;
						}
					}
					break;
				case 3:
					this.SendAddDataStrPo();
					break;
				}
			}
		}

		// Token: 0x0600049A RID: 1178 RVA: 0x00083BBC File Offset: 0x00081DBC
		private void 写频ToolStripMenuItem_Click(object sender, EventArgs e)
		{
			try
			{
				this.numericUpDown2.Visible = false;
				this.numericUpDown3.Visible = false;
				byte b = this.OpenWkorkComPro();
				if (b != 0)
				{
					this.CommuItem = 1;
					this.CommuCt = 0;
					this.GbWRCurreDataEn = false;
					this.GiCurrDataBuf = "";
					this.IicAddress = this.ConTetBegAdd;
					this.listBox1.Items.Clear();
					this.listBox1.Items.Add("/**********************写测试模式*************************/");
					this.CommuCt = 0;
					this.IicAddress = this.ConTetBegAdd;
					this.SendWriteDatAddComPro();
				}
			}
			catch
			{
				MessageBox.Show("button1_Click事件异常", Class1.RadioName);
			}
		}

		// Token: 0x0600049B RID: 1179 RVA: 0x00083C98 File Offset: 0x00081E98
		public void GetCombo_Pro(DataGridView dataGridViewAll, ComboBox comboBox_x, string[] ArrTemp)
		{
			this.ContrlVisibleDisPro();
			this.GbFirstchg = true;
			Rectangle cellDisplayRectangle = dataGridViewAll.GetCellDisplayRectangle(dataGridViewAll.CurrentCell.ColumnIndex, dataGridViewAll.CurrentCell.RowIndex, false);
			comboBox_x.Left = cellDisplayRectangle.Left + 4;
			comboBox_x.Top = cellDisplayRectangle.Top + 4;
			comboBox_x.Width = cellDisplayRectangle.Width - 2;
			comboBox_x.Height = cellDisplayRectangle.Height;
			comboBox_x.Visible = true;
			comboBox_x.Focus();
			string currCellText = this.GetCurrCellText(dataGridViewAll);
			comboBox_x.SelectedIndex = 公共控件操作.LookCombo_XAddPro(comboBox_x, ArrTemp, currCellText);
			comboBox_x.Text = currCellText;
			this.GbFirstchg = false;
		}

		// Token: 0x0600049C RID: 1180 RVA: 0x00083D48 File Offset: 0x00081F48
		private void dataGridView3_CellClick(object sender, DataGridViewCellEventArgs e)
		{
			int columnIndex = this.dataGridView3.CurrentCell.ColumnIndex;
			this.numericUpDown4.Enabled = true;
			this.numericUpDown4.Maximum = 255m;
			this.LoadContrRetProAll(this.dataGridView3, this.textBox6, this.numericUpDown4, '\r', false, columnIndex);
		}

		// Token: 0x0600049D RID: 1181 RVA: 0x00083DA7 File Offset: 0x00081FA7
		private void TextBoxResPro(TextBox Textbo, int length, string name)
		{
			Textbo.Text = name;
			Textbo.MaxLength = length;
			Textbo.TextAlign = HorizontalAlignment.Center;
			Textbo.Visible = true;
		}

		// Token: 0x0600049E RID: 1182 RVA: 0x00083DCC File Offset: 0x00081FCC
		private string GetCurrCellText(DataGridView DataGridViewAll)
		{
			string result = "";
			try
			{
				int rowIndex = DataGridViewAll.SelectedCells[0].RowIndex;
				int columnIndex = DataGridViewAll.SelectedCells[0].ColumnIndex;
				result = DataGridViewAll[columnIndex, rowIndex].Value.ToString();
			}
			catch
			{
				result = "";
			}
			return result;
		}

		// Token: 0x0600049F RID: 1183 RVA: 0x00083E3C File Offset: 0x0008203C
		private void FreEditPro(DataGridView DataGridViewAll, TextBox textBoxAll, char KeyDat, bool TempBit)
		{
			Rectangle cellDisplayRectangle = DataGridViewAll.GetCellDisplayRectangle(DataGridViewAll.CurrentCell.ColumnIndex, DataGridViewAll.CurrentCell.RowIndex, false);
			textBoxAll.Left = cellDisplayRectangle.Left + 3;
			textBoxAll.Top = cellDisplayRectangle.Top + 4;
			textBoxAll.Width = cellDisplayRectangle.Width;
			textBoxAll.Height = cellDisplayRectangle.Height;
			textBoxAll.TextAlign = HorizontalAlignment.Center;
			textBoxAll.Visible = true;
			textBoxAll.Focus();
			string name;
			if (TempBit)
			{
				if (KeyDat >= '0' && KeyDat <= '9')
				{
					name = KeyDat.ToString();
				}
				else
				{
					name = this.GetCurrCellText(DataGridViewAll);
					textBoxAll.SelectionLength = textBoxAll.Text.Length;
				}
			}
			else
			{
				name = this.GetCurrCellText(DataGridViewAll);
				textBoxAll.SelectionLength = textBoxAll.Text.Length;
			}
			this.TextBoxResPro(textBoxAll, 9, name);
			if (textBoxAll.Text.Length == 1)
			{
				textBoxAll.SelectionStart = textBoxAll.Text.Length;
			}
		}

		// Token: 0x060004A0 RID: 1184 RVA: 0x00083F50 File Offset: 0x00082150
		private void TextBoxResPro(NumericUpDown numericUpDo, int length, string name)
		{
			try
			{
				int value = (int)Convert.ToInt16(name, 16);
				numericUpDo.Value = value;
				numericUpDo.TextAlign = HorizontalAlignment.Center;
				numericUpDo.Visible = true;
			}
			catch
			{
			}
		}

		// Token: 0x060004A1 RID: 1185 RVA: 0x00083FA0 File Offset: 0x000821A0
		private void FreEditPro1(DataGridView dataGridVi, NumericUpDown numericUpDow, char KeyDat, bool TempBit)
		{
			this.GbFirstchg = true;
			Rectangle cellDisplayRectangle = dataGridVi.GetCellDisplayRectangle(dataGridVi.CurrentCell.ColumnIndex, dataGridVi.CurrentCell.RowIndex, false);
			numericUpDow.Left = cellDisplayRectangle.Left + 3;
			numericUpDow.Top = cellDisplayRectangle.Top + 3;
			numericUpDow.Width = cellDisplayRectangle.Width;
			numericUpDow.Height = cellDisplayRectangle.Height;
			numericUpDow.TextAlign = HorizontalAlignment.Center;
			numericUpDow.Visible = true;
			numericUpDow.Focus();
			string name;
			if (TempBit)
			{
				if (KeyDat >= '0' && KeyDat <= '9')
				{
					name = KeyDat.ToString();
				}
				else
				{
					name = this.GetCurrCellText(dataGridVi);
				}
			}
			else
			{
				name = this.GetCurrCellText(dataGridVi);
			}
			this.TextBoxResPro(numericUpDow, 9, name);
			this.GbFirstchg = false;
		}

		// Token: 0x060004A2 RID: 1186 RVA: 0x00084078 File Offset: 0x00082278
		private void LoadContrRetPro(DataGridView dataGridViewAll, TextBox TextBoxAll, NumericUpDown numericUpDow, char KeyData, bool TempBit)
		{
			int index = dataGridViewAll.CurrentRow.Index;
			this.ContrlVisibleDisPro();
			if (dataGridViewAll.CurrentCell.ColumnIndex == 0)
			{
				this.FreEditPro(dataGridViewAll, TextBoxAll, KeyData, TempBit);
			}
			else
			{
				this.FreEditPro1(dataGridViewAll, numericUpDow, KeyData, TempBit);
			}
		}

		// Token: 0x060004A3 RID: 1187 RVA: 0x000840CA File Offset: 0x000822CA
		private void LoadContrRetProAll(DataGridView dataGridViewAll, TextBox TextBoxAll, NumericUpDown numericUpDow, char KeyData, bool TempBit, int Col)
		{
			this.LoadContrRetPro(dataGridViewAll, TextBoxAll, numericUpDow, KeyData, TempBit);
		}

		// Token: 0x060004A4 RID: 1188 RVA: 0x000840DB File Offset: 0x000822DB
		private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
		{
			this.LoadContrRetPro(this.dataGridView1, this.textBox1, this.numericUpDown2, '\r', false);
		}

		// Token: 0x060004A5 RID: 1189 RVA: 0x000840FA File Offset: 0x000822FA
		private void dataGridView2_CellClick(object sender, DataGridViewCellEventArgs e)
		{
			this.LoadContrRetPro(this.dataGridView2, this.textBox4, this.numericUpDown3, '\r', false);
		}

		// Token: 0x060004A6 RID: 1190 RVA: 0x0008411C File Offset: 0x0008231C
		private void dataGridView4_CellClick(object sender, DataGridViewCellEventArgs e)
		{
			this.numericUpDown5.Enabled = true;
			if (this.dataGridView4.CurrentCell.ColumnIndex <= 6)
			{
				this.numericUpDown5.Maximum = 255m;
			}
			else
			{
				this.numericUpDown5.Maximum = 255m;
			}
			this.LoadContrRetPro(this.dataGridView4, this.textBox7, this.numericUpDown5, '\r', false);
		}

		// Token: 0x060004A7 RID: 1191 RVA: 0x00084198 File Offset: 0x00082398
		private void dataGridView5_CellClick(object sender, DataGridViewCellEventArgs e)
		{
			this.numericUpDown6.Enabled = true;
			this.LoadContrRetPro(this.dataGridView5, this.textBox8, this.numericUpDown6, '\r', false);
		}

		// Token: 0x060004A8 RID: 1192 RVA: 0x000841C4 File Offset: 0x000823C4
		private void dataGridView6_CellClick(object sender, DataGridViewCellEventArgs e)
		{
			int columnIndex = this.dataGridView6.CurrentCell.ColumnIndex;
			if (columnIndex == 1)
			{
				this.GetCombo_Pro(this.dataGridView6, this.comboBox4, Class1.Disc_MicTab);
			}
			else if (columnIndex == 2)
			{
				this.GetCombo_Pro(this.dataGridView6, this.comboBox6, Class1.Audio_ModTab);
			}
			else
			{
				this.LoadContrRetPro(this.dataGridView6, this.textBox9, this.numericUpDown7, '\r', false);
			}
		}

		// Token: 0x060004A9 RID: 1193 RVA: 0x0008424D File Offset: 0x0008244D
		private void dataGridView7_CellClick(object sender, DataGridViewCellEventArgs e)
		{
			this.LoadContrRetPro(this.dataGridView7, this.textBox10, this.numericUpDown8, '\r', false);
		}

		// Token: 0x060004AA RID: 1194 RVA: 0x0008426C File Offset: 0x0008246C
		private void dataGridView8_CellClick(object sender, DataGridViewCellEventArgs e)
		{
			this.LoadContrRetPro(this.dataGridView8, this.textBox11, this.numericUpDown9, '\r', false);
		}

		// Token: 0x060004AB RID: 1195 RVA: 0x0008428B File Offset: 0x0008248B
		private void dataGridView9_CellClick(object sender, DataGridViewCellEventArgs e)
		{
			this.LoadContrRetPro(this.dataGridView9, this.textBox5, this.numericUpDown10, '\r', false);
		}

		// Token: 0x060004AC RID: 1196 RVA: 0x000842AC File Offset: 0x000824AC
		private void SendFreComPro(DataGridView dataGridViewAll)
		{
			string text;
			try
			{
				int rowIndex = dataGridViewAll.SelectedCells[0].RowIndex;
				text = dataGridViewAll[0, rowIndex].Value.ToString();
			}
			catch
			{
				text = dataGridViewAll[0, 0].Value.ToString();
			}
			text = Class2.ChgRxFreToDataPro(text);
			text = this.ConSetFredCom + text;
			this.SendComDatPro(text, 8, 4);
		}

		// Token: 0x060004AD RID: 1197 RVA: 0x0008432C File Offset: 0x0008252C
		private void ButterAll_Press(DataGridView dataGridViewAll, int TXmodEn, byte AdjTab)
		{
			try
			{
				this.ContrlVisibleDisPro();
				bool gbRxmodEn = this.GbRxmodEn;
				bool gbTxmodEn = this.GbTxmodEn;
				if (gbRxmodEn && TXmodEn == 1)
				{
					MessageBox.Show("当前处于接收中", Class1.RadioName);
				}
				else if (gbTxmodEn && TXmodEn == 0)
				{
					MessageBox.Show("当前处于发射中", Class1.RadioName);
				}
				else
				{
					byte b = this.OpenWkorkComPro();
					if (b != 0)
					{
						dataGridViewAll.Focus();
						this.listBox1.Items.Clear();
						int columnIndex = dataGridViewAll.SelectedCells[0].ColumnIndex;
						this.CommuItem = 2;
						this.ConItemNum = AdjTab;
						this.GbRxmodEn = false;
						this.GbTxmodEn = false;
						if (this.ConItemNum == 2 || this.ConItemNum == 5)
						{
							if (columnIndex == 0)
							{
								this.GiBegCol = 1;
							}
							else
							{
								this.GiBegCol = columnIndex;
							}
						}
						else if (this.ConItemNum == 3)
						{
							if (columnIndex >= 7 || columnIndex == 0)
							{
								this.GiBegCol = 1;
							}
							else
							{
								this.GiBegCol = columnIndex;
							}
						}
						else if (columnIndex == 0)
						{
							this.GiBegCol = 1;
						}
						else
						{
							this.GiBegCol = columnIndex;
						}
						switch (this.ConItemNum)
						{
						case 0:
							this.ConTalTm = 3;
							break;
						case 1:
							this.ConTalTm = 3;
							break;
						case 2:
							this.ConTalTm = 7;
							break;
						case 3:
							this.ConTalTm = 4;
							break;
						case 4:
							if (this.Gb1750PttEn)
							{
								this.ConTalTm = 3;
							}
							else
							{
								this.ConTalTm = 4;
							}
							break;
						case 5:
							this.ConTalTm = 6;
							break;
						case 6:
							this.ConTalTm = 3;
							break;
						case 7:
							this.ConTalTm = 2;
							break;
						case 8:
							this.ConTalTm = 3;
							break;
						}
						if (TXmodEn == 1)
						{
							this.GbTxmodEn = true;
							this.GbRxmodEn = false;
						}
						else
						{
							this.GbTxmodEn = false;
							this.GbRxmodEn = true;
						}
						this.listBox1.Items.Add("/**********************模式切换*************************/");
						this.CommuCt = 0;
						this.SendFreComPro(dataGridViewAll);
					}
				}
			}
			catch
			{
				MessageBox.Show("button1_Click事件异常", Class1.RadioName);
			}
		}

		// Token: 0x060004AE RID: 1198 RVA: 0x000845D4 File Offset: 0x000827D4
		private void button26_Click(object sender, EventArgs e)
		{
			this.ButterAll_Press(this.dataGridView9, 1, 8);
		}

		// Token: 0x060004AF RID: 1199 RVA: 0x000845E8 File Offset: 0x000827E8
		private void ButterAll_PressOff(int TXmodEn, byte AdjTab)
		{
			try
			{
				bool gbRxmodEn = this.GbRxmodEn;
				bool gbTxmodEn = this.GbTxmodEn;
				this.ContrlVisibleDisPro();
				if (gbRxmodEn && TXmodEn == 1)
				{
					MessageBox.Show("当前处于接收中", Class1.RadioName);
				}
				else if (gbTxmodEn && TXmodEn == 0)
				{
					MessageBox.Show("当前处于发射中", Class1.RadioName);
				}
				else
				{
					byte b = this.OpenWkorkComPro();
					if (b != 0)
					{
						this.ConTalTm = 1;
						this.CommuItem = 2;
						this.ConItemNum = AdjTab;
						this.GbRxmodEn = false;
						this.GbTxmodEn = false;
						this.listBox1.Items.Add("/**********************结束模式切换*************************/");
						this.CommuCt = 0;
						this.SendTXComPro("FF");
					}
				}
			}
			catch
			{
				MessageBox.Show("button1_Click事件异常", Class1.RadioName);
			}
		}

		// Token: 0x060004B0 RID: 1200 RVA: 0x000846E8 File Offset: 0x000828E8
		private void button25_Click(object sender, EventArgs e)
		{
			this.ButterAll_PressOff(1, 8);
		}

		// Token: 0x060004B1 RID: 1201 RVA: 0x000846F4 File Offset: 0x000828F4
		private string Get_Write_Str()
		{
			int num = this.GiCurrDataBuf.Length - (int)(this.CommuCt * 32 * 2);
			num >>= 1;
			if (num >= this.ConOneTmWriteCt)
			{
				num = this.ConOneTmWriteCt;
			}
			num <<= 1;
			return this.GiCurrDataBuf.Substring((int)this.CommuCt * this.ConOneTmWriteCt * 2, num);
		}

		// Token: 0x060004B2 RID: 1202 RVA: 0x00084760 File Offset: 0x00082960
		private void SendAddDataStrPo()
		{
			byte b;
			if ((int)this.CommuCt == this.ConTalTm - 1)
			{
				b = (byte)(this.GiCurrDataBuf.Length - (int)(this.CommuCt * 32 * 2));
				b = (byte)(b >> 1);
			}
			else
			{
				b = 32;
			}
			string text = this.Get_Write_Str();
			string str = Class1.StrHexAutoAdd0Pro((long)(b + 2), 2) + Class1.StrHexAutoAdd0Pro((long)this.IicAddress, 4);
			text = this.ConTxWriteCom + str + text;
			byte sendByteCt = (byte)(b + 6);
			text = Class1.Chga_z_ToA_Z(text);
			this.SendComDatPro(text, sendByteCt, 4);
		}

		// Token: 0x060004B3 RID: 1203 RVA: 0x000847FC File Offset: 0x000829FC
		private void ButterAll_WriteCurData(byte AdjTab)
		{
			try
			{
				this.ContrlVisibleDisPro();
				if (this.GbTxmodEn)
				{
					MessageBox.Show("当前处于发射中", Class1.RadioName);
				}
				else if (this.GbRxmodEn)
				{
					MessageBox.Show("当前处于接收中", Class1.RadioName);
				}
				byte b = this.OpenWkorkComPro();
				if (b != 0)
				{
					this.IicAddress = this.ConTestTableAdd_CHG[(int)AdjTab];
					this.CommuItem = 3;
					this.ConItemNum = AdjTab;
					switch (AdjTab)
					{
					case 0:
						this.GiCurrDataBuf = this.GetDataFromGridViewX(4, this.ConGrid1, this.dataGridView1, 640, 1);
						break;
					case 2:
						this.GiCurrDataBuf = this.GetDataFromGridViewX(2, this.ConGrid3, this.dataGridView3, 48, 1);
						break;
					case 3:
						this.GiCurrDataBuf = this.GetDataFromGridViewX(7, this.ConGrid4, this.dataGridView4, 272, 1);
						break;
					case 6:
						this.GiCurrDataBuf = this.GetDataFromGridViewX(5, this.ConGrid7, this.dataGridView7, 192, 1);
						break;
					case 7:
						this.GiCurrDataBuf = this.GetDataFromGridViewX(3, this.ConGrid8, this.dataGridView8, 8, 1);
						break;
					case 8:
						this.GiCurrDataBuf = this.GetDataFromGridViewX(2, this.ConGrid9, this.dataGridView9, 1, 1);
						break;
					}
					this.ConTalTm = this.GiCurrDataBuf.Length / 2 / this.ConOneTmWriteCt;
					if (this.GiCurrDataBuf.Length / 2 % this.ConOneTmWriteCt != 0)
					{
						this.ConTalTm++;
					}
					this.GbTxmodEn = false;
					this.GbRxmodEn = false;
					this.listBox1.Items.Add("/**********************保存当前频段*************************/");
					this.CommuCt = 0;
					this.SendAddDataStrPo();
				}
			}
			catch
			{
				MessageBox.Show("button1_Click事件异常", Class1.RadioName);
			}
		}

		// Token: 0x060004B4 RID: 1204 RVA: 0x00084A44 File Offset: 0x00082C44
		private string GetDataFromGridViewX(int TalCol, int TalRow, DataGridView DataGridViewName, int lenght, int OneTableleg)
		{
			string text = "";
			string text2 = "";
			for (int i = 0; i < TalRow; i++)
			{
				for (int j = 0; j < TalCol - 1; j++)
				{
					try
					{
						text = DataGridViewName.Rows[i].Cells[j + 1].Value.ToString();
					}
					catch
					{
						if (OneTableleg == 1)
						{
							text = "01";
						}
						else if (OneTableleg == 2)
						{
							text = "0001";
						}
					}
					if (OneTableleg == 1)
					{
						text = Class1.StrAutoAdd0Pro(text, 2);
					}
					else if (OneTableleg == 2)
					{
						text = Class1.StrAutoAdd0Pro(text, 4);
					}
					text2 += text;
				}
			}
			text2 = Class1.StrAutoAddEnd0ProAll(text2, lenght * 2);
			return text2;
		}

		// Token: 0x060004B5 RID: 1205 RVA: 0x00084B4C File Offset: 0x00082D4C
		private string GetDataFromGridViewXAdd(int TalCol, int TalCol1, int TalRow, int lenght)
		{
			string text = "";
			string text2 = "";
			int num = 2;
			for (int i = 0; i < TalRow; i++)
			{
				for (int j = 0; j < TalCol - 1; j++)
				{
					if (j < TalCol1 - 1)
					{
						num = 2;
					}
					else
					{
						num = 1;
					}
					try
					{
						text = this.dataGridView4.Rows[i].Cells[j + 1].Value.ToString();
					}
					catch
					{
						if (num == 1)
						{
							text = "01";
						}
						else if (num == 2)
						{
							text = "0001";
						}
					}
					if (num == 1)
					{
						text = Class1.StrAutoAdd0Pro(text, 2);
					}
					else if (num == 2)
					{
						text = Class1.StrAutoAdd0Pro(text, 4);
					}
					text2 += text;
				}
				for (int j = 0; j < TalCol1 - 1; j++)
				{
					try
					{
						text = this.dataGridView5.Rows[i].Cells[j + 1].Value.ToString();
					}
					catch
					{
						text = "01";
					}
					text = Class1.StrAutoAdd0Pro(text, 2);
					text2 += text;
				}
				text2 += "00";
			}
			text2 = Class1.StrAutoAddEnd0ProAll(text2, lenght * 2);
			return text2;
		}

		// Token: 0x060004B6 RID: 1206 RVA: 0x00084CF0 File Offset: 0x00082EF0
		private string GetDataFromGridViewX1(int TalCol, int TalRow, DataGridView DataGridViewName, int lenght, int OneTableleg)
		{
			string text = "";
			string text2 = "";
			for (int i = 0; i < TalRow; i++)
			{
				for (int j = 0; j < TalCol - 1; j++)
				{
					if (j <= 1)
					{
						OneTableleg = 1;
					}
					else
					{
						OneTableleg = 2;
					}
					try
					{
						text = DataGridViewName.Rows[i].Cells[j + 1].Value.ToString();
					}
					catch
					{
						if (OneTableleg == 1)
						{
							text = "01";
						}
						else if (OneTableleg == 2)
						{
							text = "0001";
						}
					}
					if (OneTableleg == 1)
					{
						text = Class1.StrAutoAdd0Pro(text, 2);
					}
					else if (OneTableleg == 2)
					{
						text = Class1.StrAutoAdd0Pro(text, 4);
					}
					text2 += text;
				}
			}
			text2 = Class1.StrAutoAddEnd0ProAll(text2, lenght * 2);
			return text2;
		}

		// Token: 0x060004B7 RID: 1207 RVA: 0x00084E0C File Offset: 0x0008300C
		private string GetDataFromGridView()
		{
			string str = "";
			string dataFromGridViewX = this.GetDataFromGridViewX(4, this.ConGrid1, this.dataGridView1, AdjWin.ConTableLength[4], 1);
			str += dataFromGridViewX;
			dataFromGridViewX = this.GetDataFromGridViewX(2, this.ConGrid3, this.dataGridView3, AdjWin.ConTableLength[5], 1);
			str += dataFromGridViewX;
			dataFromGridViewX = this.GetDataFromGridViewX(7, this.ConGrid3, this.dataGridView4, AdjWin.ConTableLength[6], 1);
			str += dataFromGridViewX;
			dataFromGridViewX = this.GetDataFromGridViewX(5, this.ConGrid3, this.dataGridView7, AdjWin.ConTableLength[0], 1);
			str += dataFromGridViewX;
			dataFromGridViewX = this.GetDataFromGridViewX(3, this.ConGrid8, this.dataGridView8, AdjWin.ConTableLength[1], 1);
			str += dataFromGridViewX;
			dataFromGridViewX = this.GetDataFromGridViewX(2, this.ConGrid9, this.dataGridView9, AdjWin.ConTableLength[8], 1);
			return str + dataFromGridViewX;
		}

		// Token: 0x060004B8 RID: 1208 RVA: 0x00084F04 File Offset: 0x00083104
		private void SavDefDataPro()
		{
			string text = Class1.ReadFileDataPro(this.GiFilePathName);
			string text2 = "";
			string text3 = "";
			this.WriteDataBuf = text.Split(new char[]
			{
				'\r'
			});
			for (int i = 0; i < this.ConTestWriteDataTm; i++)
			{
				text2 = this.WriteDataBuf[i + 3];
				string a = text2.Substring(0, 1);
				if (a == "\n" || a == "n")
				{
					text3 += text2.Substring(7, text2.Length - 7);
				}
				else
				{
					text3 += text2.Substring(6, text2.Length - 6);
				}
			}
			if (text3.Length > this.GiDefDataBuf.Length)
			{
				this.GiDefDataBuf += text3.Substring(this.GiDefDataBuf.Length, text3.Length - this.GiDefDataBuf.Length);
			}
			int num = Class1.ConOneRowDatCt * 2;
			for (int i = 0; i < this.ConTestWriteDataTm; i++)
			{
				text3 = this.WriteDataBuf[i + 3];
				string a = text2.Substring(0, 1);
				if (a == "\n" || a == "n")
				{
					text3 = text3.Substring(0, 7);
				}
				else
				{
					text3 = text3.Substring(0, 6);
				}
				text2 = this.GiDefDataBuf.Substring(i * num, num);
				this.WriteDataBuf[i + 3] = text3 + text2;
			}
			Class1.SaveFileDataPro(this.GiFilePathName, this.WriteDataBuf);
		}

		// Token: 0x060004B9 RID: 1209 RVA: 0x000850CC File Offset: 0x000832CC
		private void saveToolStripMenuItem_Click(object sender, EventArgs e)
		{
			SaveFileDialog saveFileDialog = new SaveFileDialog();
			saveFileDialog.RestoreDirectory = true;
			saveFileDialog.Filter = "（*.test）|*.test|（*.*）|*.*";
			saveFileDialog.FileName = "TestData";
			if (saveFileDialog.ShowDialog(this) == DialogResult.OK)
			{
				this.GiCurrDataBuf = this.GetDataFromGridView();
				this.GiDefDataBuf = this.GiCurrDataBuf + "FFFFFFFFFFFFFFFFFFFFFFFFFFFFFF";
				this.SavDefDataPro();
				string giFilePathName = this.GiFilePathName;
				string fileName = saveFileDialog.FileName;
				if (giFilePathName != fileName)
				{
					this.SaveDataFile(fileName);
				}
			}
		}

		// Token: 0x060004BA RID: 1210 RVA: 0x0008516C File Offset: 0x0008336C
		private void newToolStripMenuItem_Click(object sender, EventArgs e)
		{
			this.LoadFileDataDisPro();
		}

		// Token: 0x060004BB RID: 1211 RVA: 0x00085178 File Offset: 0x00083378
		private void openToolStripMenuItem_Click(object sender, EventArgs e)
		{
			this.openFileDialog1.CheckFileExists = true;
			this.openFileDialog1.CheckPathExists = true;
			this.openFileDialog1.Multiselect = true;
			this.openFileDialog1.ReadOnlyChecked = true;
			this.openFileDialog1.ShowHelp = true;
			this.openFileDialog1.Filter = "（*.Test）|*.Test|（*.*）|*.*";
			this.openFileDialog1.FileName = "TestData";
			this.openFileDialog1.ShowDialog();
		}

		// Token: 0x060004BC RID: 1212 RVA: 0x000851F8 File Offset: 0x000833F8
		private void SaveAllDataToTestFile1(string FileNameTemp)
		{
			string text = Class1.ReadFileDataPro(FileNameTemp);
			string[] array = text.Split(new char[]
			{
				'\r'
			});
			text = Class1.ReadFileDataPro(this.GiFilePathName);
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
			if (num >= num2)
			{
				for (int i = 0; i < num2; i++)
				{
					array2[i] = array[i];
				}
			}
			string fileName = Class1.MainFilePath + "TestModDef.icf";
			Class1.SaveFileDataPro(fileName, array2);
			this.LoadFileDataDisPro();
		}

		// Token: 0x060004BD RID: 1213 RVA: 0x000852F0 File Offset: 0x000834F0
		private void openFileDialog1_FileOk(object sender, CancelEventArgs e)
		{
			string fileName = this.openFileDialog1.FileName;
			string text = Class1.ReadFileDataPro(fileName);
			string text2 = "";
			this.WriteDataBuf = text.Split(new char[]
			{
				'\r'
			});
			for (int i = 0; i < this.ConTestWriteDataTm; i++)
			{
				string text3 = this.WriteDataBuf[i + 3];
				string a = text3.Substring(0, 1);
				if (a == "\n" || a == "n")
				{
					text2 += text3.Substring(7, text3.Length - 7);
				}
				else
				{
					text2 += text3.Substring(6, text3.Length - 6);
				}
			}
			this.GridViewUpdataPro(text2);
		}

		// Token: 0x060004BE RID: 1214 RVA: 0x000853D2 File Offset: 0x000835D2
		private void exitToolStripMenuItem_Click(object sender, EventArgs e)
		{
			base.Close();
		}

		// Token: 0x060004BF RID: 1215 RVA: 0x000853DC File Offset: 0x000835DC
		private void numericUpDownAll_Change(DataGridView dataGridViewAll, int TXmodEn, byte AdjTab)
		{
			try
			{
				if (!this.GbAdjEn)
				{
					bool gbRxmodEn = this.GbRxmodEn;
					bool gbTxmodEn = this.GbTxmodEn;
					if (!this.GbFirstchg)
					{
						if ((gbRxmodEn && TXmodEn == 1) || (gbTxmodEn && TXmodEn == 0))
						{
							MessageBox.Show("当前处于接收中", Class1.RadioName);
						}
						else if ((gbRxmodEn && TXmodEn == 0) || (gbTxmodEn && TXmodEn == 1))
						{
							byte b = this.OpenWkorkComPro();
							if (b != 0)
							{
								switch (AdjTab)
								{
								case 0:
									this.numericUpDown2.Enabled = false;
									break;
								case 1:
									this.numericUpDown3.Enabled = false;
									break;
								case 2:
									this.numericUpDown4.Enabled = false;
									break;
								case 3:
									this.numericUpDown5.Enabled = false;
									break;
								case 4:
									this.numericUpDown6.Enabled = false;
									break;
								case 8:
									this.numericUpDown10.Enabled = false;
									break;
								}
								this.ConTalTm = 1;
								this.CommuItem = 2;
								this.ConItemNum = AdjTab;
								this.listBox1.Items.Add("/**********************改数数值*************************/");
								this.CommuCt = 0;
								this.SendAdjDatComPro(dataGridViewAll, 0);
							}
						}
					}
				}
			}
			catch
			{
				MessageBox.Show("button1_Click事件异常", Class1.RadioName);
			}
		}

		// Token: 0x060004C0 RID: 1216 RVA: 0x0008558C File Offset: 0x0008378C
		private void numericUpDown2_ValueChanged(object sender, EventArgs e)
		{
			this.numericUpDownAll_Change(this.dataGridView1, 1, 0);
		}

		// Token: 0x060004C1 RID: 1217 RVA: 0x000855A0 File Offset: 0x000837A0
		private void numericUpDownAll_Leave(NumericUpDown numericUpDowAll, DataGridView dataGridViewAll)
		{
			int rowIndex = dataGridViewAll.CurrentCell.RowIndex;
			int columnIndex = dataGridViewAll.CurrentCell.ColumnIndex;
			string text = numericUpDowAll.Value.ToString();
			byte length = 2;
			text = Class1.StrHexAutoAdd0Pro((long)Convert.ToInt32(text, 10), length);
			text = Class1.Chga_z_ToA_Z(text);
			dataGridViewAll.Rows[rowIndex].Cells[columnIndex].Value = text;
			if (this.checkBox9.Checked && this.ConItemNum == 0)
			{
				for (int i = 0; i < this.ConGrid1; i++)
				{
					dataGridViewAll.Rows[i].Cells[columnIndex].Value = text;
				}
			}
			else if (this.checkBox5.Checked && this.ConItemNum == 2)
			{
				for (int i = 0; i < this.ConGrid3; i++)
				{
					dataGridViewAll.Rows[i].Cells[columnIndex].Value = text;
				}
			}
			else if (this.checkBox6.Checked && this.ConItemNum == 3)
			{
				for (int i = 0; i < this.ConGrid4; i++)
				{
					dataGridViewAll.Rows[i].Cells[columnIndex].Value = text;
				}
			}
			else if (this.checkBox7.Checked && this.ConItemNum == 6)
			{
				for (int i = 0; i < this.ConGrid7; i++)
				{
					dataGridViewAll.Rows[i].Cells[columnIndex].Value = text;
				}
			}
		}

		// Token: 0x060004C2 RID: 1218 RVA: 0x0008578A File Offset: 0x0008398A
		private void numericUpDown2_Leave(object sender, EventArgs e)
		{
			this.numericUpDown2.Enabled = true;
			this.ConItemNum = 0;
			this.numericUpDownAll_Leave(this.numericUpDown2, this.dataGridView1);
		}

		// Token: 0x060004C3 RID: 1219 RVA: 0x000857B4 File Offset: 0x000839B4
		private void textBoxAll_KeyPress(TextBox textBoxALL, DataGridView dataGridViewAll, object sender, KeyPressEventArgs e)
		{
			bool handled = Class1.KeyUseFul0_9ChkPro(e.KeyChar);
			e.Handled = handled;
			if (e.KeyChar == '\r')
			{
				string text = textBoxALL.Text;
				int index = dataGridViewAll.CurrentCell.ColumnIndex;
				text = Class2.DataUseFulFreChk(text, 0);
				if (text == "BandOver")
				{
					index = dataGridViewAll.CurrentCell.RowIndex;
					string text2;
					try
					{
						text2 = dataGridViewAll.Rows[index].Cells[dataGridViewAll.CurrentCell.ColumnIndex].Value.ToString();
					}
					catch
					{
						text2 = "400.00000";
					}
					text2 = text2.Replace(",", ".");
					textBoxALL.Text = text2;
					textBoxALL.SelectionLength = textBoxALL.Text.Length;
					textBoxALL.Focus();
				}
				else
				{
					textBoxALL.Visible = false;
				}
			}
		}

		// Token: 0x060004C4 RID: 1220 RVA: 0x000858B8 File Offset: 0x00083AB8
		private void textBoxAll_Leave(TextBox textBoxALL, DataGridView dataGridViewAll)
		{
			int[] array = new int[3];
			int[] array2 = new int[3];
			int[] array3 = new int[3];
			int[] array4 = new int[3];
			int index = 0;
			string text = textBoxALL.Text;
			int columnIndex = dataGridViewAll.CurrentCell.ColumnIndex;
			text = Class2.DataUseFulFreChk(text, 0);
			index = dataGridViewAll.CurrentCell.RowIndex;
			if (text == "BandOver")
			{
				string text2 = "";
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
				try
				{
					text = dataGridViewAll.Rows[index].Cells[dataGridViewAll.CurrentCell.ColumnIndex].Value.ToString();
				}
				catch
				{
					text = "400.00000";
				}
				text = text.Replace(",", ".");
				textBoxALL.Text = text;
				textBoxALL.Focus();
			}
			else
			{
				try
				{
					string text3 = dataGridViewAll.Rows[index].Cells[dataGridViewAll.CurrentCell.ColumnIndex].Value.ToString();
				}
				catch
				{
				}
				if (text == "")
				{
					text = dataGridViewAll.Rows[index].Cells[dataGridViewAll.CurrentCell.ColumnIndex].Value.ToString();
				}
				else
				{
					text = text.Replace(",", ".");
				}
				dataGridViewAll.Rows[index].Cells[dataGridViewAll.CurrentCell.ColumnIndex].Value = text;
			}
		}

		// Token: 0x060004C5 RID: 1221 RVA: 0x00085BAC File Offset: 0x00083DAC
		private void textBox1_KeyPress(object sender, KeyPressEventArgs e)
		{
			this.textBoxAll_KeyPress(this.textBox1, this.dataGridView1, sender, e);
		}

		// Token: 0x060004C6 RID: 1222 RVA: 0x00085BC4 File Offset: 0x00083DC4
		private void textBox1_Leave(object sender, EventArgs e)
		{
			this.textBoxAll_Leave(this.textBox1, this.dataGridView1);
		}

		// Token: 0x060004C7 RID: 1223 RVA: 0x00085BDA File Offset: 0x00083DDA
		private void textBox4_KeyPress(object sender, KeyPressEventArgs e)
		{
			this.textBoxAll_KeyPress(this.textBox4, this.dataGridView2, sender, e);
		}

		// Token: 0x060004C8 RID: 1224 RVA: 0x00085BF2 File Offset: 0x00083DF2
		private void textBox4_Leave(object sender, EventArgs e)
		{
			this.textBoxAll_Leave(this.textBox4, this.dataGridView2);
		}

		// Token: 0x060004C9 RID: 1225 RVA: 0x00085C08 File Offset: 0x00083E08
		private void numericUpDown3_Leave(object sender, EventArgs e)
		{
			this.numericUpDown3.Enabled = true;
			this.ConItemNum = 1;
			this.numericUpDownAll_Leave(this.numericUpDown3, this.dataGridView2);
		}

		// Token: 0x060004CA RID: 1226 RVA: 0x00085C32 File Offset: 0x00083E32
		private void numericUpDown3_ValueChanged(object sender, EventArgs e)
		{
			this.numericUpDownAll_Change(this.dataGridView2, 0, 1);
		}

		// Token: 0x060004CB RID: 1227 RVA: 0x00085C44 File Offset: 0x00083E44
		private void numericUpDown4_ValueChanged(object sender, EventArgs e)
		{
			this.numericUpDownAll_Change(this.dataGridView3, 1, 2);
		}

		// Token: 0x060004CC RID: 1228 RVA: 0x00085C56 File Offset: 0x00083E56
		private void numericUpDown4_Leave(object sender, EventArgs e)
		{
			this.numericUpDown3.Enabled = true;
			this.ConItemNum = 2;
			this.numericUpDownAll_Leave(this.numericUpDown4, this.dataGridView3);
		}

		// Token: 0x060004CD RID: 1229 RVA: 0x00085C80 File Offset: 0x00083E80
		private void textBox6_KeyPress(object sender, KeyPressEventArgs e)
		{
			this.textBoxAll_KeyPress(this.textBox6, this.dataGridView3, sender, e);
		}

		// Token: 0x060004CE RID: 1230 RVA: 0x00085C98 File Offset: 0x00083E98
		private void textBox6_Leave(object sender, EventArgs e)
		{
			this.textBoxAll_Leave(this.textBox6, this.dataGridView3);
		}

		// Token: 0x060004CF RID: 1231 RVA: 0x00085CAE File Offset: 0x00083EAE
		private void textBox7_Leave(object sender, EventArgs e)
		{
			this.textBoxAll_Leave(this.textBox7, this.dataGridView4);
		}

		// Token: 0x060004D0 RID: 1232 RVA: 0x00085CC4 File Offset: 0x00083EC4
		private void textBox7_KeyPress(object sender, KeyPressEventArgs e)
		{
			this.textBoxAll_KeyPress(this.textBox7, this.dataGridView4, sender, e);
		}

		// Token: 0x060004D1 RID: 1233 RVA: 0x00085CDC File Offset: 0x00083EDC
		private void numericUpDown5_Leave(object sender, EventArgs e)
		{
			this.numericUpDown3.Enabled = true;
			this.ConItemNum = 3;
			this.numericUpDownAll_Leave(this.numericUpDown5, this.dataGridView4);
		}

		// Token: 0x060004D2 RID: 1234 RVA: 0x00085D06 File Offset: 0x00083F06
		private void numericUpDown5_ValueChanged(object sender, EventArgs e)
		{
			this.numericUpDownAll_Change(this.dataGridView4, 1, 3);
		}

		// Token: 0x060004D3 RID: 1235 RVA: 0x00085D18 File Offset: 0x00083F18
		private void numericUpDown6_ValueChanged(object sender, EventArgs e)
		{
			this.numericUpDownAll_Change(this.dataGridView5, 1, 4);
		}

		// Token: 0x060004D4 RID: 1236 RVA: 0x00085D2A File Offset: 0x00083F2A
		private void numericUpDown6_Leave(object sender, EventArgs e)
		{
			this.numericUpDown6.Enabled = true;
			this.ConItemNum = 4;
			this.numericUpDownAll_Leave(this.numericUpDown6, this.dataGridView5);
		}

		// Token: 0x060004D5 RID: 1237 RVA: 0x00085D54 File Offset: 0x00083F54
		private void textBox8_KeyPress(object sender, KeyPressEventArgs e)
		{
			this.textBoxAll_KeyPress(this.textBox8, this.dataGridView5, sender, e);
		}

		// Token: 0x060004D6 RID: 1238 RVA: 0x00085D6C File Offset: 0x00083F6C
		private void textBox8_Leave(object sender, EventArgs e)
		{
			this.textBoxAll_Leave(this.textBox8, this.dataGridView5);
		}

		// Token: 0x060004D7 RID: 1239 RVA: 0x00085D82 File Offset: 0x00083F82
		private void numericUpDown7_Leave(object sender, EventArgs e)
		{
			this.numericUpDown7.Enabled = true;
			this.ConItemNum = 5;
			this.numericUpDownAll_Leave(this.numericUpDown7, this.dataGridView6);
		}

		// Token: 0x060004D8 RID: 1240 RVA: 0x00085DAC File Offset: 0x00083FAC
		private void numericUpDown7_ValueChanged(object sender, EventArgs e)
		{
			this.numericUpDown6.Enabled = false;
			this.numericUpDownAll_Change(this.dataGridView6, 0, 5);
		}

		// Token: 0x060004D9 RID: 1241 RVA: 0x00085DCB File Offset: 0x00083FCB
		private void textBox9_KeyPress(object sender, KeyPressEventArgs e)
		{
			this.textBoxAll_KeyPress(this.textBox9, this.dataGridView6, sender, e);
		}

		// Token: 0x060004DA RID: 1242 RVA: 0x00085DE3 File Offset: 0x00083FE3
		private void textBox9_Leave(object sender, EventArgs e)
		{
			this.textBoxAll_Leave(this.textBox9, this.dataGridView6);
		}

		// Token: 0x060004DB RID: 1243 RVA: 0x00085DF9 File Offset: 0x00083FF9
		private void textBox10_KeyPress(object sender, KeyPressEventArgs e)
		{
			this.textBoxAll_KeyPress(this.textBox10, this.dataGridView7, sender, e);
		}

		// Token: 0x060004DC RID: 1244 RVA: 0x00085E11 File Offset: 0x00084011
		private void textBox10_Leave(object sender, EventArgs e)
		{
			this.textBoxAll_Leave(this.textBox10, this.dataGridView7);
		}

		// Token: 0x060004DD RID: 1245 RVA: 0x00085E27 File Offset: 0x00084027
		private void numericUpDown8_Leave(object sender, EventArgs e)
		{
			this.ConItemNum = 6;
			this.numericUpDownAll_Leave(this.numericUpDown8, this.dataGridView7);
		}

		// Token: 0x060004DE RID: 1246 RVA: 0x00085E44 File Offset: 0x00084044
		private void numericUpDown8_ValueChanged(object sender, EventArgs e)
		{
		}

		// Token: 0x060004DF RID: 1247 RVA: 0x00085E47 File Offset: 0x00084047
		private void textBox11_KeyPress(object sender, KeyPressEventArgs e)
		{
			this.textBoxAll_KeyPress(this.textBox11, this.dataGridView8, sender, e);
		}

		// Token: 0x060004E0 RID: 1248 RVA: 0x00085E5F File Offset: 0x0008405F
		private void textBox11_Leave(object sender, EventArgs e)
		{
			this.textBoxAll_Leave(this.textBox11, this.dataGridView8);
		}

		// Token: 0x060004E1 RID: 1249 RVA: 0x00085E75 File Offset: 0x00084075
		private void numericUpDown9_Leave(object sender, EventArgs e)
		{
			this.ConItemNum = 7;
			this.numericUpDownAll_Leave(this.numericUpDown9, this.dataGridView8);
		}

		// Token: 0x060004E2 RID: 1250 RVA: 0x00085E92 File Offset: 0x00084092
		private void numericUpDown9_ValueChanged(object sender, EventArgs e)
		{
		}

		// Token: 0x060004E3 RID: 1251 RVA: 0x00085E95 File Offset: 0x00084095
		private void textBox5_KeyPress(object sender, KeyPressEventArgs e)
		{
			this.textBoxAll_KeyPress(this.textBox5, this.dataGridView9, sender, e);
		}

		// Token: 0x060004E4 RID: 1252 RVA: 0x00085EAD File Offset: 0x000840AD
		private void textBox5_Leave(object sender, EventArgs e)
		{
			this.textBoxAll_Leave(this.textBox5, this.dataGridView9);
		}

		// Token: 0x060004E5 RID: 1253 RVA: 0x00085EC3 File Offset: 0x000840C3
		private void numericUpDown10_Leave(object sender, EventArgs e)
		{
			this.numericUpDown3.Enabled = true;
			this.ConItemNum = 8;
			this.numericUpDownAll_Leave(this.numericUpDown10, this.dataGridView9);
		}

		// Token: 0x060004E6 RID: 1254 RVA: 0x00085EED File Offset: 0x000840ED
		private void numericUpDown10_ValueChanged(object sender, EventArgs e)
		{
			this.numericUpDownAll_Change(this.dataGridView9, 1, 8);
		}

		// Token: 0x060004E7 RID: 1255 RVA: 0x00085F00 File Offset: 0x00084100
		private void DisComBoTextToDataGridPro(ComboBox comboBox_x, DataGridView dataGridViewAll)
		{
			string text = comboBox_x.Text;
			int rowIndex = dataGridViewAll.CurrentCell.RowIndex;
			int columnIndex = dataGridViewAll.CurrentCell.ColumnIndex;
			dataGridViewAll.Rows[rowIndex].Cells[columnIndex].Value = text;
		}

		// Token: 0x060004E8 RID: 1256 RVA: 0x00085F4B File Offset: 0x0008414B
		private void comboBox3_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.numericUpDownAll_Change(this.dataGridView3, 1, 2);
		}

		// Token: 0x060004E9 RID: 1257 RVA: 0x00085F5D File Offset: 0x0008415D
		private void comboBox3_Leave(object sender, EventArgs e)
		{
			this.DisComBoTextToDataGridPro(this.comboBox8, this.dataGridView3);
		}

		// Token: 0x060004EA RID: 1258 RVA: 0x00085F73 File Offset: 0x00084173
		private void comboBox5_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.numericUpDownAll_Change(this.dataGridView3, 1, 2);
		}

		// Token: 0x060004EB RID: 1259 RVA: 0x00085F85 File Offset: 0x00084185
		private void comboBox5_Leave(object sender, EventArgs e)
		{
			this.DisComBoTextToDataGridPro(this.comboBox5, this.dataGridView3);
		}

		// Token: 0x060004EC RID: 1260 RVA: 0x00085F9C File Offset: 0x0008419C
		private void tabControl1_Click(object sender, EventArgs e)
		{
			int selectedIndex = this.tabControl1.SelectedIndex;
			this.DataGridView_Arr[selectedIndex].Focus();
		}

		// Token: 0x060004ED RID: 1261 RVA: 0x00085FC4 File Offset: 0x000841C4
		private void button3_Click(object sender, EventArgs e)
		{
			this.ButterAll_Press(this.dataGridView1, 1, 0);
		}

		// Token: 0x060004EE RID: 1262 RVA: 0x00085FD6 File Offset: 0x000841D6
		private void button2_Click(object sender, EventArgs e)
		{
			this.ButterAll_PressOff(1, 0);
		}

		// Token: 0x060004EF RID: 1263 RVA: 0x00085FE2 File Offset: 0x000841E2
		private void button1_Click(object sender, EventArgs e)
		{
			this.ButterAll_WriteCurData(0);
		}

		// Token: 0x060004F0 RID: 1264 RVA: 0x00085FED File Offset: 0x000841ED
		private void button4_Click(object sender, EventArgs e)
		{
			this.ButterAll_WriteCurData(1);
		}

		// Token: 0x060004F1 RID: 1265 RVA: 0x00085FF8 File Offset: 0x000841F8
		private void button7_Click(object sender, EventArgs e)
		{
			this.ButterAll_WriteCurData(2);
		}

		// Token: 0x060004F2 RID: 1266 RVA: 0x00086003 File Offset: 0x00084203
		private void button10_Click(object sender, EventArgs e)
		{
			this.ButterAll_WriteCurData(3);
		}

		// Token: 0x060004F3 RID: 1267 RVA: 0x0008600E File Offset: 0x0008420E
		private void button13_Click(object sender, EventArgs e)
		{
			this.ButterAll_WriteCurData(4);
		}

		// Token: 0x060004F4 RID: 1268 RVA: 0x00086019 File Offset: 0x00084219
		private void button17_Click(object sender, EventArgs e)
		{
			this.ButterAll_WriteCurData(5);
		}

		// Token: 0x060004F5 RID: 1269 RVA: 0x00086024 File Offset: 0x00084224
		private void button20_Click(object sender, EventArgs e)
		{
			this.ButterAll_WriteCurData(6);
		}

		// Token: 0x060004F6 RID: 1270 RVA: 0x0008602F File Offset: 0x0008422F
		private void button22_Click(object sender, EventArgs e)
		{
			this.ButterAll_WriteCurData(7);
		}

		// Token: 0x060004F7 RID: 1271 RVA: 0x0008603A File Offset: 0x0008423A
		private void button24_Click(object sender, EventArgs e)
		{
			this.ButterAll_WriteCurData(8);
		}

		// Token: 0x060004F8 RID: 1272 RVA: 0x00086045 File Offset: 0x00084245
		private void button6_Click(object sender, EventArgs e)
		{
			this.ButterAll_Press(this.dataGridView2, 0, 1);
		}

		// Token: 0x060004F9 RID: 1273 RVA: 0x00086057 File Offset: 0x00084257
		private void button5_Click(object sender, EventArgs e)
		{
			this.ButterAll_PressOff(0, 1);
		}

		// Token: 0x060004FA RID: 1274 RVA: 0x00086063 File Offset: 0x00084263
		private void button8_Click(object sender, EventArgs e)
		{
			this.ButterAll_PressOff(1, 0);
		}

		// Token: 0x060004FB RID: 1275 RVA: 0x0008606F File Offset: 0x0008426F
		private void button9_Click(object sender, EventArgs e)
		{
			this.ButterAll_Press(this.dataGridView3, 1, 2);
		}

		// Token: 0x060004FC RID: 1276 RVA: 0x00086081 File Offset: 0x00084281
		private void button12_Click(object sender, EventArgs e)
		{
			this.ButterAll_Press(this.dataGridView4, 1, 3);
		}

		// Token: 0x060004FD RID: 1277 RVA: 0x00086093 File Offset: 0x00084293
		private void button11_Click(object sender, EventArgs e)
		{
			this.ButterAll_PressOff(1, 0);
		}

		// Token: 0x060004FE RID: 1278 RVA: 0x0008609F File Offset: 0x0008429F
		private void button16_Click(object sender, EventArgs e)
		{
			this.Gb1750PttEn = true;
			this.ButterAll_Press(this.dataGridView5, 1, 4);
		}

		// Token: 0x060004FF RID: 1279 RVA: 0x000860B8 File Offset: 0x000842B8
		private void button15_Click(object sender, EventArgs e)
		{
			this.Gb1750PttEn = false;
			this.ButterAll_Press(this.dataGridView5, 1, 4);
		}

		// Token: 0x06000500 RID: 1280 RVA: 0x000860D1 File Offset: 0x000842D1
		private void button14_Click(object sender, EventArgs e)
		{
			this.ButterAll_PressOff(1, 0);
		}

		// Token: 0x06000501 RID: 1281 RVA: 0x000860DD File Offset: 0x000842DD
		private void button19_Click(object sender, EventArgs e)
		{
			this.ButterAll_Press(this.dataGridView6, 0, 5);
		}

		// Token: 0x06000502 RID: 1282 RVA: 0x000860EF File Offset: 0x000842EF
		private void button18_Click(object sender, EventArgs e)
		{
			this.ButterAll_PressOff(0, 0);
		}

		// Token: 0x06000503 RID: 1283 RVA: 0x000860FC File Offset: 0x000842FC
		private void button21_Click(object sender, EventArgs e)
		{
			if (!this.GbAutoReadEn)
			{
				this.GiSetRow = this.dataGridView7.SelectedCells[0].RowIndex;
				this.GiSetCol = this.dataGridView7.SelectedCells[0].ColumnIndex;
				if (this.GiSetCol == 0)
				{
					this.GiSetCol = 1;
				}
				this.button21.Text = AdjWin.DataGridButtonName[Class1.English_En, 4];
				this.GbAutoReadEn = true;
				this.ButterAll_Press(this.dataGridView7, 0, 6);
			}
			else
			{
				this.button21.Text = AdjWin.DataGridButtonName[Class1.English_En, 7];
				this.GbAutoReadEn = false;
				AdjWin.aTimer2.Enabled = false;
				try
				{
					this.serialPort1.Close();
				}
				catch
				{
				}
				this.ButterAll_PressOff(0, 0);
			}
		}

		// Token: 0x06000504 RID: 1284 RVA: 0x000861FC File Offset: 0x000843FC
		private void button23_Click(object sender, EventArgs e)
		{
			if (!this.GbAutoReadEn)
			{
				this.GiSetRow = this.dataGridView8.SelectedCells[0].RowIndex;
				this.GiSetCol = this.dataGridView8.SelectedCells[0].ColumnIndex;
				if (this.GiSetCol == 0)
				{
					this.GiSetCol = 1;
				}
				this.button23.Text = AdjWin.DataGridButtonName[Class1.English_En, 4];
				this.GbAutoReadEn = true;
				this.ButterAll_Press(this.dataGridView8, 0, 7);
			}
			else
			{
				this.button23.Text = AdjWin.DataGridButtonName[Class1.English_En, 7];
				this.GbAutoReadEn = false;
				AdjWin.aTimer2.Enabled = false;
				this.serialPort1.Close();
				this.ButterAll_PressOff(0, 0);
			}
		}

		// Token: 0x06000505 RID: 1285 RVA: 0x000862E2 File Offset: 0x000844E2
		private void comboBox4_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.numericUpDownAll_Change(this.dataGridView6, 0, 5);
		}

		// Token: 0x06000506 RID: 1286 RVA: 0x000862F4 File Offset: 0x000844F4
		private void comboBox6_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.numericUpDownAll_Change(this.dataGridView6, 0, 5);
		}

		// Token: 0x06000507 RID: 1287 RVA: 0x00086306 File Offset: 0x00084506
		private void comboBox4_Leave(object sender, EventArgs e)
		{
			this.DisComBoTextToDataGridPro(this.comboBox4, this.dataGridView6);
		}

		// Token: 0x06000508 RID: 1288 RVA: 0x0008631C File Offset: 0x0008451C
		private void comboBox6_Leave(object sender, EventArgs e)
		{
			this.DisComBoTextToDataGridPro(this.comboBox6, this.dataGridView6);
		}

		// Token: 0x06000509 RID: 1289 RVA: 0x00086332 File Offset: 0x00084532
		private void dataGridView2_CellContentClick(object sender, DataGridViewCellEventArgs e)
		{
		}

		// Token: 0x0600050A RID: 1290 RVA: 0x00086338 File Offset: 0x00084538
		private void button28_Click_1(object sender, EventArgs e)
		{
			try
			{
				this.numericUpDown3.Enabled = true;
				this.numericUpDown2.Visible = false;
				this.numericUpDown3.Visible = false;
				byte b = this.OpenWkorkComPro();
				if (b != 0)
				{
					this.GbAdjEn = true;
					this.CommuItem = 0;
					this.CommuItem = 0;
					this.CommuCt = 0;
					this.GiCurrDataBuf = "";
					this.GbOtherAdj = true;
					this.listBox1.Items.Clear();
					this.listBox1.Items.Add("/**********************读整体测试模式*************************/");
					this.CommuCt = 0;
					this.IicAddress = this.ConAllTetBegAdd;
					this.SendReadDatAddComPro();
				}
			}
			catch
			{
				MessageBox.Show("button1_Click事件异常", Class1.RadioName);
			}
		}

		// Token: 0x0600050B RID: 1291 RVA: 0x00086424 File Offset: 0x00084624
		private string GetUp_DownData1Pro(NumericUpDown numericUpDownContrl, byte length)
		{
			string text;
			try
			{
				text = numericUpDownContrl.Value.ToString();
			}
			catch
			{
				text = "64";
			}
			text = Class1.ConvertString(text, 10, 16);
			text = Class1.StrAutoAdd0Pro(text, length);
			return text;
		}

		// Token: 0x0600050C RID: 1292 RVA: 0x0008647C File Offset: 0x0008467C
		private string GetCurstrDataPro()
		{
			string str = "";
			str += this.GetUp_DownData1Pro(this.numericUpDown17, 2);
			str += this.GetUp_DownData1Pro(this.numericUpDown18, 2);
			str += "00";
			if (1 == this.comboBox7.SelectedIndex)
			{
				str += "01";
			}
			else
			{
				str += "00";
			}
			str += this.GetUp_DownData1Pro(this.numericUpDown21, 2);
			str += this.GetUp_DownData1Pro(this.numericUpDown22, 2);
			str += "00";
			str += "00";
			str += "00";
			str += "00";
			str += this.GetUp_DownData1Pro(this.numericUpDown23, 2);
			str += this.GetUp_DownData1Pro(this.numericUpDown24, 2);
			str += "00";
			int selectedIndex = this.comboBox3.SelectedIndex;
			int num;
			if (!this.checkBox2.Checked)
			{
				num = 1;
			}
			else
			{
				num = 0;
			}
			int num2;
			if (!this.checkBox3.Checked)
			{
				num2 = 1;
			}
			else
			{
				num2 = 0;
			}
			int num3;
			if (!this.checkBox1.Checked)
			{
				num3 = 1;
			}
			else
			{
				num3 = 0;
			}
			int num4;
			if (!this.checkBox4.Checked)
			{
				num4 = 1;
			}
			else
			{
				num4 = 0;
			}
			int num5 = selectedIndex;
			num <<= 4;
			num5 |= num;
			num2 <<= 5;
			num5 |= num2;
			num3 <<= 6;
			num5 |= num3;
			num4 <<= 7;
			num5 |= num4;
			string str2 = Class1.DataToHexStr((long)num5);
			str += str2;
			str += this.GetUp_DownData1Pro(this.numericUpDown30, 2);
			str += this.GetUp_DownData1Pro(this.numericUpDown31, 2);
			str += this.GetUp_DownData1Pro(this.numericUpDown32, 2);
			str += this.GetUp_DownData1Pro(this.numericUpDown33, 2);
			str += this.GetUp_DownData1Pro(this.numericUpDown34, 2);
			str += this.GetUp_DownData1Pro(this.numericUpDown36, 2);
			str += this.GetUp_DownData1Pro(this.numericUpDown35, 2);
			return str + "FFFFFFFFFFFFFFFFFFFFFF";
		}

		// Token: 0x0600050D RID: 1293 RVA: 0x000866D0 File Offset: 0x000848D0
		private void button29_Click(object sender, EventArgs e)
		{
			try
			{
				byte b = this.OpenWkorkComPro();
				if (b != 0)
				{
					this.numericUpDown17.Enabled = true;
					this.CommuItem = 1;
					this.CommuCt = 0;
					this.GbWRCurreDataEn = false;
					this.GiCurrDataBuf = "";
					this.GbOtherAdj = true;
					this.listBox1.Items.Clear();
					this.listBox1.Items.Add("/**********************写整体测试模式*************************/");
					this.CommuCt = 0;
					this.IicAddress = this.ConAllTetBegAdd;
					string text = this.GetCurstrDataPro();
					this.GiDefDataBuf = text;
					string str = Class1.StrHexAutoAdd0Pro(23L, 2) + Class1.StrHexAutoAdd0Pro((long)this.IicAddress, 4);
					byte sendByteCt = 27;
					text = this.ConTxWriteCom + str + text;
					this.SendComDatPro(text, sendByteCt, 4);
					this.IicAddress += this.ConOneTmWriteCt;
				}
			}
			catch
			{
				MessageBox.Show("button1_Click事件异常", Class1.RadioName);
			}
		}

		// Token: 0x0600050E RID: 1294 RVA: 0x000867F0 File Offset: 0x000849F0
		private void numericUpDown17_ValueChanged(object sender, EventArgs e)
		{
			try
			{
				if (!this.GbAdjEn)
				{
					byte b = this.OpenWkorkComPro();
					if (b != 0)
					{
						this.GbAdjEn = true;
						this.CommuItem = 4;
						this.ConItemNum = 9;
						string conReadBatCom = this.ConReadBatCom;
						this.SendComDatPro(conReadBatCom, 4, 6);
					}
				}
			}
			catch
			{
				MessageBox.Show("button1_Click事件异常", Class1.RadioName);
			}
		}

		// Token: 0x0600050F RID: 1295 RVA: 0x0008687C File Offset: 0x00084A7C
		private void UpdataViewPro()
		{
			for (int i = 0; i <= 8; i++)
			{
				while (this.DataGridView_Arr[i].Columns.Count != 0)
				{
					this.DataGridView_Arr[i].Columns.Remove(this.DataGridView_Arr[i].Columns[0]);
				}
			}
			this.ChgBandPro();
			this.LoadFileDataDisPro();
		}

		// Token: 0x06000510 RID: 1296 RVA: 0x000868F4 File Offset: 0x00084AF4
		private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (!this.GbFirstchg)
			{
				this.UpdataViewPro();
			}
		}

		// Token: 0x06000511 RID: 1297 RVA: 0x00086913 File Offset: 0x00084B13
		private void button30_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x06000512 RID: 1298 RVA: 0x00086916 File Offset: 0x00084B16
		private void saveAsToolStripMenuItem_Click(object sender, EventArgs e)
		{
			this.saveToolStripMenuItem_Click(sender, e);
		}

		// Token: 0x06000513 RID: 1299 RVA: 0x00086922 File Offset: 0x00084B22
		private void dataGridView1_Scroll(object sender, ScrollEventArgs e)
		{
			this.ContrlVisibleDisPro();
		}

		// Token: 0x06000514 RID: 1300 RVA: 0x0008692C File Offset: 0x00084B2C
		private void dataGridView2_Scroll(object sender, ScrollEventArgs e)
		{
			this.ContrlVisibleDisPro();
		}

		// Token: 0x06000515 RID: 1301 RVA: 0x00086936 File Offset: 0x00084B36
		private void dataGridView3_Scroll(object sender, ScrollEventArgs e)
		{
			this.ContrlVisibleDisPro();
		}

		// Token: 0x06000516 RID: 1302 RVA: 0x00086940 File Offset: 0x00084B40
		private void dataGridView4_Scroll(object sender, ScrollEventArgs e)
		{
			this.ContrlVisibleDisPro();
		}

		// Token: 0x06000517 RID: 1303 RVA: 0x0008694A File Offset: 0x00084B4A
		private void dataGridView5_Scroll(object sender, ScrollEventArgs e)
		{
			this.ContrlVisibleDisPro();
		}

		// Token: 0x06000518 RID: 1304 RVA: 0x00086954 File Offset: 0x00084B54
		private void dataGridView6_Scroll(object sender, ScrollEventArgs e)
		{
			this.ContrlVisibleDisPro();
		}

		// Token: 0x06000519 RID: 1305 RVA: 0x0008695E File Offset: 0x00084B5E
		private void dataGridView7_Scroll(object sender, ScrollEventArgs e)
		{
			this.ContrlVisibleDisPro();
		}

		// Token: 0x0600051A RID: 1306 RVA: 0x00086968 File Offset: 0x00084B68
		private void dataGridView8_Scroll(object sender, ScrollEventArgs e)
		{
			this.ContrlVisibleDisPro();
		}

		// Token: 0x0600051B RID: 1307 RVA: 0x00086972 File Offset: 0x00084B72
		private void dataGridView9_Scroll(object sender, ScrollEventArgs e)
		{
			this.ContrlVisibleDisPro();
		}

		// Token: 0x0600051C RID: 1308 RVA: 0x0008697C File Offset: 0x00084B7C
		private void button30_Click_1(object sender, EventArgs e)
		{
			string text = Class1.ReadFileDataPro(this.GiFilePathName);
			this.WriteDataBuf = text.Split(new char[]
			{
				'\r'
			});
			this.GiDefDataBuf = this.GetCurstrDataPro();
			this.GiDefDataBuf = Class1.Chga_z_ToA_Z(this.GiDefDataBuf);
			int num = Class1.ConOneRowDatCt * 2;
			for (int i = 0; i < 1; i++)
			{
				string text2 = this.WriteDataBuf[i + 3];
				text2 = Class2.AutoAdd_n_Pro(text2);
				text2 = text2.Substring(0, 7);
				string str = this.GiDefDataBuf.Substring(i * num, num);
				this.WriteDataBuf[i + 3] = text2 + str;
			}
			Class1.SaveFileDataPro(this.GiFilePathName, this.WriteDataBuf);
		}

		// Token: 0x0600051D RID: 1309 RVA: 0x00086A4C File Offset: 0x00084C4C
		private void button31_Click(object sender, EventArgs e)
		{
			string text = "";
			try
			{
				byte b = this.OpenWkorkComPro();
				if (b != 0)
				{
					this.CommuCt = 0;
					this.CommuItem = 1;
					this.GbCommDelay = (int)Convert.ToInt16(this.textBox1.Text, 10);
					this.listBox1.Items.Clear();
					this.GiTestWriteDataTm = 1;
					string text2 = Class1.ReadFileDataPro(this.GiFilePathName);
					this.WriteDataBuf = text2.Split(new char[]
					{
						'\r'
					});
					for (int i = 0; i < 1; i++)
					{
						string text3 = this.WriteDataBuf[i + 3];
						text3 = Class2.AutoAdd_n_Pro(text3);
						string a = text3.Substring(0, 1);
						if (a == "\n" || a == "n")
						{
							text += text3.Substring(7, text3.Length - 7);
						}
						else
						{
							text += text3.Substring(6, text3.Length - 6);
						}
					}
					string giDefDataBuf = text;
					this.GiDefDataBuf = giDefDataBuf;
					this.ComTempStr = "##保存当前内容##";
					base.Invoke(new EventHandler(this.ComuDis));
					Thread.Sleep(1000);
					this.SendComDatPro("FEFEEEEFF255563838000000FD", 13, 7);
				}
			}
			catch
			{
				MessageBox.Show("button2_Click事件异常", Class1.RadioName);
			}
		}

		// Token: 0x06000520 RID: 1312 RVA: 0x0008E9B4 File Offset: 0x0008CBB4
		// Note: this type is marked as 'beforefieldinit'.
		static AdjWin()
		{
			string[,] array = new string[2, 9];
			array[0, 0] = "PTT 开始";
			array[0, 1] = "PTT 结束";
			array[0, 2] = "保存当前频段";
			array[0, 3] = "测试开始";
			array[0, 4] = "结束";
			array[0, 5] = "PTT 1750";
			array[0, 6] = "PTT DTMF";
			array[0, 7] = "自动调节";
			array[0, 8] = "搜索当前端口";
			array[1, 0] = "PTT 开始";
			array[1, 1] = "PTT 结束";
			array[1, 2] = "保存当前频段";
			array[1, 3] = "测试开始";
			array[1, 4] = "结束";
			array[1, 5] = "PTT 1750";
			array[1, 6] = "PTT DTMF";
			array[1, 7] = "自动调节";
			array[1, 8] = "搜索当前端口";
			AdjWin.DataGridButtonName = array;
			array = new string[2, 11];
			array[0, 0] = "频率";
			array[0, 1] = "低功率 (0-FF)";
			array[0, 2] = "中功率2 (0-FF)";
			array[0, 3] = "高功率 (0-FF)";
			array[0, 4] = "高功率 (0-FF)";
			array[0, 5] = "重新检测端口";
			array[0, 6] = "重新检测端口";
			array[0, 7] = "重新检测端口";
			array[0, 8] = "重新检测端口";
			array[0, 9] = "重新检测端口";
			array[0, 10] = "重新检测端口";
			array[1, 0] = "Fre ";
			array[1, 1] = "POW Low(0-FF)";
			array[1, 2] = "POW Mid (0-FF)";
			array[1, 3] = "POW Hig (0-FF)";
			array[1, 4] = "POW Hig (0-FF)";
			array[1, 5] = "重新检测端口";
			array[1, 6] = "重新检测端口";
			array[1, 7] = "重新检测端口";
			array[1, 8] = "重新检测端口";
			array[1, 9] = "重新检测端口";
			array[1, 10] = "重新检测端口";
			AdjWin.DataGridPowName = array;
			array = new string[2, 2];
			array[0, 0] = "频率";
			array[0, 1] = "调节值(0-FF)";
			array[1, 0] = "Fre ";
			array[1, 1] = "Adj(0-3FF)";
			AdjWin.DataGridTuneName = array;
			array = new string[2, 6];
			array[0, 0] = "频率";
			array[0, 1] = "MOD微调 (0-FF)";
			array[0, 2] = "MOD增益db";
			array[0, 3] = "MIC微调 (0-2A73)";
			array[0, 4] = "MOD微调 (0-2A73)";
			array[0, 5] = "限幅控制(0-3FFF)";
			array[1, 0] = "频率";
			array[1, 1] = "MOD微调 (0-FF)";
			array[1, 2] = "MOD增益db";
			array[1, 3] = "MIC微调 (0-2A73)";
			array[1, 4] = "MOD微调 (0-2A73)";
			array[1, 5] = "限幅控制(0-3FFF)";
			AdjWin.DataGridTxDevName = array;
			array = new string[2, 8];
			array[0, 0] = "频率";
			array[0, 1] = "67.0(0-FF)";
			array[0, 2] = "91.5(0-FF)";
			array[0, 3] = "154.1(0-FF)";
			array[0, 4] = "192.8(0-FF)";
			array[0, 5] = "254.1(0-FF)";
			array[0, 6] = "023N(0-FF)";
			array[0, 7] = "MEV(0-FF)";
			array[1, 0] = "频率";
			array[1, 1] = "67.0(0-FF)";
			array[1, 2] = "91.5(0-FF)";
			array[1, 3] = "154.1(0-FF)";
			array[1, 4] = "192.8(0-FF)";
			array[1, 5] = "254.1(0-FF)";
			array[1, 6] = "023N(0-FF)";
			array[1, 7] = "MEV(0-FF)";
			AdjWin.DataGridSubDevName = array;
			array = new string[2, 3];
			array[0, 0] = "频率";
			array[0, 1] = "DTMF(0-FF)";
			array[0, 2] = "1750(0-FF)";
			array[1, 0] = "频率";
			array[1, 1] = "DTMF(0-FF)";
			array[1, 2] = "1750(0-FF)";
			AdjWin.DataGridToneDevName = array;
			array = new string[2, 5];
			array[0, 0] = "频率";
			array[0, 1] = "Disc增益db";
			array[0, 2] = "Audio增益db";
			array[0, 3] = "Disc微调 (0-2A73)";
			array[0, 4] = "Audio微调 (0-2A73)";
			array[1, 0] = "频率";
			array[1, 1] = "Disc增益db";
			array[1, 2] = "Audio增益db";
			array[1, 3] = "Disc微调 (0-2A73)";
			array[1, 4] = "Audio微调 (0-2A73)";
			AdjWin.DataGridRxTestName = array;
			array = new string[2, 5];
			array[0, 0] = "频率";
			array[0, 1] = "W Sql1(0-FF)";
			array[0, 2] = "W Sql9(0-FF)";
			array[0, 3] = "N Sql1(0-FF)";
			array[0, 4] = "N Sql9(0-FF)";
			array[1, 0] = "频率";
			array[1, 1] = "W Sql1(0-FF)";
			array[1, 2] = "W Sql9(0-FF)";
			array[1, 3] = "N Sql1(0-FF)";
			array[1, 4] = "N Sql9(0-FF)";
			AdjWin.DataGridSqlName = array;
			array = new string[2, 3];
			array[0, 0] = "频率";
			array[0, 1] = "RSSI 1(0-FF)";
			array[0, 2] = "RSSI 9(0-FF)";
			array[1, 0] = "频率";
			array[1, 1] = "RSSI 1(0-FF)";
			array[1, 2] = "RSSI 9(0-FF)";
			AdjWin.DataGridRSSIName = array;
			array = new string[2, 2];
			array[0, 0] = "频率";
			array[0, 1] = "频率校准(0-FF)";
			array[1, 0] = "Fre ";
			array[1, 1] = "Fre Adj(0-FF) ";
			AdjWin.DataGridFreAdjName = array;
			AdjWin.ConTableLength = new int[]
			{
				336,
				16,
				0,
				0,
				1216,
				96,
				496,
				0,
				1
			};
		}

		// Token: 0x040007BF RID: 1983
		public bool GbFirstchg = true;

		// Token: 0x040007C0 RID: 1984
		public bool GbTxmodEn = false;

		// Token: 0x040007C1 RID: 1985
		public bool GbRxmodEn = false;

		// Token: 0x040007C2 RID: 1986
		private string GiFilePath;

		// Token: 0x040007C3 RID: 1987
		private bool GbAdjEn = false;

		// Token: 0x040007C4 RID: 1988
		private bool GbFirstSet = false;

		// Token: 0x040007C5 RID: 1989
		private bool GbOtherAdj = false;

		// Token: 0x040007C6 RID: 1990
		private Label[] Label_Arr;

		// Token: 0x040007C7 RID: 1991
		private ComboBox[] ComboBoxl_Arr;

		// Token: 0x040007C8 RID: 1992
		private TextBox[] TextBoxl_Arr;

		// Token: 0x040007C9 RID: 1993
		private CheckBox[] CheckBox_Arr;

		// Token: 0x040007CA RID: 1994
		private GroupBox[] GroupBox_Arr;

		// Token: 0x040007CB RID: 1995
		private Button[] Button_Arr;

		// Token: 0x040007CC RID: 1996
		private NumericUpDown[] numericUpDow_Arr;

		// Token: 0x040007CD RID: 1997
		private DataGridView[] DataGridView_Arr;

		// Token: 0x040007CE RID: 1998
		private int GbCommDelay = 15;

		// Token: 0x040007CF RID: 1999
		private static System.Timers.Timer aTimer1;

		// Token: 0x040007D0 RID: 2000
		private static System.Timers.Timer aTimer2;

		// Token: 0x040007D1 RID: 2001
		public static string[,] DataGridButtonName;

		// Token: 0x040007D2 RID: 2002
		public static string[,] DataGridPowName;

		// Token: 0x040007D3 RID: 2003
		public static string[,] DataGridTuneName;

		// Token: 0x040007D4 RID: 2004
		public static string[,] DataGridTxDevName;

		// Token: 0x040007D5 RID: 2005
		public static string[,] DataGridSubDevName;

		// Token: 0x040007D6 RID: 2006
		public static string[,] DataGridToneDevName;

		// Token: 0x040007D7 RID: 2007
		public static string[,] DataGridRxTestName;

		// Token: 0x040007D8 RID: 2008
		public static string[,] DataGridSqlName;

		// Token: 0x040007D9 RID: 2009
		public static string[,] DataGridRSSIName;

		// Token: 0x040007DA RID: 2010
		public static string[,] DataGridFreAdjName;

		// Token: 0x040007DB RID: 2011
		private string[] StrRssiFre = new string[]
		{
			"145.02500",
			"245.02500",
			"345.02500",
			"445.02500",
			"545.02500",
			"645.02500",
			"745.02500",
			"845.02500"
		};

		// Token: 0x040007DC RID: 2012
		private string[,] MessBoxName;

		// Token: 0x040007DD RID: 2013
		private string[] RadioType;

		// Token: 0x040007DE RID: 2014
		private int[] ConTestTableAdd_CHG;

		// Token: 0x040007DF RID: 2015
		private string[] SubFreTabStr;

		// Token: 0x040007E0 RID: 2016
		private int ConGrid1;

		// Token: 0x040007E1 RID: 2017
		private int ConGrid2;

		// Token: 0x040007E2 RID: 2018
		private int ConGrid3;

		// Token: 0x040007E3 RID: 2019
		private int ConGrid4;

		// Token: 0x040007E4 RID: 2020
		private int ConGrid5;

		// Token: 0x040007E5 RID: 2021
		private int ConGrid6;

		// Token: 0x040007E6 RID: 2022
		private int ConGrid7;

		// Token: 0x040007E7 RID: 2023
		private int ConGrid8;

		// Token: 0x040007E8 RID: 2024
		private int ConGrid9;

		// Token: 0x040007E9 RID: 2025
		public static int[] ConTableLength;

		// Token: 0x040007EA RID: 2026
		private double ConDatastr;

		// Token: 0x040007EB RID: 2027
		private double ConDataMax;

		// Token: 0x040007EC RID: 2028
		private int ConOneTmReadCt;

		// Token: 0x040007ED RID: 2029
		private int ConOneTmWriteCt;

		// Token: 0x040007EE RID: 2030
		private int ConTetBegAdd;

		// Token: 0x040007EF RID: 2031
		private int ConAllTetBegAdd;

		// Token: 0x040007F0 RID: 2032
		private int ConMaxStopAdd1;

		// Token: 0x040007F1 RID: 2033
		private int ConMaxStopAdd;

		// Token: 0x040007F2 RID: 2034
		private int ConTestBand1Tm;

		// Token: 0x040007F3 RID: 2035
		private int ConTestBand2Tm;

		// Token: 0x040007F4 RID: 2036
		private int ConTestBand3Tm;

		// Token: 0x040007F5 RID: 2037
		private int ConTestReadDataTm;

		// Token: 0x040007F6 RID: 2038
		private int ConTestWriteDataTm;

		// Token: 0x040007F7 RID: 2039
		private int ConTalTm;

		// Token: 0x040007F8 RID: 2040
		private int GiBegCol;

		// Token: 0x040007F9 RID: 2041
		private int GiSetCol;

		// Token: 0x040007FA RID: 2042
		private int GiSetRow;

		// Token: 0x040007FB RID: 2043
		private int RxCT;

		// Token: 0x040007FC RID: 2044
		public string GiFilePathName;

		// Token: 0x040007FD RID: 2045
		private string GiCurrDataBuf;

		// Token: 0x040007FE RID: 2046
		private string GiDefDataBuf;

		// Token: 0x040007FF RID: 2047
		private string ComTempStr;

		// Token: 0x04000800 RID: 2048
		private string[] WriteDataBuf;

		// Token: 0x04000801 RID: 2049
		private int CurrtabControl;

		// Token: 0x04000802 RID: 2050
		private bool GbWRCurreDataEn;

		// Token: 0x04000803 RID: 2051
		private bool OnlyOneLine;

		// Token: 0x04000804 RID: 2052
		private bool ComFail;

		// Token: 0x04000805 RID: 2053
		private bool GbTestMod;

		// Token: 0x04000806 RID: 2054
		private int GbResSendTm;

		// Token: 0x04000807 RID: 2055
		private string CurrCommandStr;

		// Token: 0x04000808 RID: 2056
		private byte CurrSendByteCt;

		// Token: 0x04000809 RID: 2057
		private byte CurrAckByteCt;

		// Token: 0x0400080A RID: 2058
		private bool GbAtLineMod;

		// Token: 0x0400080B RID: 2059
		private bool GbItemAjdEn;

		// Token: 0x0400080C RID: 2060
		private bool Gb1750PttEn;

		// Token: 0x0400080D RID: 2061
		private bool GbAutoReadEn;

		// Token: 0x0400080E RID: 2062
		private string[,] ConStrTable;

		// Token: 0x0400080F RID: 2063
		private int[] ConStrTableNum;

		// Token: 0x04000810 RID: 2064
		private int IicAddress;

		// Token: 0x04000811 RID: 2065
		private int GiTestWriteDataTm;

		// Token: 0x04000812 RID: 2066
		private int CurrentCom;

		// Token: 0x04000813 RID: 2067
		private int SendByte;

		// Token: 0x04000814 RID: 2068
		private int CurrAdjData;

		// Token: 0x04000815 RID: 2069
		private int CurrAdjItem;

		// Token: 0x04000816 RID: 2070
		private byte[] RxBuffer;

		// Token: 0x04000817 RID: 2071
		private byte CommuCt;

		// Token: 0x04000818 RID: 2072
		private byte CommuItem;

		// Token: 0x04000819 RID: 2073
		private byte ConItemNum;

		// Token: 0x0400081A RID: 2074
		private string ConEntTestCom;

		// Token: 0x0400081B RID: 2075
		private string ConExitTestCom;

		// Token: 0x0400081C RID: 2076
		private string ConWriTestCom;

		// Token: 0x0400081D RID: 2077
		private string ConExtWriModCom;

		// Token: 0x0400081E RID: 2078
		private string ConEntItemCom;

		// Token: 0x0400081F RID: 2079
		private string ConExitItemCom;

		// Token: 0x04000820 RID: 2080
		private string ConPttpressCom;

		// Token: 0x04000821 RID: 2081
		private string ConPttupCom;

		// Token: 0x04000822 RID: 2082
		private string ConTxReadCom;

		// Token: 0x04000823 RID: 2083
		private string ConTxWriteCom;

		// Token: 0x04000824 RID: 2084
		private string ConFreCom;

		// Token: 0x04000825 RID: 2085
		private string ConPowerCom;

		// Token: 0x04000826 RID: 2086
		private string ConTuneCom;

		// Token: 0x04000827 RID: 2087
		private string ConMicGainCom;

		// Token: 0x04000828 RID: 2088
		private string ConModGainCom;

		// Token: 0x04000829 RID: 2089
		private string ConMicDataCom;

		// Token: 0x0400082A RID: 2090
		private string ConModDataCom;

		// Token: 0x0400082B RID: 2091
		private string ConLimitCom;

		// Token: 0x0400082C RID: 2092
		private string ConCtcFrelistCom;

		// Token: 0x0400082D RID: 2093
		private string ConDcsFrelistCom;

		// Token: 0x0400082E RID: 2094
		private string ConCtcSubCom;

		// Token: 0x0400082F RID: 2095
		private string ConDcsSubCom;

		// Token: 0x04000830 RID: 2096
		private string ConMevDevCom;

		// Token: 0x04000831 RID: 2097
		private string Con1750DevCom;

		// Token: 0x04000832 RID: 2098
		private string ConDtmfDevCom;

		// Token: 0x04000833 RID: 2099
		private string ConDtmflistCom;

		// Token: 0x04000834 RID: 2100
		private string ConDiscGainCom;

		// Token: 0x04000835 RID: 2101
		private string ConAudioGainCom;

		// Token: 0x04000836 RID: 2102
		private string ConDiscDataCom;

		// Token: 0x04000837 RID: 2103
		private string ConMAudioataCom;

		// Token: 0x04000838 RID: 2104
		private string ConSetW_NCom;

		// Token: 0x04000839 RID: 2105
		private string ConReadSQlCom;

		// Token: 0x0400083A RID: 2106
		private string ConReadRssiCom;

		// Token: 0x0400083B RID: 2107
		private string ConReadBatCom;

		// Token: 0x0400083C RID: 2108
		private string ConTxCom;

		// Token: 0x0400083D RID: 2109
		private string ConRxCom;

		// Token: 0x0400083E RID: 2110
		private string ConSetFredCom;

		// Token: 0x0400083F RID: 2111
		private string ConAckCom;

		// Token: 0x04000840 RID: 2112
		private string ConReadDatAckCom;
	}
}
