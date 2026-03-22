using global::System.ComponentModel;
using global::System.Windows.Forms;

namespace MiniMES.UI.Forms.Equipment
{
    partial class FrmEquipment
    {
        private IContainer components = null;
        private Panel pnlTop;
        private Label lblKeyword;
        private TextBox txtKeyword;
        private Button btnSearch;
        private Button btnAdd;
        private Button btnEdit;
        private Button btnDelete;
        private DataGridView dgvEquipment;
        private GroupBox grpEdit;
        private Button btnCancel;
        private Button btnSave;
        private ComboBox cboStatus;
        private Label lblStatus;
        private TextBox txtLineName;
        private Label lblLineName;
        private TextBox txtEqName;
        private Label lblEqName;
        private TextBox txtEqCode;
        private Label lblEqCode;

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
            this.pnlTop = new Panel();
            this.lblKeyword = new Label();
            this.txtKeyword = new TextBox();
            this.btnSearch = new Button();
            this.btnAdd = new Button();
            this.btnEdit = new Button();
            this.btnDelete = new Button();
            this.dgvEquipment = new DataGridView();
            this.grpEdit = new GroupBox();
            this.btnCancel = new Button();
            this.btnSave = new Button();
            this.cboStatus = new ComboBox();
            this.lblStatus = new Label();
            this.txtLineName = new TextBox();
            this.lblLineName = new Label();
            this.txtEqName = new TextBox();
            this.lblEqName = new Label();
            this.txtEqCode = new TextBox();
            this.lblEqCode = new Label();
            this.pnlTop.SuspendLayout();
            ((ISupportInitialize)(this.dgvEquipment)).BeginInit();
            this.grpEdit.SuspendLayout();
            this.SuspendLayout();
            
            // pnlTop
            this.pnlTop.Controls.Add(this.lblKeyword);
            this.pnlTop.Controls.Add(this.txtKeyword);
            this.pnlTop.Controls.Add(this.btnSearch);
            this.pnlTop.Controls.Add(this.btnAdd);
            this.pnlTop.Controls.Add(this.btnEdit);
            this.pnlTop.Controls.Add(this.btnDelete);
            this.pnlTop.Dock = DockStyle.Top;
            this.pnlTop.Height = 45;
            this.pnlTop.Location = new global::System.Drawing.Point(0, 0);
            this.pnlTop.Name = "pnlTop";
            this.pnlTop.Size = new global::System.Drawing.Size(900, 45);
            this.pnlTop.TabIndex = 0;
            
            // lblKeyword
            this.lblKeyword.AutoSize = true;
            this.lblKeyword.Location = new global::System.Drawing.Point(8, 12);
            this.lblKeyword.Name = "lblKeyword";
            this.lblKeyword.Size = new global::System.Drawing.Size(56, 17);
            this.lblKeyword.TabIndex = 0;
            this.lblKeyword.Text = "关键字：";
            
            // txtKeyword
            this.txtKeyword.Location = new global::System.Drawing.Point(65, 9);
            this.txtKeyword.Name = "txtKeyword";
            this.txtKeyword.Size = new global::System.Drawing.Size(160, 23);
            this.txtKeyword.TabIndex = 1;
            this.txtKeyword.KeyDown += new KeyEventHandler(this.txtKeyword_KeyDown);
            
            // btnSearch
            this.btnSearch.Location = new global::System.Drawing.Point(238, 7);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new global::System.Drawing.Size(80, 30);
            this.btnSearch.TabIndex = 2;
            this.btnSearch.Text = "查  询";
            this.btnSearch.UseVisualStyleBackColor = true;
            this.btnSearch.Click += new global::System.EventHandler(this.btnSearch_Click);
            
            // btnAdd
            this.btnAdd.BackColor = global::System.Drawing.Color.LightGreen;
            this.btnAdd.Location = new global::System.Drawing.Point(328, 7);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new global::System.Drawing.Size(80, 30);
            this.btnAdd.TabIndex = 3;
            this.btnAdd.Text = "新  增";
            this.btnAdd.UseVisualStyleBackColor = false;
            this.btnAdd.Click += new global::System.EventHandler(this.btnAdd_Click);
            
            // btnEdit
            this.btnEdit.Location = new global::System.Drawing.Point(418, 7);
            this.btnEdit.Name = "btnEdit";
            this.btnEdit.Size = new global::System.Drawing.Size(80, 30);
            this.btnEdit.TabIndex = 4;
            this.btnEdit.Text = "编  辑";
            this.btnEdit.UseVisualStyleBackColor = true;
            this.btnEdit.Click += new global::System.EventHandler(this.btnEdit_Click);
            
            // btnDelete
            this.btnDelete.BackColor = global::System.Drawing.Color.LightCoral;
            this.btnDelete.Location = new global::System.Drawing.Point(508, 7);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new global::System.Drawing.Size(80, 30);
            this.btnDelete.TabIndex = 5;
            this.btnDelete.Text = "删  除";
            this.btnDelete.UseVisualStyleBackColor = false;
            this.btnDelete.Click += new global::System.EventHandler(this.btnDelete_Click);
            
            // dgvEquipment
            this.dgvEquipment.AllowUserToAddRows = false;
            this.dgvEquipment.AllowUserToDeleteRows = false;
            this.dgvEquipment.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvEquipment.Dock = DockStyle.Fill;
            this.dgvEquipment.Location = new global::System.Drawing.Point(0, 0);
            this.dgvEquipment.Name = "dgvEquipment";
            this.dgvEquipment.ReadOnly = true;
            this.dgvEquipment.RowHeadersVisible = false;
            this.dgvEquipment.RowTemplate.Height = 23;
            this.dgvEquipment.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvEquipment.Size = new global::System.Drawing.Size(630, 600);
            this.dgvEquipment.TabIndex = 1;
            this.dgvEquipment.CellDoubleClick += new DataGridViewCellEventHandler(this.dgvEquipment_CellDoubleClick);
            
