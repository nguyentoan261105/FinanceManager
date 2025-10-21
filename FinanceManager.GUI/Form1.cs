using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace FinanceManager.GUI
{
    public partial class Form1 : Form
    {
        //private User _currentUser;
        public Form1()
        {
            InitializeComponent();
        }

        //private void Form1_Load(object sender, EventArgs e)
        //{
        //    try
        //    {
        //        using (var db = new FinanceManager())
        //        {
        //            // 🔹 Lấy user đầu tiên trong database (giả lập người đăng nhập)
        //            _currentUser = db.Users.FirstOrDefault();

        //            if (_currentUser == null)
        //            {
        //                MessageBox.Show("Chưa có người dùng nào trong hệ thống!", "Thông báo");
        //                return;
        //            }

        //            // 🔹 Hiển thị thông tin người dùng
        //            lblUsername.Text = _currentUser.Username;
        //            lblFullName.Text = _currentUser.FullName;
        //            lblEmail.Text = _currentUser.Email;

        //            // 🔹 Lấy danh sách ngân sách của người dùng
        //            var budgets = db.Budgets
        //                            .Where(b => b.UserId == _currentUser.Id)
        //                            .Select(b => new
        //                            {
        //                                b.Id,
        //                                b.Category,
        //                                b.Amount,
        //                                b.DateCreated
        //                            })
        //                            .ToList();

        //            dgvBudgets.DataSource = budgets;
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        MessageBox.Show("Lỗi khi tải dữ liệu: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        //    }
        //}
    }
}
