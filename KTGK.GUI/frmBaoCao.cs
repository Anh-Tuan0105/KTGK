using KTGK.BUS;
using KTGK.DAL.Models;
using Microsoft.Reporting.WinForms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace KTGK.GUI
{
    public partial class frmBaoCao : Form
    {
        private readonly TrangThaiService ttService = new TrangThaiService();
        private readonly DiaPhuongService dpService = new DiaPhuongService();
        public frmBaoCao()
        {
            InitializeComponent();
        }

        private void frmBaoCao_Load(object sender, EventArgs e)
        {
            try
            {
                // 1. Load danh sách Trạng thái vào ComboBox
                cboTrangThai.DataSource = ttService.GetAll();
                cboTrangThai.DisplayMember = "TenTT";
                cboTrangThai.ValueMember = "MaTT";

                // Mặc định refresh report trống hoặc load cái đầu tiên tùy ý
                this.reportViewer1.RefreshReport();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                // 1. Lấy mã trạng thái đang chọn
                int maTT = (int)cboTrangThai.SelectedValue;

                // 2. Lấy dữ liệu từ BUS theo mã trạng thái
                List<DiaPhuong> listReport = dpService.GetAllByTrangThai(maTT);

                reportViewer1.LocalReport.ReportPath = "rptBaoCao.rdlc";

                var source = new ReportDataSource("DataSet1", listReport);

                reportViewer1.LocalReport.DataSources.Clear();
                reportViewer1.LocalReport.DataSources.Add(source);

                // 5. Truyền tham số tên Trạng thái vào Report (cho dòng phụ đề)
                ReportParameter[] paramsReport = new ReportParameter[1];
                paramsReport[0] = new ReportParameter("paTenTrangThai", cboTrangThai.Text);
                reportViewer1.LocalReport.SetParameters(paramsReport);

                // 6. Hiển thị
                this.reportViewer1.RefreshReport();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tạo báo cáo: " + ex.Message);
            }
        }
    }
}
