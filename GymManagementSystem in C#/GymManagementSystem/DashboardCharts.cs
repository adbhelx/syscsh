using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.Windows.Forms.DataVisualization.Charting;

namespace GymManagementSystem
{
    public partial class DashboardCharts : Form
    {
        private string connectionString = @"Data Source=.\SQLEXPRESS;AttachDbFilename=F:\Sem.4\C# Projects\GymManagementSystem in C#\GymManagementSystem\Gym.mdf;Integrated Security=True;User Instance=True";

        public DashboardCharts()
        {
            InitializeComponent();
            LoadAllCharts();
        }

        private void LoadAllCharts()
        {
            LoadGenderChart();
            LoadMembershipChart();
            LoadMonthlyJoinChart();
            LoadEquipmentCostChart();
        }

        // رسم بياني دائري لعدد الأعضاء حسب الجنس
        private void LoadGenderChart()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();
                    string query = "SELECT gender, COUNT(*) as count FROM members GROUP BY gender";
                    SqlCommand cmd = new SqlCommand(query, con);
                    SqlDataReader reader = cmd.ExecuteReader();

                    chartGender.Series.Clear();
                    Series series = new Series("Gender Distribution");
                    series.ChartType = SeriesChartType.Pie;

                    while (reader.Read())
                    {
                        string gender = reader["gender"].ToString();
                        int count = Convert.ToInt32(reader["count"]);
                        
                        if (!string.IsNullOrEmpty(gender))
                        {
                            series.Points.AddXY(gender, count);
                        }
                    }

                    chartGender.Series.Add(series);
                    chartGender.Titles.Clear();
                    chartGender.Titles.Add("توزيع الأعضاء حسب الجنس");
                    
                    // إضافة labels للقيم
                    series.IsValueShownAsLabel = true;
                    series.LabelFormat = "{0}";
                    
