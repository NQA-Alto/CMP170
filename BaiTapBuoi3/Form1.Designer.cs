namespace BaiTapBuoi3
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lsvDanhSach = new ListView();
            colHo = new ColumnHeader();
            colTen = new ColumnHeader();
            colDienThoai = new ColumnHeader();
            lblHo = new Label();
            lblTen = new Label();
            lblDienThoai = new Label();
            txtHo = new TextBox();
            txtTen = new TextBox();
            txtPhone = new TextBox();
            btnThem = new Button();
            btnSua = new Button();
            btnXoa = new Button();
            SuspendLayout();
            // 
            // lsvDanhSach
            // 
            lsvDanhSach.Columns.AddRange(new ColumnHeader[] { colHo, colTen, colDienThoai });
            lsvDanhSach.FullRowSelect = true;
            lsvDanhSach.GridLines = true;
            lsvDanhSach.Location = new Point(29, 31);
            lsvDanhSach.MultiSelect = false;
            lsvDanhSach.Name = "lsvDanhSach";
            lsvDanhSach.Size = new Size(404, 267);
            lsvDanhSach.TabIndex = 0;
            lsvDanhSach.UseCompatibleStateImageBehavior = false;
            lsvDanhSach.View = View.Details;
            lsvDanhSach.SelectedIndexChanged += lsvDanhSach_SelectedIndexChanged;
            // 
            // colHo
            // 
            colHo.Text = "Họ";
            colHo.Width = 120;
            // 
            // colTen
            // 
            colTen.Text = "Tên";
            colTen.Width = 120;
            // 
            // colDienThoai
            // 
            colDienThoai.Text = "Điện thoại";
            colDienThoai.Width = 155;
            // 
            // lblHo
            // 
            lblHo.AutoSize = true;
            lblHo.Location = new Point(472, 47);
            lblHo.Name = "lblHo";
            lblHo.Size = new Size(29, 20);
            lblHo.TabIndex = 1;
            lblHo.Text = "Họ";
            // 
            // lblTen
            // 
            lblTen.AutoSize = true;
            lblTen.Location = new Point(472, 106);
            lblTen.Name = "lblTen";
            lblTen.Size = new Size(32, 20);
            lblTen.TabIndex = 2;
            lblTen.Text = "Tên";
            // 
            // lblDienThoai
            // 
            lblDienThoai.AutoSize = true;
            lblDienThoai.Location = new Point(472, 165);
            lblDienThoai.Name = "lblDienThoai";
            lblDienThoai.Size = new Size(78, 20);
            lblDienThoai.TabIndex = 3;
            lblDienThoai.Text = "Điện thoại";
            // 
            // txtHo
            // 
            txtHo.Location = new Point(472, 70);
            txtHo.Name = "txtHo";
            txtHo.Size = new Size(218, 27);
            txtHo.TabIndex = 4;
            // 
            // txtTen
            // 
            txtTen.Location = new Point(472, 129);
            txtTen.Name = "txtTen";
            txtTen.Size = new Size(218, 27);
            txtTen.TabIndex = 5;
            // 
            // txtPhone
            // 
            txtPhone.Location = new Point(472, 188);
            txtPhone.Name = "txtPhone";
            txtPhone.Size = new Size(218, 27);
            txtPhone.TabIndex = 6;
            // 
            // btnThem
            // 
            btnThem.Location = new Point(472, 254);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(70, 34);
            btnThem.TabIndex = 7;
            btnThem.Text = "Thêm";
            btnThem.UseVisualStyleBackColor = true;
            btnThem.Click += btnThem_Click;
            // 
            // btnSua
            // 
            btnSua.Location = new Point(552, 254);
            btnSua.Name = "btnSua";
            btnSua.Size = new Size(60, 34);
            btnSua.TabIndex = 8;
            btnSua.Text = "Sửa";
            btnSua.UseVisualStyleBackColor = true;
            btnSua.Click += btnSua_Click;
            // 
            // btnXoa
            // 
            btnXoa.Location = new Point(622, 254);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(68, 34);
            btnXoa.TabIndex = 9;
            btnXoa.Text = "Xóa";
            btnXoa.UseVisualStyleBackColor = true;
            btnXoa.Click += btnXoa_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(728, 333);
            Controls.Add(btnXoa);
            Controls.Add(btnSua);
            Controls.Add(btnThem);
            Controls.Add(txtPhone);
            Controls.Add(txtTen);
            Controls.Add(txtHo);
            Controls.Add(lblDienThoai);
            Controls.Add(lblTen);
            Controls.Add(lblHo);
            Controls.Add(lsvDanhSach);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Form đăng nhập";
            ResumeLayout(false);
            PerformLayout();
        }

        private ListView lsvDanhSach;
        private ColumnHeader colHo;
        private ColumnHeader colTen;
        private ColumnHeader colDienThoai;
        private Label lblHo;
        private Label lblTen;
        private Label lblDienThoai;
        private TextBox txtHo;
        private TextBox txtTen;
        private TextBox txtPhone;
        private Button btnThem;
        private Button btnSua;
        private Button btnXoa;
    }
}
