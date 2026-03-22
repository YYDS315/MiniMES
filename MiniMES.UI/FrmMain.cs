using System;
using System.Windows.Forms;

namespace MiniMES.UI
{
    public partial class FrmMain : Form
    {
        public FrmMain()
        {
            InitializeComponent();
        }

        private void FrmMain_Load(object sender, EventArgs e)
        {
            timer1.Start();
            tslTime.Text = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            tslTime.Text = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
        }

        // 通用窗体打开方法，避免重复实例化
        private void OpenForm<T>() where T : Form, new()
        {
            foreach (Form child in this.MdiChildren)
            {
                if (child is T)
                {
                    child.Activate();
                    return;
                }
            }

            T form = new T
            {
                MdiParent = this,
                WindowState = FormWindowState.Maximized
            };
            form.Show();
        }

        // 基础档案菜单事件
        private void 物料管理ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenForm<Forms.Material.FrmMaterial>();
        }

        private void 工序管理ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenForm<Forms.Process.FrmProcess>();
        }

        private void 设备管理ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenForm<Forms.Equipment.FrmEquipment>();
        }

        // 生产管理菜单事件
        private void 工单管理ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenForm<Forms.WorkOrder.FrmWorkOrder>();
        }

        private void 过站报工ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenForm<Forms.Production.FrmReport>();
        }

        // 统计报表菜单事件
        private void 日产量报表ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenForm<Forms.Query.FrmDailyReport>();
        }

        // 系统管理菜单事件
        private void 操作日志ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenForm<Forms.System.FrmOperationLog>();
        }

        private void 退出系统ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("确定要退出系统吗？", "提示", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                Application.Exit();
            }
        }
    }
}
