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
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace CS464M_DoAn_Nhom
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        int sai = 0;
        QuanLyQuanNetEntities qlnet = new QuanLyQuanNetEntities();
        public MainWindow()
        {
            InitializeComponent();
        }

        private void BtnExit_Click(object sender, RoutedEventArgs e)
        {
            MessageBoxResult result = MessageBox.Show("Do you want to exit?", "Chosse your option!", MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (result == MessageBoxResult.Yes)
            {
                Application.Current.Shutdown();
            }
        }
        
        private void BtnLogin_Click(object sender, RoutedEventArgs e)
        {
            string tenTK = txtUserName.Text;
            string matkhau = txtPass.Password;
            TaiKhoan tk = qlnet.TaiKhoans.FirstOrDefault(t => t.TenTaiKhoan == tenTK && t.MatKhau == matkhau);
            if (tk != null)
            {
                
                if (tk.LoaiTaiKhoan == "admin")
                {
                    TrangChu tc = new TrangChu();
                    this.Close();
                    tc.Show();
                }
                else if (tk.LoaiTaiKhoan == "thungan")
                {
                    TrangChu tc = new TrangChu();
                    tc.CheckRole(tk);
                    this.Close();
                    tc.Show();
                }
                else
                {
                    MessageBox.Show("Tai khoan cua ban dang o phan quyen la khach hang nen khong the login vao he thong quan tri! vui long lien he lai sau!");
                }
            }
            else
            {
                sai++;
                MessageBox.Show("Ban da nhap sai tai khoan hoac mat khau " + sai + " lan!");
                if (sai == 3)
                {
                    MessageBox.Show("Ban nhap sai qua 3 lan, he thong tu dong thoat!");
                    Application.Current.Shutdown();
                }
            }
        }
    }
}
