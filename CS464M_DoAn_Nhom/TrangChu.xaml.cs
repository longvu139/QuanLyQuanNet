using System;
using System.Linq;
using System.Windows;
using System.Windows.Threading;

namespace CS464M_DoAn_Nhom
{
    public partial class TrangChu : Window
    {
        QuanLyQuanNetEntities qlnet = new QuanLyQuanNetEntities();
        DispatcherTimer timer;

        public TrangChu()
        {
            InitializeComponent();

            // Khởi tạo timer cập nhật 1s/lần
            timer = new DispatcherTimer();
            timer.Interval = TimeSpan.FromSeconds(1);
            timer.Tick += Timer_Tick;
        }

        private void Timer_Tick(object sender, EventArgs e)
        {
            LoadData();
        }

        public void CheckRole(TaiKhoan taiKhoan)
        {
            if (taiKhoan.LoaiTaiKhoan.ToLower() != "admin")
            {
                mnQLNV.IsEnabled = false;
                mnDoanhThu.IsEnabled = false;
            }
        }

        private void BtnCraeteUser_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new TaoTK();
            dialog.Owner = this;
            dialog.ShowDialog();
        }

        private void MnTrangChu_Click(object sender, RoutedEventArgs e)
        {
            TrangChu tc = new TrangChu();
            this.Close();
            tc.Show();
        }

        private void MnQLNV_Click(object sender, RoutedEventArgs e)
        {
            QLNV qlnv = new QLNV();
            this.Close();
            qlnv.Show();
        }

        private void MnDoanhThu_Click(object sender, RoutedEventArgs e)
        {
            DoanhThu dt = new DoanhThu();
            this.Close();
            dt.Show();
        }

        private void BtnMoMay_Click(object sender, RoutedEventArgs e)
        {
            MoMay mm = new MoMay();
            mm.Owner = this;
            mm.ShowDialog();
        }

        private void BtnLogOut_Click(object sender, RoutedEventArgs e)
        {
            MainWindow main = new MainWindow();
            this.Close();
            main.Show();
        }

        // 🔹 Load danh sách máy và tính giờ đã dùng
        public void LoadData()
        {
            var danhSach = (from may in qlnet.Mays
                            join sd in qlnet.SuDungMays
                                on may.MaMay equals sd.MaMay into sdGroup
                            from sd in sdGroup
                                .Where(x => x.GioKetThuc == null) // chỉ lấy phiên đang chạy
                                .OrderByDescending(x => x.GioBatDau)
                                .Take(1)
                                .DefaultIfEmpty()
                            join tk in qlnet.TaiKhoans
                                on sd.MaTaiKhoan equals tk.MaTaiKhoan into tkGroup
                            from tk in tkGroup.DefaultIfEmpty()
                            select new
                            {
                                may.MaMay,
                                TenTaiKhoan = tk != null ? tk.TenTaiKhoan : "",
                                may.TrangThai,
                                GioBatDau = sd != null ? sd.GioBatDau : (DateTime?)null,
                                GioBatDauGoc = sd != null ? sd.GioBatDau : (DateTime?)null,
                                SoTien = tk != null ? tk.SoTien : 0
                            })
                            .AsEnumerable() // chuyển sang LINQ to Objects để tính toán
                            .Select(x => new
                            {
                                x.MaMay,
                                x.TenTaiKhoan,
                                x.TrangThai,
                                x.GioBatDau,
                                SoGioDaDung = x.GioBatDauGoc != null
                                              ? (DateTime.Now - x.GioBatDauGoc.Value).TotalHours
                                              : 0,
                                x.SoTien
                            })
                            .ToList();

            dgMay.ItemsSource = danhSach;
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            LoadData();
            timer.Start(); // bắt đầu cập nhật liên tục
        }

        private void BtnNapTien_Click(object sender, RoutedEventArgs e)
        {
            NapTien nap = new NapTien();
            nap.Owner = this;
            nap.ShowDialog();
        }

        // 🔹 Khóa máy
        private void btnLock_Click(object sender, RoutedEventArgs e)
        {
            if (dgMay.SelectedItem == null)
            {
                MessageBox.Show("Vui lòng chọn máy cần khóa!");
                return;
            }

            // Lấy mã máy đang chọn
            var selected = (dynamic)dgMay.SelectedItem;
            string maMay = selected.MaMay;

            // Lấy phiên sử dụng đang chạy
            var suDung = qlnet.SuDungMays
                .FirstOrDefault(s => s.MaMay == maMay && s.GioKetThuc == null);

            if (suDung == null)
            {
                MessageBox.Show("Máy này hiện không có phiên sử dụng!");
                return;
            }

            // Cập nhật giờ kết thúc
            suDung.GioKetThuc = DateTime.Now;

            // Tính số giờ đã dùng
            if (suDung.GioBatDau.HasValue)
            {
                TimeSpan tg = suDung.GioKetThuc.Value - suDung.GioBatDau.Value;
                suDung.SoGioDaDung = (decimal?)tg.TotalHours; // ép double → decimal?
            }
            else
            {
                suDung.SoGioDaDung = 0;
            }

            // Tính tiền (10.000 VND/giờ)
            decimal giaTienMoiGio = 10000m;
            decimal gioDaDung = suDung.SoGioDaDung ?? 0;
            decimal tienTru = gioDaDung * giaTienMoiGio;
            suDung.TienTru = tienTru;

            // Cập nhật số tiền trong tài khoản
            var taiKhoan = qlnet.TaiKhoans.FirstOrDefault(t => t.MaTaiKhoan == suDung.MaTaiKhoan);
            if (taiKhoan != null)
            {
                if (taiKhoan.SoTien == null) taiKhoan.SoTien = 0;
                taiKhoan.SoTien -= tienTru;
                if (taiKhoan.SoTien < 0) taiKhoan.SoTien = 0;
            }

            // Đổi trạng thái máy
            var may = qlnet.Mays.FirstOrDefault(m => m.MaMay == maMay);
            if (may != null)
            {
                may.TrangThai = "CHƯA SỬ DỤNG";
            }

            // Lưu vào DB
            qlnet.SaveChanges();

            MessageBox.Show($"Đã khóa máy {maMay}. Trừ {tienTru} VND khỏi tài khoản.");

            // Refresh lại danh sách
            LoadData();
        }



    }
}
