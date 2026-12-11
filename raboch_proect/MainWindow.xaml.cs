using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using MySql.Data;
using MySql.Data.MySqlClient;

namespace raboch_proect
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            conectopen();
        }
        public MySqlConnection conn = new();
        public string connstring = "server=localhost; uid=root;pwd=root;database=demo";
       
        public int checks;

        

        private void conectopen()
        {
            try 
            {
                conn.ConnectionString = connstring;
                conn.Open();
            }
            catch (MySql.Data.MySqlClient.MySqlException ex) { MessageBox.Show(ex.Message); }
        
        }
        private void Button_Click(object sender, RoutedEventArgs e)
        {
            angel1.Angle += 90;
            angel2.Angle += 90;
            angel3.Angle += 90;
            angel4.Angle += 90;

            // Капча пройдена, если ВСЕ углы кратны 360
           
        }


        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(login.Text) || string.IsNullOrWhiteSpace(pasword.Text))
            {
                MessageBox.Show("Введите логин и пароль.");
                return;
            }

            // 2. Капча
            if (!checkCapcha())
            {
                MessageBox.Show("Капча не пройдена.");
                return;
            }

            // 3. Запрос — параметры
            const string sql = "SELECT login, isadmin, blocked FROM `demo`.`users` " +
                               "WHERE login = @login AND pass = @pass LIMIT 1;";

            using var command = new MySqlCommand(sql, conn);
            command.Parameters.AddWithValue("@login", login.Text.Trim());
            command.Parameters.AddWithValue("@pass", pasword.Text);

            using var reader = command.ExecuteReader();

            // 4. Пользователь не найден — неудачная попытка
            if (!reader.Read())
            {
                reader.Close();

                checks++;
                MessageBox.Show("Вы неправильно ввели логин или пароль. Пожалуйста проверьт ещё раз введённые данные");

                if (checks >= 3)
                    blockUser();

                return;
            }

            string dbLogin = reader.GetString("login");
            bool isAdmin = reader.GetBoolean("isadmin");
            bool isBlocked = reader.GetBoolean("blocked");
            reader.Close();

            // 5. Блокировка в БД
            if (isBlocked)
            {
                MessageBox.Show("Вы заблокированы. Обратитесь к администратору.");
                return;
            }

            // 6. Успешный вход — сбрасываем счётчик
            checks = 0;
            MessageBox.Show("Вы успешно авторизовались.");

            TableWindow table = new TableWindow(isAdmin);
            table.Show();
            this.Close();
        }

        private bool checkCapcha()
        {
            return angel1.Angle % 360 == 0
        && angel2.Angle % 360 == 0
        && angel3.Angle % 360 == 0
        && angel4.Angle % 360 == 0;
        }
        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            Random random = new Random();
            int i = random.Next(1,3);
            i = i * 90;
            angel1.Angle = i;
            angel2.Angle = i;
            angel3.Angle = i;
            angel4.Angle = i;
        }

        private void blockUser()
        {
            const string sql = "UPDATE `demo`.`users` SET blocked = 1 WHERE login = @login AND blocked = 0;";

            using var command = new MySqlCommand(sql, conn);
            command.Parameters.AddWithValue("@login", login.Text.Trim());

            int rows = command.ExecuteNonQuery();
            if (rows > 0)
                MessageBox.Show("Вы заблокированы! Обратитесь к администратору.");
        }
    }
}