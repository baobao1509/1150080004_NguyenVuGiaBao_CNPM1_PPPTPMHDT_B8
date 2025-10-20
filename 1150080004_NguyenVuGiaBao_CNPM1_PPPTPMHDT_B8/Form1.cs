using Microsoft.Data.SqlClient;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
namespace _1150080004_NguyenVuGiaBao_CNPM1_PPPTPMHDT_B8
{
    public partial class Form1 : Form
    {
        // ====== CHỈNH ĐƯỜNG DẪN NẾU CẦN ======
        // Nếu bạn để QuanLySach.mdf trong thư mục dự án, bạn có thể dùng:
        // string strCon = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\QuanLySach.mdf;Integrated Security=True";
        // Hoặc dùng đường dẫn tuyệt đối như cũ (nhớ escape hoặc dùng @)
        string strCon = @"Data Source=LAPTOP-KAKA43LR\MSSQLSERVER02;Initial Catalog=QuanLyBanSach;User ID=sa;Password=15092004;Encrypt=True;Trust Server Certificate=True";

        SqlConnection sqlCon = null;

        // Controls (tạo ở code)
        private ListView lsvDanhSach;
        private TextBox txtMaXB, txtTenXB, txtDiaChi;
        private Button btnThem, btnSua, btnXoa, btnLamMoi;
        private Label lblMa, lblTen, lblDiaChi;

        public Form1()
        {
            BuildUI();
            // Gán sự kiện form closing để đóng kết nối an toàn
            this.FormClosing += Form1_FormClosing;
        }

        // ---------------------------
        // Mở kết nối (an toàn hơn: tạo mới nếu null or closed)
        void MoKetNoi()
        {
            try
            {
                if (sqlCon == null)
                    sqlCon = new SqlConnection(strCon);

                if (sqlCon.State == ConnectionState.Closed)
                    sqlCon.Open();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi mở kết nối SQL:\n" + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                throw;
            }
        }

        // ---------------------------
        // Đóng kết nối
        void DongKetNoi()
        {
            try
            {
                if (sqlCon != null && sqlCon.State == ConnectionState.Open)
                    sqlCon.Close();
            }
            catch
            {
                // ignore
            }
        }

