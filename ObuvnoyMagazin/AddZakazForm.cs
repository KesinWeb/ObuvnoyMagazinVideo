using Npgsql;
using ObuvnoyMagazin.Properties;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace ObuvnoyMagazin
{
    public partial class AddZakazForm : Form
    {
        string connectDB = "Host = localhost; Username = postgres; Password = postgres; Port = 5432; Database = db_obuv_test ";
        public bool isRedactZakaz = false;
        public int nomer_zakaza_pk;
        public AddZakazForm(bool isRedactZakaz, int nomer_zakaza_pk)
        {
            InitializeComponent();
            SetData();
            this.isRedactZakaz = isRedactZakaz;
            this.nomer_zakaza_pk = nomer_zakaza_pk;
            button2.Text = "Сохранить изменения";
            labelAddZakaz.Text = "Редактирование заказа";
            AddRedactSelect();
        }
        public AddZakazForm()
        {
            InitializeComponent();
            SetData();
        }
        public void UpdateZakaz() 
        {
            var con = new NpgsqlConnection(connectDB);
            con.Open();
            var sql = $@"UPDATE public.zakaz
	SET  data_zakaza=@dataz, data_dostavki=@datad, adress_fk=@adres, fio_users_fk=@fio, status_zakaza_fk=@status
	WHERE nomer_zakaza_pk = {nomer_zakaza_pk}";
            var cmd = new NpgsqlCommand(sql, con);
            cmd.Parameters.AddWithValue("dataz", dateTimePickerZakaz.Value);
            cmd.Parameters.AddWithValue("datad", dateTimePickerDostavki.Value);
            cmd.Parameters.AddWithValue("adres", comboBoxAdress.SelectedIndex + 1);
            cmd.Parameters.AddWithValue("fio", comboBoxFio.SelectedIndex + 1);
            cmd.Parameters.AddWithValue("status", comboBoxStatus.SelectedIndex + 1);
            cmd.ExecuteNonQuery();
            MessageBox.Show("Заказ успешно отредактирован!", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
            var main = (MainForm)Application.OpenForms["MainForm"];
            main.Zakaz();
            this.Close();
        }
        public void AddRedactSelect() 
        {
            var con = new NpgsqlConnection(connectDB);
            con.Open();
            var sql = $@"SELECT data_zakaza, data_dostavki, adress_fk, fio_users_fk, status_zakaza_fk
	                                FROM public.zakaz
                                    WHERE nomer_zakaza_pk = '{nomer_zakaza_pk}'";
            var cmd = new NpgsqlCommand(sql, con);
            var reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                dateTimePickerZakaz.Value = reader.GetDateTime(0);
                dateTimePickerDostavki.Value = reader.GetDateTime(1);
                comboBoxAdress.SelectedIndex = reader.GetInt32(2) - 1;
                comboBoxFio.SelectedIndex = reader.GetInt32(3) - 1;
                comboBoxStatus.SelectedIndex = reader.GetInt32(4) - 1;
            }
            con.Close();
            con.Open();
            var sql1 = $@"SELECT article_fk, quantity
	FROM public.zakaz_tovar
	where nomer_zakaza_fk = {nomer_zakaza_pk}";
            var cmd1 = new NpgsqlCommand(sql1, con);
            var reader1 = cmd1.ExecuteReader();
            while (reader1.Read())
            {
                listBox1.Items.Add(reader1.GetString(0) + " " + reader1.GetInt32(1).ToString());
            }       
        }

        
        private void SetData() 
        {
            var con = new NpgsqlConnection(connectDB);
            con.Open();
            var sql = @"SELECT status_zakaza FROM public.status_zakaza;
                        SELECT name_adress FROM public.adress;
                        SELECT fio FROM public.users;
                        SELECT id_article FROM public.tovar;";
            var cmd = new NpgsqlCommand(sql, con);
            var reader = cmd.ExecuteReader();
            while (reader.Read())
            { 
                comboBoxStatus.Items.Add(reader.GetString(0));
            }
            if (reader.NextResult())
            {
                while(reader.Read())
                {
                    comboBoxAdress.Items.Add(reader.GetString(0));
                }
            }
            if (reader.NextResult())
            {
                while (reader.Read())
                {
                    comboBoxFio.Items.Add(reader.GetString(0));
                }
            }
            if (reader.NextResult())
            {
                while (reader.Read())
                {
                    comboBoxArticle.Items.Add(reader.GetString(0));
                }
            }
        }

        private void AddZakaz()
        {
                int zakazId = 0;
                var con = new NpgsqlConnection(connectDB);
                con.Open();
                var sql = @"INSERT INTO public.zakaz(
	data_zakaza, data_dostavki, adress_fk, fio_users_fk, status_zakaza_fk)
	VALUES (@data_zakaza, @data_dostavki, @adress_fk, @fio_users_fk, @status_zakaza_fk) returning nomer_zakaza_pk";
                var cmd = new NpgsqlCommand(sql, con);
                cmd.Parameters.AddWithValue("@data_zakaza", dateTimePickerZakaz.Value);
                cmd.Parameters.AddWithValue("@data_dostavki", dateTimePickerDostavki.Value);
                cmd.Parameters.AddWithValue("@adress_fk", comboBoxAdress.SelectedIndex + 1);
                cmd.Parameters.AddWithValue("@fio_users_fk", comboBoxFio.SelectedIndex + 1);
                cmd.Parameters.AddWithValue("@status_zakaza_fk", comboBoxStatus.SelectedIndex + 1);
                zakazId = Convert.ToInt32(cmd.ExecuteScalar());
                con.Close();
                con.Open();
                var sql1 = @"INSERT INTO public.zakaz_tovar(
	                    nomer_zakaza_fk, article_fk, quantity)
	                    VALUES ((select nomer_zakaza_pk from zakaz where nomer_zakaza_pk = @nomer_zakaza), @article, @quantity);";
                var cmd1 = new NpgsqlCommand(sql1, con);
                foreach (var item in listBox1.Items)
                {
                    cmd1.Parameters.Clear();
                    cmd1.Parameters.AddWithValue("@article", item.ToString().Split(' ')[0]);
                    cmd1.Parameters.AddWithValue("@quantity", Convert.ToInt32(item.ToString().Split(' ')[1]));
                    cmd1.Parameters.AddWithValue("@nomer_zakaza", zakazId);
                    cmd1.ExecuteNonQuery();
                }
                MessageBox.Show("Заказ успешно добавлен!", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
                var main = (MainForm)Application.OpenForms["MainForm"];
                main.Zakaz();
                this.Close();
        }
        
        private void button3_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void label8_Click(object sender, EventArgs e)
        {
            if (comboBoxArticle.SelectedIndex == -1 || numericUpDownQuantity.Value == 0)
            {
                MessageBox.Show("Пожалуйста выберите артикл и количество", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            foreach (var item in listBox1.Items)
            {
                if (item.ToString().Split(' ')[0].Equals(comboBoxArticle.Text))
                {
                    MessageBox.Show("Этот артикул уже есть в списке товаров, пожалуйста выберите другой артикул", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }
            if (isRedactZakaz == false)
            {
                listBox1.Items.Add(comboBoxArticle.Text + " " + numericUpDownQuantity.Value);
            }
            else 
            {
                var art = comboBoxArticle.SelectedItem;
                var nomerz = numericUpDownQuantity.Value;
                var con = new NpgsqlConnection(connectDB);
                con.Open();
                var sql = @"INSERT INTO public.zakaz_tovar(
	nomer_zakaza_fk, article_fk, quantity)
	VALUES (@nomerz, @art, @quant)";
                var cmd = new NpgsqlCommand(sql, con);
                cmd.Parameters.AddWithValue("nomerz", nomer_zakaza_pk);
                cmd.Parameters.AddWithValue("art",art);
                cmd.Parameters.AddWithValue("quant",Convert.ToInt32(nomerz));
                cmd.ExecuteNonQuery();
                MessageBox.Show("Товар успешно добавлен в заказ", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
                listBox1.Items.Add(comboBoxArticle.Text + " " + numericUpDownQuantity.Value);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            listBox1.Items.Clear();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (dateTimePickerDostavki.Value < dateTimePickerZakaz.Value)
            {
                MessageBox.Show("Дата заказа не может быть больше даты доставки, пожалуйста проверьты даты!", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            else if (comboBoxAdress.SelectedIndex == -1 || comboBoxFio.SelectedIndex == -1 || comboBoxStatus.SelectedIndex == -1 || comboBoxAdress.SelectedIndex == -1)
            {
                MessageBox.Show("Пожалуйста заполните все поля!!!", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            else if (listBox1.Items.Count == 0)
            {
                MessageBox.Show("Пожалуйста добавьте товары в список заказа", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (isRedactZakaz == false)
            {
                AddZakaz();
            }
            else
            {
                UpdateZakaz();
            } 
        }

        private void label9_Click(object sender, EventArgs e)
        {
            if(isRedactZakaz == false)
            { 
                listBox1.Items.RemoveAt(listBox1.SelectedIndex); 
            }
            else 
            {
                var art = listBox1.SelectedItem.ToString().Split(' ')[0];
                var con = new NpgsqlConnection(connectDB);
                con.Open();
                var sql = $@"DELETE FROM public.zakaz_tovar
	WHERE nomer_zakaza_fk = {nomer_zakaza_pk} and article_fk = '{art}';";
                var cmd = new NpgsqlCommand(sql, con);
                cmd.ExecuteNonQuery();
                MessageBox.Show("Товар из списка успешно удалён", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
                listBox1.Items.RemoveAt(listBox1.SelectedIndex);
            }
        }
    }
}
