using global::System.ComponentModel;
using global::System.Windows.Forms;
using global::System.Drawing;

namespace MiniMES.UI.Forms.Process
{
    partial class FrmProcess
    {
        private IContainer components = null;
        private Panel pnlTop;
        private Label lblKeyword;
        private TextBox txtKeyword;
        private Button btnSearch;
        private Button btnAdd;
        private Button btnEdit;
        private Button btnDelete;
        private DataGridView dgvProcess;
        private GroupBox grpEdit;
        private Button btnCancel;
        private Button btnSave;
        private NumericUpDown numStdTime;
        private Label lblStdTime;
        private TextBox txtProcName;
        private Label lblProcName;
        private TextBox txtProcCode;
        private Label lblProcCode;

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
            this.dgvProcess = new DataGridView();
            this.grpEdit = new GroupBox();
            this.btnCancel = new Button();
            this.btnSave = new Button();
            this.numStdTime = new NumericUpDown();
            this.lblStdTime = new Label();
            this.txtProcName = new TextBox();
            this.lblProcName = new Label();
            this.txtProcCode = new TextBox();
            this.lblProcCode = new Label();
            this.pnlTop.SuspendLayout();
            ((global::System.ComponentModel.ISupportInitialize)(this.dgvProcess)).BeginInit();
            this.grpEdit.SuspendLayout();
            ((global::System.ComponentModel.ISupportInitialize)(this.numStdTime)).BeginInit();
            this.SuspendLayout();

            // pnlTop
            this.pnlTop.Controls.Add(this.lblKeyword);
            this.pnlTop.Controls.Add(this.txtKeyword);
            this.pnlTop.Controls.Add(this.btnSearch);
            this.pnlTop.Controls.Add(this.btnAdd);
            this.pnlTop.Controls.Add(this.btnEdit);
            this.pnlTop.Controls.Add(this.btnDelete);
            this.pnlTop.Dock = global::System.Windows.Forms.DockStyle.Top;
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
            this.txtKeyword.KeyDown += new global::System.Windows.Forms.KeyEventHandler(this.txtKeyword_KeyDown);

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

            // dgvProcess
            this.dgvProcess.AllowUserToAddRows = false;
            this.dgvProcess.AllowUserToDeleteRows = false;
            this.dgvProcess.AutoSizeColumnsMode = global::System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvProcess.Dock = global::System.Windows.Forms.DockStyle.Fill;
            this.dgvProcess.Location = new global::System.Drawing.Point(0, 0);
            this.dgvProcess.Name = "dgvProcess";
            this.dgvProcess.ReadOnly = true;
            this.dgvProcess.RowHeadersVisible = false;
            this.dgvProcess.RowTemplate.Height = 23;
            this.dgvProcess.SelectionMode = global::System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvProcess.Size = new global::System.Drawing.Size(640, 600);
            this.dgvProcess.TabIndex = 1;
            this.dgvProcess.CellDoubleClick += new global::System.Windows.Forms.DataGridViewCellEventHandler(this.dgvProcess_CellDoubleClick);

            // grpEdit
            this.grpEdit.Controls.Add(this.btnCancel);
            this.grpEdit.Controls.Add(this.btnSave);
            this.grpEdit.Controls.Add(this.numStdTime);
            this.grpEdit.Controls.Add(this.lblStdTime);
            this.grpEdit.Controls.Add(this.txtProcName);
            this.grpEdit.Controls.Add(this.lblProcName);
            this.grpEdit.Controls.Add(this.txtProcCode);
            this.grpEdit.Controls.Add(this.lblProcCode);
            this.grpEdit.Dock = global::System.Windows.Forms.DockStyle.Right;
            this.grpEdit.Location = new global::System.Drawing.Point(640, 0);
            this.grpEdit.Name = "grpEdit";
            this.grpEdit.Padding = new global::System.Windows.Forms.Padding(10);
            this.grpEdit.Size = new global::System.Drawing.Size(260, 600);
            this.grpEdit.TabIndex = 2;
            this.grpEdit.TabStop = false;
            this.grpEdit.Text = "工序信息";
            this.grpEdit.Visible = false;

