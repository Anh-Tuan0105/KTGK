using KTGK.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KTGK.BUS
{
    public class DiaPhuongService
    {
        public List<DiaPhuong> GetAll()
        { 
            Model1 context = new Model1();
            return context.DiaPhuongs.ToList();
        }

        // 2. Tìm kiếm theo ID
        public DiaPhuong FindById(string maDP)
        {
            Model1 context = new Model1();
            return context.DiaPhuongs.FirstOrDefault(p => p.MaDP == maDP);
        }

        // 3. Thêm mới (Insert)
        public void Insert(DiaPhuong dp)
        {
            Model1 context = new Model1();
            context.DiaPhuongs.Add(dp);
            context.SaveChanges();
        }

        // 4. Cập nhật (Update)
        public void Update(DiaPhuong dp)
        {
            Model1 context = new Model1();
            // Tìm đối tượng cũ trong DB để cập nhật
            var existing = context.DiaPhuongs.FirstOrDefault(p => p.MaDP == dp.MaDP);
            if (existing != null)
            {
                existing.TenDP = dp.TenDP;
                existing.SoCaNhiemMoi = dp.SoCaNhiemMoi;
                existing.MaTT = dp.MaTT;
                context.SaveChanges();
            }
        }

        // 5. Lấy tên trạng thái theo ID (Dùng để kiểm tra logic cảnh báo khi Sửa)
        public string GetTenTrangThaiById(string maDP)
        {
            Model1 context = new Model1();
            var dp = context.DiaPhuongs.Include("TrangThai").FirstOrDefault(p => p.MaDP == maDP);
            if (dp != null && dp.TrangThai != null)
            {
                return dp.TrangThai.TenTT;
            }
            return "";
        }

        public List<DiaPhuong> GetNhomNguyCo()
        {
            Model1 context = new Model1();
            return context.DiaPhuongs.Include("TrangThai")
                          .Where(p => p.MaTT != 1)
                          .ToList();
        }

        public List<DiaPhuong> GetListSorted(bool isDesc)
        {
            Model1 context = new Model1();

            // Chuẩn bị câu truy vấn (chưa chạy ngay)
            var query = context.DiaPhuongs.Include("TrangThai");

            if (isDesc)
            {
                // Sắp xếp Giảm dần theo số ca nhiễm
                return query.OrderByDescending(p => p.SoCaNhiemMoi).ToList();
            }
            else
            {
                // Sắp xếp Tăng dần theo số ca nhiễm
                return query.OrderBy(p => p.SoCaNhiemMoi).ToList();
            }
        }

        public List<DiaPhuong> GetAllByTrangThai(int maTT)
        {
            Model1 context = new Model1();
            // Lọc ra các địa phương có MaTT trùng với tham số truyền vào
            return context.DiaPhuongs.Where(p => p.MaTT == maTT).ToList();
        }
    }
}
