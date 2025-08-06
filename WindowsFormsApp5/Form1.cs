using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

/*
 * button1_Click DB연결(SSMS)
 * buttton2_Click DB연결 해제
 * button3_Click 데이터베이스에서 고객 정보 조회
 * button4_Click 데이터베이스에 고객 정보 추가
 * button5_Click 데이터베이스에서 고객 정보 삭제
 * button6_Click 데이터베이스에서 고객 정보 수정
 * button7_Click 고객ID로 고객 정보 조회
 * button8_Click 데이터베이스에서 고객 정보 수정
 * button9_Click 데이터베이스에서 고객 정보 삭제
 * button10_Click 데이터베이스에서 고객 정보 추가
 */

namespace WindowsFormsApp5
{
    public partial class Form1 : Form
    {
        private SqlConnection conn = null;
        string connStr = ConfigurationManager.ConnectionStrings["MyDBConnectionString"].ConnectionString;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            try
            {
                conn = new SqlConnection(connStr);

                conn.Open();
                MessageBox.Show("데이터베이스 연결 성공");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }

        private void button2_Click_1(object sender, EventArgs e)
        {
            try
            {
                //null이 아니라면 버튼1 클릭이 실행된 것을 의미 -> 데이터베이스 연결됨
                if (conn != null)
                {
                    //데이터 베이스 연결 끊기
                    conn.Close();
                    MessageBox.Show("데이터 베이스 연결 해제");
                }   
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (conn == null || conn.State != ConnectionState.Open)
            {
                MessageBox.Show("데이터베이스에 연결되어 있지 않습니다.");
                return;
            }

            listBox1.Items.Clear();

            String query = "SELECT Customerid, Name, Email FROM Customers";
            using (SqlCommand cmd = new SqlCommand(query, conn))
            using (SqlDataReader reader = cmd.ExecuteReader())
            {
                while (reader.Read())
                {
                    listBox1.Items.Add(reader["Customerid"] + " " + reader["Name"] + " " + reader["Email"]);
                }
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            if (conn == null || conn.State != ConnectionState.Open)
            {
                MessageBox.Show("데이터베이스에 연결되어 있지 않습니다.");
                return;
            }

            String inputValue = textBox1.Text;
            String inputValue2 = textBox2.Text;
            String inputValue3 = textBox3.Text;

            String Customerid = textBox1.Text.Trim();
            String Name = textBox2.Text.Trim();
            String Email = textBox3.Text.Trim();

            if (!String.IsNullOrEmpty(Customerid) && !String.IsNullOrEmpty(Name) && !String.IsNullOrEmpty(Email))
            {

                using (SqlCommand cmd = new SqlCommand("INSERT INTO Customers (Customerid, Name, Email) VALUES (@Val1, @Val2, @Val3)", conn))
                {
                    cmd.Parameters.AddWithValue("@val1", inputValue);
                    cmd.Parameters.AddWithValue("@val2", inputValue2);
                    cmd.Parameters.AddWithValue("@val3", inputValue3);

                    cmd.ExecuteNonQuery();

                    MessageBox.Show("데이터가 추가되었습니다.");
                }
            }

            else
            {
                MessageBox.Show("미기입된 항목이 있습니다.");
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            if (conn == null || conn.State != ConnectionState.Open)
            {
                MessageBox.Show("데이터베이스에 연결되어 있지 않습니다.");
                return;
            }

            String inputValue4 = textBox4.Text;
            String Customerid = textBox4.Text.Trim();

            if (string.IsNullOrEmpty(Customerid))
            {
                MessageBox.Show("삭제할 고객 ID를 입력해주세요");
            }

            else
            {
                using (SqlCommand cmd = new SqlCommand("DELETE FROM Customers WHERE Customerid = @val4", conn))
                {
                    cmd.Parameters.AddWithValue("@val4", inputValue4);
                    cmd.ExecuteNonQuery();

                    MessageBox.Show("데이터가 삭제되었습니다.");
                }
            }

        }

        private void button7_Click(object sender, EventArgs e)
        {
            if (conn == null || conn.State != ConnectionState.Open)
            {
                MessageBox.Show("데이터베이스에 연결되어 있지 않습니다.");
                return;
            }

            String Customerid = textBox5.Text.Trim();
            String inputValue8 = textBox5.Text;

            if(string.IsNullOrEmpty(Customerid))
            {
                MessageBox.Show("조회하려는 고객ID를 입력해주세요.");
            }

            string query = "SELECT Email, Name FROM Customers WHERE Customerid = @id";
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@id", Customerid);

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        textBox6.Text = reader["Name"].ToString();
                        textBox7.Text = reader["Email"].ToString();
                    }

                    else
                    {
                        MessageBox.Show("조회된 고객ID가 없습니다.");
                    }
                }
            }
        }

        private void button6_Click(object sender, EventArgs e)
        {
            if (conn == null || conn.State != ConnectionState.Open)
            {
                MessageBox.Show("데이터베이스에 연결되어 있지 않습니다.");
                return;
            }

            String Customerid = textBox5.Text.Trim();
            String Name = textBox6.Text.Trim();
            String Email = textBox7.Text.Trim();

            String inputValue5 = textBox5.Text;
            String inputValue6 = textBox6.Text;
            String inputValue7 = textBox7.Text;

            if(string.IsNullOrEmpty(Customerid) || string.IsNullOrEmpty(Name) || string.IsNullOrEmpty(Email))
            {
                MessageBox.Show("미기입된 항목이 있습니다.");
            }

            else
            {
                using (SqlCommand cmd = new SqlCommand("UPDATE Customers SET Name = @val6, Email = @val7 WHERE Customerid = @val5", conn))
                {
                    cmd.Parameters.AddWithValue("@val5", inputValue5);
                    cmd.Parameters.AddWithValue("@val6", inputValue6);
                    cmd.Parameters.AddWithValue("@val7", inputValue7);
                    cmd.ExecuteNonQuery();

                    MessageBox.Show("데이터가 변경되었습니다.");
                }
            }
        }


        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }
    }
}
