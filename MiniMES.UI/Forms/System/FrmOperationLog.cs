using MiniMES.BLL;
using System;
using System.Windows.Forms;

namespace MiniMES.UI.Forms.System
{
    public partial class FrmOperationLog : Form
    {
        private readonly OperationLogBLL _bll = new OperationLogBLL();

        public FrmOperationLog()
        {
            InitializeComponent();
        }

        private void FrmOperationLog_Load(object sender, EventArgs e)
        {
            dtpStart.Value = DateTime.Now.AddDays(-7).Date;
            dtpEnd.Value = DateTime.Now.Date;

            // 动态加载模块下拉框
            var modules = _bll.GetModules();
            cboModule.DataSource = modules;
            cboModule.SelectedIndex = 0;

            LoadLog();
        }

        private void LoadLog()
        {
            var dt = _bll.GetList(dtpStart.Value, dtpEnd.Value, cboModule.Text);
            dgvLog.DataSource = dt;
        }

        private void btnQuery_Click(object sender, EventArgs e)
        {
            if (dtpEnd.Value.Date < dtpStart.Value.Date)
            {
                MessageBox.Show("结束日期不能早于开始日期！", "提示",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            LoadLog();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            dgvLog.DataSource = null;
        }
    }
}