            // lblProcCode
            this.lblProcCode.AutoSize = true;
            this.lblProcCode.Location = new global::System.Drawing.Point(10, 30);
            this.lblProcCode.Name = "lblProcCode";
            this.lblProcCode.Size = new global::System.Drawing.Size(68, 17);
            this.lblProcCode.TabIndex = 0;
            this.lblProcCode.Text = "工序编码：";

            // txtProcCode
            this.txtProcCode.Location = new global::System.Drawing.Point(90, 27);
            this.txtProcCode.Name = "txtProcCode";
            this.txtProcCode.Size = new global::System.Drawing.Size(150, 23);
            this.txtProcCode.TabIndex = 1;

            // lblProcName
            this.lblProcName.AutoSize = true;
            this.lblProcName.Location = new global::System.Drawing.Point(10, 70);
            this.lblProcName.Name = "lblProcName";
            this.lblProcName.Size = new global::System.Drawing.Size(68, 17);
            this.lblProcName.TabIndex = 2;
            this.lblProcName.Text = "工序名称：";

            // txtProcName
            this.txtProcName.Location = new global::System.Drawing.Point(90, 67);
            this.txtProcName.Name = "txtProcName";
            this.txtProcName.Size = new global::System.Drawing.Size(150, 23);
            this.txtProcName.TabIndex = 3;

            // lblStdTime
            this.lblStdTime.AutoSize = true;
            this.lblStdTime.Location = new global::System.Drawing.Point(10, 110);
            this.lblStdTime.Name = "lblStdTime";
            this.lblStdTime.Size = new global::System.Drawing.Size(68, 17);
            this.lblStdTime.TabIndex = 4;
            this.lblStdTime.Text = "标准工时：";

            // numStdTime
            this.numStdTime.DecimalPlaces = 1;
            this.numStdTime.Location = new global::System.Drawing.Point(90, 107);
            this.numStdTime.Maximum = new decimal(new int[] { 9999, 0, 0, 0 });
            this.numStdTime.Name = "numStdTime";
            this.numStdTime.Size = new global::System.Drawing.Size(150, 23);
            this.numStdTime.TabIndex = 5;

            // btnSave
            this.btnSave.BackColor = global::System.Drawing.Color.LightGreen;
            this.btnSave.Location = new global::System.Drawing.Point(20, 170);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new global::System.Drawing.Size(90, 30);
            this.btnSave.TabIndex = 6;
            this.btnSave.Text = "保  存";
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.Click += new global::System.EventHandler(this.btnSave_Click);

            // btnCancel
            this.btnCancel.Location = new global::System.Drawing.Point(130, 170);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new global::System.Drawing.Size(90, 30);
            this.btnCancel.TabIndex = 7;
            this.btnCancel.Text = "取  消";
            this.btnCancel.UseVisualStyleBackColor = true;
            this.btnCancel.Click += new global::System.EventHandler(this.btnCancel_Click);

            // FrmProcess
            this.AutoScaleDimensions = new global::System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new global::System.Drawing.Size(900, 600);
            this.Name = "FrmProcess";
            this.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "工序管理";
            this.Load += new global::System.EventHandler(this.FrmProcess_Load);

            // 控件添加顺序
            this.Controls.Add(this.dgvProcess);
            this.Controls.Add(this.grpEdit);
            this.Controls.Add(this.pnlTop);

            this.pnlTop.ResumeLayout(false);
            this.pnlTop.PerformLayout();
            ((global::System.ComponentModel.ISupportInitialize)(this.dgvProcess)).EndInit();
            this.grpEdit.ResumeLayout(false);
            this.grpEdit.PerformLayout();
            ((global::System.ComponentModel.ISupportInitialize)(this.numStdTime)).EndInit();
            this.ResumeLayout(false);
        }
    }
}