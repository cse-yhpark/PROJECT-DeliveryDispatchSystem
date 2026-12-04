using MySql.Data.MySqlClient;
using Org.BouncyCastle.Asn1.Cmp;
using System;
using System.Windows.Forms;

namespace DeliveryDispatchSystem
{
    public partial class Form1 : Form
    {
        // 본인 MySQL 환경에 맞게 uid / pwd 를 확인하세요.
        private readonly string connStr =
            "Server=localhost;Database=DeliveryDB;Uid=root;Pwd=1234;Charset=utf8mb4;";

        private int selectedId = -1;

        public Form1()
        {
            InitializeComponent();
            InitializeControlsAndEvents();
        }

        private void InitializeControlsAndEvents()
        {
            this.Load += Form1_Load;

            if (cboDeliveryType.Items.Count == 0)
            {
                cboDeliveryType.Items.AddRange(new object[] { "일반택배", "빠른택배", "기타" });
            }
            if (cboDeliveryType.SelectedIndex < 0 && cboDeliveryType.Items.Count > 0)
            {
                cboDeliveryType.SelectedIndex = 0;
            }

            if (cboStatus.Items.Count == 0)
            {
                cboStatus.Items.AddRange(new object[] { "접수", "배송중", "배송완료" });
            }
            if (cboStatus.SelectedIndex < 0 && cboStatus.Items.Count > 0)
            {
                cboStatus.SelectedIndex = 0;
            }

            ListView lv = GetDeliveryListView();
            if (lv != null)
            {
                lv.View = View.Details;
                lv.FullRowSelect = true;
                lv.GridLines = true;
                lv.MultiSelect = false;

                if (lv.Columns.Count == 0)
                {
                    lv.Columns.Add("보내는 사람", 100);
                    lv.Columns.Add("받는 사람", 100);
                    lv.Columns.Add("배송 주소", 155);
                    lv.Columns.Add("배송 종류", 90);
                    lv.Columns.Add("상태", 80);
                    lv.Columns.Add("발송 날짜", 90);
                }

                lv.SelectedIndexChanged -= IvDelivery_SelectedIndexChanged;
                lv.SelectedIndexChanged += IvDelivery_SelectedIndexChanged;
            }

            btnInsert.Click -= btnInsert_Click;
            btnInsert.Click += btnInsert_Click;

            btnUpdate.Click -= btnUpdate_Click;
            btnUpdate.Click += btnUpdate_Click;

            btnDelete.Click -= btnDelete_Click;
            btnDelete.Click += btnDelete_Click;

            btnLoad.Click -= btnLoad_Click;
            btnLoad.Click += btnLoad_Click;
        }

        private ListView GetDeliveryListView()
        {
            if (this.Controls.Find("IvDelivery", true).Length > 0 &&
                this.Controls.Find("IvDelivery", true)[0] is ListView lv1)
            {
                return lv1;
            }
            if (this.Controls.Find("lvDelivery", true).Length > 0 &&
                this.Controls.Find("lvDelivery", true)[0] is ListView lv2)
            {
                return lv2;
            }
            return null;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            LoadDeliveries();
        }

