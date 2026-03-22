using global::System.ComponentModel;
using global::System.Windows.Forms;
using global::System.Drawing;

namespace MiniMES.UI.Forms.Material
{
    partial class FrmMaterial : Form
    {
        private IContainer components = null;
        private Panel panelTop;
        private Button btnDelete;
        private Button btnEdit;
        private Button btnAdd;
        private Button btnSearch;
        private TextBox txtKeyword;
        private Label label1;
        private DataGridView dgvMaterial;
        private GroupBox grpEdit;
        private Button btnCancel;
        private Button btnSave;
        private TextBox txtUnit;
        private Label label5;
        private TextBox txtSpec;
        private Label label4;
        private TextBox txtMatName;
        private Label label3;
        private TextBox txtMatCode;
        private Label label2;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.panelTop = new Panel();
            this.btnDelete = new Button();
            this.btnEdit = new Button();
            this.btnAdd = new Button();
            this.btnSearch = new Button();
            this.txtKeyword = new TextBox();
            this.label1 = new Label();
            this.dgvMaterial = new DataGridView();
            this.grpEdit = new GroupBox();
            this.btnCancel = new Button();
            this.btnSave = new Button();
            this.txtUnit = new TextBox();
            this.label5 = new Label();
            this.txtSpec = new TextBox();
            this.label4 = new Label();
            this.txtMatName = new TextBox();
            this.label3 = new Label();
            this.txtMatCode = new TextBox();
            this.label2 = new Label();
            this.panelTop.SuspendLayout();
            ((ISupportInitialize)(this.dgvMaterial)).BeginInit();
            this.grpEdit.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelTop
            // 
            this.panelTop.Controls.Add(this.btnDelete);
            this.panelTop.Controls.Add(this.btnEdit);
            this.panelTop.Controls.Add(this.btnAdd);
            this.panelTop.Controls.Add(this.btnSearch);
            this.panelTop.Controls.Add(this.txtKeyword);
            this.panelTop.Controls.Add(this.label1);
            this.panelTop.Dock = DockStyle.Top;
            this.panelTop.Location = new Point(0, 0);
            this.panelTop.Name = "panelTop";
            this.panelTop.Size = new Size(1000, 50);
            this.panelTop.TabIndex = 0;
            // 
            // btnDelete
            // 
            this.btnDelete.BackColor = Color.LightCoral;
            this.btnDelete.Location = new Point(520, 12);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new Size(80, 30);
            this.btnDelete.TabIndex = 5;
            this.btnDelete.Text = "删 除";
            this.btnDelete.UseVisualStyleBackColor = false;
            this.btnDelete.Click += new EventHandler(this.btnDelete_Click);
            // 
            // btnEdit
            // 
            this.btnEdit.Location = new Point(430, 12);
            this.btnEdit.Name = "btnEdit";
            this.btnEdit.Size = new Size(80, 30);
            this.btnEdit.TabIndex = 4;
            this.btnEdit.Text = "编 辑";
            this.btnEdit.UseVisualStyleBackColor = true;
            this.btnEdit.Click += new EventHandler(this.btnEdit_Click);
            // 
            // btnAdd
            // 
            this.btnAdd.BackColor = Color.LightGreen;
            this.btnAdd.Location = new Point(340, 12);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new Size(80, 30);
            this.btnAdd.TabIndex = 3;
            this.btnAdd.Text = "新 增";
            this.btnAdd.UseVisualStyleBackColor = false;
            this.btnAdd.Click += new EventHandler(this.btnAdd_Click);
            // 
            // btnSearch
            // 
            this.btnSearch.Location = new Point(250, 12);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new Size(80, 30);
            this.btnSearch.TabIndex = 2;
            this.btnSearch.Text = "查 询";
            this.btnSearch.UseVisualStyleBackColor = true;
            this.btnSearch.Click += new EventHandler(this.btnSearch_Click);
            // 
            // txtKeyword
            // 
            this.txtKeyword.Location = new Point(80, 15);
            this.txtKeyword.Name = "txtKeyword";
            this.txtKeyword.Size = new Size(150, 23);
            this.txtKeyword.TabIndex = 1;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new Point(20, 18);
            this.label1.Name = "label1";
            this.label1.Size = new Size(56, 17);
            this.label1.TabIndex = 0;
            this.label1.Text = "关键字：";
            // 
            // dgvMaterial
            // 
            this.dgvMaterial.AllowUserToAddRows = false;
            this.dgvMaterial.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvMaterial.Dock = DockStyle.Fill;
            this.dgvMaterial.Location = new Point(0, 50);
            this.dgvMaterial.Name = "dgvMaterial";
            this.dgvMaterial.ReadOnly = true;
            this.dgvMaterial.RowHeadersVisible = false;
            this.dgvMaterial.RowTemplate.Height = 23;
            this.dgvMaterial.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvMaterial.Size = new Size(720, 550);
            this.dgvMaterial.TabIndex = 1;
            this.dgvMaterial.CellDoubleClick += new DataGridViewCellEventHandler(this.dgvMaterial_CellDoubleClick);
            // 
            // grpEdit
            // 
            this.grpEdit.Controls.Add(this.btnCancel);
            this.grpEdit.Controls.Add(this.btnSave);
            this.grpEdit.Controls.Add(this.txtUnit);
            this.grpEdit.Controls.Add(this.label5);
            this.grpEdit.Controls.Add(this.txtSpec);
            this.grpEdit.Controls.Add(this.label4);
            this.grpEdit.Controls.Add(this.txtMatName);
            this.grpEdit.Controls.Add(this.label3);
            this.grpEdit.Controls.Add(this.txtMatCode);
            this.grpEdit.Controls.Add(this.label2);
            this.grpEdit.Dock = DockStyle.Right;
            this.grpEdit.Location = new Point(720, 50);
            this.grpEdit.Name = "grpEdit";
            this.grpEdit.Size = new Size(280, 550);
            this.grpEdit.TabIndex = 2;
            this.grpEdit.TabStop = false;
            this.grpEdit.Text = "物料信息";
            this.grpEdit.Visible = false;
            // 
            // btnCancel
            // 
            this.btnCancel.Location = new Point(150, 220);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new Size(80, 30);
            this.btnCancel.TabIndex = 9;
            this.btnCancel.Text = "取 消";
            this.btnCancel.UseVisualStyleBackColor = true;
            this.btnCancel.Click += new EventHandler(this.btnCancel_Click);
            // 
            // btnSave
            // 
            this.btnSave.BackColor = Color.LightGreen;
            this.btnSave.Location = new Point(50, 220);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new Size(80, 30);
            this.btnSave.TabIndex = 8;
            this.btnSave.Text = "保 存";
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.Click += new EventHandler(this.btnSave_Click);
            // 
            // txtUnit
            // 
            this.txtUnit.Location = new Point(80, 160);
            this.txtUnit.Name = "txtUnit";
            this.txtUnit.Size = new Size(170, 23);
            this.txtUnit.TabIndex = 7;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new Point(30, 163);
            this.label5.Name = "label5";
            this.label5.Size = new Size(44, 17);
            this.label5.TabIndex = 6;
            this.label5.Text = "单位：";
            // 
            // txtSpec
            // 
            this.txtSpec.Location = new Point(80, 120);
            this.txtSpec.Name = "txtSpec";
            this.txtSpec.Size = new Size(170, 23);
            this.txtSpec.TabIndex = 5;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new Point(30, 123);
            this.label4.Name = "label4";
            this.label4.Size = new Size(44, 17);
            this.label4.TabIndex = 4;
            this.label4.Text = "规格：";
            // 
            // txtMatName
            // 
            this.txtMatName.Location = new Point(80, 80);
            this.txtMatName.Name = "txtMatName";
            this.txtMatName.Size = new Size(170, 23);
            this.txtMatName.TabIndex = 3;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new Point(6, 83);
            this.label3.Name = "label3";
            this.label3.Size = new Size(68, 17);
            this.label3.TabIndex = 2;
            this.label3.Text = "物料名称：";
            // 
            // txtMatCode
            // 
            this.txtMatCode.Location = new Point(80, 40);
            this.txtMatCode.Name = "txtMatCode";
            this.txtMatCode.Size = new Size(170, 23);
            this.txtMatCode.TabIndex = 1;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new Point(6, 43);
            this.label2.Name = "label2";
            this.label2.Size = new Size(68, 17);
            this.label2.TabIndex = 0;
            this.label2.Text = "物料编码：";
            // 
            // FrmMaterial
            // 
            this.AutoScaleDimensions = new SizeF(7F, 17F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(1000, 600);
            this.Controls.Add(this.dgvMaterial);
            this.Controls.Add(this.grpEdit);
            this.Controls.Add(this.panelTop);
            this.Font = new Font("微软雅黑", 9F, FontStyle.Regular, GraphicsUnit.Point);
            this.Margin = new Padding(4);
            this.Name = "FrmMaterial";
            this.Text = "物料管理";
            this.Load += new EventHandler(this.FrmMaterial_Load);
            this.panelTop.ResumeLayout(false);
            this.panelTop.PerformLayout();
            ((ISupportInitialize)(this.dgvMaterial)).EndInit();
            this.grpEdit.ResumeLayout(false);
            this.grpEdit.PerformLayout();
            this.ResumeLayout(false);

        }
    }
}
