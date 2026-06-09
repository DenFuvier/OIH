using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace OIH
{
    public partial class UserControl1 : UserControl
    {
        public UserControl1()
        {
            InitializeComponent();
            this.BackColor = ColorTranslator.FromHtml("#F4E8D3");
            this.MouseEnter += kjwfh_MouseEnter;
            this.MouseLeave += dsfsdf_MMM;
        }

        private void dsfsdf_MMM(object sender, EventArgs e)
        {
            this.BackColor = ColorTranslator.FromHtml("#F4E8D3");
        }

        private void kjwfh_MouseEnter(object sender, EventArgs e)
        {
            this.BackColor = ColorTranslator.FromHtml("#67BA80");
        }

        public void SetData(partners_import X)
        {
            label1.Text = X.TypePartner + " | " + X.NamePartner;
            label2.Text = X.Director;
            label3.Text = X.Phone.ToString();
            label4.Text = "Ваш рейтинг:" + X.Rating.ToString();
            label5.Text = X.Rating.ToString();
        }

        private void UserControl1_Load(object sender, EventArgs e)
        {

        }
    }
}
