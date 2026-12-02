using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace _8890DTest
{
	// Token: 0x0200001E RID: 30
	public partial class 编程注意事项 : Form
	{
		// Token: 0x060003F6 RID: 1014 RVA: 0x000742D1 File Offset: 0x000724D1
		public 编程注意事项()
		{
			this.InitializeComponent();
		}

		// Token: 0x060003F7 RID: 1015 RVA: 0x000742EA File Offset: 0x000724EA
		private void 编程注意事项_Load(object sender, EventArgs e)
		{
			this.textBox1.Text = "编程注意事项1、在串口事件处理中（中断）改变除控件属性（串口控件外）必须通过跨线程操作。如 this.Invoke(new EventHandler(DisplayText))2、在串口事件处理中（中断）跨线程操作时，禁止关闭口串口否则会引起死机。3、串口属性serialPort1.RtsEnable = true  serialPort1.DtrEnable = true 必须视情况而开启，否则可能认写频线";
			this.textBox2.Text = "TreeView单击事件注意： 因为你每次在触发Click的时候Treeview选择的节点还是上次选中的节点如果你对同一节点点击两次以上就会显示正确的节点名称了！解决办法：原因是SelectedNode并不是你刚点上去的那个节点，而是之前选中的那一个。解决方法是在MouseDown事件里面写如下代码： if ((sender as TreeView) != null){treeView1.SelectedNode = treeView1.GetNodeAt(e.X, e.Y);}";
		}

		// Token: 0x060003F8 RID: 1016 RVA: 0x0007430F File Offset: 0x0007250F
		private void textBox1_TextChanged(object sender, EventArgs e)
		{
		}
	}
}
