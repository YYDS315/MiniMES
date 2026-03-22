using System;
using System.Windows.Forms;
using MiniMES.BLL;
using MiniMES.Model;

namespace MiniMES.UI.Forms.Process
{
    public partial class FrmProcess : Form
    {
        private readonly ProcessBLL _bll = new ProcessBLL();
        private int _editId = 0;

        public FrmProcess()
        {
            InitializeComponent();
        }

        private void FrmProcess_Load(object sender, EventArgs e)
        {
            LoadGrid();
        }

        private void LoadGrid(string kw = "")
        {
            dgvProcess.DataSource = null;
            var list = string.IsNullOrEmpty(kw) ? _bll.GetAll() : _bll.Search(kw);
            dgvProcess.DataSource = list;

            if (dgvProcess.Columns.Count > 0)
            {
                dgvProcess.Columns["Id"].Visible = false;
                dgvProcess.Columns["IsDeleted"].Visible = false;
                dgvProcess.Columns["CreateBy"].Visible = false;
                
                dgvProcess.Columns["ProcCode"].HeaderText = "工序编码";
                dgvProcess.Columns["ProcName"].HeaderText = "工序名称";
                dgvProcess.Columns["StdTime"].HeaderText = "标准工时(分钟)";
                dgvProcess.Columns["CreateTime"].HeaderText = "创建时间";
            }
        }

        private void txtKeyword_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btnSearch_Click(sender, e);
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            LoadGrid(txtKeyword.Text.Trim());
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            _editId = 0;
            ClearForm();
            grpEdit.Visible = true;
            txtProcCode.Focus();
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dgvProcess.CurrentRow == null)
            {
                MessageBox.Show("请选择要编辑的工序记录！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var row = dgvProcess.CurrentRow.DataBoundItem as MiniMES.Model.Process;
            if (row == null) return;

            _editId = row.Id;
            txtProcCode.Text = row.ProcCode;
            txtProcName.Text = row.ProcName;
            numStdTime.Value = (decimal)(row.StdTime ?? 0m);
            grpEdit.Visible = true;
            txtProcCode.Focus();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvProcess.CurrentRow == null)
            {
                MessageBox.Show("请选择要删除的工序记录！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var row = dgvProcess.CurrentRow.DataBoundItem as MiniMES.Model.Process;
            if (row == null) return;

            if (MessageBox.Show($"确定要删除工序【{row.ProcCode} - {row.ProcName}】吗？", "确认删除",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                _bll.Delete(row.Id);
                LoadGrid();
                MessageBox.Show("删除成功！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            var process = new MiniMES.Model.Process
            {
                Id = _editId,
                ProcCode = txtProcCode.Text.Trim(),
                ProcName = txtProcName.Text.Trim(),
                StdTime = numStdTime.Value,
                CreateBy = "admin"
            };

            (bool ok, string msg) result;
            if (_editId == 0)
            {
                result = _bll.Insert(process);
            }
            else
            {
                result = _bll.Update(process);
            }

            if (result.ok)
            {
                MessageBox.Show(result.msg, "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadGrid();
                ClearForm();
                grpEdit.Visible = false;
            }
            else
            {
                MessageBox.Show(result.msg, "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            grpEdit.Visible = false;
            ClearForm();
        }

        private void dgvProcess_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                btnEdit_Click(sender, e);
            }
        }

        private void ClearForm()
        {
            txtProcCode.Text = "";
            txtProcName.Text = "";
            numStdTime.Value = 0;
        }
    }
}
