using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace _8890DTest
{
	// Token: 0x02000010 RID: 16
	public partial class company_Information : Form
	{
		// Token: 0x060001A8 RID: 424 RVA: 0x0001ED00 File Offset: 0x0001CF00
		public company_Information()
		{
			string[,] array = new string[2, 5];
			array[0, 0] = "版本";
			array[0, 1] = "写频软件用于 ";
			array[0, 2] = "完成时间：";
			array[0, 3] = "警告版权所有(C)2016-2020，保留所有权利";
			array[0, 4] = "关于 ";
			array[1, 0] = "Ver:";
			array[1, 1] = "The SoftWare Apply For ";
			array[1, 2] = "Compelete Time:";
			array[1, 3] = "警告版权所有(C)2016-2020，保留所有权利";
			array[1, 4] = "About ";
			this.MessBoxName = array;
			this.components = null;
			//base..ctor();
			this.InitializeComponent();
			base.StartPosition = FormStartPosition.CenterScreen;
		}

		// Token: 0x060001A9 RID: 425 RVA: 0x0001EDC0 File Offset: 0x0001CFC0
		private void company_Information_Load(object sender, EventArgs e)
		{
			base.Icon = new Icon(Class1.MainFilePath + "logo.ico");
			this.label1.Text = Class1.RadioName;
			this.label2.Text = this.MessBoxName[Class1.English_En, 0] + Class1.SoftVer;
			this.label3.Text = this.MessBoxName[Class1.English_En, 1] + Class1.RadioName;
			this.label5.Text = this.MessBoxName[Class1.English_En, 2] + Class1.CompleteTime;
			this.Text = this.MessBoxName[Class1.English_En, 4];
			this.button1.Text = company_Information.Button_EngCh[Class1.English_En, 0];
			string filename = Class1.MainFilePath + "pictureBoxImag.jpg";
			this.pictureBox1.Image = Image.FromFile(filename);
		}

		// Token: 0x060001AA RID: 426 RVA: 0x0001EEC5 File Offset: 0x0001D0C5
		private void button1_Click(object sender, EventArgs e)
		{
			base.Close();
		}

		// Token: 0x060001AB RID: 427 RVA: 0x0001EECF File Offset: 0x0001D0CF
		private void label1_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x060001AC RID: 428 RVA: 0x0001EED2 File Offset: 0x0001D0D2
		private void label2_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x060001AD RID: 429 RVA: 0x0001EED5 File Offset: 0x0001D0D5
		private void label3_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x060001AE RID: 430 RVA: 0x0001EED8 File Offset: 0x0001D0D8
		private void label5_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x060001B1 RID: 433 RVA: 0x0001F408 File Offset: 0x0001D608
		// Note: this type is marked as 'beforefieldinit'.
		static company_Information()
		{
			string[,] array = new string[2, 2];
			array[0, 0] = "确定";
			array[0, 1] = "取消";
			array[1, 0] = "Enter";
			array[1, 1] = "Canel";
			company_Information.Button_EngCh = array;
		}

		// Token: 0x040001C3 RID: 451
		public static string Warning = "警告版权所有(C)2016-2020，保留所有权利";

		// Token: 0x040001C4 RID: 452
		private string[,] MessBoxName;

		// Token: 0x040001C5 RID: 453
		public static string[,] Button_EngCh;
	}
}
