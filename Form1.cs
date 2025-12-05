using System;
using System.Windows.Forms;

namespace Bai03_03
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            Form2 frm = new Form2();
            if (frm.ShowDialog() == DialogResult.OK)
            {
                dataGridView1.Rows.Add(frm.MSNV, frm.TenNV, frm.LuongCB);
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow != null)
            {
                int idx = dataGridView1.CurrentRow.Index;
                Form2 frm = new Form2();
                frm.MSNV = dataGridView1.Rows[idx].Cells[0].Value?.ToString();
                frm.TenNV = dataGridView1.Rows[idx].Cells[1].Value?.ToString();
                frm.LuongCB = dataGridView1.Rows[idx].Cells[2].Value?.ToString();

                if (frm.ShowDialog() == DialogResult.OK)
                {
                    dataGridView1.Rows[idx].SetValues(frm.MSNV, frm.TenNV, frm.LuongCB);
                }
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow != null)
            {
                dataGridView1.Rows.RemoveAt(dataGridView1.CurrentRow.Index);
            }
        }

        private void btnDong_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
