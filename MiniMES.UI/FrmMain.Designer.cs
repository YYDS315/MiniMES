namespace MiniMES.UI
{
    partial class FrmMain
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem 基础档案ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem 物料管理ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem 工序管理ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem 设备管理ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem 生产管理ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem 工单管理ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem 过站报工ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem 统计报表ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem 日产量报表ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem 系统管理ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem 操作日志ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem 退出系统ToolStripMenuItem;
        private System.Windows.Forms.StatusStrip statusStrip1;
        private System.Windows.Forms.ToolStripStatusLabel tslTime;
        private System.Windows.Forms.Timer timer1;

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
            components = new System.ComponentModel.Container();
            menuStrip1 = new MenuStrip();
            基础档案ToolStripMenuItem = new ToolStripMenuItem();
            物料管理ToolStripMenuItem = new ToolStripMenuItem();
            工序管理ToolStripMenuItem = new ToolStripMenuItem();
            设备管理ToolStripMenuItem = new ToolStripMenuItem();
            生产管理ToolStripMenuItem = new ToolStripMenuItem();
            工单管理ToolStripMenuItem = new ToolStripMenuItem();
            过站报工ToolStripMenuItem = new ToolStripMenuItem();
            统计报表ToolStripMenuItem = new ToolStripMenuItem();
            日产量报表ToolStripMenuItem = new ToolStripMenuItem();
            系统管理ToolStripMenuItem = new ToolStripMenuItem();
            操作日志ToolStripMenuItem = new ToolStripMenuItem();
            退出系统ToolStripMenuItem = new ToolStripMenuItem();
            statusStrip1 = new StatusStrip();
            tslTime = new ToolStripStatusLabel();
            timer1 = new System.Windows.Forms.Timer(components);
            menuStrip1.SuspendLayout();
            statusStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.ImageScalingSize = new Size(20, 20);
            menuStrip1.Items.AddRange(new ToolStripItem[] { 基础档案ToolStripMenuItem, 生产管理ToolStripMenuItem, 统计报表ToolStripMenuItem, 系统管理ToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Padding = new Padding(8, 2, 0, 2);
            menuStrip1.Size = new Size(1296, 28);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "menuStrip1";
            // 
            // 基础档案ToolStripMenuItem
            // 
            基础档案ToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { 物料管理ToolStripMenuItem, 工序管理ToolStripMenuItem, 设备管理ToolStripMenuItem });
            基础档案ToolStripMenuItem.Name = "基础档案ToolStripMenuItem";
            基础档案ToolStripMenuItem.Size = new Size(83, 24);
            基础档案ToolStripMenuItem.Text = "基础档案";
            // 
            // 物料管理ToolStripMenuItem
            // 
            物料管理ToolStripMenuItem.Name = "物料管理ToolStripMenuItem";
            物料管理ToolStripMenuItem.Size = new Size(224, 26);
            物料管理ToolStripMenuItem.Text = "物料管理";
            物料管理ToolStripMenuItem.Click += 物料管理ToolStripMenuItem_Click;
            // 
            // 工序管理ToolStripMenuItem
            // 
            工序管理ToolStripMenuItem.Name = "工序管理ToolStripMenuItem";
            工序管理ToolStripMenuItem.Size = new Size(224, 26);
            工序管理ToolStripMenuItem.Text = "工序管理";
            工序管理ToolStripMenuItem.Click += 工序管理ToolStripMenuItem_Click;
            // 
            // 设备管理ToolStripMenuItem
            // 
            设备管理ToolStripMenuItem.Name = "设备管理ToolStripMenuItem";
            设备管理ToolStripMenuItem.Size = new Size(224, 26);
            设备管理ToolStripMenuItem.Text = "设备管理";
            设备管理ToolStripMenuItem.Click += 设备管理ToolStripMenuItem_Click;
            // 
            // 生产管理ToolStripMenuItem
            // 
            生产管理ToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { 工单管理ToolStripMenuItem, 过站报工ToolStripMenuItem });
            生产管理ToolStripMenuItem.Name = "生产管理ToolStripMenuItem";
            生产管理ToolStripMenuItem.Size = new Size(83, 24);
            生产管理ToolStripMenuItem.Text = "生产管理";
            // 
            // 工单管理ToolStripMenuItem
            // 
            工单管理ToolStripMenuItem.Name = "工单管理ToolStripMenuItem";
            工单管理ToolStripMenuItem.Size = new Size(152, 26);
            工单管理ToolStripMenuItem.Text = "工单管理";
            工单管理ToolStripMenuItem.Click += 工单管理ToolStripMenuItem_Click;
            // 
            // 过站报工ToolStripMenuItem
            // 
            过站报工ToolStripMenuItem.Name = "过站报工ToolStripMenuItem";
            过站报工ToolStripMenuItem.Size = new Size(152, 26);
            过站报工ToolStripMenuItem.Text = "过站报工";
            过站报工ToolStripMenuItem.Click += 过站报工ToolStripMenuItem_Click;
            // 
            // 统计报表ToolStripMenuItem
            // 
            统计报表ToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { 日产量报表ToolStripMenuItem });
            统计报表ToolStripMenuItem.Name = "统计报表ToolStripMenuItem";
            统计报表ToolStripMenuItem.Size = new Size(83, 24);
            统计报表ToolStripMenuItem.Text = "统计报表";
            // 
            // 日产量报表ToolStripMenuItem
            // 
            日产量报表ToolStripMenuItem.Name = "日产量报表ToolStripMenuItem";
            日产量报表ToolStripMenuItem.Size = new Size(167, 26);
            日产量报表ToolStripMenuItem.Text = "日产量报表";
            日产量报表ToolStripMenuItem.Click += 日产量报表ToolStripMenuItem_Click;
            // 
            // 系统管理ToolStripMenuItem
            // 
            系统管理ToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { 操作日志ToolStripMenuItem, 退出系统ToolStripMenuItem });
            系统管理ToolStripMenuItem.Name = "系统管理ToolStripMenuItem";
            系统管理ToolStripMenuItem.Size = new Size(83, 24);
            系统管理ToolStripMenuItem.Text = "系统管理";
            // 
            // 操作日志ToolStripMenuItem
            // 
            操作日志ToolStripMenuItem.Name = "操作日志ToolStripMenuItem";
            操作日志ToolStripMenuItem.Size = new Size(152, 26);
            操作日志ToolStripMenuItem.Text = "操作日志";
            操作日志ToolStripMenuItem.Click += 操作日志ToolStripMenuItem_Click;
            // 
            // 退出系统ToolStripMenuItem
            // 
            退出系统ToolStripMenuItem.Name = "退出系统ToolStripMenuItem";
            退出系统ToolStripMenuItem.Size = new Size(152, 26);
            退出系统ToolStripMenuItem.Text = "退出系统";
            退出系统ToolStripMenuItem.Click += 退出系统ToolStripMenuItem_Click;
            // 
            // statusStrip1
            // 
            statusStrip1.ImageScalingSize = new Size(20, 20);
            statusStrip1.Items.AddRange(new ToolStripItem[] { tslTime });
            statusStrip1.Location = new Point(0, 836);
            statusStrip1.Name = "statusStrip1";
            statusStrip1.Padding = new Padding(1, 0, 18, 0);
            statusStrip1.Size = new Size(1296, 22);
            statusStrip1.TabIndex = 1;
            statusStrip1.Text = "statusStrip1";
            // 
            // tslTime
            // 
            tslTime.Name = "tslTime";
            tslTime.Size = new Size(0, 16);
            // 
            // timer1
            // 
            timer1.Interval = 1000;
            timer1.Tick += timer1_Tick;
            // 
            // FrmMain
            // 
            AutoScaleDimensions = new SizeF(9F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1296, 858);
            Controls.Add(statusStrip1);
            Controls.Add(menuStrip1);
            IsMdiContainer = true;
            MainMenuStrip = menuStrip1;
            Margin = new Padding(4, 4, 4, 4);
            Name = "FrmMain";
            Text = "MiniMES生产制造执行系统";
            WindowState = FormWindowState.Maximized;
            Load += FrmMain_Load;
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            statusStrip1.ResumeLayout(false);
            statusStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
