using System;
using System.Windows.Forms;

namespace Bai03_03
{
    public partial class Form2 : Form
    {
        public string MSNV
        {
            get { return txtMSNV.Text; }
            set { txtMSNV.Text = value; }
        }
        public string TenNV
        {
            get { return txtTenNV.Text; }
            set { txtTenNV.Text = value; }
        }
        public string LuongCB
        {
            get { return txtLuongCB.Text; }
            set { txtLuongCB.Text = value; }
        }

        public Form2()
        {
            InitializeComponent();
        }

        private void btnDongY_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(MSNV) || string.IsNullOrWhiteSpace(TenNV) || string.IsNullOrWhiteSpace(LuongCB))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin!");
                return;
            }
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void btnBoQua_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}
