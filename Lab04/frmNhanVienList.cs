using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Lab04
{
    public partial class frmNhanVienList : Form
    {
        List<Employee> dsNV = new List<Employee>();

        public frmNhanVienList()
        {
            InitializeComponent();
        }

        private void frmNhanVienList_Load(object sender, EventArgs e)
        {
            loadData();
        }

        void loadData()
        {
            dgvNhanVien.DataSource = null;
            dgvNhanVien.DataSource = dsNV;
        }
        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void dvgNhanVien_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            frmNhanVien f = new frmNhanVien();
            if (f.ShowDialog() == DialogResult.OK)
            {
                dsNV.Add(f.NhanVien);
                loadData();
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dgvNhanVien.CurrentRow == null) return;

            Employee item = dgvNhanVien.CurrentRow.DataBoundItem as Employee;

            frmNhanVien f = new frmNhanVien(item);
            if (f.ShowDialog() == DialogResult.OK)
            {
                // Giá trị đã được cập nhật ngay trong form con
                loadData();
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvNhanVien.CurrentRow == null) return;

            Employee item = dgvNhanVien.CurrentRow.DataBoundItem as Employee;

            if (MessageBox.Show("Bạn có chắc muốn xóa?", "Xóa",
                MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                dsNV.Remove(item);
                loadData();
            }
        }
    }
}
