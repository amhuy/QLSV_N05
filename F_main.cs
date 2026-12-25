using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QLSV_HUY_N05
{
    public partial class F_main : Form
    {
        public F_main()
        {
            InitializeComponent();
        }

        private void sINHVIÊNToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.an();
            F_sinhvien f=new F_sinhvien();
            f.MdiParent = this;
            f.WindowState= FormWindowState.Maximized;
            f.Show();
        }
        public void an()
        {
           
        }
        public void hien( )
        {
            
        }
        private void hien1from(Form a)
        {
            this.an();
            
            
            foreach (Form chill in this.MdiChildren.Cast<Form>().ToArray())
            {
               if(a.GetType()!=chill.GetType()) chill.Close();
               
            }
           
            a.MdiParent = this;
            a.WindowState = FormWindowState.Maximized;
             a.Show();
        }
        private void F_main_Load(object sender, EventArgs e)
        {
            this.hien();
        }

        private void qUẢNLÝToolStripMenuItem_Click(object sender, EventArgs e)
        {
          
        }

        private void kHOAToolStripMenuItem_Click(object sender, EventArgs e)
        {
           this.hien1from(new F_khoa());
        }

        private void mÔNHỌCToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.hien1from(new F_monhoc());
        }

        private void đIỂMToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.hien1from(new F_ketqua());
        }
    }
}