        // 요구사항 6: 보내는 사람과 받는 사람이 입력되지 않은 경우 등록하지 않음
        private bool ValidateInputs()
        {
            if (string.IsNullOrWhiteSpace(txtSender.Text))
            {
                MessageBox.Show("보내는 사람을 입력하세요.", "입력 확인", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtSender.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtReceiver.Text))
            {
                MessageBox.Show("받는 사람을 입력하세요.", "입력 확인", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtReceiver.Focus();
                return false;
            }

            return true;
        }

        private void ClearInputs()
        {
            txtSender.Clear();
            txtReceiver.Clear();
            txtAddress.Clear();
            if (cboDeliveryType.Items.Count > 0) cboDeliveryType.SelectedIndex = 0;
            if (cboStatus.Items.Count > 0) cboStatus.SelectedIndex = 0;
            dtpSendDate.Value = DateTime.Today;
            selectedId = -1;
            txtSender.Focus();
        }

        // 2. 등록 (INSERT)
        private void btnInsert_Click(object sender, EventArgs e)
        {
            if (!ValidateInputs()) return;

            string sql = @"INSERT INTO Delivery (sender, receiver, address, delivery_type, status, send_date)
                           VALUES (@sender, @receiver, @address, @delivery_type, @status, @send_date);";

            try
            {
                using (MySqlConnection conn = new MySqlConnection(connStr))
                using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@sender", txtSender.Text.Trim());
                    cmd.Parameters.AddWithValue("@receiver", txtReceiver.Text.Trim());
                    cmd.Parameters.AddWithValue("@address", txtAddress.Text.Trim());
                    cmd.Parameters.AddWithValue("@delivery_type", cboDeliveryType.Text);
                    cmd.Parameters.AddWithValue("@status", cboStatus.Text);
                    cmd.Parameters.AddWithValue("@send_date", dtpSendDate.Value.Date);

                    conn.Open();
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("택배 발송 정보가 등록되었습니다.", "등록 완료", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadDeliveries();
                ClearInputs();
            }
            catch (Exception ex)
            {
                MessageBox.Show("등록 중 오류가 발생했습니다.\n" + ex.Message, "DB 오류", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // 3. 전체조회 (SELECT)
        private void btnLoad_Click(object sender, EventArgs e)
        {
            LoadDeliveries();
        }

        private void LoadDeliveries()
        {
            ListView lv = GetDeliveryListView();
            if (lv == null) return;

            string sql = @"SELECT id, sender, receiver, address, delivery_type, status, send_date
                           FROM Delivery
                           ORDER BY id DESC;";

            try
            {
                lv.Items.Clear();
                selectedId = -1;

                using (MySqlConnection conn = new MySqlConnection(connStr))
                using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                {
                    conn.Open();
                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            int id = reader.GetInt32("id");
                            string sender = reader["sender"]?.ToString() ?? "";
                            string receiver = reader["receiver"]?.ToString() ?? "";
                            string address = reader["address"]?.ToString() ?? "";
                            string deliveryType = reader["delivery_type"]?.ToString() ?? "";
                            string status = reader["status"]?.ToString() ?? "";
                            string sendDate = reader["send_date"] != DBNull.Value
                                ? Convert.ToDateTime(reader["send_date"]).ToString("yyyy-MM-dd")
                                : "";

                            ListViewItem item = new ListViewItem(sender);
                            item.SubItems.Add(receiver);
                            item.SubItems.Add(address);
                            item.SubItems.Add(deliveryType);
                            item.SubItems.Add(status);
                            item.SubItems.Add(sendDate);
                            item.Tag = id;

                            lv.Items.Add(item);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("조회 중 오류가 발생했습니다.\n" + ex.Message, "DB 오류", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ListView 항목 선택 시 입력 컨트롤에 반영
        private void IvDelivery_SelectedIndexChanged(object sender, EventArgs e)
        {
            ListView lv = GetDeliveryListView();
            if (lv == null || lv.SelectedItems.Count == 0) return;

            ListViewItem item = lv.SelectedItems[0];
            if (item.Tag != null && int.TryParse(item.Tag.ToString(), out int id))
            {
                selectedId = id;
            }

            txtSender.Text = item.SubItems[0].Text;
            txtReceiver.Text = item.SubItems[1].Text;
            txtAddress.Text = item.SubItems[2].Text;
            cboDeliveryType.Text = item.SubItems[3].Text;
            cboStatus.Text = item.SubItems[4].Text;

            if (item.SubItems.Count > 5 && DateTime.TryParse(item.SubItems[5].Text, out DateTime dt))
            {
                dtpSendDate.Value = dt;
            }
        }

        // 4. 선택 항목 수정 (UPDATE)
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (selectedId <= 0)
            {
                MessageBox.Show("수정할 택배 항목을 목록에서 먼저 선택하세요.", "선택 확인", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!ValidateInputs()) return;

            string sql = @"UPDATE Delivery
                           SET sender = @sender,
                               receiver = @receiver,
                               address = @address,
                               delivery_type = @delivery_type,
                               status = @status,
                               send_date = @send_date
                           WHERE id = @id;";

            try
            {
                using (MySqlConnection conn = new MySqlConnection(connStr))
                using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@sender", txtSender.Text.Trim());
                    cmd.Parameters.AddWithValue("@receiver", txtReceiver.Text.Trim());
                    cmd.Parameters.AddWithValue("@address", txtAddress.Text.Trim());
                    cmd.Parameters.AddWithValue("@delivery_type", cboDeliveryType.Text);
                    cmd.Parameters.AddWithValue("@status", cboStatus.Text);
                    cmd.Parameters.AddWithValue("@send_date", dtpSendDate.Value.Date);
                    cmd.Parameters.AddWithValue("@id", selectedId);

                    conn.Open();
                    int affected = cmd.ExecuteNonQuery();

                    if (affected > 0)
                    {
                        MessageBox.Show("선택한 택배 정보가 수정되었습니다.", "수정 완료", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadDeliveries();
                        ClearInputs();
                    }
                    else
                    {
                        MessageBox.Show("수정할 대상을 찾지 못했습니다.", "알림", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("수정 중 오류가 발생했습니다.\n" + ex.Message, "DB 오류", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // 5. 선택 항목 삭제 (DELETE)
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (selectedId <= 0)
            {
                MessageBox.Show("삭제할 택배 항목을 목록에서 먼저 선택하세요.", "선택 확인", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult confirm = MessageBox.Show(
                "선택한 택배 발송 정보를 삭제하시겠습니까?",
                "삭제 확인",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes) return;

            string sql = "DELETE FROM Delivery WHERE id = @id;";

            try
            {
                using (MySqlConnection conn = new MySqlConnection(connStr))
                using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@id", selectedId);

                    conn.Open();
                    int affected = cmd.ExecuteNonQuery();

                    if (affected > 0)
                    {
                        MessageBox.Show("선택한 택배 정보가 삭제되었습니다.", "삭제 완료", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadDeliveries();
                        ClearInputs();
                    }
                    else
                    {
                        MessageBox.Show("삭제할 대상을 찾지 못했습니다.", "알림", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("삭제 중 오류가 발생했습니다.\n" + ex.Message, "DB 오류", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}