using KTGK.BUS;
using KTGK.DAL.Models;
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
    public partial class Form1 : Form
    {
        private readonly DiaPhuongService dpService = new DiaPhuongService();
        private readonly TrangThaiService ttService = new TrangThaiService();

        private bool isSortDesc = true;
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            try
            {
                var listTrangThai = ttService.GetAll(); 

                TrangThai(listTrangThai);
                LoadDataGrid();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối CSDL: " + ex.Message);
            }
        }

        private void TrangThai(List<TrangThai> listTrangThai)
        {
            cboTrangThai.DataSource = listTrangThai;
            cboTrangThai.DisplayMember = "TenTT";
            cboTrangThai.ValueMember = "MaTT";
        }

        private void LoadDataGrid()
        {
            List<DiaPhuong> list = dpService.GetAll();
            BindGrid(list);
        }
        private void BindGrid(List<DiaPhuong> listDiaPhuong)
        {
            dgvDiaPhuong.Rows.Clear(); // Xóa các dòng cũ

            foreach (var item in listDiaPhuong)
            {
                int index = dgvDiaPhuong.Rows.Add(); // Thêm dòng mới và lấy chỉ số

                // Gán giá trị cho từng cột
                dgvDiaPhuong.Rows[index].Cells[0].Value = item.MaDP;
                dgvDiaPhuong.Rows[index].Cells[1].Value = item.TenDP;
                dgvDiaPhuong.Rows[index].Cells[2].Value = item.SoCaNhiemMoi;

                // Xử lý hiển thị Tên Trạng Thái (giống như đoạn item.Faculty != null của bạn)
                if (item.TrangThai != null)
                {
                    dgvDiaPhuong.Rows[index].Cells[3].Value = item.TrangThai.TenTT;
                }

                // (Tùy chọn) Gán tag nếu bạn muốn lấy lại đối tượng này khi click vào dòng
                // dgvDiaPhuong.Rows[index].Tag = item; 
            }
        }
        private void dgvDiaPhuong_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                var row = dgvDiaPhuong.Rows[e.RowIndex];
                txtMaDP.Text = row.Cells[0].Value.ToString();
                txtTenDP.Text = row.Cells[1].Value.ToString();
                txtSoCa.Text = row.Cells[2].Value.ToString();
                if (row.Cells[3].Value != null)
                    cboTrangThai.Text = row.Cells[3].Value.ToString();

                //txtMaDP.Enabled = false; // Khóa mã khi click để sửa
            }
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            // Validate dữ liệu
            if (string.IsNullOrWhiteSpace(txtMaDP.Text) || string.IsNullOrWhiteSpace(txtTenDP.Text) || string.IsNullOrWhiteSpace(txtSoCa.Text))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin!"); return;
            }
            if (txtMaDP.Text.Length != 3) { MessageBox.Show("Mã ĐP phải 3 ký tự!"); return; }

            // Check trùng mã
            if (dpService.FindById(txtMaDP.Text) != null)
            {
                MessageBox.Show("Mã địa phương đã tồn tại!", "Lỗi");
                return;
            }

            DiaPhuong dp = new DiaPhuong
            {
                MaDP = txtMaDP.Text,
                TenDP = txtTenDP.Text,
                SoCaNhiemMoi = int.Parse(txtSoCa.Text),
                MaTT = (int)cboTrangThai.SelectedValue
            };

            dpService.Insert(dp);
            MessageBox.Show("Thêm mới thành công!");
            LoadDataGrid();
            ResetForm();
        }

        private void btnCapNhat_Click(object sender, EventArgs e)
        {
            // Check tồn tại
            if (dpService.FindById(txtMaDP.Text) == null)
            {
                MessageBox.Show("Không tìm thấy thông tin địa phương!", "Lỗi");
                return;
            }

            // Logic cảnh báo thay đổi trạng thái
            string trangThaiCu = dpService.GetTenTrangThaiById(txtMaDP.Text);
            string trangThaiMoi = cboTrangThai.Text;

            if (trangThaiCu != trangThaiMoi)
            {
                DialogResult dr = MessageBox.Show($"Địa phương có sự thay đổi về từ {trangThaiCu} -> {trangThaiMoi}?",
                    "Cảnh báo", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (dr == DialogResult.No) return;
            }

            DiaPhuong dp = new DiaPhuong
            {
                MaDP = txtMaDP.Text,
                TenDP = txtTenDP.Text,
                SoCaNhiemMoi = int.Parse(txtSoCa.Text),
                MaTT = (int)cboTrangThai.SelectedValue
            };

            dpService.Update(dp);
            MessageBox.Show("Cập nhật thành công!");
            LoadDataGrid();
            ResetForm();
        }



        private void ResetForm()
        {
            txtMaDP.Text = ""; txtTenDP.Text = ""; txtSoCa.Text = "";
            cboTrangThai.SelectedIndex = 0;
            txtMaDP.Enabled = true;
        }

        private void menuSapXep_Click(object sender, EventArgs e)
        {
            List<DiaPhuong> listSorted = dpService.GetListSorted(isSortDesc);

            // 2. Hiển thị lên Grid
            BindGrid(listSorted);

            // 3. Đảo chiều cho lần bấm sau
            isSortDesc = !isSortDesc;
        }

        private void menuNhomNguyCo_Click(object sender, EventArgs e)
        {
            // Gọi hàm lọc đã viết bên BUS
            List<DiaPhuong> listNguyCo = dpService.GetNhomNguyCo();

            // Hiển thị danh sách đã lọc lên Grid
            BindGrid(listNguyCo);
        }

        private void menuXuatBaoCao_Click(object sender, EventArgs e)
        {
            // Mở form báo cáo dưới dạng Dialog (cửa sổ con)
            frmBaoCao frm = new frmBaoCao();
            frm.ShowDialog();
        }
    }
}
