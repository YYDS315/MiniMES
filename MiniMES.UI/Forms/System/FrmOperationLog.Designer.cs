using global::System.ComponentModel;
using global::System.Windows.Forms;
using global::System.Drawing;

namespace MiniMES.UI.Forms.System
{
    partial class FrmOperationLog
    {
        private IContainer components = null;

        // ── 顶部查询区 ──
        private Panel pnlTop;
        private Label lblStart;
        private DateTimePicker dtpStart;
        private Label lblEnd;
        private DateTimePicker dtpEnd;
        private Label lblModule;
        private ComboBox cboModule;
        private Button btnQuery;
        private Button btnClear;

        // ── 数据列表 ──
        private DataGridView dgvLog;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.pnlTop = new Panel();
            this.lblStart = new Label();
            this.dtpStart = new DateTimePicker();
            this.lblEnd = new Label();
            this.dtpEnd = new DateTimePicker();
            this.lblModule = new Label();
            this.cboModule = new ComboBox();
            this.btnQuery = new Button();
            this.btnClear = new Button();
            this.dgvLog = new DataGridView();

            this.pnlTop.SuspendLayout();
            ((global::System.ComponentModel.ISupportInitialize)(this.dgvLog)).BeginInit();
            this.SuspendLayout();

            // ── pnlTop ──────────────────────────────────────────────
            this.pnlTop.Controls.Add(this.lblStart);
            this.pnlTop.Controls.Add(this.dtpStart);
            this.pnlTop.Controls.Add(this.lblEnd);
            this.pnlTop.Controls.Add(this.dtpEnd);
            this.pnlTop.Controls.Add(this.lblModule);
            this.pnlTop.Controls.Add(this.cboModule);
            this.pnlTop.Controls.Add(this.btnQuery);
            this.pnlTop.Controls.Add(this.btnClear);
            this.pnlTop.Dock = global::System.Windows.Forms.DockStyle.Top;
            this.pnlTop.Height = 50;
            this.pnlTop.Name = "pnlTop";

            // ── lblStart ─────────────────────────────────────────────
            this.lblStart.AutoSize = true;
            this.lblStart.Location = new global::System.Drawing.Point(8, 14);
            this.lblStart.Text = "开始日期：";

            // ── dtpStart ─────────────────────────────────────────────
            this.dtpStart.Format = global::System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpStart.Location = new global::System.Drawing.Point(72, 10);
            this.dtpStart.Size = new global::System.Drawing.Size(120, 23);
            this.dtpStart.Name = "dtpStart";

            // ── lblEnd ───────────────────────────────────────────────
            this.lblEnd.AutoSize = true;
            this.lblEnd.Location = new global::System.Drawing.Point(200, 14);
            this.lblEnd.Text = "结束日期：";

            // ── dtpEnd ───────────────────────────────────────────────
            this.dtpEnd.Format = global::System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpEnd.Location = new global::System.Drawing.Point(264, 10);
            this.dtpEnd.Size = new global::System.Drawing.Size(120, 23);
            this.dtpEnd.Name = "dtpEnd";

            // ── lblModule ────────────────────────────────────────────
            this.lblModule.AutoSize = true;
            this.lblModule.Location = new global::System.Drawing.Point(395, 14);
            this.lblModule.Text = "模块：";

            // ── cboModule ────────────────────────────────────────────
            this.cboModule.DropDownStyle = global::System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboModule.Location = new global::System.Drawing.Point(440, 10);
            this.cboModule.Size = new global::System.Drawing.Size(130, 25);
            this.cboModule.Name = "cboModule";
            this.cboModule.Items.AddRange(new object[]
            {
                "全部", "工单管理", "工序管理", "过站报工", "设备管理", "系统管理"
            });

            // ── btnQuery ─────────────────────────────────────────────
            this.btnQuery.Location = new global::System.Drawing.Point(585, 10);
            this.btnQuery.Size = new global::System.Drawing.Size(80, 30);
            this.btnQuery.Text = "查  询";
            this.btnQuery.Name = "btnQuery";
            this.btnQuery.UseVisualStyleBackColor = true;
            this.btnQuery.Click += new global::System.EventHandler(this.btnQuery_Click);

            // ── btnClear ─────────────────────────────────────────────
            this.btnClear.Location = new global::System.Drawing.Point(675, 10);
            this.btnClear.Size = new global::System.Drawing.Size(80, 30);
            this.btnClear.Text = "清  空";
            this.btnClear.Name = "btnClear";
            this.btnClear.UseVisualStyleBackColor = true;
            this.btnClear.Click += new global::System.EventHandler(this.btnClear_Click);

            // ── dgvLog ───────────────────────────────────────────────
            this.dgvLog.AllowUserToAddRows = false;
            this.dgvLog.AllowUserToDeleteRows = false;
            this.dgvLog.ReadOnly = true;
            this.dgvLog.RowHeadersVisible = false;
            this.dgvLog.SelectionMode = global::System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvLog.AutoSizeColumnsMode = global::System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvLog.Dock = global::System.Windows.Forms.DockStyle.Fill;
            this.dgvLog.Name = "dgvLog";
            this.dgvLog.RowTemplate.Height = 23;

            // ── FrmOperationLog ──────────────────────────────────────
            this.AutoScaleDimensions = new global::System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new global::System.Drawing.Size(900, 600);
            this.Name = "FrmOperationLog";
            this.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "操作日志";
            this.Load += new global::System.EventHandler(this.FrmOperationLog_Load);

            this.Controls.Add(this.dgvLog);   // Fill 控件先加
            this.Controls.Add(this.pnlTop);   // Top 控件后加

            this.pnlTop.ResumeLayout(false);
            this.pnlTop.PerformLayout();
            ((global::System.ComponentModel.ISupportInitialize)(this.dgvLog)).EndInit();
            this.ResumeLayout(false);
        }
    }
}