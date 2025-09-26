using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace CS464M_DoAn_Nhom
{
    /// <summary>
    /// Interaction logic for TaoTK.xaml
    /// </summary>
    public partial class TaoTK : Window
    {
        QuanLyQuanNetEntities qlnet = new QuanLyQuanNetEntities();
        public TaoTK()
        {
            InitializeComponent();
        }

        private void BtnThemMoi_Click(object sender, RoutedEventArgs e)
        {
            string tenTK = txtTk.Text;
            string mKhau = txtMk.Text;
            decimal soTienNap;
            if (!decimal.TryParse(txtTienNap.Text, out soTienNap))
            {
                MessageBox.Show("Số tiền nạp không hợp lệ!");
                return;
            }
            if (qlnet.TaiKhoans.Any(t => t.TenTaiKhoan == tenTK))
            {
                MessageBox.Show("Tên tài khoản đã được sử dụng!");
                return;
            }
            var taiKhoanMoi = new TaiKhoan
            {
                TenTaiKhoan = tenTK,
                MatKhau = mKhau,
                SoTien = soTienNap,
                LoaiTaiKhoan = "khach"
            };
            qlnet.TaiKhoans.Add(taiKhoanMoi);
            qlnet.SaveChanges();
            MessageBox.Show("Thêm thành công!");
            var lichsuNap = new LichSuNapTien
            {
                MaTaiKhoan = taiKhoanMoi.MaTaiKhoan,
                GioNap = DateTime.Now,
                SoTien = soTienNap
            };
            qlnet.LichSuNapTiens.Add(lichsuNap);
            qlnet.SaveChanges();
            this.Close();
        }
    }
}
