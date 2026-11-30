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
using System.Windows.Forms.DataVisualization.Charting;

namespace Asemukele_Management_and_Scheduling_System
{
    public partial class Form6 : Form
    {
        // Paste this inside your Form class (e.g., inside public partial class DashboardForm : Form)

        protected override CreateParams CreateParams
        {
            get
            {
                CreateParams cp = base.CreateParams;
                // WS_EX_COMPOSITED: Forces Windows to render all controls off-screen first 
                // in memory before drawing them smoothly to the screen all at once.
                cp.ExStyle |= 0x02000000;
                return cp;
            }
        }
        public Form6()
        {
            InitializeComponent();
            InitializeConfettiEngine();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panel1_Paint_1(object sender, PaintEventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void Form6_Load(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Maximized;

            cmbYear.SelectedItem = DateTime.Now.Year.ToString();
            comboBox1.SelectedItem = DateTime.Now.ToString("MMMM");
            if (int.TryParse(cmbYear.SelectedItem?.ToString(), out int initialYear))
            {
                UpdateDashboardKPIs();
                LoadPackagePieChart();
                PopulateDashboardCharts();
                PopulateYearlyPlanCrossTab(initialYear);
            }

        }

        private void PopulateDashboardCharts()
        {
            if (cmbYear.SelectedItem == null || comboBox1.SelectedItem == null) return;

            string selectedYear = cmbYear.SelectedItem.ToString().Trim();
            string selectedMonth = comboBox1.SelectedItem.ToString().Trim();

            DateTime targetDate;
            if (!DateTime.TryParse($"{selectedMonth} 1, {selectedYear}", out targetDate))
            {
                targetDate = DateTime.Now;
            }

            string connectionString = @"Data Source=146.230.177.46;Persist Security Info=True;User ID=GroupWst19;Password=ngjb8;Encrypt=True;TrustServerCertificate=True";

            int activeCount = 0;
            int waitingCount = 0;
            int lapsedCount = 0;
            int paidCount = 0;
            int overdueCount = 0;

            string chartQuery = @"
        DECLARE @SelectedDate DATETIME = CAST(@Year + '-' + @MonthName + '-01' AS DATETIME);
        DECLARE @EndOfMonth DATETIME = EOMONTH(@SelectedDate);

        WITH DynamicClientStatus AS (
            SELECT 
                p.clientID,
                -- Total distinct calendar months paid up to this selection boundary
                (SELECT COUNT(DISTINCT DATEFROMPARTS(YEAR(pay.PaymentDate), MONTH(pay.PaymentDate), 1)) 
                 FROM Payment pay 
                 WHERE pay.clientID = p.clientID AND pay.PaymentDate <= @EndOfMonth) AS MonthsPaid,
                -- Check if they logged any transaction in the 3 months leading to this selected view
                (SELECT COUNT(*) 
                 FROM Payment lp 
                 WHERE lp.clientID = p.clientID 
                   AND lp.PaymentDate >= DATEADD(day, -90, @EndOfMonth) 
                   AND lp.PaymentDate <= @EndOfMonth) AS PaymentsInPast90Days,
                -- Flag if they completed a transaction inside this specific selected month
                (SELECT COUNT(*) 
                 FROM Payment mPay 
                 WHERE mPay.clientID = p.clientID 
                   AND YEAR(mPay.PaymentDate) = YEAR(@SelectedDate) 
                   AND MONTH(mPay.PaymentDate) = MONTH(@SelectedDate)) AS PaidThisMonth
            FROM Policy p
            WHERE p.Registration_Date <= @EndOfMonth
        )
        SELECT 
            -- Active Rule: 3+ distinct paid months and has paid within the last 90 days
            SUM(CASE WHEN MonthsPaid >= 3 AND PaymentsInPast90Days > 0 THEN 1 ELSE 0 END) AS ActiveCount,
            -- Waiting Rule: Less than 3 distinct paid months but still inside paying window
            SUM(CASE WHEN MonthsPaid < 3 AND PaymentsInPast90Days > 0 THEN 1 ELSE 0 END) AS WaitingCount,
            -- Lapsed Rule: Zero payments over the trailing 90 days
            SUM(CASE WHEN PaymentsInPast90Days = 0 THEN 1 ELSE 0 END) AS LapsedCount,
            
            -- Account status for Donut Chart
            SUM(CASE WHEN PaidThisMonth > 0 THEN 1 ELSE 0 END) AS PaidCount,
            SUM(CASE WHEN PaidThisMonth = 0 THEN 1 ELSE 0 END) AS OverdueCount
        FROM DynamicClientStatus;";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand(chartQuery, conn))
                {
                    cmd.Parameters.AddWithValue("@Year", selectedYear);
                    cmd.Parameters.AddWithValue("@MonthName", selectedMonth);
                    try
                    {
                        conn.Open();
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                activeCount = reader["ActiveCount"] != DBNull.Value ? Convert.ToInt32(reader["ActiveCount"]) : 0;
                                waitingCount = reader["WaitingCount"] != DBNull.Value ? Convert.ToInt32(reader["WaitingCount"]) : 0;
                                lapsedCount = reader["LapsedCount"] != DBNull.Value ? Convert.ToInt32(reader["LapsedCount"]) : 0;
                                paidCount = reader["PaidCount"] != DBNull.Value ? Convert.ToInt32(reader["PaidCount"]) : 0;
                                overdueCount = reader["OverdueCount"] != DBNull.Value ? Convert.ToInt32(reader["OverdueCount"]) : 0;
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Chart Sync Failure: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            chartPayment.Series.Clear(); chartPayment.ChartAreas.Clear(); chartPayment.Titles.Clear(); chartPayment.Legends.Clear();
            chartPayment.ChartAreas.Add("MainArea"); chartPayment.Legends.Add("Legend");
            var paymentSeries = new System.Windows.Forms.DataVisualization.Charting.Series { ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Doughnut };
            paymentSeries["DoughnutRadius"] = "60"; paymentSeries["PieLabelStyle"] = "Disabled";
            paymentSeries.LegendText = "#VALX (#VALY Clients)";
            paymentSeries.Points.AddXY("Paid", paidCount);
            paymentSeries.Points.AddXY("Overdue", overdueCount);
            paymentSeries.Points[0].Color = Color.Green; paymentSeries.Points[1].Color = Color.Red;
            chartPayment.Series.Add(paymentSeries);
            chartPayment.Titles.Add("Payment Performance");

            chartClientStatus.Series.Clear(); chartClientStatus.ChartAreas.Clear(); chartClientStatus.Titles.Clear(); chartClientStatus.Legends.Clear();
            chartClientStatus.ChartAreas.Add("MainArea"); chartClientStatus.Legends.Add("Legend");
            var clientSeries = new System.Windows.Forms.DataVisualization.Charting.Series { ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Pie };
            clientSeries["PieLabelStyle"] = "Disabled";
            clientSeries.LegendText = "#VALX: #VALY Clients";
            clientSeries.Points.AddXY("Active", activeCount);
            clientSeries.Points.AddXY("Waiting", waitingCount);
            clientSeries.Points.AddXY("Lapsed", lapsedCount);
            clientSeries.Points[0].Color = Color.Green; clientSeries.Points[1].Color = Color.SteelBlue; clientSeries.Points[2].Color = Color.Gray;
            chartClientStatus.Series.Add(clientSeries);
            chartClientStatus.Titles.Add("Client Distribution Matrix");

            chartRevenueProfit.Series.Clear(); chartRevenueProfit.ChartAreas.Clear(); chartRevenueProfit.Titles.Clear(); chartRevenueProfit.Legends.Clear();
            chartRevenueProfit.ChartAreas.Add("MainArea"); chartRevenueProfit.Legends.Add("Legend");
            var revenueSeries = new System.Windows.Forms.DataVisualization.Charting.Series { Name = "Revenue", ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Column, Color = Color.SteelBlue };

            string revenueQuery = @"
        SELECT m.MonthName, ISNULL(SUM(p.Amount), 0) AS TotalRevenue
        FROM (SELECT 1 AS M, 'Jan' AS MonthName UNION SELECT 2,'Feb' UNION SELECT 3,'Mar' UNION SELECT 4,'Apr' UNION SELECT 5,'May' UNION SELECT 6,'Jun' UNION SELECT 7,'Jul' UNION SELECT 8,'Aug' UNION SELECT 9,'Sep' UNION SELECT 10,'Oct' UNION SELECT 11,'Nov' UNION SELECT 12,'Dec') m
        LEFT JOIN Payment p ON MONTH(p.PaymentDate) = m.M AND YEAR(p.PaymentDate) = YEAR(@SelectedDate)
        GROUP BY m.M, m.MonthName ORDER BY m.M;";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand(revenueQuery, conn))
                {
                    cmd.Parameters.AddWithValue("@SelectedDate", targetDate);
                    try
                    {
                        conn.Open();
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                revenueSeries.Points.AddXY(reader["MonthName"].ToString(), Convert.ToDecimal(reader["TotalRevenue"]));
                            }
                        }
                    }
                    catch { }
                }
            }
            chartRevenueProfit.Series.Add(revenueSeries);
            chartRevenueProfit.ChartAreas[0].AxisX.Interval = 1;
            chartRevenueProfit.Titles.Add("Revenue Matrix - " + selectedYear);

            chartNewClients.Series.Clear(); chartNewClients.ChartAreas.Clear(); chartNewClients.Titles.Clear(); chartNewClients.Legends.Clear();
            chartNewClients.ChartAreas.Add("MainArea"); chartNewClients.Legends.Add("Legend");
            var newClientSeries = new System.Windows.Forms.DataVisualization.Charting.Series { Name = "New Clients", ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Line, BorderWidth = 3, Color = Color.DarkOrange };

            string signupsQuery = @"
        SELECT m.MonthName, COUNT(p.policyID) AS TotalSignups
        FROM (SELECT 1 AS M, 'Jan' AS MonthName UNION SELECT 2,'Feb' UNION SELECT 3,'Mar' UNION SELECT 4,'Apr' UNION SELECT 5,'May' UNION SELECT 6,'Jun' UNION SELECT 7,'Jul' UNION SELECT 8,'Aug' UNION SELECT 9,'Sep' UNION SELECT 10,'Oct' UNION SELECT 11,'Nov' UNION SELECT 12,'Dec') m
        LEFT JOIN Policy p ON MONTH(p.Registration_Date) = m.M AND YEAR(p.Registration_Date) = YEAR(@SelectedDate)
        GROUP BY m.M, m.MonthName ORDER BY m.M;";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand(signupsQuery, conn))
                {
                    cmd.Parameters.AddWithValue("@SelectedDate", targetDate);
                    try
                    {
                        conn.Open();
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                newClientSeries.Points.AddXY(reader["MonthName"].ToString(), Convert.ToInt32(reader["TotalSignups"]));
                            }
                        }
                    }
                    catch { }
                }
            }
            chartNewClients.Series.Add(newClientSeries);
            chartNewClients.ChartAreas[0].AxisX.Interval = 1;
            chartNewClients.Titles.Add("Acquisitions Timeline - " + selectedYear);
        }






        private void groupBox2_Enter(object sender, EventArgs e)
        {

        }

        private void userControl11_Load(object sender, EventArgs e)
        {

        }
        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateDashboardKPIs();
            PopulateDashboardCharts();
        }

        private void panel4_Paint(object sender, PaintEventArgs e)
        {

        }

        private List<ConfettiPiece> confettiList = new List<ConfettiPiece>();

        private Timer animationTimer = new Timer();
        private Timer stopTimer = new Timer();
        private Random rand = new Random();
        public class ConfettiPiece
        {
            public float X { get; set; }
            public float Y { get; set; }
            public float SpeedY { get; set; }
            public float SpeedX { get; set; }
            public int Size { get; set; }
            public Color PieceColor { get; set; }
        }

        private void InitializeConfettiEngine()
        {
            animationTimer.Interval = 30;
            animationTimer.Tick += AnimationTimer_Tick;

            stopTimer.Interval = 40000000;
            stopTimer.Tick += StopTimer_Tick;
        }
        private void AnimationTimer_Tick(object sender, EventArgs e)
        {
            foreach (var piece in confettiList)
            {
                piece.Y += piece.SpeedY;
                piece.X += piece.SpeedX;

                if (piece.Y > panelRecruiter.Height)
                {
                    piece.Y = -15;
                    piece.X = rand.Next(5, panelRecruiter.Width - 5);
                }
            }

            panelRecruiter.Invalidate();
        }
        private void StopTimer_Tick(object sender, EventArgs e)
        {
            animationTimer.Stop();
            stopTimer.Stop();

            confettiList.Clear();
            panelRecruiter.Invalidate();
        }
        private void StartRecruiterCelebration()
        {
            confettiList.Clear();

            Color[] celebrationColors = { Color.Pink, Color.Black, Color.DarkGoldenrod };

            for (int i = 0; i < 50; i++)
            {
                confettiList.Add(new ConfettiPiece
                {
                    X = rand.Next(5, panelRecruiter.Width - 5),
                    Y = rand.Next(-100, 0),
                    SpeedY = (float)(rand.NextDouble() * 4 + 2),
                    SpeedX = (float)(rand.NextDouble() * 2 - 1),
                    Size = rand.Next(6, 12),
                    PieceColor = celebrationColors[rand.Next(celebrationColors.Length)]
                });
            }

            animationTimer.Start();
            stopTimer.Start();
        }
        private void panelRecruiter_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;

            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            foreach (var piece in confettiList)
            {
                using (Brush brush = new SolidBrush(piece.PieceColor))
                {
                    g.FillRectangle(brush, piece.X, piece.Y, piece.Size, piece.Size);
                }
            }
        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void LoadPackagePieChart()
        {
            string connectionString = "Data Source=146.230.177.46;Persist Security Info=True;User ID=GroupWst19;Password=ngjb8;Encrypt=True;TrustServerCertificate=True"; // replace with your actual connection string

            string query = @"SELECT pt.typeName AS [PackageName], COUNT(p.policyID) AS [TotalClients]
                 FROM Policy p
                 INNER JOIN policyType pt ON p.policyTypeID = pt.policyTypeID
                 GROUP BY pt.typeName
                 ORDER BY [TotalClients] DESC";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    try
                    {
                        conn.Open();
                        SqlDataReader reader = cmd.ExecuteReader();

                        chartPackages.Series[0].Points.Clear();
                        chartPackages.Titles.Clear();
                        chartPackages.Legends.Clear();

                        chartPackages.Titles.Add("Package Sales Distribution");
                        chartPackages.Titles[0].Font = new Font("Arial", 12, FontStyle.Bold);

                        chartPackages.Series[0].Legend = "";

                        chartPackages.Legends.Clear();

                        Legend chartLegend = new Legend("PackagesLegend");
                        chartLegend.Docking = Docking.Right;
                        chartPackages.Legends.Add(chartLegend);

                        chartPackages.Series[0].Legend = "PackagesLegend";

                        chartPackages.Palette = ChartColorPalette.None;
                        chartPackages.PaletteCustomColors = new Color[] {
                        Color.FromArgb(212, 160, 23),
                        Color.FromArgb(232, 129, 166),
                        Color.FromArgb(170, 120, 15),
                        Color.FromArgb(255, 127, 127)
                    };

                        chartPackages.Series[0].IsValueShownAsLabel = true;
                        chartPackages.Series[0]["PieLabelStyle"] = "Percent";
                        chartPackages.Series[0].Font = new Font("Arial", 10, FontStyle.Bold);
                        chartPackages.Series[0].LabelForeColor = Color.White;

                        while (reader.Read())
                        {
                            string packageName = reader["PackageName"].ToString();
                            int totalClients = Convert.ToInt32(reader["TotalClients"]);

                            int pointIndex = chartPackages.Series[0].Points.AddXY(packageName, totalClients);


                            chartPackages.Series[0].Points[pointIndex].LegendText = $"{packageName} ({totalClients} Clients)";
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error loading dynamic package data: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void cmbYear_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (int.TryParse(cmbYear.SelectedItem?.ToString(), out int selectedYear))
            {
                UpdateDashboardKPIs();
                PopulateDashboardCharts();
                PopulateYearlyPlanCrossTab(selectedYear);
            }
        }

        private void UpdateDashboardKPIs()
        {
            if (cmbYear.SelectedItem == null || comboBox1.SelectedItem == null) return;

            string selectedMonth = comboBox1.SelectedItem.ToString().Trim();
            string selectedYear = cmbYear.SelectedItem.ToString().Trim();

            DateTime targetDate;
            if (!DateTime.TryParse($"{selectedMonth} 1, {selectedYear}", out targetDate))
            {
                targetDate = DateTime.Now;
            }

            string connectionString = @"Data Source=146.230.177.46;Persist Security Info=True;User ID=GroupWst19;Password=ngjb8;Encrypt=True;TrustServerCertificate=True";

            string kpiQuery = @"
        DECLARE @SelectedDate DATETIME = CAST(@Year + '-' + @MonthName + '-01' AS DATETIME);
        DECLARE @EndOfMonth DATETIME = EOMONTH(@SelectedDate);

        -- Total cumulative pool of clients up to this month (Active, Lapsed, and Waiting)
        DECLARE @TotalClientsTillThisMonth INT = (
            SELECT COUNT(*) FROM Policy WHERE Registration_Date <= @EndOfMonth
        );

        -- Unique clients who actually logged a paid amount during this specific month
        DECLARE @ActualPaidClients INT = (
            SELECT COUNT(DISTINCT clientID) FROM Payment 
            WHERE YEAR(PaymentDate) = YEAR(@SelectedDate) AND MONTH(PaymentDate) = MONTH(@SelectedDate)
        );

        SELECT 
            -- KPI 1: Funerals
            (SELECT COUNT(*) FROM Schedule WHERE YEAR(scheduleDate) = YEAR(@SelectedDate) AND MONTH(scheduleDate) = MONTH(@SelectedDate)) AS TotalFunerals,
            -- KPI 2: New Clients
            (SELECT COUNT(*) FROM Policy WHERE YEAR(Registration_Date) = YEAR(@SelectedDate) AND MONTH(Registration_Date) = MONTH(@SelectedDate)) AS NewClients,
            -- KPI 3: Total Revenue
            (SELECT ISNULL(SUM(Amount), 0) FROM Payment WHERE YEAR(PaymentDate) = YEAR(@SelectedDate) AND MONTH(PaymentDate) = MONTH(@SelectedDate)) AS TotalRevenue,
            -- KPI 4: Payment Rate Percentage
            CASE 
                WHEN @TotalClientsTillThisMonth = 0 THEN 0
                ELSE CAST(ROUND((@ActualPaidClients * 100.0) / @TotalClientsTillThisMonth, 0) AS INT)
            END AS PaymentRate;

        -- KPI 5: Recruiter of the Month (Scoped cleanly to this target month registration date)
        SELECT TOP 1 
            c.Recruiters_Name + ' ' + c.Recruiters_Surname AS RecruiterFullName,
            COUNT(p.policyID) AS TotalRecruited
        FROM Policy p
        INNER JOIN Client c ON p.clientID = c.Client_ID
        WHERE YEAR(p.Registration_Date) = YEAR(@SelectedDate) AND MONTH(p.Registration_Date) = MONTH(@SelectedDate)
          AND c.Recruiters_Name IS NOT NULL AND LTRIM(RTRIM(c.Recruiters_Name)) <> ''
        GROUP BY c.Recruiters_Name, c.Recruiters_Surname
        ORDER BY COUNT(p.policyID) DESC, MIN(p.Registration_Date) ASC;";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand(kpiQuery, conn))
                {
                    cmd.Parameters.AddWithValue("@Year", selectedYear);
                    cmd.Parameters.AddWithValue("@MonthName", selectedMonth);
                    try
                    {
                        conn.Open();
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                lblFuneralsCount.Text = reader["TotalFunerals"].ToString();
                                lblNewClientsCount.Text = reader["NewClients"].ToString();
                                lblRevenueAmount.Text = "R " + Convert.ToDecimal(reader["TotalRevenue"]).ToString("N0");

                                int rate = Convert.ToInt32(reader["PaymentRate"]);
                                if (rate > 100) rate = 100;
                                lblPaymentRatePercent.Text = rate.ToString() + "%";
                            }
                            if (reader.NextResult() && reader.Read())
                            {
                                lblRecruiterName.Text = reader["RecruiterFullName"].ToString();
                                lblRecruiterCount.Text = reader["TotalRecruited"].ToString() + " Clients";
                            }
                            else
                            {
                                lblRecruiterName.Text = "No Activity";
                                lblRecruiterCount.Text = "0 Clients";
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("KPI Error: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void SetupCrossTabGridStyle()
        {
            dgvCrossTab.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvCrossTab.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCrossTab.AllowUserToAddRows = false;
            dgvCrossTab.ReadOnly = true;
            dgvCrossTab.RowHeadersVisible = false;
            dgvCrossTab.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(240, 244, 250);
        }

        private void PopulateYearlyPlanCrossTab(int targetYear)
        {
            dgvCrossTab.RightToLeft = RightToLeft.No;
            SetupCrossTabGridStyle();

            string connectionString = @"Data Source=146.230.177.46;Persist Security Info=True;User ID=GroupWst19;Password=ngjb8;Encrypt=True;TrustServerCertificate=True";

            string query = @"
        DECLARE @YearStart DATETIME = CAST(@TargetYear AS VARCHAR(4)) + '-01-01 00:00:00';
        DECLARE @YearEnd DATETIME = CASE 
            WHEN @TargetYear = YEAR(GETDATE()) THEN GETDATE()
            ELSE CAST(@TargetYear AS VARCHAR(4)) + '-12-31 23:59:59'
        END;

        WITH PolicyYearStats AS (
            SELECT 
                p.policyID,
                p.policyTypeID,
                p.PolicyStatus,
                -- A client is Active if they made at least 1 payment during the target year
                CASE 
                    WHEN EXISTS (
                        SELECT 1 FROM [GroupWst19].[dbo].[Payment] pm 
                        WHERE pm.ClientID = p.clientID 
                          AND pm.PaymentDate >= @YearStart 
                          AND pm.PaymentDate <= @YearEnd
                    ) THEN 1 
                    ELSE 0 
                END AS IsActive,

                -- Waiting period check (either string status or registered in last 3 months of year)
                CASE 
                    WHEN p.PolicyStatus LIKE '%Wait%' THEN 1 
                    ELSE 0 
                END AS IsWaiting
            FROM [GroupWst19].[dbo].[Policy] p
            WHERE p.Registration_Date <= @YearEnd
        )

        SELECT 
            pt.typeName AS [Package Plan],
            
            -- Total Subscribers for this plan
            COUNT(s.policyID) AS [Total Subscribers],
            
            -- Active Clients (Paid within the year)
            SUM(s.IsActive) AS [Active Clients],
            
            -- Waiting Clients
            SUM(CASE WHEN s.IsActive = 0 AND s.IsWaiting = 1 THEN 1 ELSE 0 END) AS [Waiting Clients],
            
            -- Lapsed / Overdue (Not active and not waiting)
            SUM(CASE WHEN s.IsActive = 0 AND s.IsWaiting = 0 THEN 1 ELSE 0 END) AS [Lapsed / Overdue],
            
            -- Funerals conducted within selected year
            ISNULL(f.FuneralCount, 0) AS [Funerals Conducted],
            
            -- Revenue collected within selected year
            ISNULL(pay.TotalRevenue, 0) AS [Total Revenue (R)],
            
            -- Payment Rate (%) = (Active Clients / Total Subscribers) * 100
            CAST(
                CASE 
                    WHEN COUNT(s.policyID) = 0 THEN 0.0
                    ELSE (CAST(SUM(s.IsActive) AS FLOAT) / COUNT(s.policyID)) * 100.0
                END AS DECIMAL(10, 1)
            ) AS [Payment Rate (%)]

        FROM [GroupWst19].[dbo].[PolicyType] pt
        LEFT JOIN PolicyYearStats s ON pt.policyTypeID = s.policyTypeID

        -- Funerals conducted link
        LEFT JOIN (
            SELECT PolicyTypeName, COUNT(scheduleID) AS FuneralCount
            FROM [GroupWst19].[dbo].[Schedule]
            WHERE scheduleDate >= @YearStart AND scheduleDate <= @YearEnd
            GROUP BY PolicyTypeName
        ) f ON pt.typeName = f.PolicyTypeName

        -- Revenue link
        LEFT JOIN (
            SELECT p_inner.policyTypeID, SUM(pm.Amount) AS TotalRevenue
            FROM [GroupWst19].[dbo].[Payment] pm
            INNER JOIN [GroupWst19].[dbo].[Policy] p_inner ON pm.ClientID = p_inner.clientID
            WHERE pm.PaymentDate >= @YearStart AND pm.PaymentDate <= @YearEnd
            GROUP BY p_inner.policyTypeID
        ) pay ON pt.policyTypeID = pay.policyTypeID

        GROUP BY 
            pt.typeName, 
            pt.policyTypeID, 
            f.FuneralCount, 
            pay.TotalRevenue
        ORDER BY 
            pt.policyTypeID ASC;";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@TargetYear", targetYear);
                    try
                    {
                        SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);

                        dgvCrossTab.DataSource = dt;

                        // Explicit column indices (Left to Right)
                        dgvCrossTab.Columns["Package Plan"].DisplayIndex = 0;
                        dgvCrossTab.Columns["Total Subscribers"].DisplayIndex = 1;
                        dgvCrossTab.Columns["Active Clients"].DisplayIndex = 2;
                        dgvCrossTab.Columns["Waiting Clients"].DisplayIndex = 3;
                        dgvCrossTab.Columns["Lapsed / Overdue"].DisplayIndex = 4;
                        dgvCrossTab.Columns["Funerals Conducted"].DisplayIndex = 5;
                        dgvCrossTab.Columns["Total Revenue (R)"].DisplayIndex = 7;
                        dgvCrossTab.Columns["Payment Rate (%)"].DisplayIndex = 6;

                        // Formatting
                        if (dgvCrossTab.Columns["Total Revenue (R)"] != null)
                            dgvCrossTab.Columns["Total Revenue (R)"].DefaultCellStyle.Format = "N2";

                        if (dgvCrossTab.Columns["Payment Rate (%)"] != null)
                            dgvCrossTab.Columns["Payment Rate (%)"].DefaultCellStyle.Format = "0.0'%'";
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Yearly Cross-Tabulation Error: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }


        private void chartClientStatus_Click(object sender, EventArgs e)
        {

        }

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void comboBox3_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void panel3_Paint(object sender, PaintEventArgs e)
        {

        }

        private void chartNewClients_Click(object sender, EventArgs e)
        {

        }

        private void userControl11_Load_1(object sender, EventArgs e)
        {

        }

        private void groupBox3_Enter(object sender, EventArgs e)
        {

        }

        private void showTable_Click(object sender, EventArgs e)
        {
            dgvCrossTab.Visible = true;
            chartRevenueProfit.Visible = false;
            chartNewClients.Visible = false;
        }

        private void hideTable_Click(object sender, EventArgs e)
        {
            dgvCrossTab.Visible = false;
            chartRevenueProfit.Visible = true;
            chartNewClients.Visible = true;
        }
    }
}

