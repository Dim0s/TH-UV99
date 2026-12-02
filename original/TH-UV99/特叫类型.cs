using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace _8890DTest
{
	// Token: 0x02000015 RID: 21
	public partial class 特叫类型 : Form
	{
		// Token: 0x06000296 RID: 662 RVA: 0x00049338 File Offset: 0x00047538
		public 特叫类型()
		{
			this.InitializeComponent();
			base.StartPosition = FormStartPosition.CenterScreen;
		}

		// Token: 0x06000297 RID: 663 RVA: 0x00049430 File Offset: 0x00047630
		private void load_GroupBox1Pro()
		{
			公共控件操作.Load_CmbBoxNPro(this.comboBox1, this.ConDtmfCh, 15);
			公共控件操作.load_CmbBoxNProEng_Ch1(this.comboBox2, 特叫类型.ConDtmfTxKind, 特叫类型.ConDtmfTxKind.GetLength(1) - 1);
			this.textBox2.Text = this.CallId_String;
			this.comboBox1.SelectedIndex = this.GiCurrCh;
			this.comboBox1.Enabled = false;
			this.comboBox2.SelectedIndex = this.GiKind;
			this.comboBox2.Enabled = false;
			if (2 == this.GiKind)
			{
				this.textBox1.Visible = true;
				this.label4.Visible = true;
				this.textBox1.Text = Class1.GBKTOHanzi_ChangePro(this.Inf_String);
			}
			else if (1 == this.GiKind)
			{
				this.textBox1.Visible = false;
				this.label4.Visible = false;
			}
		}

		// Token: 0x06000298 RID: 664 RVA: 0x00049534 File Offset: 0x00047734
		private void SetContrlAs_arrPro()
		{
			this.Label_Arr = new Label[5];
			this.Label_Arr[0] = this.label1;
			this.Label_Arr[1] = this.label2;
			this.Label_Arr[2] = this.label3;
			this.Label_Arr[3] = this.label4;
			this.Button_Arr = new Button[2];
			this.Button_Arr[0] = this.button1;
			this.Button_Arr[1] = this.button2;
		}

		// Token: 0x06000299 RID: 665 RVA: 0x000495B0 File Offset: 0x000477B0
		private void load_GroBox1_LabelPro()
		{
			for (int i = 0; i <= 3; i++)
			{
				this.Label_Arr[i].Text = 特叫类型.lableArrName[Class1.English_En, i];
			}
		}

		// Token: 0x0600029A RID: 666 RVA: 0x000495F4 File Offset: 0x000477F4
		private void load_GroBox1_ButtonPro()
		{
			for (int i = 0; i <= 1; i++)
			{
				this.Button_Arr[i].Text = 特叫类型.Button_EngCh[Class1.English_En, i];
			}
		}

		// Token: 0x0600029B RID: 667 RVA: 0x00049638 File Offset: 0x00047838
		private void 特叫类型_Load(object sender, EventArgs e)
		{
			base.Icon = new Icon(Class1.MainFilePath + "logo.ico");
			this.SetContrlAs_arrPro();
			this.load_GroBox1_LabelPro();
			this.load_GroBox1_ButtonPro();
			this.Text = 特叫类型.lableArrName[Class1.English_En, 4];
			this.load_GroupBox1Pro();
		}

		// Token: 0x0600029C RID: 668 RVA: 0x00049694 File Offset: 0x00047894
		private void button2_Click(object sender, EventArgs e)
		{
			if (this.Inf_String == "")
			{
				this.Inf_String = "313233";
			}
			if (this.CallId_String == "")
			{
				this.CallId_String = "001";
			}
			if (1 == this.GiKind)
			{
				Class1.GiDailData = this.CallId_String + this.Spilt_String + this.OwnId_String;
			}
			else if (2 == this.GiKind)
			{
				Class1.GiDailData = this.CallId_String + this.Spilt_String + this.Spilt_String + this.Inf_String;
			}
			base.Close();
		}

		// Token: 0x0600029D RID: 669 RVA: 0x00049754 File Offset: 0x00047954
		private void button1_Click(object sender, EventArgs e)
		{
			this.CallId_String = this.textBox2.Text;
			this.Inf_String = this.textBox1.Text;
			this.Inf_String = Class1.hanziTOGbk_ChangePro1(this.Inf_String);
			if (this.Inf_String == "")
			{
				this.Inf_String = "313233";
			}
			if (this.CallId_String == "")
			{
				this.CallId_String = "001";
			}
			if (1 == this.GiKind)
			{
				Class1.GiDailData = this.CallId_String + this.Spilt_String + this.OwnId_String;
				Class1.GiCallId = this.CallId_String;
			}
			else if (2 == this.GiKind)
			{
				Class1.GiDailData = this.CallId_String + this.Spilt_String + this.Spilt_String + this.Inf_String;
				Class1.GiCallId = this.CallId_String;
				Class1.GiInfData = this.Inf_String;
			}
			base.Close();
		}

		// Token: 0x0600029E RID: 670 RVA: 0x00049865 File Offset: 0x00047A65
		private void textBox1_KeyPress(object sender, KeyPressEventArgs e)
		{
			this.textBox1.MaxLength = Class1.InputLengthSetPro(this.textBox1.Text, this.MaxLength);
		}

		// Token: 0x0600029F RID: 671 RVA: 0x0004988C File Offset: 0x00047A8C
		// Note: this type is marked as 'beforefieldinit'.
		static 特叫类型()
		{
			string[,] array = new string[2, 3];
			array[0, 0] = "无";
			array[0, 1] = "ANI";
			array[0, 2] = "数传";
			array[1, 0] = "OFF. ";
			array[1, 1] = "ANI";
			array[1, 2] = "Send Message";
			特叫类型.ConDtmfTxKind = array;
			array = new string[2, 13];
			array[0, 0] = "序号";
			array[0, 1] = "呼叫类型";
			array[0, 2] = " 呼叫ID";
			array[0, 3] = "数传信息";
			array[0, 4] = "     特殊呼叫";
			array[0, 5] = "首位数码时间(MS)";
			array[0, 6] = "   自动复位时间(S)";
			array[0, 7] = " 选定信道";
			array[0, 8] = "PTT ID 类型";
			array[0, 9] = " PTT ID 开始";
			array[0, 10] = "PTT ID 结束";
			array[0, 11] = "   遥晕码";
			array[0, 12] = "   遥毙码";
			array[1, 0] = "  No";
			array[1, 1] = "Call Type";
			array[1, 2] = "Call ID";
			array[1, 3] = " Message";
			array[1, 4] = " Specical Call";
			array[1, 5] = " First Digit(MS)";
			array[1, 6] = "Auto Reset Time(S)";
			array[1, 7] = "Select Ch";
			array[1, 8] = "PTT ID Type";
			array[1, 9] = "PTT ID Begin";
			array[1, 10] = " PTT ID End";
			array[1, 11] = "Stun Code";
			array[1, 12] = "Kill Code";
			特叫类型.lableArrName = array;
			array = new string[2, 2];
			array[0, 0] = "确定";
			array[0, 1] = "取消";
			array[1, 0] = "Enter";
			array[1, 1] = "Cancel";
			特叫类型.Button_EngCh = array;
		}

		// Token: 0x0400032D RID: 813
		private string[] ConDtmfCh = new string[]
		{
			"M1",
			"M2",
			"M3",
			"M4",
			"M5",
			"M6",
			"M7",
			"M8",
			"M9",
			"M10",
			"M11",
			"M12",
			"M13",
			"M14",
			"M15",
			"M16"
		};

		// Token: 0x0400032E RID: 814
		public static string[,] ConDtmfTxKind;

		// Token: 0x0400032F RID: 815
		public static string[,] lableArrName;

		// Token: 0x04000330 RID: 816
		public static string[,] Button_EngCh;

		// Token: 0x04000331 RID: 817
		private Label[] Label_Arr;

		// Token: 0x04000332 RID: 818
		private ComboBox[] ComboBoxl_Arr;

		// Token: 0x04000333 RID: 819
		private TextBox[] TextBoxl_Arr;

		// Token: 0x04000334 RID: 820
		private CheckBox[] CheckBox_Arr;

		// Token: 0x04000335 RID: 821
		private GroupBox[] GroupBox_Arr;

		// Token: 0x04000336 RID: 822
		private Button[] Button_Arr;

		// Token: 0x04000337 RID: 823
		public int GiCurrCh;

		// Token: 0x04000338 RID: 824
		public int GiKind;

		// Token: 0x04000339 RID: 825
		public string Spilt_String = "*";

		// Token: 0x0400033A RID: 826
		public string OwnId_String = "";

		// Token: 0x0400033B RID: 827
		public string CallId_String = "";

		// Token: 0x0400033C RID: 828
		public string Inf_String = "";

		// Token: 0x0400033D RID: 829
		public int MaxLength = 4;
	}
}