            // grpEdit
            this.grpEdit.Controls.Add(this.btnCancel);
            this.grpEdit.Controls.Add(this.btnSave);
            this.grpEdit.Controls.Add(this.cboStatus);
            this.grpEdit.Controls.Add(this.lblStatus);
            this.grpEdit.Controls.Add(this.txtLineName);
            this.grpEdit.Controls.Add(this.lblLineName);
            this.grpEdit.Controls.Add(this.txtEqName);
            this.grpEdit.Controls.Add(this.lblEqName);
            this.grpEdit.Controls.Add(this.txtEqCode);
            this.grpEdit.Controls.Add(this.lblEqCode);
            this.grpEdit.Dock = DockStyle.Right;
            this.grpEdit.Location = new global::System.Drawing.Point(630, 0);
            this.grpEdit.Name = "grpEdit";
            this.grpEdit.Padding = new Padding(10);
            this.grpEdit.Size = new global::System.Drawing.Size(270, 600);
            this.grpEdit.TabIndex = 2;
            this.grpEdit.TabStop = false;
            this.grpEdit.Text = "设备信息";
            this.grpEdit.Visible = false;
            
            // lblEqCode
            this.lblEqCode.AutoSize = true;
            this.lblEqCode.Location = new global::System.Drawing.Point(10, 30);
            this.lblEqCode.Name = "lblEqCode";
            this.lblEqCode.Size = new global::System.Drawing.Size(68, 17);
            this.lblEqCode.TabIndex = 0;
            this.lblEqCode.Text = "设备编码：";
            
            // txtEqCode
            this.txtEqCode.Location = new global::System.Drawing.Point(90, 27);
            this.txtEqCode.Name = "txtEqCode";
            this.txtEqCode.Size = new global::System.Drawing.Size(160, 23);
            this.txtEqCode.TabIndex = 1;
            
            // lblEqName
            this.lblEqName.AutoSize = true;
            this.lblEqName.Location = new global::System.Drawing.Point(10, 70);
            this.lblEqName.Name = "lblEqName";
            this.lblEqName.Size = new global::System.Drawing.Size(68, 17);
            this.lblEqName.TabIndex = 2;
            this.lblEqName.Text = "设备名称：";
            
            // txtEqName
            this.txtEqName.Location = new global::System.Drawing.Point(90, 67);
            this.txtEqName.Name = "txtEqName";
            this.txtEqName.Size = new global::System.Drawing.Size(160, 23);
            this.txtEqName.TabIndex = 3;
            
            // lblLineName
            this.lblLineName.AutoSize = true;
            this.lblLineName.Location = new global::System.Drawing.Point(10, 110);
            this.lblLineName.Name = "lblLineName";
            this.lblLineName.Size = new global::System.Drawing.Size(68, 17);
            this.lblLineName.TabIndex = 4;
            this.lblLineName.Text = "所在产线：";
            
            // txtLineName
            this.txtLineName.Location = new global::System.Drawing.Point(90, 107);
            this.txtLineName.Name = "txtLineName";
            this.txtLineName.Size = new global::System.Drawing.Size(160, 23);
            this.txtLineName.TabIndex = 5;
            
            // lblStatus
            this.lblStatus.AutoSize = true;
            this.lblStatus.Location = new global::System.Drawing.Point(10, 150);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new global::System.Drawing.Size(68, 17);
            this.lblStatus.TabIndex = 6;
            this.lblStatus.Text = "设备状态：";
            
            // cboStatus
            this.cboStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cboStatus.FormattingEnabled = true;
            this.cboStatus.Items.AddRange(new object[] { "正常", "维修中", "停用" });
            this.cboStatus.Location = new global::System.Drawing.Point(90, 147);
            this.cboStatus.Name = "cboStatus";
            this.cboStatus.Size = new global::System.Drawing.Size(160, 25);
            this.cboStatus.TabIndex = 7;
            this.cboStatus.SelectedIndex = 0;
            
            // btnSave
            this.btnSave.BackColor = global::System.Drawing.Color.LightGreen;
            this.btnSave.Location = new global::System.Drawing.Point(20, 210);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new global::System.Drawing.Size(90, 30);
            this.btnSave.TabIndex = 8;
            this.btnSave.Text = "保  存";
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.Click += new global::System.EventHandler(this.btnSave_Click);
            
            // btnCancel
            this.btnCancel.Location = new global::System.Drawing.Point(140, 210);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new global::System.Drawing.Size(90, 30);
            this.btnCancel.TabIndex = 9;
            this.btnCancel.Text = "取  消";
            this.btnCancel.UseVisualStyleBackColor = true;
            this.btnCancel.Click += new global::System.EventHandler(this.btnCancel_Click);
            
            // FrmEquipment
            this.AutoScaleDimensions = new global::System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new global::System.Drawing.Size(900, 600);
            this.Name = "FrmEquipment";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "设备管理";
            this.Load += new global::System.EventHandler(this.FrmEquipment_Load);
            
            // 控件添加顺序必须严格按照要求
            this.Controls.Add(this.dgvEquipment);
            this.Controls.Add(this.grpEdit);
            this.Controls.Add(this.pnlTop);
            
            this.pnlTop.ResumeLayout(false);
            this.pnlTop.PerformLayout();
            ((ISupportInitialize)(this.dgvEquipment)).EndInit();
            this.grpEdit.ResumeLayout(false);
            this.grpEdit.PerformLayout();
            this.ResumeLayout(false);
        }
    }
}