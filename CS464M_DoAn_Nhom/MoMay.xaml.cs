using System;
using System.Linq;
using System.Windows;

namespace CS464M_DoAn_Nhom
{
    public partial class MoMay : Window
    {
        QuanLyQuanNetEntities qlnet = new QuanLyQuanNetEntities();

        public MoMay()
        {
            InitializeComponent();
            LoadMaMay();
        }

        private void LoadMaMay()
        {
            // Lấy danh sách máy chưa sử dụng
            var dsMay = qlnet.Mays
                             .Where(m => m.TrangThai == "CHƯA SỬ DỤNG")
                             .Select(m => m.MaMay)
                             .ToList();

            cbMaMay.ItemsSource = dsMay;
        }

        private void btnMoMay_Click(object sender, RoutedEventArgs e)
        {
            if (cbMaMay.SelectedItem == null || string.IsNullOrWhiteSpace(txtTenTK.Text))
            {
                MessageBox.Show("Vui lòng chọn máy và nhập tên tài khoản!");
                return;
            }

            string maMay = cbMaMay.SelectedItem.ToString();
            string tenTK = txtTenTK.Text.Trim();

            var may = qlnet.Mays.FirstOrDefault(m => m.MaMay == maMay);
            var taiKhoan = qlnet.TaiKhoans.FirstOrDefault(t => t.TenTaiKhoan == tenTK);

            if (may == null)
            {
                MessageBox.Show("Không tìm thấy máy!");
                return;
            }
            if (taiKhoan == null)
            {
                MessageBox.Show("Không tìm thấy tài khoản!");
                return;
            }
            if (may.TrangThai == "ĐANG SỬ DỤNG")
            {
                MessageBox.Show("Máy này đang được sử dụng!");
                return;
            }

            // Cập nhật trạng thái máy
            may.TrangThai = "ĐANG SỬ DỤNG";

            // Thêm bản ghi sử dụng
            var suDung = new SuDungMay
            {
                MaMay = may.MaMay,
                MaTaiKhoan = taiKhoan.MaTaiKhoan,
                GioBatDau = DateTime.Now,
                SoGioDaDung = 0,
                TienTru = 0
            };

            qlnet.SuDungMays.Add(suDung);
            qlnet.SaveChanges();

            MessageBox.Show($"Đã mở máy {maMay} cho tài khoản {tenTK}");
            this.Close();
        }
    }
}
