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
    /// Interaction logic for DoanhThu.xaml
    /// </summary>
    public partial class DoanhThu : Window
    {
        QuanLyQuanNetEntities qlnet = new QuanLyQuanNetEntities();
        public DoanhThu()
        {
            InitializeComponent();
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
        public void LoadDT()
        {
            dgDoanhThu.ItemsSource = qlnet.LichSuNapTiens.ToList();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            LoadDT();
        }

        private void BtnLocDoanhThu_Click(object sender, RoutedEventArgs e)
        {
            DateTime? ngayBatDau = dp_Start.SelectedDate;
            DateTime? ngayKetThuc = dp_End.SelectedDate;
            if (ngayBatDau == null || ngayKetThuc == null)
            {
                MessageBox.Show("Vui lòng chọn ngày để lọc!");
                return;
            }
            DateTime batDau = ngayBatDau.Value.Date;
            DateTime ketThuc = ngayKetThuc.Value.Date.AddDays(1).AddTicks(-1);
            var locData = qlnet.LichSuNapTiens.Where(x => x.GioNap >= batDau && x.GioNap <= ketThuc).ToList();
            dgDoanhThu.ItemsSource = locData;
        }
    }
}
