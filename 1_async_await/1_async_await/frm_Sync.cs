using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _1_async_await
{
    public partial class frm_Sync : Form
    {
        public frm_Sync()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            DoSomeTask();
        }
              

        private void frm_Sync_Load(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            DoSomeTask2();
        }

        public void DoSomeTask()
        {
            label1.Text = "Work Started";
            Thread.Sleep(30000);
            label1.Text = "Work Completed";
        }

        public void DoSomeTask2()
        {
            label2.Text = "Work Started";
            Thread.Sleep(30000);
            label2.Text = "Work Completed";
        }
    }
}