                    reader.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("خطأ في تحميل بيانات الجنس: " + ex.Message);
            }
        }

        // رسم بياني شريطي لتوزيع الأعضاء حسب نوع العضوية
        private void LoadMembershipChart()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();
                    string query = "SELECT mem_time, COUNT(*) as count FROM members GROUP BY mem_time";
                    SqlCommand cmd = new SqlCommand(query, con);
                    SqlDataReader reader = cmd.ExecuteReader();

                    chartMembership.Series.Clear();
                    Series series = new Series("Membership Type");
                    series.ChartType = SeriesChartType.Bar;

                    while (reader.Read())
                    {
                        string memType = reader["mem_time"].ToString();
                        int count = Convert.ToInt32(reader["count"]);
                        
                        if (!string.IsNullOrEmpty(memType))
                        {
                            series.Points.AddXY(memType, count);
                        }
                    }

                    chartMembership.Series.Add(series);
                    chartMembership.Titles.Clear();
                    chartMembership.Titles.Add("توزيع الأعضاء حسب نوع العضوية");
                    
                    series.IsValueShownAsLabel = true;
                    chartMembership.ChartAreas[0].AxisX.Title = "نوع العضوية";
                    chartMembership.ChartAreas[0].AxisY.Title = "عدد الأعضاء";
                    
                    reader.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("خطأ في تحميل بيانات العضوية: " + ex.Message);
            }
        }

        // رسم بياني خطي لإحصائيات الانضمام حسب الشهر
        private void LoadMonthlyJoinChart()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();
                    // نستخرج الشهر من تاريخ الانضمام jod
                    string query = @"SELECT 
                                        SUBSTRING(jod, 4, 2) as month,
                                        COUNT(*) as count 
                                    FROM members 
                                    WHERE jod IS NOT NULL AND jod != ''
                                    GROUP BY SUBSTRING(jod, 4, 2)
                                    ORDER BY SUBSTRING(jod, 4, 2)";
                    SqlCommand cmd = new SqlCommand(query, con);
                    SqlDataReader reader = cmd.ExecuteReader();

                    chartMonthly.Series.Clear();
                    Series series = new Series("Monthly Joins");
                    series.ChartType = SeriesChartType.Column;
                    series.Color = Color.FromArgb(75, 192, 192);

                    Dictionary<string, int> monthData = new Dictionary<string, int>();

                    while (reader.Read())
                    {
                        string month = reader["month"].ToString();
                        int count = Convert.ToInt32(reader["count"]);
                        
                        if (!string.IsNullOrEmpty(month))
                        {
                            monthData[month] = count;
                        }
                    }

                    // ترتيب البيانات حسب الشهر
                    foreach (var item in monthData.OrderBy(x => x.Key))
                    {
                        series.Points.AddXY(GetMonthName(item.Key), item.Value);
                    }

                    chartMonthly.Series.Add(series);
                    chartMonthly.Titles.Clear();
                    chartMonthly.Titles.Add("إحصائيات الانضمام الشهرية");
                    
                    series.IsValueShownAsLabel = true;
                    chartMonthly.ChartAreas[0].AxisX.Title = "الشهر";
                    chartMonthly.ChartAreas[0].AxisY.Title = "عدد المنضمين";
                    
                    reader.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("خطأ في تحميل بيانات الانضمام: " + ex.Message);
            }
        }

        // رسم بياني لتكلفة المعدات
        private void LoadEquipmentCostChart()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();
                    string query = "SELECT TOP 10 name, CAST(cost as float) as cost FROM equipment ORDER BY CAST(cost as float) DESC";
                    SqlCommand cmd = new SqlCommand(query, con);
                    SqlDataReader reader = cmd.ExecuteReader();

                    chartEquipment.Series.Clear();
                    Series series = new Series("Equipment Cost");
                    series.ChartType = SeriesChartType.Column;
                    series.Color = Color.FromArgb(255, 99, 132);

                    while (reader.Read())
                    {
                        string name = reader["name"].ToString();
                        double cost = Convert.ToDouble(reader["cost"]);
                        
                        if (!string.IsNullOrEmpty(name))
                        {
                            series.Points.AddXY(name, cost);
                        }
                    }

                    chartEquipment.Series.Add(series);
                    chartEquipment.Titles.Clear();
                    chartEquipment.Titles.Add("تكلفة المعدات (أعلى 10)");
                    
                    series.IsValueShownAsLabel = true;
                    chartEquipment.ChartAreas[0].AxisX.Title = "المعدات";
                    chartEquipment.ChartAreas[0].AxisY.Title = "التكلفة";
                    chartEquipment.ChartAreas[0].AxisX.Interval = 1;
                    chartEquipment.ChartAreas[0].AxisX.LabelStyle.Angle = -45;
                    
                    reader.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("خطأ في تحميل بيانات المعدات: " + ex.Message);
            }
        }

        // دالة مساعدة لتحويل رقم الشهر إلى اسم
        private string GetMonthName(string monthNumber)
        {
            try
            {
                int month = int.Parse(monthNumber);
                string[] months = { "يناير", "فبراير", "مارس", "أبريل", "مايو", "يونيو", 
                                  "يوليو", "أغسطس", "سبتمبر", "أكتوبر", "نوفمبر", "ديسمبر" };
                
                if (month >= 1 && month <= 12)
                    return months[month - 1];
                else
                    return monthNumber;
            }
            catch
            {
                return monthNumber;
            }
        }

        // زر التحديث
        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadAllCharts();
            MessageBox.Show("تم تحديث الرسوم البيانية بنجاح!", "تحديث");
        }

        // زر الطباعة
        private void btnPrint_Click(object sender, EventArgs e)
        {
            try
            {
                PrintDialog printDialog = new PrintDialog();
                if (printDialog.ShowDialog() == DialogResult.OK)
                {
                    MessageBox.Show("ستتم طباعة الرسوم البيانية", "طباعة");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("خطأ في الطباعة: " + ex.Message);
            }
        }

        // زر الإغلاق
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
