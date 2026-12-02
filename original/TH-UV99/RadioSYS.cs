using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace _8890DTest
{
	// Token: 0x02000025 RID: 37
	public partial class RadioSYS : Form
	{
		// Token: 0x0600053E RID: 1342 RVA: 0x0009271C File Offset: 0x0009091C
		public RadioSYS()
		{
			string[,] array = new string[2, 3];
			array[0, 0] = "当前频率超出范围，请重新输入！[";
			array[0, 1] = "第";
			array[0, 2] = "行数据非法！";
			array[1, 0] = "Frequency Out Off Rang  [";
			array[1, 1] = "No:";
			array[1, 2] = "Line Data Error!";
			this.MessBoxName = array;
			this.GbChChangeen = false;
			this.components = null;
			//base..ctor();
			this.InitializeComponent();
			base.StartPosition = FormStartPosition.CenterScreen;
		}

		// Token: 0x0600053F RID: 1343 RVA: 0x000927B8 File Offset: 0x000909B8
		private void SetContrlAs_arrPro()
		{
			this.Label_Arr = new Label[37];
			this.Label_Arr[0] = this.label1;
			this.Label_Arr[1] = this.label2;
			this.Label_Arr[2] = this.label3;
			this.Label_Arr[3] = this.label4;
			this.Label_Arr[4] = this.label5;
			this.Label_Arr[5] = this.label6;
			this.Label_Arr[6] = this.label7;
			this.Label_Arr[7] = this.label8;
			this.Label_Arr[8] = this.label9;
			this.Label_Arr[9] = this.label10;
			this.Label_Arr[10] = this.label11;
			this.Label_Arr[11] = this.label12;
			this.Label_Arr[12] = this.label13;
			this.Label_Arr[13] = this.label14;
			this.Label_Arr[14] = this.label15;
			this.Label_Arr[15] = this.label16;
			this.Label_Arr[16] = this.label17;
			this.Label_Arr[17] = this.label18;
			this.Label_Arr[18] = this.label19;
			this.Label_Arr[19] = this.label20;
			this.Label_Arr[20] = this.label21;
			this.Label_Arr[21] = this.label22;
			this.Label_Arr[22] = this.label23;
			this.Label_Arr[23] = this.label24;
			this.Label_Arr[24] = this.label25;
			this.Label_Arr[25] = this.label26;
			this.Label_Arr[26] = this.label27;
			this.Label_Arr[27] = this.label28;
			this.TextBoxl_Arr = new TextBox[24];
			this.TextBoxl_Arr[0] = this.textBox1;
			this.TextBoxl_Arr[1] = this.textBox2;
			this.TextBoxl_Arr[2] = this.textBox3;
			this.TextBoxl_Arr[3] = this.textBox4;
			this.TextBoxl_Arr[4] = this.textBox5;
			this.TextBoxl_Arr[5] = this.textBox6;
			this.TextBoxl_Arr[6] = this.textBox7;
			this.TextBoxl_Arr[7] = this.textBox8;
			this.TextBoxl_Arr[8] = this.textBox9;
			this.TextBoxl_Arr[9] = this.textBox10;
			this.TextBoxl_Arr[10] = this.textBox11;
			this.TextBoxl_Arr[11] = this.textBox12;
			this.TextBoxl_Arr[12] = this.textBox13;
			this.TextBoxl_Arr[13] = this.textBox14;
			this.TextBoxl_Arr[14] = this.textBox15;
			this.TextBoxl_Arr[15] = this.textBox16;
			this.TextBoxl_Arr[16] = this.textBox17;
			this.TextBoxl_Arr[17] = this.textBox18;
			this.TextBoxl_Arr[18] = this.textBox19;
			this.TextBoxl_Arr[19] = this.textBox20;
			this.TextBoxl_Arr[20] = this.textBox21;
			this.TextBoxl_Arr[21] = this.textBox22;
			this.TextBoxl_Arr[22] = this.textBox23;
			this.TextBoxl_Arr[23] = this.textBox24;
			this.Button_Arr = new Button[2];
			this.Button_Arr[0] = this.button1;
			this.Button_Arr[1] = this.button2;
		}

		// Token: 0x06000540 RID: 1344 RVA: 0x00092B04 File Offset: 0x00090D04
		private string GetOneRadioChStringPro(string[] n, int i)
		{
			int num = Class1.ConOneRadioChDatCt * i / Class1.ConOneRowDatCt;
			num += Class1.ConRadioBegAdd / Class1.ConOneRowDatCt;
			string text = n[Class1.FielBegRow + num];
			text = Class2.AutoAdd_n_Pro(text);
			string text2 = text.Substring(Class1.ConUseChDatSta + 1, text.Length - Class1.ConUseChDatSta - 1);
			text = n[Class1.FielBegRow + num + 1];
			text = Class2.AutoAdd_n_Pro(text);
			text2 += text.Substring(Class1.ConUseChDatSta + 1, text.Length - Class1.ConUseChDatSta - 1);
			num = Class1.ConOneRadioChDatCt * i % Class1.ConOneRowDatCt;
			num <<= 1;
			return text2.Substring(num, 2 * Class1.ConOneRadioChDatCt);
		}

		// Token: 0x06000541 RID: 1345 RVA: 0x00092BB8 File Offset: 0x00090DB8
		private void load_WinDisplayPro()
		{
			string text = "";
			byte[] array = new byte[4];
			int num = 24;
			string text2 = Class1.ReadFileDataPro(this.GiFileName);
			string[] array2 = text2.Split(new char[]
			{
				'\r'
			});
			for (int i = 0; i < num; i++)
			{
				try
				{
					string text3 = array2[Class1.FielBegRow + Class1.ConRadioEnableBegAdd / Class1.ConOneRowDatCt];
					text3 = Class2.AutoAdd_n_Pro(text3);
					int num2 = Class2.StringChUsefulPro(text3, i);
					if (num2 == 0)
					{
						text2 = "";
					}
					else
					{
						text2 = this.GetOneRadioChStringPro(array2, i);
					}
				}
				catch
				{
					text2 = "";
				}
				if (text2 != "")
				{
					try
					{
						text = text2.Substring(0, 8);
						text = Class2.StringChgPro(text, 4);
						text = Class2.StringChgFrePro(text, 5);
					}
					catch
					{
						text = "";
					}
				}
				else
				{
					text = "";
				}
				this.TextBoxl_Arr[i].Text = text;
			}
			try
			{
				int num2 = Class1.ConFMVfoBegAdd / Class1.ConOneRowDatCt;
				string text3 = array2[Class1.FielBegRow + num2];
				text3 = Class2.AutoAdd_n_Pro(text3);
				text2 = text3.Substring(Class1.ConUseChDatSta + 1, text3.Length - Class1.ConUseChDatSta - 1);
				int num3 = Class1.ConFMVfoBegAdd % Class1.ConOneRowDatCt;
				num3 <<= 1;
				text = text2.Substring(num3, 8);
				text = Class2.StringChgPro(text, 4);
				text = Class2.StringChgFrePro(text, 5);
			}
			catch
			{
				text = "90.4";
			}
			this.textBox25.Text = text;
		}

		// Token: 0x06000542 RID: 1346 RVA: 0x00092D78 File Offset: 0x00090F78
		private void RadioSYS_Load(object sender, EventArgs e)
		{
			base.Icon = new Icon(Class1.MainFilePath + "logo.ico");
			this.SetContrlAs_arrPro();
			for (int i = 0; i <= 1; i++)
			{
				this.Button_Arr[i].Text = RadioSYS.Button_EngCh[Class1.English_En, i];
			}
			for (int i = 0; i <= 23; i++)
			{
				this.Label_Arr[i].Text = RadioSYS.lableArrChannelName[Class1.English_En, 0] + (i + 1).ToString();
			}
			for (int i = 0; i <= 23; i++)
			{
				this.TextBoxl_Arr[i].Text = "";
			}
			for (int i = 24; i <= 27; i++)
			{
				this.Label_Arr[i].Text = RadioSYS.lableArrName[Class1.English_En, 0];
			}
			this.load_WinDisplayPro();
		}

		// Token: 0x06000543 RID: 1347 RVA: 0x00092E84 File Offset: 0x00091084
		private void SavRadioDatPro(string CurrStr, string FileName)
		{
			string text = Class1.ReadFileDataPro(FileName);
			string[] array = text.Split(new char[]
			{
				'\r'
			});
			string str = array[Class1.FielBegRow + Class1.ConRadioBegAdd / Class1.ConOneRowDatCt];
			str += array[Class1.FielBegRow + Class1.ConRadioBegAdd / Class1.ConOneRowDatCt + 1];
			str += array[Class1.FielBegRow + Class1.ConRadioBegAdd / Class1.ConOneRowDatCt + 2];
			Class1.SaveFileDataPro(FileName, array);
		}

		// Token: 0x06000544 RID: 1348 RVA: 0x00092F0C File Offset: 0x0009110C
		private void RadioChSavePro(string Chinf, string FileName)
		{
			string text = Class1.ReadFileDataPro(FileName);
			string[] array = text.Split(new char[]
			{
				'\r'
			});
			int num = Class1.FielBegRow + Class1.ConRadioBegAdd / Class1.ConOneRowDatCt;
			int i;
			string text2;
			for (i = 0; i <= 2; i++)
			{
				text2 = array[num + i];
				text2 = text2.Substring(0, Class1.ConUseChDatSta + 1);
				text2 += Chinf.Substring(i * 64, 64);
				array[num + i] = text2;
			}
			text2 = array[num + i];
			text2 = text2.Substring(0, Class1.ConUseChDatSta + 1) + Chinf.Substring(i * 64, 6) + text2.Substring(Class1.ConUseChDatSta + 1 + 6, text2.Length - (Class1.ConUseChDatSta + 1 + 6));
			array[num + i] = text2;
			Class1.SaveFileDataPro(FileName, array);
		}

		// Token: 0x06000545 RID: 1349 RVA: 0x00092FF0 File Offset: 0x000911F0
		private void RadioVFoSavePro(string Chinf, string FileName)
		{
			string text = Class1.ReadFileDataPro(FileName);
			string[] array = text.Split(new char[]
			{
				'\r'
			});
			int num = Class1.FielBegRow + Class1.ConFMVfoBegAdd / Class1.ConOneRowDatCt;
			int num2 = Class1.ConFMVfoBegAdd % Class1.ConOneRowDatCt;
			num2 <<= 1;
			string text2 = array[num];
			text2 = text2.Substring(0, Class1.ConUseChDatSta + 1 + num2) + Chinf + text2.Substring(Class1.ConUseChDatSta + 1 + num2 + 8, text2.Length - (Class1.ConUseChDatSta + 1 + num2 + 8));
			array[num] = text2;
			Class1.SaveFileDataPro(FileName, array);
		}

		// Token: 0x06000546 RID: 1350 RVA: 0x00093094 File Offset: 0x00091294
		private void SaveCurrenChData()
		{
			byte[] array = new byte[3];
			string text = "";
			string text2;
			for (int i = 0; i <= 23; i++)
			{
				text2 = this.TextBoxl_Arr[i].Text;
				if (text2 == "")
				{
					byte[] array2 = array;
					int num = i / 8;
					byte b = array2[num];
					byte b2 = 0;
					int num2 = i % 8;
                    array2[num] = (byte)(b | b2);
					text2 = "FFFFFFFF";
				}
				else
				{
					byte[] array3 = array;
					int num3 = i / 8;
					array3[num3] |= (byte)(1 << i % 8);
					text2 = Class2.ChgRxFreToDataPro(text2);
				}
				text += text2;
			}
			for (int i = 0; i <= 2; i++)
			{
				text2 = Class1.DataToHexStr((long)((ulong)array[i]));
				text += text2;
			}
			text = Class1.Chga_z_ToA_Z(text);
			this.RadioChSavePro(text, this.GiFileName);
			text2 = Class2.ChgRxFreToDataPro(this.textBox25.Text);
			text2 = Class1.Chga_z_ToA_Z(text2);
			this.RadioVFoSavePro(text2, this.GiFileName);
		}

		// Token: 0x06000547 RID: 1351 RVA: 0x000931AC File Offset: 0x000913AC
		private void button1_Click(object sender, EventArgs e)
		{
			base.Close();
			this.SaveCurrenChData();
		}

		// Token: 0x06000548 RID: 1352 RVA: 0x000931BD File Offset: 0x000913BD
		private void button2_Click(object sender, EventArgs e)
		{
			base.Close();
		}

		// Token: 0x06000549 RID: 1353 RVA: 0x000931C8 File Offset: 0x000913C8
		private string DataUseFulFreChk9(string StrTemp)
		{
			try
			{
				if (StrTemp == "")
				{
					return "BandOver";
				}
				StrTemp = Class2.DoubleDataChgPro(StrTemp);
				double num = Convert.ToDouble(StrTemp);
				num *= 100000.0;
				if (num < 6400000.0 || num > 10800000.0)
				{
					return "BandOver";
				}
				StrTemp = Class2.AutoAddFreBytePro(StrTemp);
			}
			catch
			{
				StrTemp = "";
			}
			return StrTemp;
		}

		// Token: 0x0600054A RID: 1354 RVA: 0x00093268 File Offset: 0x00091468
		private void textBoxX_KeyPress(object sender, KeyPressEventArgs e, TextBox TextBoxX)
		{
			bool handled = Class1.KeyUseFul0_9ChkPro(e.KeyChar);
			e.Handled = handled;
			if (e.KeyChar == '\r')
			{
				string text = TextBoxX.Text;
				text = this.DataUseFulFreChk9(text);
				if (text == "BandOver")
				{
					string text2 = this.MessBoxName[Class1.English_En, 0] + "64M,108M]";
					MessageBox.Show(text2, Class1.RadioName);
					text = this.GiRxFreTemp;
					text = text.Replace(",", ".");
					TextBoxX.Text = text;
					TextBoxX.SelectionLength = TextBoxX.Text.Length;
					TextBoxX.Focus();
				}
				else
				{
					this.button1.Focus();
				}
			}
		}

		// Token: 0x0600054B RID: 1355 RVA: 0x00093338 File Offset: 0x00091538
		private void textBoxX_Leave(object sender, EventArgs e, TextBox TextBoxX)
		{
			string text = TextBoxX.Text;
			int[] array = new int[3];
			int[] array2 = new int[3];
			int[] array3 = new int[3];
			int[] array4 = new int[3];
			if (!(text == ""))
			{
				text = this.DataUseFulFreChk9(text);
				if (text == "BandOver")
				{
					string text2 = this.MessBoxName[Class1.English_En, 0] + "64M,108M]";
					MessageBox.Show(text2, Class1.RadioName);
					text = this.GiRxFreTemp;
					text = text.Replace(",", ".");
					TextBoxX.Text = text;
					TextBoxX.SelectionLength = TextBoxX.Text.Length;
					TextBoxX.Focus();
				}
				else
				{
					text = text.Replace(",", ".");
					TextBoxX.Text = text;
					if (text == "")
					{
						if (text != this.GiRxFreTemp)
						{
							this.GbChChangeen = true;
						}
					}
					else if (text != this.GiRxFreTemp)
					{
						this.GbChChangeen = true;
					}
				}
			}
		}

		// Token: 0x0600054C RID: 1356 RVA: 0x0009347A File Offset: 0x0009167A
		private void textBoxX_Enter(object sender, EventArgs e, TextBox TextBoxX)
		{
			this.GiRxFreTemp = TextBoxX.Text;
		}

		// Token: 0x0600054D RID: 1357 RVA: 0x00093489 File Offset: 0x00091689
		private void textBox1_KeyPress(object sender, KeyPressEventArgs e)
		{
			this.textBoxX_KeyPress(sender, e, this.textBox1);
		}

		// Token: 0x0600054E RID: 1358 RVA: 0x0009349B File Offset: 0x0009169B
		private void textBox1_Leave(object sender, EventArgs e)
		{
			this.textBoxX_Leave(sender, e, this.textBox1);
		}

		// Token: 0x0600054F RID: 1359 RVA: 0x000934AD File Offset: 0x000916AD
		private void textBox1_Enter(object sender, EventArgs e)
		{
			this.textBoxX_Enter(sender, e, this.textBox1);
		}

		// Token: 0x06000550 RID: 1360 RVA: 0x000934BF File Offset: 0x000916BF
		private void textBox2_KeyPress(object sender, KeyPressEventArgs e)
		{
			this.textBoxX_KeyPress(sender, e, this.textBox2);
		}

		// Token: 0x06000551 RID: 1361 RVA: 0x000934D1 File Offset: 0x000916D1
		private void textBox3_KeyPress(object sender, KeyPressEventArgs e)
		{
			this.textBoxX_KeyPress(sender, e, this.textBox3);
		}

		// Token: 0x06000552 RID: 1362 RVA: 0x000934E3 File Offset: 0x000916E3
		private void textBox4_KeyPress(object sender, KeyPressEventArgs e)
		{
			this.textBoxX_KeyPress(sender, e, this.textBox4);
		}

		// Token: 0x06000553 RID: 1363 RVA: 0x000934F5 File Offset: 0x000916F5
		private void textBox5_KeyPress(object sender, KeyPressEventArgs e)
		{
			this.textBoxX_KeyPress(sender, e, this.textBox5);
		}

		// Token: 0x06000554 RID: 1364 RVA: 0x00093507 File Offset: 0x00091707
		private void textBox6_KeyPress(object sender, KeyPressEventArgs e)
		{
			this.textBoxX_KeyPress(sender, e, this.textBox6);
		}

		// Token: 0x06000555 RID: 1365 RVA: 0x00093519 File Offset: 0x00091719
		private void textBox7_KeyPress(object sender, KeyPressEventArgs e)
		{
			this.textBoxX_KeyPress(sender, e, this.textBox7);
		}

		// Token: 0x06000556 RID: 1366 RVA: 0x0009352B File Offset: 0x0009172B
		private void textBox8_KeyPress(object sender, KeyPressEventArgs e)
		{
			this.textBoxX_KeyPress(sender, e, this.textBox8);
		}

		// Token: 0x06000557 RID: 1367 RVA: 0x0009353D File Offset: 0x0009173D
		private void textBox9_KeyPress(object sender, KeyPressEventArgs e)
		{
			this.textBoxX_KeyPress(sender, e, this.textBox9);
		}

		// Token: 0x06000558 RID: 1368 RVA: 0x0009354F File Offset: 0x0009174F
		private void textBox10_KeyPress(object sender, KeyPressEventArgs e)
		{
			this.textBoxX_KeyPress(sender, e, this.textBox10);
		}

		// Token: 0x06000559 RID: 1369 RVA: 0x00093561 File Offset: 0x00091761
		private void textBox11_KeyPress(object sender, KeyPressEventArgs e)
		{
			this.textBoxX_KeyPress(sender, e, this.textBox11);
		}

		// Token: 0x0600055A RID: 1370 RVA: 0x00093573 File Offset: 0x00091773
		private void textBox12_KeyPress(object sender, KeyPressEventArgs e)
		{
			this.textBoxX_KeyPress(sender, e, this.textBox12);
		}

		// Token: 0x0600055B RID: 1371 RVA: 0x00093585 File Offset: 0x00091785
		private void textBox13_KeyPress(object sender, KeyPressEventArgs e)
		{
			this.textBoxX_KeyPress(sender, e, this.textBox13);
		}

		// Token: 0x0600055C RID: 1372 RVA: 0x00093597 File Offset: 0x00091797
		private void textBox14_KeyPress(object sender, KeyPressEventArgs e)
		{
			this.textBoxX_KeyPress(sender, e, this.textBox14);
		}

		// Token: 0x0600055D RID: 1373 RVA: 0x000935A9 File Offset: 0x000917A9
		private void textBox15_KeyPress(object sender, KeyPressEventArgs e)
		{
			this.textBoxX_KeyPress(sender, e, this.textBox15);
		}

		// Token: 0x0600055E RID: 1374 RVA: 0x000935BB File Offset: 0x000917BB
		private void textBox16_KeyPress(object sender, KeyPressEventArgs e)
		{
			this.textBoxX_KeyPress(sender, e, this.textBox16);
		}

		// Token: 0x0600055F RID: 1375 RVA: 0x000935CD File Offset: 0x000917CD
		private void textBox17_KeyPress(object sender, KeyPressEventArgs e)
		{
			this.textBoxX_KeyPress(sender, e, this.textBox17);
		}

		// Token: 0x06000560 RID: 1376 RVA: 0x000935DF File Offset: 0x000917DF
		private void textBox18_KeyPress(object sender, KeyPressEventArgs e)
		{
			this.textBoxX_KeyPress(sender, e, this.textBox18);
		}

		// Token: 0x06000561 RID: 1377 RVA: 0x000935F1 File Offset: 0x000917F1
		private void textBox19_KeyPress(object sender, KeyPressEventArgs e)
		{
			this.textBoxX_KeyPress(sender, e, this.textBox19);
		}

		// Token: 0x06000562 RID: 1378 RVA: 0x00093603 File Offset: 0x00091803
		private void textBox20_KeyPress(object sender, KeyPressEventArgs e)
		{
			this.textBoxX_KeyPress(sender, e, this.textBox20);
		}

		// Token: 0x06000563 RID: 1379 RVA: 0x00093615 File Offset: 0x00091815
		private void textBox21_KeyPress(object sender, KeyPressEventArgs e)
		{
			this.textBoxX_KeyPress(sender, e, this.textBox21);
		}

		// Token: 0x06000564 RID: 1380 RVA: 0x00093627 File Offset: 0x00091827
		private void textBox22_KeyPress(object sender, KeyPressEventArgs e)
		{
			this.textBoxX_KeyPress(sender, e, this.textBox22);
		}

		// Token: 0x06000565 RID: 1381 RVA: 0x00093639 File Offset: 0x00091839
		private void textBox23_KeyPress(object sender, KeyPressEventArgs e)
		{
			this.textBoxX_KeyPress(sender, e, this.textBox23);
		}

		// Token: 0x06000566 RID: 1382 RVA: 0x0009364B File Offset: 0x0009184B
		private void textBox24_KeyPress(object sender, KeyPressEventArgs e)
		{
			this.textBoxX_KeyPress(sender, e, this.textBox24);
		}

		// Token: 0x06000567 RID: 1383 RVA: 0x0009365D File Offset: 0x0009185D
		private void textBox2_Leave(object sender, EventArgs e)
		{
			this.textBoxX_Leave(sender, e, this.textBox2);
		}

		// Token: 0x06000568 RID: 1384 RVA: 0x0009366F File Offset: 0x0009186F
		private void textBox3_Leave(object sender, EventArgs e)
		{
			this.textBoxX_Leave(sender, e, this.textBox3);
		}

		// Token: 0x06000569 RID: 1385 RVA: 0x00093681 File Offset: 0x00091881
		private void textBox4_Leave(object sender, EventArgs e)
		{
			this.textBoxX_Leave(sender, e, this.textBox4);
		}

		// Token: 0x0600056A RID: 1386 RVA: 0x00093693 File Offset: 0x00091893
		private void textBox5_Leave(object sender, EventArgs e)
		{
			this.textBoxX_Leave(sender, e, this.textBox5);
		}

		// Token: 0x0600056B RID: 1387 RVA: 0x000936A5 File Offset: 0x000918A5
		private void textBox6_Leave(object sender, EventArgs e)
		{
			this.textBoxX_Leave(sender, e, this.textBox6);
		}

		// Token: 0x0600056C RID: 1388 RVA: 0x000936B7 File Offset: 0x000918B7
		private void textBox7_Leave(object sender, EventArgs e)
		{
			this.textBoxX_Leave(sender, e, this.textBox7);
		}

		// Token: 0x0600056D RID: 1389 RVA: 0x000936C9 File Offset: 0x000918C9
		private void textBox8_Leave(object sender, EventArgs e)
		{
			this.textBoxX_Leave(sender, e, this.textBox8);
		}

		// Token: 0x0600056E RID: 1390 RVA: 0x000936DB File Offset: 0x000918DB
		private void textBox9_Leave(object sender, EventArgs e)
		{
			this.textBoxX_Leave(sender, e, this.textBox9);
		}

		// Token: 0x0600056F RID: 1391 RVA: 0x000936ED File Offset: 0x000918ED
		private void textBox10_Leave(object sender, EventArgs e)
		{
			this.textBoxX_Leave(sender, e, this.textBox10);
		}

		// Token: 0x06000570 RID: 1392 RVA: 0x000936FF File Offset: 0x000918FF
		private void textBox11_Leave(object sender, EventArgs e)
		{
			this.textBoxX_Leave(sender, e, this.textBox11);
		}

		// Token: 0x06000571 RID: 1393 RVA: 0x00093711 File Offset: 0x00091911
		private void textBox12_Leave(object sender, EventArgs e)
		{
			this.textBoxX_Leave(sender, e, this.textBox12);
		}

		// Token: 0x06000572 RID: 1394 RVA: 0x00093723 File Offset: 0x00091923
		private void textBox13_Leave(object sender, EventArgs e)
		{
			this.textBoxX_Leave(sender, e, this.textBox13);
		}

		// Token: 0x06000573 RID: 1395 RVA: 0x00093735 File Offset: 0x00091935
		private void textBox14_Leave(object sender, EventArgs e)
		{
			this.textBoxX_Leave(sender, e, this.textBox14);
		}

		// Token: 0x06000574 RID: 1396 RVA: 0x00093747 File Offset: 0x00091947
		private void textBox15_Leave(object sender, EventArgs e)
		{
			this.textBoxX_Leave(sender, e, this.textBox15);
		}

		// Token: 0x06000575 RID: 1397 RVA: 0x00093759 File Offset: 0x00091959
		private void textBox16_Leave(object sender, EventArgs e)
		{
			this.textBoxX_Leave(sender, e, this.textBox16);
		}

		// Token: 0x06000576 RID: 1398 RVA: 0x0009376B File Offset: 0x0009196B
		private void textBox17_Leave(object sender, EventArgs e)
		{
			this.textBoxX_Leave(sender, e, this.textBox17);
		}

		// Token: 0x06000577 RID: 1399 RVA: 0x0009377D File Offset: 0x0009197D
		private void textBox18_Leave(object sender, EventArgs e)
		{
			this.textBoxX_Leave(sender, e, this.textBox18);
		}

		// Token: 0x06000578 RID: 1400 RVA: 0x0009378F File Offset: 0x0009198F
		private void textBox19_Leave(object sender, EventArgs e)
		{
			this.textBoxX_Leave(sender, e, this.textBox19);
		}

		// Token: 0x06000579 RID: 1401 RVA: 0x000937A1 File Offset: 0x000919A1
		private void textBox20_Leave(object sender, EventArgs e)
		{
			this.textBoxX_Leave(sender, e, this.textBox20);
		}

		// Token: 0x0600057A RID: 1402 RVA: 0x000937B3 File Offset: 0x000919B3
		private void textBox21_Leave(object sender, EventArgs e)
		{
			this.textBoxX_Leave(sender, e, this.textBox21);
		}

		// Token: 0x0600057B RID: 1403 RVA: 0x000937C5 File Offset: 0x000919C5
		private void textBox22_Leave(object sender, EventArgs e)
		{
			this.textBoxX_Leave(sender, e, this.textBox22);
		}

		// Token: 0x0600057C RID: 1404 RVA: 0x000937D7 File Offset: 0x000919D7
		private void textBox23_Leave(object sender, EventArgs e)
		{
			this.textBoxX_Leave(sender, e, this.textBox23);
		}

		// Token: 0x0600057D RID: 1405 RVA: 0x000937E9 File Offset: 0x000919E9
		private void textBox24_Leave(object sender, EventArgs e)
		{
			this.textBoxX_Leave(sender, e, this.textBox24);
		}

		// Token: 0x0600057E RID: 1406 RVA: 0x000937FB File Offset: 0x000919FB
		private void textBox2_Enter(object sender, EventArgs e)
		{
			this.textBoxX_Enter(sender, e, this.textBox2);
		}

		// Token: 0x0600057F RID: 1407 RVA: 0x0009380D File Offset: 0x00091A0D
		private void textBox3_Enter(object sender, EventArgs e)
		{
			this.textBoxX_Enter(sender, e, this.textBox3);
		}

		// Token: 0x06000580 RID: 1408 RVA: 0x0009381F File Offset: 0x00091A1F
		private void textBox4_Enter(object sender, EventArgs e)
		{
			this.textBoxX_Enter(sender, e, this.textBox4);
		}

		// Token: 0x06000581 RID: 1409 RVA: 0x00093831 File Offset: 0x00091A31
		private void textBox5_Enter(object sender, EventArgs e)
		{
			this.textBoxX_Enter(sender, e, this.textBox5);
		}

		// Token: 0x06000582 RID: 1410 RVA: 0x00093843 File Offset: 0x00091A43
		private void textBox6_Enter(object sender, EventArgs e)
		{
			this.textBoxX_Enter(sender, e, this.textBox6);
		}

		// Token: 0x06000583 RID: 1411 RVA: 0x00093855 File Offset: 0x00091A55
		private void textBox7_Enter(object sender, EventArgs e)
		{
			this.textBoxX_Enter(sender, e, this.textBox7);
		}

		// Token: 0x06000584 RID: 1412 RVA: 0x00093867 File Offset: 0x00091A67
		private void textBox8_Enter(object sender, EventArgs e)
		{
			this.textBoxX_Enter(sender, e, this.textBox8);
		}

		// Token: 0x06000585 RID: 1413 RVA: 0x00093879 File Offset: 0x00091A79
		private void textBox9_Enter(object sender, EventArgs e)
		{
			this.textBoxX_Enter(sender, e, this.textBox9);
		}

		// Token: 0x06000586 RID: 1414 RVA: 0x0009388B File Offset: 0x00091A8B
		private void textBox10_Enter(object sender, EventArgs e)
		{
			this.textBoxX_Enter(sender, e, this.textBox10);
		}

		// Token: 0x06000587 RID: 1415 RVA: 0x0009389D File Offset: 0x00091A9D
		private void textBox11_Enter(object sender, EventArgs e)
		{
			this.textBoxX_Enter(sender, e, this.textBox11);
		}

		// Token: 0x06000588 RID: 1416 RVA: 0x000938AF File Offset: 0x00091AAF
		private void textBox12_Enter(object sender, EventArgs e)
		{
			this.textBoxX_Enter(sender, e, this.textBox12);
		}

		// Token: 0x06000589 RID: 1417 RVA: 0x000938C1 File Offset: 0x00091AC1
		private void textBox13_Enter(object sender, EventArgs e)
		{
			this.textBoxX_Enter(sender, e, this.textBox13);
		}

		// Token: 0x0600058A RID: 1418 RVA: 0x000938D3 File Offset: 0x00091AD3
		private void textBox14_Enter(object sender, EventArgs e)
		{
			this.textBoxX_Enter(sender, e, this.textBox14);
		}

		// Token: 0x0600058B RID: 1419 RVA: 0x000938E5 File Offset: 0x00091AE5
		private void textBox15_Enter(object sender, EventArgs e)
		{
			this.textBoxX_Enter(sender, e, this.textBox15);
		}

		// Token: 0x0600058C RID: 1420 RVA: 0x000938F7 File Offset: 0x00091AF7
		private void textBox16_Enter(object sender, EventArgs e)
		{
			this.textBoxX_Enter(sender, e, this.textBox16);
		}

		// Token: 0x0600058D RID: 1421 RVA: 0x00093909 File Offset: 0x00091B09
		private void textBox17_Enter(object sender, EventArgs e)
		{
			this.textBoxX_Enter(sender, e, this.textBox17);
		}

		// Token: 0x0600058E RID: 1422 RVA: 0x0009391B File Offset: 0x00091B1B
		private void textBox18_Enter(object sender, EventArgs e)
		{
			this.textBoxX_Enter(sender, e, this.textBox18);
		}

		// Token: 0x0600058F RID: 1423 RVA: 0x0009392D File Offset: 0x00091B2D
		private void textBox19_Enter(object sender, EventArgs e)
		{
			this.textBoxX_Enter(sender, e, this.textBox19);
		}

		// Token: 0x06000590 RID: 1424 RVA: 0x0009393F File Offset: 0x00091B3F
		private void textBox20_Enter(object sender, EventArgs e)
		{
			this.textBoxX_Enter(sender, e, this.textBox20);
		}

		// Token: 0x06000591 RID: 1425 RVA: 0x00093951 File Offset: 0x00091B51
		private void textBox21_Enter(object sender, EventArgs e)
		{
			this.textBoxX_Enter(sender, e, this.textBox21);
		}

		// Token: 0x06000592 RID: 1426 RVA: 0x00093963 File Offset: 0x00091B63
		private void textBox22_Enter(object sender, EventArgs e)
		{
			this.textBoxX_Enter(sender, e, this.textBox22);
		}

		// Token: 0x06000593 RID: 1427 RVA: 0x00093975 File Offset: 0x00091B75
		private void textBox23_Enter(object sender, EventArgs e)
		{
			this.textBoxX_Enter(sender, e, this.textBox23);
		}

		// Token: 0x06000594 RID: 1428 RVA: 0x00093987 File Offset: 0x00091B87
		private void textBox24_Enter(object sender, EventArgs e)
		{
			this.textBoxX_Enter(sender, e, this.textBox24);
		}

		// Token: 0x06000595 RID: 1429 RVA: 0x00093999 File Offset: 0x00091B99
		private void textBox25_Enter(object sender, EventArgs e)
		{
			this.textBoxX_Enter(sender, e, this.textBox25);
		}

		// Token: 0x06000596 RID: 1430 RVA: 0x000939AB File Offset: 0x00091BAB
		private void textBox25_KeyPress(object sender, KeyPressEventArgs e)
		{
			this.textBoxX_KeyPress(sender, e, this.textBox25);
		}

		// Token: 0x06000597 RID: 1431 RVA: 0x000939BD File Offset: 0x00091BBD
		private void textBox25_Leave(object sender, EventArgs e)
		{
			this.textBoxX_Leave(sender, e, this.textBox25);
		}

		// Token: 0x0600059A RID: 1434 RVA: 0x0009606C File Offset: 0x0009426C
		// Note: this type is marked as 'beforefieldinit'.
		static RadioSYS()
		{
			string[,] array = new string[2, 15];
			array[0, 0] = "   频率(MHZ)  ";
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
			array[0, 12] = "DTMF PTTID";
			array[0, 13] = "5TONE PTTID";
			array[0, 14] = "扫描";
			array[1, 0] = "Frequency(MHZ)";
			array[1, 1] = "  Rx Fre";
			array[1, 2] = "  Tx Fre";
			array[1, 3] = "  Decode";
			array[1, 4] = "  Encode";
			array[1, 5] = "Scramble";
			array[1, 6] = "Power";
			array[1, 7] = "   B_Lock";
			array[1, 8] = "Step";
			array[1, 9] = "Wide";
			array[1, 10] = " Singnal";
			array[1, 11] = " Ch Name";
			array[1, 12] = "DTMF PTTID";
			array[1, 13] = "5TONE PTTID";
			array[1, 14] = "Scan";
			RadioSYS.lableArrName = array;
			array = new string[2, 1];
			array[0, 0] = "   信道";
			array[1, 0] = "Channel";
			RadioSYS.lableArrChannelName = array;
			array = new string[2, 3];
			array[0, 0] = "信道信息";
			array[0, 1] = "模拟";
			array[0, 2] = "数字";
			array[1, 0] = "Chanel Inf";
			array[1, 1] = "Analog";
			array[1, 2] = "Digital";
			RadioSYS.GroupBox_EngCh = array;
			array = new string[2, 2];
			array[0, 0] = "确定";
			array[0, 1] = "取消";
			array[1, 0] = "Enter";
			array[1, 1] = "Cancel";
			RadioSYS.Button_EngCh = array;
		}

		// Token: 0x04000967 RID: 2407
		public string GiFileName = "8890D_TempFile.icf";

		// Token: 0x04000968 RID: 2408
		public static string[,] lableArrName;

		// Token: 0x04000969 RID: 2409
		public static string[,] lableArrChannelName;

		// Token: 0x0400096A RID: 2410
		public static string[,] GroupBox_EngCh;

		// Token: 0x0400096B RID: 2411
		public static string[,] Button_EngCh;

		// Token: 0x0400096C RID: 2412
		private string[,] MessBoxName;

		// Token: 0x0400096D RID: 2413
		private Label[] Label_Arr;

		// Token: 0x0400096E RID: 2414
		private ComboBox[] ComboBoxl_Arr;

		// Token: 0x0400096F RID: 2415
		private TextBox[] TextBoxl_Arr;

		// Token: 0x04000970 RID: 2416
		private CheckBox[] CheckBox_Arr;

		// Token: 0x04000971 RID: 2417
		private GroupBox[] GroupBox_Arr;

		// Token: 0x04000972 RID: 2418
		private Button[] Button_Arr;

		// Token: 0x04000973 RID: 2419
		private string GiRxFreTemp;

		// Token: 0x04000974 RID: 2420
		public bool GbChChangeen;
	}
}
