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
    /// Interaction logic for NapTien.xaml
    /// </summary>
    public partial class NapTien : Window
    {
        QuanLyQuanNetEntities qlnet = new QuanLyQuanNetEntities();
        public NapTien()
        {
            InitializeComponent();
        }

        private void BtnNap_Click(object sender, RoutedEventArgs e)
        {
            string tenTK = txtTenTK.Text;
            decimal soTienNap;
            if (!decimal.TryParse(txtSoTien.Text, out soTienNap))
            {
                MessageBox.Show("Số tiền nạp không hợp lệ!");
                return;
            }
            var taiKhoan = qlnet.TaiKhoans.FirstOrDefault(t => t.TenTaiKhoan == tenTK);
            if (taiKhoan == null)
            {
                MessageBox.Show("Tài khoản không tồn tại!");
                return;
            }
            taiKhoan.SoTien += soTienNap;
            var lsNap = new LichSuNapTien
            {
                MaTaiKhoan = taiKhoan.MaTaiKhoan,
                GioNap = DateTime.Now,
                SoTien = soTienNap
            };
            qlnet.LichSuNapTiens.Add(lsNap);
            qlnet.SaveChanges();
            MessageBox.Show("Nạp tiền thành công!");
            this.Close();
        }
    }
}
