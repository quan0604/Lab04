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
    public partial class frmNhanVien : Form
    {
        public Employee NhanVien { get; set; }
        public frmNhanVien()
        {
            InitializeComponent();
        }
        public frmNhanVien(Employee nv) : this()
        {
            NhanVien = nv;
            txtMSNV.Text = nv.MSNV;
            txtTenNV.Text = nv.TenNV;
            txtLuongCB.Text = nv.LuongCB.ToString();
            txtMSNV.Enabled = false; 
        }

        private void btnDongY_Click(object sender, EventArgs e)
        {
            if (NhanVien == null) NhanVien = new Employee();

            NhanVien.MSNV = txtMSNV.Text;
            NhanVien.TenNV = txtTenNV.Text;
            NhanVien.LuongCB = int.Parse(txtLuongCB.Text);

            this.DialogResult = DialogResult.OK;
        }

        private void btnBoQua_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
        }
    }
}
