using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Automotive
{
    public partial class DashboardUC : UserControl
    {
        private int userId;
        private string connectionString = @"Data Source=localhost\SQLEXPRESS;Initial Catalog=AutomotiveDB;Integrated Security=True;";
        public DashboardUC(int userId)
        {
            InitializeComponent();
            this.userId = userId;
        }

        private void loadLowStock()
        {
            string query = @"
                            SELECT itemID as 'ID', itemName as 'Name', stock as 'Stock(s)'
                            FROM Items
                            WHERE stock <= 5";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {
                    conn.Open();

                    SqlDataAdapter sda = new SqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    sda.Fill(dt);

                    dgvLowStock.DataSource = dt;
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }

        private void loadClientInfoPending()
        {
            string query = @"
                            SELECT *
                            FROM Clients
                            WHERE userId = @userId AND isPending = 1";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {
                    conn.Open();

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@userId", userId);

                        SqlDataAdapter sda = new SqlDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        sda.Fill(dt);

                        dgvClientInfo.DataSource = dt;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }

        private void DashboardUC_Load(object sender, EventArgs e)
        {
            loadLowStock();
            loadClientInfoPending();
        }
    }
}
