namespace BaiTapBuoi3
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private bool IsInputValid()
        {
            if (string.IsNullOrWhiteSpace(txtHo.Text) ||
                string.IsNullOrWhiteSpace(txtTen.Text) ||
                string.IsNullOrWhiteSpace(txtPhone.Text))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ họ, tên và điện thoại.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }

        private void ClearInput()
        {
            txtHo.Clear();
            txtTen.Clear();
            txtPhone.Clear();
            txtHo.Focus();
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            if (!IsInputValid())
            {
                return;
            }

            ListViewItem item = new ListViewItem(txtHo.Text.Trim());
            item.SubItems.Add(txtTen.Text.Trim());
            item.SubItems.Add(txtPhone.Text.Trim());
            lsvDanhSach.Items.Add(item);
            ClearInput();
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (lsvDanhSach.SelectedItems.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn dòng cần sửa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!IsInputValid())
            {
                return;
            }

            ListViewItem item = lsvDanhSach.SelectedItems[0];
            item.Text = txtHo.Text.Trim();
            item.SubItems[1].Text = txtTen.Text.Trim();
            item.SubItems[2].Text = txtPhone.Text.Trim();
            ClearInput();
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (lsvDanhSach.SelectedItems.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn dòng cần xóa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult result = MessageBox.Show(
                "Bạn có muốn xóa dòng đang chọn không?",
                "Xác nhận xóa",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                lsvDanhSach.Items.Remove(lsvDanhSach.SelectedItems[0]);
                ClearInput();
            }
        }

        private void lsvDanhSach_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lsvDanhSach.SelectedItems.Count == 0)
            {
                return;
            }

            ListViewItem item = lsvDanhSach.SelectedItems[0];
            txtHo.Text = item.Text;
            txtTen.Text = item.SubItems[1].Text;
            txtPhone.Text = item.SubItems[2].Text;
        }
    }
}
