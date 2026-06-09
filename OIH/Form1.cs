using System;
using System.CodeDom;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace OIH
{
    public partial class Form1 : Form
    {
        SQLConnect sql = new SQLConnect();

        public Form1()
        {
            InitializeComponent();
            LoadPartners();
        }
        private void LoadPartners()
        {
            string cs = sql.GetConnect();
            try
            {
                using (var con = new MySqlConnection(cs))
                using (var cmd = new MySqlCommand("SELECT * FROM partners_import", con))
                {
                    con.Open();
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            var XXX = new partners_import
                            {
                               ID = reader.GetInt32(0),
                               TypePartner = reader.GetString(1),
                               NamePartner = reader.GetString(2),
                                Director = reader.GetString(3),
                                E_mail = reader.GetString(4),
                                Phone = reader.GetInt64(5),
                                UR_Adress = reader.GetString(6),
                                INN = reader.GetInt64(7),
                                Rating = reader.GetInt32(8)
                            };
                            UserControl1 userControl1 = new UserControl1();
                            userControl1.SetData( XXX );
                            flowLayoutPanel1.Controls.Add( userControl1 );
                        }
                    }               
                }
            }
            catch (MySqlException exd)
            {
                MessageBox.Show(exd.Message);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            
        
        }
    }
}
