using KTGK.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KTGK.BUS
{
    public class TrangThaiService
    {
        public List<TrangThai> GetAll()
        {
            Model1 context = new Model1();
            return context.TrangThais.ToList();
        }
    }
}
