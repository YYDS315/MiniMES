using MiniMES.BLL;
using MiniMES.Model;
using System;
using System.Windows.Forms;

namespace MiniMES.UI.Forms.Production
{
    public partial class FrmReport : Form
    {
        private readonly ReportRecordBLL _reportBll = new ReportRecordBLL();
        private readonly WorkOrderBLL _woBll = new WorkOrderBLL();
        private readonly ProcessBLL _procBll = new ProcessBLL();
        private readonly EquipmentBLL _eqBll = new EquipmentBLL();

        public FrmReport()
        {
            InitializeComponent();
        }

        private void FrmReport_Load(object sender, EventArgs e)
        {
            LoadWorkOrderCombo();
            LoadProcessCombo();
            LoadEquipmentCombo();
            UpdateGoodQty();
        }

        /// <summary>
        /// 加载生产中的工单下拉框
        /// </summary>
        private void LoadWorkOrderCombo()
        {
            // 只加载状态为2=生产中的工单
            var woList = _woBll.GetAll(status: 2);
            cboWo.DataSource = woList;
            cboWo.DisplayMember = "WoNo";
            cboWo.ValueMember = "Id";

            if (woList.Count > 0)
            {
                cboWo.SelectedIndex = 0;
                LoadHistory();
            }
        }

        /// <summary>
        /// 加载所有工序下拉框
        /// </summary>
        private void LoadProcessCombo()
        {
            var procList = _procBll.GetAll();
            cboProc.DataSource = procList;
            cboProc.DisplayMember = "ProcName";
            cboProc.ValueMember = "Id";
        }

        /// <summary>
        /// 加载正常状态的设备下拉框
        /// </summary>
        private void LoadEquipmentCombo()
        {
            var eqList = _eqBll.GetActive(); // 只加载status=1正常的设备
            cboEq.DataSource = eqList;
            cboEq.DisplayMember = "EqName";
            cboEq.ValueMember = "Id";
        }

        /// <summary>
        /// 加载当前工单的报工历史
        /// </summary>
        private void LoadHistory()
        {
            if (cboWo.SelectedValue == null)
                return;

            int woId = (int)cboWo.SelectedValue;
            var list = _reportBll.GetByWo(woId);
            dgvHistory.DataSource = list;

            if (dgvHistory.Columns.Count > 0)
            {
                // 隐藏不需要的列
                dgvHistory.Columns["Id"].Visible = false;
                dgvHistory.Columns["WoId"].Visible = false;
                dgvHistory.Columns["ProcId"].Visible = false;
                dgvHistory.Columns["EqId"].Visible = false;
                dgvHistory.Columns["IsDeleted"].Visible = false;
                dgvHistory.Columns["CreateBy"].Visible = false;

                // 设置列标题
                dgvHistory.Columns["WoNo"].HeaderText = "工单号";
                dgvHistory.Columns["ProcName"].HeaderText = "工序";
                dgvHistory.Columns["EqName"].HeaderText = "设备";
                dgvHistory.Columns["DoneQty"].HeaderText = "完工数";
                dgvHistory.Columns["DefectQty"].HeaderText = "不良数";
                dgvHistory.Columns["GoodQty"].HeaderText = "良品数";
                dgvHistory.Columns["Operator"].HeaderText = "操作人";
                dgvHistory.Columns["ReportTime"].HeaderText = "报工时间";
                dgvHistory.Columns["Remark"].HeaderText = "备注";

                dgvHistory.Columns["WoNo"].Width = 120;
                dgvHistory.Columns["ProcName"].Width = 120;
                dgvHistory.Columns["EqName"].Width = 120;
                dgvHistory.Columns["ReportTime"].Width = 150;
            }
        }

        /// <summary>
        /// 更新良品数量显示
        /// </summary>
        private void UpdateGoodQty()
        {
            int done = (int)numDone.Value;
            int defect = (int)numDefect.Value;
            int good = done - defect;

            lblGood.Text = good.ToString();

            if (defect > done)
            {
                lblGood.ForeColor = global::System.Drawing.Color.Red;
            }
            else
            {
                lblGood.ForeColor = global::System.Drawing.Color.Black;
            }
        }

        private void numDone_ValueChanged(object sender, EventArgs e)
        {
            UpdateGoodQty();
        }

        private void numDefect_ValueChanged(object sender, EventArgs e)
        {
            UpdateGoodQty();
        }

        private void cboWo_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadHistory();
        }

        private void btnSubmit_Click(object sender, EventArgs e)
        {
            if (cboWo.SelectedValue == null)
            {
                MessageBox.Show("请选择工单", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int done = (int)numDone.Value;
            int defect = (int)numDefect.Value;

            if (defect > done)
            {
                MessageBox.Show("不良数量不能大于完工数量", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtOperator.Text))
            {
                MessageBox.Show("请填写操作人", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var rec = new ReportRecord
            {
                WoId = (int)cboWo.SelectedValue,
                ProcId = (int)cboProc.SelectedValue,
                EqId = cboEq.SelectedValue is int eqId ? eqId : null,
                DoneQty = done,
                DefectQty = defect,
                GoodQty = done - defect,
                Operator = txtOperator.Text.Trim(),
                Remark = txtReportRemark.Text.Trim(),
                CreateBy = "admin"
            };

            var result = _reportBll.Submit(rec);
            if (result.ok)
            {
                MessageBox.Show($"报工成功！良品数：{rec.GoodQty}", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadHistory();
                // 重置表单
                numDone.Value = 1;
                numDefect.Value = 0;
                txtReportRemark.Clear();
            }
            else
            {
                MessageBox.Show(result.msg, "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
