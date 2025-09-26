using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace CS464M_DoAn_Nhom
{
    /// <summary>
    /// Interaction logic for QLNV.xaml
    /// </summary>
    public partial class QLNV : Window
    {
        QuanLyQuanNetEntities qlnet = new QuanLyQuanNetEntities();

        public QLNV()
        {
            InitializeComponent();
            LoadData();
        }

        private void LoadData()
        {
            var ds = qlnet.NhanViens.ToList();
            dgNhanVien.ItemsSource = ds;
        }

        private void dgNhanVien_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var nv = dgNhanVien.SelectedItem as NhanVien;
            if (nv != null)
            {
                txtManv.Text = nv.MaNhanVien.ToString();
                txtTennv.Text = nv.TenNhanVien;
                txtSdt.Text = nv.SoDienThoai;
                cbVitrilamviec.Text = nv.ViTriCongViec;
                cbCalamviec.Text = nv.CaLamViec;
            }
        }

        private void btnThemmoi_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTennv.Text) || string.IsNullOrWhiteSpace(txtSdt.Text))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin!");
                return;
            }

            var nv = new NhanVien
            {
                TenNhanVien = txtTennv.Text,
                SoDienThoai = txtSdt.Text,
                ViTriCongViec = (cbVitrilamviec.SelectedItem as ComboBoxItem)?.Content.ToString(),
                CaLamViec = (cbCalamviec.SelectedItem as ComboBoxItem)?.Content.ToString(),
                MaTaiKhoan = null
            };

            qlnet.NhanViens.Add(nv);
            qlnet.SaveChanges();
            LoadData();
            MessageBox.Show("Thêm nhân viên thành công!");
        }

        private void btnSua_Click(object sender, RoutedEventArgs e)
        {
            if (dgNhanVien.SelectedItem == null) return;

            var nv = dgNhanVien.SelectedItem as NhanVien;
            if (nv != null)
            {
                var nvDB = qlnet.NhanViens.Find(nv.MaNhanVien);
                if (nvDB != null)
                {
                    nvDB.TenNhanVien = txtTennv.Text;
                    nvDB.SoDienThoai = txtSdt.Text;
                    nvDB.ViTriCongViec = (cbVitrilamviec.SelectedItem as ComboBoxItem)?.Content.ToString();
                    nvDB.CaLamViec = (cbCalamviec.SelectedItem as ComboBoxItem)?.Content.ToString();

                    qlnet.SaveChanges();
                    LoadData();
                    MessageBox.Show("Sửa nhân viên thành công!");
                }
            }
        }

        private void btnXoa_Click(object sender, RoutedEventArgs e)
        {
            if (dgNhanVien.SelectedItem == null) return;

            var nv = dgNhanVien.SelectedItem as NhanVien;
            if (nv != null)
            {
                var nvDB = qlnet.NhanViens.Find(nv.MaNhanVien);
                if (nvDB != null)
                {
                    if (MessageBox.Show("Bạn có chắc muốn xóa nhân viên này?", "Xác nhận", MessageBoxButton.YesNo, MessageBoxImage.Warning) == MessageBoxResult.Yes)
                    {
                        qlnet.NhanViens.Remove(nvDB);
                        qlnet.SaveChanges();
                        LoadData();
                        MessageBox.Show("Xóa nhân viên thành công!");
                    }
                }
            }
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
    }
}