        // ---------------------------
        // Hiển thị danh sách NXB
        void HienThiDanhSachXB()
        {
            try
            {
                MoKetNoi();
                using (SqlCommand cmd = new SqlCommand("HienThiXB", sqlCon))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        lsvDanhSach.Items.Clear();
                        while (reader.Read())
                        {
                            // Kiểm tra null trước khi GetString để tránh exception
                            string ma = reader.IsDBNull(0) ? "" : reader.GetString(0).Trim();
                            string ten = reader.IsDBNull(1) ? "" : reader.GetString(1);
                            string diachi = reader.IsDBNull(2) ? "" : reader.GetString(2);

                            ListViewItem lvi = new ListViewItem(ma);
                            lvi.SubItems.Add(ten);
                            lvi.SubItems.Add(diachi);
                            lsvDanhSach.Items.Add(lvi);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi hiển thị danh sách:\n" + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ---------------------------
        // Hiển thị chi tiết theo mã
        void HienThiChiTietXB(string maXB)
        {
            try
            {
                MoKetNoi();
                using (SqlCommand cmd = new SqlCommand("HienThiChiTietXB", sqlCon))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add(new SqlParameter("@MaXB", SqlDbType.Char, 10) { Value = maXB });

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            txtMaXB.Text = reader.IsDBNull(0) ? "" : reader.GetString(0).Trim();
                            txtTenXB.Text = reader.IsDBNull(1) ? "" : reader.GetString(1);
                            txtDiaChi.Text = reader.IsDBNull(2) ? "" : reader.GetString(2);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi lấy chi tiết:\n" + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ---------------------------
        // Sự kiện Load
        private void Form1_Load(object sender, EventArgs e)
        {
            HienThiDanhSachXB();
            txtMaXB.Focus();
        }

        // ---------------------------
        // Khi chọn 1 dòng trong ListView
        private void lsvDanhSach_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lsvDanhSach.SelectedItems.Count == 0) return;
            string maXB = lsvDanhSach.SelectedItems[0].SubItems[0].Text;
            HienThiChiTietXB(maXB);
        }

        // ---------------------------
        // Nút Thêm
        private void btnThem_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaXB.Text))
            {
                MessageBox.Show("Vui lòng nhập Mã NXB.", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMaXB.Focus();
                return;
            }

            try
            {
                MoKetNoi();
                using (SqlCommand cmd = new SqlCommand("ThemDuLieu", sqlCon))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add(new SqlParameter("@MaXB", SqlDbType.Char, 10) { Value = txtMaXB.Text.Trim() });
                    cmd.Parameters.Add(new SqlParameter("@TenXB", SqlDbType.NVarChar, 100) { Value = txtTenXB.Text.Trim() });
                    cmd.Parameters.Add(new SqlParameter("@DiaChi", SqlDbType.NVarChar, 500) { Value = txtDiaChi.Text.Trim() });

                    int kq = cmd.ExecuteNonQuery();
                    if (kq > 0)
                    {
                        MessageBox.Show("Thêm dữ liệu thành công!");
                        HienThiDanhSachXB();
                    }
                    else
                    {
                        MessageBox.Show("Không thể thêm (kq=0).");
                    }
                }
            }
            catch (SqlException sqlex)
            {
                MessageBox.Show("Lỗi SQL khi thêm:\n" + sqlex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi thêm:\n" + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ---------------------------
        // Nút Sửa
        private void btnSua_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaXB.Text))
            {
                MessageBox.Show("Vui lòng chọn / nhập Mã NXB để sửa.", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                MoKetNoi();
                using (SqlCommand cmd = new SqlCommand("SuaDuLieu", sqlCon))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add(new SqlParameter("@MaXB", SqlDbType.Char, 10) { Value = txtMaXB.Text.Trim() });
                    cmd.Parameters.Add(new SqlParameter("@TenXB", SqlDbType.NVarChar, 100) { Value = txtTenXB.Text.Trim() });
                    cmd.Parameters.Add(new SqlParameter("@DiaChi", SqlDbType.NVarChar, 500) { Value = txtDiaChi.Text.Trim() });

                    int kq = cmd.ExecuteNonQuery();
                    if (kq > 0)
                    {
                        MessageBox.Show("Cập nhật dữ liệu thành công!");
                        HienThiDanhSachXB();
                    }
                    else
                    {
                        MessageBox.Show("Không có bản ghi nào được cập nhật (kq=0).");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi sửa:\n" + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ---------------------------
        // Nút Xóa
        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (lsvDanhSach.SelectedItems.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn dòng cần xóa.", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string maXB = txtMaXB.Text.Trim();
            if (string.IsNullOrEmpty(maXB))
            {
                MessageBox.Show("Mã NXB không hợp lệ.", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show($"Bạn có chắc muốn xóa NXB có mã '{maXB}'?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            try
            {
                MoKetNoi();
                using (SqlCommand cmd = new SqlCommand("XoaDuLieu", sqlCon))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add(new SqlParameter("@MaXB", SqlDbType.Char, 10) { Value = maXB });

                    int kq = cmd.ExecuteNonQuery();
                    if (kq > 0)
                    {
                        MessageBox.Show("Xóa thành công!");
                        HienThiDanhSachXB();
                        // Xóa các textbox
                        txtMaXB.Clear();
                        txtTenXB.Clear();
                        txtDiaChi.Clear();
                    }
                    else
                    {
                        MessageBox.Show("Xóa không thành công (kq=0).");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi xóa:\n" + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ---------------------------
        // Nút Làm mới
        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            txtMaXB.Clear();
            txtTenXB.Clear();
            txtDiaChi.Clear();
            HienThiDanhSachXB();
            txtMaXB.Focus();
        }

        // Đóng kết nối khi đóng form
        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            DongKetNoi();
        }

        // ============================
        // InitializeComponent (tạo UI bằng code)
        // ============================
        private void BuildUI()
        {
            this.Text = "Quản lý Nhà xuất bản - Lab 6";
            this.Size = new Size(800, 520);
            this.StartPosition = FormStartPosition.CenterScreen;

            // ListView
            lsvDanhSach = new ListView();
            lsvDanhSach.Bounds = new Rectangle(10, 10, 560, 440);
            lsvDanhSach.View = View.Details;
            lsvDanhSach.FullRowSelect = true;
            lsvDanhSach.GridLines = true;
            lsvDanhSach.MultiSelect = false;
            lsvDanhSach.HideSelection = false;
            lsvDanhSach.SelectedIndexChanged += lsvDanhSach_SelectedIndexChanged;

            // Columns
            lsvDanhSach.Columns.Add("Mã NXB", 100, HorizontalAlignment.Left);
            lsvDanhSach.Columns.Add("Tên NXB", 220, HorizontalAlignment.Left);
            lsvDanhSach.Columns.Add("Địa chỉ", 220, HorizontalAlignment.Left);

            // Panel phải chứa form nhập
            Panel panelRight = new Panel();
            panelRight.Bounds = new Rectangle(580, 10, 200, 440);
            panelRight.BorderStyle = BorderStyle.None;

            // Labels + TextBoxes
            lblMa = new Label() { Text = "Mã NXB:", Location = new Point(5, 10), AutoSize = true };
            txtMaXB = new TextBox() { Location = new Point(5, 30), Width = 185 };

            lblTen = new Label() { Text = "Tên NXB:", Location = new Point(5, 65), AutoSize = true };
            txtTenXB = new TextBox() { Location = new Point(5, 85), Width = 185 };

            lblDiaChi = new Label() { Text = "Địa chỉ:", Location = new Point(5, 120), AutoSize = true };
            txtDiaChi = new TextBox() { Location = new Point(5, 140), Width = 185, Height = 100, Multiline = true, ScrollBars = ScrollBars.Vertical };

            // Buttons
            btnThem = new Button() { Text = "Thêm", Location = new Point(5, 255), Width = 85, Height = 30 };
            btnSua = new Button() { Text = "Sửa", Location = new Point(105, 255), Width = 85, Height = 30 };
            btnXoa = new Button() { Text = "Xóa", Location = new Point(5, 295), Width = 85, Height = 30 };
            btnLamMoi = new Button() { Text = "Làm mới", Location = new Point(105, 295), Width = 85, Height = 30 };

            // Gắn event
            btnThem.Click += btnThem_Click;
            btnSua.Click += btnSua_Click;
            btnXoa.Click += btnXoa_Click;
            btnLamMoi.Click += btnLamMoi_Click;

            // Thêm controls vào panel
            panelRight.Controls.Add(lblMa);
            panelRight.Controls.Add(txtMaXB);
            panelRight.Controls.Add(lblTen);
            panelRight.Controls.Add(txtTenXB);
            panelRight.Controls.Add(lblDiaChi);
            panelRight.Controls.Add(txtDiaChi);
            panelRight.Controls.Add(btnThem);
            panelRight.Controls.Add(btnSua);
            panelRight.Controls.Add(btnXoa);
            panelRight.Controls.Add(btnLamMoi);

            // Thêm vào form
            this.Controls.Add(lsvDanhSach);
            this.Controls.Add(panelRight);

            // Gắn sự kiện Load
            this.Load += Form1_Load;
        }
    }
}
