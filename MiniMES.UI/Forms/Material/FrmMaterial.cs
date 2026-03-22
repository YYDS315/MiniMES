using MiniMES.BLL;
using MaterialModel = MiniMES.Model.Material;
using global::System.Windows.Forms;

namespace MiniMES.UI.Forms.Material
{
    public partial class FrmMaterial : Form
    {
        private int _editId = 0; // 0=新增模式，&gt;0=编辑模式
        private readonly MaterialBLL _bll = new MaterialBLL();

        public FrmMaterial()
        {
            InitializeComponent();
        }

        private void FrmMaterial_Load(object sender, EventArgs e)
        {
            LoadGrid();
        }

        /// <summary>
        /// 加载数据到DataGridView
        /// </summary>
        private void LoadGrid(string kw = "")
        {
            var list = _bll.Search(kw);
            dgvMaterial.DataSource = list;

            // 设置列标题和显示
            if (dgvMaterial.Columns.Count > 0)
            {
                dgvMaterial.Columns["Id"].Visible = false;
                dgvMaterial.Columns["IsDeleted"].Visible = false;
                dgvMaterial.Columns["CreateBy"].Visible = false;

                dgvMaterial.Columns["MatCode"].HeaderText = "物料编码";
                dgvMaterial.Columns["MatName"].HeaderText = "物料名称";
                dgvMaterial.Columns["Spec"].HeaderText = "规格型号";
                dgvMaterial.Columns["Unit"].HeaderText = "单位";
                dgvMaterial.Columns["CreateTime"].HeaderText = "创建时间";

                dgvMaterial.Columns["MatCode"].Width = 120;
                dgvMaterial.Columns["MatName"].Width = 150;
                dgvMaterial.Columns["Spec"].Width = 180;
                dgvMaterial.Columns["Unit"].Width = 80;
                dgvMaterial.Columns["CreateTime"].Width = 150;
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
            txtMatCode.Focus();
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dgvMaterial.CurrentRow == null)
            {
                MessageBox.Show("请选择要编辑的记录", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var material = (MaterialModel)dgvMaterial.CurrentRow.DataBoundItem;
            _editId = material.Id;
            txtMatCode.Text = material.MatCode;
            txtMatName.Text = material.MatName;
            txtSpec.Text = material.Spec;
            txtUnit.Text = material.Unit;
            grpEdit.Visible = true;
            txtMatCode.Focus();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvMaterial.CurrentRow == null)
            {
                MessageBox.Show("请选择要删除的记录", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var material = (MaterialModel)dgvMaterial.CurrentRow.DataBoundItem;
            if (MessageBox.Show($"确定要删除物料【{material.MatCode}-{material.MatName}】吗？", "确认删除", 
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                _bll.Delete(material.Id);
                LoadGrid();
                MessageBox.Show("删除成功", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            var material = new MaterialModel
            {
                Id = _editId,
                MatCode = txtMatCode.Text.Trim(),
                MatName = txtMatName.Text.Trim(),
                Spec = txtSpec.Text.Trim(),
                Unit = txtUnit.Text.Trim(),
                CreateBy = "admin"
            };

            (bool ok, string msg) result;
            if (_editId == 0)
            {
                result = _bll.Insert(material);
            }
            else
            {
                result = _bll.Update(material);
            }

            if (result.ok)
            {
                MessageBox.Show(result.msg, "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadGrid();
                grpEdit.Visible = false;
                ClearForm();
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

        private void dgvMaterial_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                btnEdit_Click(sender, e);
            }
        }

        /// <summary>
        /// 清空表单
        /// </summary>
        private void ClearForm()
        {
            txtMatCode.Clear();
            txtMatName.Clear();
            txtSpec.Clear();
            txtUnit.Clear();
        }
    }
}
