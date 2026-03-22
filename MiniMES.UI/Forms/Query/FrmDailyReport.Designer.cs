using global::System.Windows.Forms;

namespace MiniMES.UI.Forms.Query
{
    partial class FrmDailyReport : Form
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
            this.panelTop = new Panel();
            this.btnExport = new Button();
            this.btnQuery = new Button();
            this.dtpEnd = new DateTimePicker();
            this.label2 = new Label();
            this.dtpStart = new DateTimePicker();
            this.label1 = new Label();
            this.dgvReport = new DataGridView();
            this.panelBottom = new Panel();
            this.lblSummary = new Label();
            this.saveFileDialog = new SaveFileDialog();
            this.panelTop.SuspendLayout();
            ((global::System.ComponentModel.ISupportInitialize)(this.dgvReport)).BeginInit();
            this.panelBottom.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelTop
            // 
            this.panelTop.Controls.Add(this.btnExport);
            this.panelTop.Controls.Add(this.btnQuery);
            this.panelTop.Controls.Add(this.dtpEnd);
            this.panelTop.Controls.Add(this.label2);
            this.panelTop.Controls.Add(this.dtpStart);
            this.panelTop.Controls.Add(this.label1);
            this.panelTop.Dock = DockStyle.Top;
            this.panelTop.Location = new global::System.Drawing.Point(0, 0);
            this.panelTop.Name = "panelTop";
            this.panelTop.Size = new global::System.Drawing.Size(800, 60);
            this.panelTop.TabIndex = 0;
            // 
            // btnExport
            // 
            this.btnExport.BackColor = global::System.Drawing.Color.LightGreen;
            this.btnExport.Location = new global::System.Drawing.Point(520, 15);
            this.btnExport.Name = "btnExport";
            this.btnExport.Size = new global::System.Drawing.Size(100, 30);
            this.btnExport.TabIndex = 5;
            this.btnExport.Text = "导出Excel";
            this.btnExport.UseVisualStyleBackColor = false;
            this.btnExport.Click += new global::System.EventHandler(this.btnExport_Click);
            // 
            // btnQuery
            // 
            this.btnQuery.Location = new global::System.Drawing.Point(400, 15);
            this.btnQuery.Name = "btnQuery";
            this.btnQuery.Size = new global::System.Drawing.Size(100, 30);
            this.btnQuery.TabIndex = 4;
            this.btnQuery.Text = "查 询";
            this.btnQuery.UseVisualStyleBackColor = true;
            this.btnQuery.Click += new global::System.EventHandler(this.btnQuery_Click);
            // 
            // dtpEnd
            // 
            this.dtpEnd.Location = new global::System.Drawing.Point(260, 18);
            this.dtpEnd.Name = "dtpEnd";
            this.dtpEnd.Size = new global::System.Drawing.Size(120, 23);
            this.dtpEnd.TabIndex = 3;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new global::System.Drawing.Point(190, 21);
            this.label2.Name = "label2";
            this.label2.Size = new global::System.Drawing.Size(68, 17);
            this.label2.TabIndex = 2;
            this.label2.Text = "结束日期：";
            // 
            // dtpStart
            // 
            this.dtpStart.Location = new global::System.Drawing.Point(80, 18);
            this.dtpStart.Name = "dtpStart";
            this.dtpStart.Size = new global::System.Drawing.Size(120, 23);
            this.dtpStart.TabIndex = 1;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new global::System.Drawing.Point(20, 21);
            this.label1.Name = "label1";
            this.label1.Size = new global::System.Drawing.Size(68, 17);
            this.label1.TabIndex = 0;
            this.label1.Text = "开始日期：";
            // 
            // dgvReport
            // 
            this.dgvReport.AllowUserToAddRows = false;
            this.dgvReport.AllowUserToDeleteRows = false;
            this.dgvReport.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvReport.Dock = DockStyle.Fill;
            this.dgvReport.Location = new global::System.Drawing.Point(0, 60);
            this.dgvReport.Name = "dgvReport";
            this.dgvReport.ReadOnly = true;
            this.dgvReport.RowHeadersVisible = false;
            this.dgvReport.RowTemplate.Height = 23;
            this.dgvReport.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvReport.Size = new global::System.Drawing.Size(800, 490);
            this.dgvReport.TabIndex = 1;
            // 
            // panelBottom
            // 
            this.panelBottom.Controls.Add(this.lblSummary);
            this.panelBottom.Dock = DockStyle.Bottom;
            this.panelBottom.Location = new global::System.Drawing.Point(0, 550);
            this.panelBottom.Name = "panelBottom";
            this.panelBottom.Size = new global::System.Drawing.Size(800, 50);
            this.panelBottom.TabIndex = 2;
            // 
            // lblSummary
            // 
            this.lblSummary.AutoSize = true;
            this.lblSummary.Font = new global::System.Drawing.Font("微软雅黑", 9F, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point);
            this.lblSummary.Location = new global::System.Drawing.Point(20, 18);
            this.lblSummary.Name = "lblSummary";
            this.lblSummary.Size = new global::System.Drawing.Size(284, 17);
            this.lblSummary.TabIndex = 0;
            this.lblSummary.Text = "合计：完工0件 | 良品0件 | 平均良品率0.0%";
            // 
            // saveFileDialog
            // 
            this.saveFileDialog.DefaultExt = "xlsx";
            this.saveFileDialog.Filter = "Excel文件|*.xlsx|所有文件|*.*";
            this.saveFileDialog.Title = "保存日产量报表";
            // 
            // FrmDailyReport
            // 
            this.AutoScaleDimensions = new global::System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new global::System.Drawing.Size(800, 600);
            this.Controls.Add(this.dgvReport);
            this.Controls.Add(this.panelBottom);
            this.Controls.Add(this.panelTop);
            this.Font = new global::System.Drawing.Font("微软雅黑", 9F, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point);
            this.Margin = new global::System.Windows.Forms.Padding(4);
            this.Name = "FrmDailyReport";
            this.Text = "日产量统计报表";
            this.Load += new global::System.EventHandler(this.FrmDailyReport_Load);
            this.panelTop.ResumeLayout(false);
            this.panelTop.PerformLayout();
            ((global::System.ComponentModel.ISupportInitialize)(this.dgvReport)).EndInit();
            this.panelBottom.ResumeLayout(false);
            this.panelBottom.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private Panel panelTop;
        private Button btnExport;
        private Button btnQuery;
        private DateTimePicker dtpEnd;
        private Label label2;
        private DateTimePicker dtpStart;
        private Label label1;
        private DataGridView dgvReport;
        private Panel panelBottom;
        private Label lblSummary;
        private SaveFileDialog saveFileDialog;
    }
}
