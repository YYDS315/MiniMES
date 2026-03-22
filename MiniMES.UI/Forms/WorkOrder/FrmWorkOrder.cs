using MiniMES.BLL;
using MiniMES.Model;
using System;
using System.Windows.Forms;

namespace MiniMES.UI.Forms.WorkOrder
{
    public partial class FrmWorkOrder : Form
    {
        private readonly WorkOrderBLL _woBll = new WorkOrderBLL();
        private readonly MaterialBLL _matBll = new MaterialBLL();

        public FrmWorkOrder()
        {
            InitializeComponent();
        }

        private void FrmWorkOrder_Load(object sender, EventArgs e)
        {
            // 初始化日期控件，计划完成默认加7天
            dtpStart.Value = DateTime.Now.Date;
            dtpEnd.Value = DateTime.Now.Date.AddDays(7);
            
            // 绑定状态下拉框Tag值
            cboStatus.SelectedIndex = 0; // 默认选全部
            
            LoadMaterialCombo();
            LoadGrid();
        }

        /// <summary>
        /// 加载物料下拉框
        /// </summary>
        private void LoadMaterialCombo()
        {
            var materials = _matBll.GetAll();
            cboMaterial.DataSource = materials;
            cboMaterial.DisplayMember = "MatName";
            cboMaterial.ValueMember = "Id";
        }

        /// <summary>
        /// 加载工单列表
        /// </summary>
        private void LoadGrid()
        {
            string keyword = txtWoKeyword.Text.Trim();
            int status = -1;
            
            if (cboStatus.SelectedIndex > 0)
            {
                // 状态值对应：0待下达,1已下达,2生产中,3已完成,4关闭
                status = cboStatus.SelectedIndex - 1;
            }

            var list = _woBll.GetAll(keyword, status);
            dgvWo.DataSource = list;

            if (dgvWo.Columns.Count > 0)
            {
                // 隐藏不需要的列
                dgvWo.Columns["Id"].Visible = false;
                dgvWo.Columns["MatId"].Visible = false;
                dgvWo.Columns["IsDeleted"].Visible = false;
                dgvWo.Columns["CreateBy"].Visible = false;

                // 设置列标题和宽度
                dgvWo.Columns["WoNo"].HeaderText = "工单号";
                dgvWo.Columns["MatName"].HeaderText = "物料名称";
                dgvWo.Columns["PlanQty"].HeaderText = "计划数量";
                dgvWo.Columns["CompleteQty"].HeaderText = "已完成";
                dgvWo.Columns["CompleteRate"].HeaderText = "完工率";
                dgvWo.Columns["StatusText"].HeaderText = "状态";
                dgvWo.Columns["PlanStart"].HeaderText = "计划开始";
                dgvWo.Columns["PlanEnd"].HeaderText = "计划完成";
                dgvWo.Columns["ActualStart"].HeaderText = "实际开始";
                dgvWo.Columns["ActualEnd"].HeaderText = "实际完成";
                dgvWo.Columns["CreateTime"].HeaderText = "创建时间";

                dgvWo.Columns["WoNo"].Width = 120;
                dgvWo.Columns["MatName"].Width = 150;
                dgvWo.Columns["PlanQty"].Width = 80;
                dgvWo.Columns["CompleteQty"].Width = 80;
                dgvWo.Columns["CompleteRate"].Width = 80;
                dgvWo.Columns["StatusText"].Width = 80;
                dgvWo.Columns["PlanStart"].Width = 120;
                dgvWo.Columns["PlanEnd"].Width = 120;
                dgvWo.Columns["CreateTime"].Width = 120;
            }
        }

        private void btnCreate_Click(object sender, EventArgs e)
        {
            if (dtpEnd.Value.Date < dtpStart.Value.Date)
            {
                MessageBox.Show("计划完成日期不能早于开始日期", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (cboMaterial.SelectedValue == null)
            {
                MessageBox.Show("请选择物料", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var wo = new Model.WorkOrder
            {
                MatId = (int)cboMaterial.SelectedValue,
                PlanQty = (int)numPlanQty.Value,
                PlanStart = dtpStart.Value,
                PlanEnd = dtpEnd.Value,
                Remark = txtRemark.Text.Trim(),
                CreateBy = "admin"
            };

            var result = _woBll.Create(wo);
            if (result.ok)
            {
                MessageBox.Show(result.msg, "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadGrid();
                // 清空表单
                numPlanQty.Value = 1;
                txtRemark.Clear();
            }
            else
            {
                MessageBox.Show(result.msg, "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            LoadGrid();
        }

        #region 状态流转按钮
        private void btnIssue_Click(object sender, EventArgs e)
        {
            ChangeStatus("下达工单", (id, status) => _woBll.Issue(id, status), 0);
        }

        private void btnStart_Click(object sender, EventArgs e)
        {
            ChangeStatus("开始生产", (id, status) => _woBll.StartProd(id, status), 1);
        }

        private void btnFinish_Click(object sender, EventArgs e)
        {
            ChangeStatus("完成工单", (id, status) => _woBll.Finish(id, status), 2);
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            ChangeStatus("关闭工单", (id, status) => _woBll.Close(id, status), 3);
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvWo.CurrentRow == null)
            {
                MessageBox.Show("请选择要删除的工单", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var wo = (Model.WorkOrder)dgvWo.CurrentRow.DataBoundItem;
            if (wo.Status != 0)
            {
                MessageBox.Show("只有待下达状态的工单才能删除", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show($"确定要删除工单【{wo.WoNo}】吗？", "确认删除",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                _woBll.Delete(wo.Id);
                LoadGrid();
                MessageBox.Show("删除成功", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
        #endregion

        /// <summary>
        /// 公共状态变更方法
        /// </summary>
        /// <param name="actionName">操作名称</param>
        /// <param name="action">状态变更方法委托</param>
        /// <param name="requiredStatus">需要的当前状态</param>
        private void ChangeStatus(string actionName, Func<int, int, (bool ok, string msg)> action, int requiredStatus)
        {
            if (dgvWo.CurrentRow == null)
            {
                MessageBox.Show("请选择要操作的工单", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (dgvWo.CurrentRow.DataBoundItem is not Model.WorkOrder wo)
            {
                MessageBox.Show("选中行数据无效", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            
            if (wo.Status != requiredStatus)
            {
                MessageBox.Show($"当前工单状态不允许{actionName}", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var result = action(wo.Id, wo.Status);
            if (result.ok)
            {
                MessageBox.Show(result.msg, "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadGrid();
            }
            else
            {
                MessageBox.Show(result.msg, "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvWo_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            // 状态列背景色设置
            if (dgvWo.Columns[e.ColumnIndex].Name == "StatusText")
            {
                var status = (string)e.Value;
                if (status == "生产中")
                {
                    e.CellStyle.BackColor = global::System.Drawing.Color.LightBlue;
                }
                else if (status == "已完成")
                {
                    e.CellStyle.BackColor = global::System.Drawing.Color.LightGreen;
                }
            }
        }
    }
}
