using global::System.Windows.Forms;

namespace MiniMES.UI.Forms.WorkOrder
{
    partial class FrmWorkOrder : Form
    {
        /// &lt;summary&gt;
        /// Required designer variable.
        /// &lt;/summary&gt;
        private global::System.ComponentModel.IContainer components = null;

        /// &lt;summary&gt;
        /// Clean up any resources being used.
        /// &lt;/summary&gt;
        /// &lt;param name="disposing"&gt;true if managed resources should be disposed; otherwise, false.&lt;/param&gt;
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// &lt;summary&gt;
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// &lt;/summary&gt;
        private void InitializeComponent()
        {
            this.grpCreate = new GroupBox();
            this.btnCreate = new Button();
            this.txtRemark = new TextBox();
            this.label6 = new Label();
            this.dtpEnd = new DateTimePicker();
            this.label5 = new Label();
            this.dtpStart = new DateTimePicker();
            this.label4 = new Label();
            this.numPlanQty = new NumericUpDown();
            this.label3 = new Label();
            this.cboMaterial = new ComboBox();
            this.label2 = new Label();
            this.panelFilter = new Panel();
            this.btnSearch = new Button();
            this.cboStatus = new ComboBox();
            this.labelStatus = new Label();
            this.txtWoKeyword = new TextBox();
            this.label1 = new Label();
            this.dgvWo = new DataGridView();
            this.panelBottom = new Panel();
            this.btnDelete = new Button();
            this.btnClose = new Button();
            this.btnFinish = new Button();
            this.btnStart = new Button();
            this.btnIssue = new Button();
            this.grpCreate.SuspendLayout();
            ((global::System.ComponentModel.ISupportInitialize)(this.numPlanQty)).BeginInit();
            this.panelFilter.SuspendLayout();
            ((global::System.ComponentModel.ISupportInitialize)(this.dgvWo)).BeginInit();
            this.panelBottom.SuspendLayout();
            this.SuspendLayout();
            // 
            // grpCreate
            // 
            this.grpCreate.Controls.Add(this.btnCreate);
            this.grpCreate.Controls.Add(this.txtRemark);
            this.grpCreate.Controls.Add(this.label6);
            this.grpCreate.Controls.Add(this.dtpEnd);
            this.grpCreate.Controls.Add(this.label5);
            this.grpCreate.Controls.Add(this.dtpStart);
            this.grpCreate.Controls.Add(this.label4);
            this.grpCreate.Controls.Add(this.numPlanQty);
            this.grpCreate.Controls.Add(this.label3);
            this.grpCreate.Controls.Add(this.cboMaterial);
            this.grpCreate.Controls.Add(this.label2);
            this.grpCreate.Dock = DockStyle.Top;
            this.grpCreate.Location = new global::System.Drawing.Point(0, 0);
            this.grpCreate.Name = "grpCreate";
            this.grpCreate.Size = new global::System.Drawing.Size(1000, 120);
            this.grpCreate.TabIndex = 0;
            this.grpCreate.TabStop = false;
            this.grpCreate.Text = "创建工单";
            // 
            // btnCreate
            // 
            this.btnCreate.BackColor = global::System.Drawing.Color.LightGreen;
            this.btnCreate.Location = new global::System.Drawing.Point(870, 45);
            this.btnCreate.Name = "btnCreate";
            this.btnCreate.Size = new global::System.Drawing.Size(100, 35);
            this.btnCreate.TabIndex = 10;
            this.btnCreate.Text = "创建工单";
            this.btnCreate.UseVisualStyleBackColor = false;
            this.btnCreate.Click += new global::System.EventHandler(this.btnCreate_Click);
            // 
            // txtRemark
            // 
            this.txtRemark.Location = new global::System.Drawing.Point(660, 50);
            this.txtRemark.Name = "txtRemark";
            this.txtRemark.Size = new global::System.Drawing.Size(180, 23);
            this.txtRemark.TabIndex = 9;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new global::System.Drawing.Point(610, 53);
            this.label6.Name = "label6";
            this.label6.Size = new global::System.Drawing.Size(44, 17);
            this.label6.TabIndex = 8;
            this.label6.Text = "备注：";
            // 
            // dtpEnd
            // 
            this.dtpEnd.Location = new global::System.Drawing.Point(440, 50);
            this.dtpEnd.Name = "dtpEnd";
            this.dtpEnd.Size = new global::System.Drawing.Size(150, 23);
            this.dtpEnd.TabIndex = 7;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new global::System.Drawing.Point(360, 53);
            this.label5.Name = "label5";
            this.label5.Size = new global::System.Drawing.Size(80, 17);
            this.label5.TabIndex = 6;
            this.label5.Text = "计划完成：";
            // 
            // dtpStart
            // 
            this.dtpStart.Location = new global::System.Drawing.Point(200, 50);
            this.dtpStart.Name = "dtpStart";
            this.dtpStart.Size = new global::System.Drawing.Size(150, 23);
            this.dtpStart.TabIndex = 5;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new global::System.Drawing.Point(120, 53);
            this.label4.Name = "label4";
            this.label4.Size = new global::System.Drawing.Size(80, 17);
            this.label4.TabIndex = 4;
            this.label4.Text = "计划开始：";
            // 
            // numPlanQty
            // 
            this.numPlanQty.Location = new global::System.Drawing.Point(740, 45);
            this.numPlanQty.Maximum = new decimal(new int[] {
            99999,
            0,
            0,
            0});
            this.numPlanQty.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numPlanQty.Name = "numPlanQty";
            this.numPlanQty.Size = new global::System.Drawing.Size(100, 23);
            this.numPlanQty.TabIndex = 3;
            this.numPlanQty.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new global::System.Drawing.Point(680, 53);
            this.label3.Name = "label3";
            this.label3.Size = new global::System.Drawing.Size(68, 17);
            this.label3.TabIndex = 2;
            this.label3.Text = "计划数量：";
            // 
            // cboMaterial
            // 
            this.cboMaterial.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cboMaterial.FormattingEnabled = true;
            this.cboMaterial.Location = new global::System.Drawing.Point(70, 50);
            this.cboMaterial.Name = "cboMaterial";
            this.cboMaterial.Size = new global::System.Drawing.Size(150, 25);
            this.cboMaterial.TabIndex = 1;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new global::System.Drawing.Point(20, 53);
            this.label2.Name = "label2";
            this.label2.Size = new global::System.Drawing.Size(44, 17);
            this.label2.TabIndex = 0;
            this.label2.Text = "物料：";
            // 
            // panelFilter
            // 
            this.panelFilter.Controls.Add(this.btnSearch);
            this.panelFilter.Controls.Add(this.cboStatus);
            this.panelFilter.Controls.Add(this.labelStatus);
            this.panelFilter.Controls.Add(this.txtWoKeyword);
            this.panelFilter.Controls.Add(this.label1);
            this.panelFilter.Dock = DockStyle.Top;
            this.panelFilter.Location = new global::System.Drawing.Point(0, 120);
            this.panelFilter.Name = "panelFilter";
            this.panelFilter.Size = new global::System.Drawing.Size(1000, 50);
            this.panelFilter.TabIndex = 1;
            // 
            // btnSearch
            // 
            this.btnSearch.Location = new global::System.Drawing.Point(420, 12);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new global::System.Drawing.Size(80, 30);
            this.btnSearch.TabIndex = 4;
            this.btnSearch.Text = "查 询";
            this.btnSearch.UseVisualStyleBackColor = true;
            this.btnSearch.Click += new global::System.EventHandler(this.btnSearch_Click);
            // 
            // cboStatus
            // 
            this.cboStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cboStatus.FormattingEnabled = true;
            this.cboStatus.Items.AddRange(new object[] {
            "全部",
            "待下达",
            "已下达",
            "生产中",
            "已完成",
            "关闭"});
            this.cboStatus.Location = new global::System.Drawing.Point(300, 14);
            this.cboStatus.Name = "cboStatus";
            this.cboStatus.Size = new global::System.Drawing.Size(100, 25);
            this.cboStatus.TabIndex = 3;
            // 
            // labelStatus
            // 
            this.labelStatus.AutoSize = true;
            this.labelStatus.Location = new global::System.Drawing.Point(250, 18);
            this.labelStatus.Name = "labelStatus";
            this.labelStatus.Size = new global::System.Drawing.Size(44, 17);
            this.labelStatus.TabIndex = 2;
            this.labelStatus.Text = "状态：";
            // 
            // txtWoKeyword
            // 
            this.txtWoKeyword.Location = new global::System.Drawing.Point(90, 15);
            this.txtWoKeyword.Name = "txtWoKeyword";
            this.txtWoKeyword.Size = new global::System.Drawing.Size(150, 23);
            this.txtWoKeyword.TabIndex = 1;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new global::System.Drawing.Point(20, 18);
            this.label1.Name = "label1";
            this.label1.Size = new global::System.Drawing.Size(68, 17);
            this.label1.TabIndex = 0;
            this.label1.Text = "工单号：";
            // 
            // dgvWo
            // 
            this.dgvWo.AllowUserToAddRows = false;
            this.dgvWo.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvWo.Dock = DockStyle.Fill;
            this.dgvWo.Location = new global::System.Drawing.Point(0, 170);
            this.dgvWo.Name = "dgvWo";
            this.dgvWo.ReadOnly = true;
            this.dgvWo.RowHeadersVisible = false;
            this.dgvWo.RowTemplate.Height = 23;
            this.dgvWo.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvWo.Size = new global::System.Drawing.Size(1000, 380);
            this.dgvWo.TabIndex = 2;
            this.dgvWo.CellFormatting += new DataGridViewCellFormattingEventHandler(this.dgvWo_CellFormatting);
            // 
            // panelBottom
            // 
            this.panelBottom.Controls.Add(this.btnDelete);
            this.panelBottom.Controls.Add(this.btnClose);
            this.panelBottom.Controls.Add(this.btnFinish);
            this.panelBottom.Controls.Add(this.btnStart);
            this.panelBottom.Controls.Add(this.btnIssue);
            this.panelBottom.Dock = DockStyle.Bottom;
            this.panelBottom.Location = new global::System.Drawing.Point(0, 550);
            this.panelBottom.Name = "panelBottom";
            this.panelBottom.Size = new global::System.Drawing.Size(1000, 50);
            this.panelBottom.TabIndex = 3;
            // 
            // btnDelete
            // 
            this.btnDelete.BackColor = global::System.Drawing.Color.LightCoral;
            this.btnDelete.Location = new global::System.Drawing.Point(450, 10);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new global::System.Drawing.Size(80, 30);
            this.btnDelete.TabIndex = 4;
            this.btnDelete.Text = "删 除";
            this.btnDelete.UseVisualStyleBackColor = false;
            this.btnDelete.Click += new global::System.EventHandler(this.btnDelete_Click);
            // 
            // btnClose
            // 
            this.btnClose.Location = new global::System.Drawing.Point(360, 10);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new global::System.Drawing.Size(80, 30);
            this.btnClose.TabIndex = 3;
            this.btnClose.Text = "关 闭";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new global::System.EventHandler(this.btnClose_Click);
            // 
            // btnFinish
            // 
            this.btnFinish.BackColor = global::System.Drawing.Color.LightGreen;
            this.btnFinish.Location = new global::System.Drawing.Point(270, 10);
            this.btnFinish.Name = "btnFinish";
            this.btnFinish.Size = new global::System.Drawing.Size(80, 30);
            this.btnFinish.TabIndex = 2;
            this.btnFinish.Text = "完 成";
            this.btnFinish.UseVisualStyleBackColor = false;
            this.btnFinish.Click += new global::System.EventHandler(this.btnFinish_Click);
            // 
            // btnStart
            // 
            this.btnStart.BackColor = global::System.Drawing.Color.LightBlue;
            this.btnStart.Location = new global::System.Drawing.Point(180, 10);
            this.btnStart.Name = "btnStart";
            this.btnStart.Size = new global::System.Drawing.Size(80, 30);
            this.btnStart.TabIndex = 1;
            this.btnStart.Text = "开 工";
            this.btnStart.UseVisualStyleBackColor = false;
            this.btnStart.Click += new global::System.EventHandler(this.btnStart_Click);
            // 
            // btnIssue
            // 
            this.btnIssue.Location = new global::System.Drawing.Point(90, 10);
            this.btnIssue.Name = "btnIssue";
            this.btnIssue.Size = new global::System.Drawing.Size(80, 30);
            this.btnIssue.TabIndex = 0;
            this.btnIssue.Text = "下 达";
            this.btnIssue.UseVisualStyleBackColor = true;
            this.btnIssue.Click += new global::System.EventHandler(this.btnIssue_Click);
            // 
            // FrmWorkOrder
            // 
            this.AutoScaleDimensions = new global::System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new global::System.Drawing.Size(1000, 600);
            this.Controls.Add(this.dgvWo);
            this.Controls.Add(this.panelBottom);
            this.Controls.Add(this.panelFilter);
            this.Controls.Add(this.grpCreate);
            this.Font = new global::System.Drawing.Font("微软雅黑", 9F, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point);
            this.Margin = new global::System.Windows.Forms.Padding(4);
            this.Name = "FrmWorkOrder";
            this.Text = "工单管理";
            this.Load += new global::System.EventHandler(this.FrmWorkOrder_Load);
            this.grpCreate.ResumeLayout(false);
            this.grpCreate.PerformLayout();
            ((global::System.ComponentModel.ISupportInitialize)(this.numPlanQty)).EndInit();
            this.panelFilter.ResumeLayout(false);
            this.panelFilter.PerformLayout();
            ((global::System.ComponentModel.ISupportInitialize)(this.dgvWo)).EndInit();
            this.panelBottom.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private GroupBox grpCreate;
        private DateTimePicker dtpEnd;
        private Label label5;
        private DateTimePicker dtpStart;
        private Label label4;
        private NumericUpDown numPlanQty;
        private Label label3;
        private ComboBox cboMaterial;
        private Label labelStatus;
        private Button btnCreate;
        private TextBox txtRemark;
        private Label label6;
        private Panel panelFilter;
        private Button btnSearch;
        private ComboBox cboStatus;
        private Label label2;
        private TextBox txtWoKeyword;
        private Label label1;
        private DataGridView dgvWo;
        private Panel panelBottom;
        private Button btnDelete;
        private Button btnClose;
        private Button btnFinish;
        private Button btnStart;
        private Button btnIssue;
    }
}
