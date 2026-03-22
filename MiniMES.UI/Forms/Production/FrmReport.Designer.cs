using global::System.ComponentModel;
using global::System.Windows.Forms;
using global::System.Drawing;

namespace MiniMES.UI.Forms.Production
{
    partial class FrmReport : Form
    {
        private IContainer components = null;
        private GroupBox grpOperation;
        private Button btnSubmit;
        private TextBox txtReportRemark;
        private Label label8;
        private TextBox txtOperator;
        private Label label7;
        private Label lblGood;
        private Label label6;
        private NumericUpDown numDefect;
        private Label label5;
        private NumericUpDown numDone;
        private Label label4;
        private ComboBox cboEq;
        private Label label3;
        private ComboBox cboProc;
        private Label label2;
        private ComboBox cboWo;
        private Label label1;
        private GroupBox grpHistory;
        private DataGridView dgvHistory;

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
            this.grpOperation = new GroupBox();
            this.btnSubmit = new Button();
            this.txtReportRemark = new TextBox();
            this.label8 = new Label();
            this.txtOperator = new TextBox();
            this.label7 = new Label();
            this.lblGood = new Label();
            this.label6 = new Label();
            this.numDefect = new NumericUpDown();
            this.label5 = new Label();
            this.numDone = new NumericUpDown();
            this.label4 = new Label();
            this.cboEq = new ComboBox();
            this.label3 = new Label();
            this.cboProc = new ComboBox();
            this.label2 = new Label();
            this.cboWo = new ComboBox();
            this.label1 = new Label();
            this.grpHistory = new GroupBox();
            this.dgvHistory = new DataGridView();
            this.grpOperation.SuspendLayout();
            ((ISupportInitialize)(this.numDefect)).BeginInit();
            ((ISupportInitialize)(this.numDone)).BeginInit();
            this.grpHistory.SuspendLayout();
            ((ISupportInitialize)(this.dgvHistory)).BeginInit();
            this.SuspendLayout();
            // 
            // grpOperation
            // 
            this.grpOperation.Controls.Add(this.btnSubmit);
            this.grpOperation.Controls.Add(this.txtReportRemark);
            this.grpOperation.Controls.Add(this.label8);
            this.grpOperation.Controls.Add(this.txtOperator);
            this.grpOperation.Controls.Add(this.label7);
            this.grpOperation.Controls.Add(this.lblGood);
            this.grpOperation.Controls.Add(this.label6);
            this.grpOperation.Controls.Add(this.numDefect);
            this.grpOperation.Controls.Add(this.label5);
            this.grpOperation.Controls.Add(this.numDone);
            this.grpOperation.Controls.Add(this.label4);
            this.grpOperation.Controls.Add(this.cboEq);
            this.grpOperation.Controls.Add(this.label3);
            this.grpOperation.Controls.Add(this.cboProc);
            this.grpOperation.Controls.Add(this.label2);
            this.grpOperation.Controls.Add(this.cboWo);
            this.grpOperation.Controls.Add(this.label1);
            this.grpOperation.Dock = DockStyle.Left;
            this.grpOperation.Location = new Point(0, 0);
            this.grpOperation.Name = "grpOperation";
            this.grpOperation.Size = new Size(380, 600);
            this.grpOperation.TabIndex = 0;
            this.grpOperation.TabStop = false;
            this.grpOperation.Text = "报工操作";
            // 
            // btnSubmit
            // 
            this.btnSubmit.BackColor = Color.MediumSeaGreen;
            this.btnSubmit.Font = new Font("微软雅黑", 12F, FontStyle.Bold, GraphicsUnit.Point);
            this.btnSubmit.ForeColor = Color.White;
            this.btnSubmit.Location = new Point(30, 480);
            this.btnSubmit.Name = "btnSubmit";
            this.btnSubmit.Size = new Size(320, 50);
            this.btnSubmit.TabIndex = 16;
            this.btnSubmit.Text = "提  交  报  工";
            this.btnSubmit.UseVisualStyleBackColor = false;
            this.btnSubmit.Click += new EventHandler(this.btnSubmit_Click);
            // 
            // txtReportRemark
            // 
            this.txtReportRemark.Location = new Point(90, 360);
            this.txtReportRemark.Multiline = true;
            this.txtReportRemark.Name = "txtReportRemark";
            this.txtReportRemark.Size = new Size(260, 100);
            this.txtReportRemark.TabIndex = 15;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new Point(30, 363);
            this.label8.Name = "label8";
            this.label8.Size = new Size(44, 17);
            this.label8.TabIndex = 14;
            this.label8.Text = "备注：";
            // 
            // txtOperator
            // 
            this.txtOperator.Location = new Point(90, 310);
            this.txtOperator.Name = "txtOperator";
            this.txtOperator.Size = new Size(260, 23);
            this.txtOperator.TabIndex = 13;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new Point(30, 313);
            this.label7.Name = "label7";
            this.label7.Size = new Size(56, 17);
            this.label7.TabIndex = 12;
            this.label7.Text = "操作人：";
            // 
            // lblGood
            // 
            this.lblGood.AutoSize = true;
            this.lblGood.Font = new Font("微软雅黑", 9F, FontStyle.Bold, GraphicsUnit.Point);
            this.lblGood.ForeColor = Color.Black;
            this.lblGood.Location = new Point(90, 263);
            this.lblGood.Name = "lblGood";
            this.lblGood.Size = new Size(15, 17);
            this.lblGood.TabIndex = 11;
            this.lblGood.Text = "0";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new Point(30, 263);
            this.label6.Name = "label6";
            this.label6.Size = new Size(68, 17);
            this.label6.TabIndex = 10;
            this.label6.Text = "良品数量：";
            // 
            // numDefect
            // 
            this.numDefect.Location = new Point(90, 210);
            this.numDefect.Maximum = new decimal(new int[] {
            99999,
            0,
            0,
            0});
            this.numDefect.Name = "numDefect";
            this.numDefect.Size = new Size(120, 23);
            this.numDefect.TabIndex = 9;
            this.numDefect.ValueChanged += new EventHandler(this.numDefect_ValueChanged);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new Point(30, 213);
            this.label5.Name = "label5";
            this.label5.Size = new Size(56, 17);
            this.label5.TabIndex = 8;
            this.label5.Text = "不良数：";
            // 
            // numDone
            // 
            this.numDone.Location = new Point(90, 160);
            this.numDone.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numDone.Name = "numDone";
            this.numDone.Size = new Size(120, 23);
            this.numDone.TabIndex = 7;
            this.numDone.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numDone.ValueChanged += new EventHandler(this.numDone_ValueChanged);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new Point(30, 163);
            this.label4.Name = "label4";
            this.label4.Size = new Size(56, 17);
            this.label4.TabIndex = 6;
            this.label4.Text = "完工数：";
            // 
            // cboEq
            // 
            this.cboEq.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cboEq.FormattingEnabled = true;
            this.cboEq.Location = new Point(90, 110);
            this.cboEq.Name = "cboEq";
            this.cboEq.Size = new Size(260, 25);
            this.cboEq.TabIndex = 5;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new Point(30, 113);
            this.label3.Name = "label3";
            this.label3.Size = new Size(44, 17);
            this.label3.TabIndex = 4;
            this.label3.Text = "设备：";
            // 
            // cboProc
            // 
            this.cboProc.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cboProc.FormattingEnabled = true;
            this.cboProc.Location = new Point(90, 60);
            this.cboProc.Name = "cboProc";
            this.cboProc.Size = new Size(260, 25);
            this.cboProc.TabIndex = 3;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new Point(30, 63);
            this.label2.Name = "label2";
            this.label2.Size = new Size(44, 17);
            this.label2.TabIndex = 2;
            this.label2.Text = "工序：";
            // 
            // cboWo
            // 
            this.cboWo.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cboWo.FormattingEnabled = true;
            this.cboWo.Location = new Point(90, 10);
            this.cboWo.Name = "cboWo";
            this.cboWo.Size = new Size(260, 25);
            this.cboWo.TabIndex = 1;
            this.cboWo.SelectedIndexChanged += new EventHandler(this.cboWo_SelectedIndexChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new Point(30, 13);
            this.label1.Name = "label1";
            this.label1.Size = new Size(44, 17);
            this.label1.TabIndex = 0;
            this.label1.Text = "工单：";
            // 
            // grpHistory
            // 
            this.grpHistory.Controls.Add(this.dgvHistory);
            this.grpHistory.Dock = DockStyle.Fill;
            this.grpHistory.Location = new Point(380, 0);
            this.grpHistory.Name = "grpHistory";
            this.grpHistory.Size = new Size(620, 600);
            this.grpHistory.TabIndex = 1;
            this.grpHistory.TabStop = false;
            this.grpHistory.Text = "当前工单报工记录";
            // 
            // dgvHistory
            // 
            this.dgvHistory.AllowUserToAddRows = false;
            this.dgvHistory.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvHistory.Dock = DockStyle.Fill;
            this.dgvHistory.Location = new Point(3, 19);
            this.dgvHistory.Name = "dgvHistory";
            this.dgvHistory.ReadOnly = true;
            this.dgvHistory.RowHeadersVisible = false;
            this.dgvHistory.RowTemplate.Height = 23;
            this.dgvHistory.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvHistory.Size = new Size(614, 578);
            this.dgvHistory.TabIndex = 0;
            // 
            // FrmReport
            // 
            this.AutoScaleDimensions = new SizeF(7F, 17F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(1000, 600);
            this.Controls.Add(this.grpHistory);
            this.Controls.Add(this.grpOperation);
            this.Font = new Font("微软雅黑", 9F, FontStyle.Regular, GraphicsUnit.Point);
            this.Margin = new Padding(4);
            this.Name = "FrmReport";
            this.Text = "过站报工";
            this.Load += new EventHandler(this.FrmReport_Load);
            this.grpOperation.ResumeLayout(false);
            this.grpOperation.PerformLayout();
            ((ISupportInitialize)(this.numDefect)).EndInit();
            ((ISupportInitialize)(this.numDone)).EndInit();
            this.grpHistory.ResumeLayout(false);
            ((ISupportInitialize)(this.dgvHistory)).EndInit();
            this.ResumeLayout(false);

        }
    }
}
