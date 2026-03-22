using MiniMES.BLL;
using System;
using System.Data;
using System.Diagnostics;
using System.IO;
using System.Windows.Forms;

namespace MiniMES.UI.Forms.Query
{
    public partial class FrmDailyReport : Form
    {
        private readonly ReportRecordBLL _reportBll = new ReportRecordBLL();
        private DataTable? _currentDt = null; // 保存当前查询的数据，用于导出

        public FrmDailyReport()
        {
            InitializeComponent();
        }

        private void FrmDailyReport_Load(object sender, EventArgs e)
        {
            // 默认查询最近7天数据
            dtpStart.Value = DateTime.Now.AddDays(-7).Date;
            dtpEnd.Value = DateTime.Now.Date;
            
            // 加载时自动查询
            btnQuery_Click(sender, e);
        }

        private void btnQuery_Click(object sender, EventArgs e)
        {
            if (dtpEnd.Value.Date < dtpStart.Value.Date)
            {
                MessageBox.Show("结束日期不能早于开始日期", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            _currentDt = _reportBll.GetDailyReport(dtpStart.Value, dtpEnd.Value);
            dgvReport.DataSource = _currentDt;

            // 设置全局列样式：居中对齐
            if (dgvReport.Columns.Count > 0)
            {
                dgvReport.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                foreach (DataGridViewColumn col in dgvReport.Columns)
                {
                    col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                    col.Width = 150;
                }
            }

            // 计算汇总数据
            CalcSummary();
        }

        /// <summary>
        /// 计算统计汇总
        /// </summary>
        private void CalcSummary()
        {
            if (_currentDt == null || _currentDt.Rows.Count == 0)
            {
                lblSummary.Text = "合计：完工0件 | 良品0件 | 平均良品率0.0%";
                return;
            }

            int totalDone = 0;
            int totalGood = 0;
            decimal avgRate = 0;

            foreach (DataRow row in _currentDt.Rows)
            {
                totalDone += Convert.ToInt32(row["总完工数"]);
                totalGood += Convert.ToInt32(row["良品数"]);
            }

            if (totalDone > 0)
            {
                avgRate = (decimal)totalGood / totalDone * 100;
            }

            lblSummary.Text = $"合计：完工{totalDone}件 | 良品{totalGood}件 | 平均良品率{avgRate:F1}%";
        }

        private void btnExport_Click(object sender, EventArgs e)
        {
            if (_currentDt == null || _currentDt.Rows.Count == 0)
            {
                MessageBox.Show("没有数据可以导出", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 设置默认导出文件名
            saveFileDialog.FileName = $"日产量报表_{DateTime.Now:yyyyMMdd}.xlsx";
            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    ExcelHelper.Export(_currentDt, saveFileDialog.FileName, "日产量报表");
                    MessageBox.Show("导出成功！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    
                    // 打开导出文件所在文件夹
                    var folderPath = Path.GetDirectoryName(saveFileDialog.FileName);
                    if (!string.IsNullOrEmpty(folderPath))
                    {
                        global::System.Diagnostics.Process.Start("explorer.exe", folderPath);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"导出失败：{ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}
