using System;
using System.Drawing;
using System.Windows.Forms;
using MiniMES.BLL;
using EquipmentModel = MiniMES.Model.Equipment;

namespace MiniMES.UI.Forms.Equipment
{
    public partial class FrmEquipment : Form
    {
        private readonly EquipmentBLL _bll = new EquipmentBLL();
        private int _editId = 0;

        public FrmEquipment()
        {
            InitializeComponent();
        }

        private void FrmEquipment_Load(object sender, EventArgs e)
        {
            LoadGrid();
        }

        private void LoadGrid(string kw = "")
        {
            dgvEquipment.DataSource = null;
            var list = string.IsNullOrEmpty(kw) ? _bll.GetAll() : _bll.Search(kw);
            dgvEquipment.DataSource = list;

            if (dgvEquipment.Columns.Count > 0)
            {
                dgvEquipment.Columns["Id"].Visible = false;
                dgvEquipment.Columns["IsDeleted"].Visible = false;
                dgvEquipment.Columns["CreateBy"].Visible = false;
                dgvEquipment.Columns["Status"].Visible = false;
                
                dgvEquipment.Columns["EqCode"].HeaderText = "设备编码";
                dgvEquipment.Columns["EqName"].HeaderText = "设备名称";
                dgvEquipment.Columns["LineName"].HeaderText = "所在产线";
                dgvEquipment.Columns["StatusText"].HeaderText = "状态";
                dgvEquipment.Columns["CreateTime"].HeaderText = "创建时间";
            }

            // 遍历行设置背景色
            foreach (DataGridViewRow row in dgvEquipment.Rows)
            {
                if (row.DataBoundItem is EquipmentModel eq)
                {
                    switch (eq.Status)
                    {
                        case 1:
                            row.DefaultCellStyle.BackColor = Color.Honeydew;
                            break;
                        case 2:
                            row.DefaultCellStyle.BackColor = Color.LightYellow;
                            break;
                        case 3:
                            row.DefaultCellStyle.BackColor = Color.LightCoral;
                            break;
                    }
                }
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
            txtEqCode.Focus();
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dgvEquipment.CurrentRow == null)
            {
                MessageBox.Show("请选择要编辑的设备记录！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var row = dgvEquipment.CurrentRow.DataBoundItem as MiniMES.Model.Equipment;
            if (row == null) return;

            _editId = row.Id;
            txtEqCode.Text = row.EqCode;
            txtEqName.Text = row.EqName;
            txtLineName.Text = row.LineName ?? "";
            cboStatus.SelectedIndex = row.Status - 1;
            grpEdit.Visible = true;
            txtEqCode.Focus();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvEquipment.CurrentRow == null)
            {
                MessageBox.Show("请选择要删除的设备记录！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var row = dgvEquipment.CurrentRow.DataBoundItem as EquipmentModel;
            if (row == null) return;

            if (MessageBox.Show($"确定要删除设备【{row.EqCode} - {row.EqName}】吗？", "确认删除",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                _bll.Delete(row.Id);
                LoadGrid();
                MessageBox.Show("删除成功！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            var equipment = new MiniMES.Model.Equipment
            {
                Id = _editId,
                EqCode = txtEqCode.Text.Trim(),
                EqName = txtEqName.Text.Trim(),
                LineName = txtLineName.Text.Trim(),
                Status = cboStatus.SelectedIndex + 1,
                CreateBy = "admin"
            };

            (bool ok, string msg) result;
            if (_editId == 0)
            {
                result = _bll.Insert(equipment);
            }
            else
            {
                result = _bll.Update(equipment);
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

        private void dgvEquipment_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                btnEdit_Click(sender, e);
            }
        }

        private void ClearForm()
        {
            txtEqCode.Text = "";
            txtEqName.Text = "";
            txtLineName.Text = "";
            cboStatus.SelectedIndex = 0;
        }
    }
}
